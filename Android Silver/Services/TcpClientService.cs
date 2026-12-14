using Android_Silver.Entities;
using Android_Silver.Entities.ExcelEntities;
using Android_Silver.Entities.FBEntities;
using Android_Silver.Entities.Modes;
using Android_Silver.Entities.MQTT;
using Android_Silver.Entities.Visual;
using Android_Silver.Entities.Visual.Menus;
using Android_Silver.ViewModels;

using DocumentFormat.OpenXml.Drawing.Diagrams;

using Microsoft.Maui.Controls;

using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.Services
{

    public class TcpClientService
    {

        private NetworkStream _stream;
        private EthernetEntities _ethernetEntities { get; set; }
        private ModesEntities _modesEntities { get; set; }
        private FBs _fbs { get; set; }
        private PicturesSet _pictureSet { get; set; }

        public bool IsConnecting { get; private set; } = false;
        private volatile bool _isSending = false;
        public bool IsRecieving { get; private set; } = false;

        private string _messageToServer = String.Empty;
        public string MessageToServer
        {
            get { return _messageToServer; }
            set { _messageToServer = value; }
        }
        public int ResieveCounter { get; set; }

        public Action<int> SetMode1Action { get; set; }

        private ActivePagesEntities _activePageEntities { get; set; }

        MenusEntities _menusEntities { get; set; }

        MathService _mathService { get; set; }

        private ServiceActivePagesEntities _servActivePageEntities { get; set; }

        public Action ClientDisconnected { get; set; }

        private FilesEntities _filesEntities;

        private ReadWriteService _readWriteService;

        public List<ushort> WriteValuesList = new List<ushort>();
        private byte[] _readValuesArr;
        private MQTTEntity _mqttEntitty { get; set; }

        private CalibrationEntity _calibrationEntity { get; set; }

        public TcpClientService()
        {
            _ethernetEntities = DIContainer.Resolve<EthernetEntities>();
            _modesEntities = DIContainer.Resolve<ModesEntities>();
            _activePageEntities = DIContainer.Resolve<ActivePagesEntities>();
            _menusEntities = DIContainer.Resolve<MenusEntities>();
            _fbs = DIContainer.Resolve<FBs>();
            _pictureSet = DIContainer.Resolve<PicturesSet>();
            _servActivePageEntities = DIContainer.Resolve<ServiceActivePagesEntities>();
            _mathService = DIContainer.Resolve<MathService>();
            _filesEntities = DIContainer.Resolve<FilesEntities>();
            _fbs.OtherSettings.SpecModeAction += SpecModeCallback;
            _readWriteService = DIContainer.Resolve<ReadWriteService>();
            _mqttEntitty = DIContainer.Resolve<MQTTEntity>();
            _calibrationEntity = DIContainer.Resolve<CalibrationEntity>();
            //isConnected=TryConnect(tcpClient, ip, port, ref _systemMessage);
            //RecieveData(100,8);
        }

        public async Task Connect()
        {
            try
            {
                _ethernetEntities.Client = new TcpClient();
                _ethernetEntities.Client.ReceiveTimeout = 1200;
                _ethernetEntities.Client.SendTimeout = 1200;
                _ethernetEntities.IsConnected = false;
                IsConnecting = true;
                _ethernetEntities.CanTryToConnect = !IsConnecting;
                using var cts = new CancellationTokenSource();
                Task connectTask = _ethernetEntities.Client.ConnectAsync(_ethernetEntities.ConnectIP, _ethernetEntities.ConnectPort);
                var completed = await Task.WhenAny(connectTask, Task.Delay(3000, cts.Token));
                if (completed != connectTask)
                {
                    cts.Cancel();
                    ConnectExeption("Не удалось подключиться за указаный период");
                }
                else
                {
                    cts.Cancel();
                    try
                    {
                        await connectTask;
                        if (_ethernetEntities.PagesTab == 1 || _ethernetEntities.PagesTab == 3)
                        {
                            _servActivePageEntities.SetActivePageState(SActivePageState.LoadingPage);
                            _servActivePageEntities.NewPolls = true;
                        }
                        _ethernetEntities.EthernetMessage = "Успешное подключение";
                        _ethernetEntities.SystemMessage = "Успешное подключение";
                        _ethernetEntities.IsConnected = true;
                        IsConnecting = false;
                        _fbs.CUpdater.ReadyToWriteUpdate = true;
                        _ethernetEntities.CanTryToConnect = !IsConnecting;
                    }
                    catch (Exception ex)
                    {
                        ConnectExeption("Не удалось подключиться за указаный период");
                    }
                }
            }
            catch (Exception ex)
            {
                ConnectExeption(ex.Message);
            }
        }

        private void ConnectExeption(string message)
        {
            _ethernetEntities.Client.Close();
            _ethernetEntities.Client.Dispose();
            _ethernetEntities.SystemMessage = message;
            _ethernetEntities.IsConnected = false;
            IsConnecting = false;
            _ethernetEntities.CanTryToConnect = !IsConnecting;
            _ethernetEntities.EthernetMessage = message;
        }


        StringBuilder sbResult;

        public void SendRecieveTask()
        {
            Task.Run(async () =>
             {
                 while (_ethernetEntities.IsConnected)
                 {
                     GetMessagesState();
                     string messToClient = GetMessageToServer();
                     if (!_isSending)
                     {
                         if (await SendCommand(messToClient))
                         {
                             _ethernetEntities.SystemMessage = "Успешное чтение " + ResieveCounter;
                         }
                     }
                     await Task.Delay(100);
                 }
             });
        }

        bool IsModbusDataRight(byte[] data, int length)
        {
            if (length < 3)
                return false;
            ushort crc = GetCRC(data, (ushort)(length - 2));
            byte lb = (byte)(crc & 0xff);
            byte hb = (byte)(crc >> 8);
            if (lb != data[length - 2] || hb != data[length - 1])
                return false;
            return true;
        }

        ushort GetCRC(byte[] data, ushort length)
        {
            ushort crc = 0XFFFF;
            for (ushort i = 0; i < length; i++)
            {
                crc ^= (ushort)data[i];
                for (ushort j = 0; j < 8; j++)
                {
                    bool lbSet = (crc & 0x0001) != 0;
                    crc >>= 1;
                    if (lbSet)
                        crc ^= 0xA001;
                }
            }
            return crc;
        }

        private void GetMessagesState()
        {
            //Условие при котором мы определям, что мы находимся на странице календаря или переходим на нее.
            bool isReadingShedTable = (_activePageEntities.IsLoadingPage || _activePageEntities.IsTSettingsPage)
                && _modesEntities.CTimeModeValues.Count > 0 && _modesEntities.CTimeModeValues[0].Mode2Num == 3;
            if (_fbs.CUpdater.IsUpdate == 1)
            {
                _ethernetEntities.CMessageState = MessageStates.UpdaterMessage;
            }
            else
            if (_ethernetEntities.PagesTab == 0)
            {
                _ethernetEntities.CMessageState = MessageStates.UserMessage;
            }
            else
            if (_ethernetEntities.PagesTab == 1)
            {
                if (_servActivePageEntities.IsControllerCheckPage)
                {
                    _ethernetEntities.CMessageState = MessageStates.ControllerCheck;
                }
                else
                if (_ethernetEntities.CMessageState == MessageStates.ServiceMessage1)
                {
                    _ethernetEntities.CMessageState = MessageStates.ServiceMessage2;
                }
                else
                if (_ethernetEntities.CMessageState == MessageStates.ServiceMessage2)
                {
                    _ethernetEntities.CMessageState = MessageStates.ServiceMessage3;
                }
                else
                    _ethernetEntities.CMessageState = MessageStates.ServiceMessage1;
            }
            else
            if (_ethernetEntities.PagesTab == 3)
            {
                if (_ethernetEntities.CMessageState == MessageStates.ServiceMessage1)
                {
                    _ethernetEntities.CMessageState = MessageStates.ServiceMessage2;
                }
                else
                if (_ethernetEntities.CMessageState == MessageStates.ServiceMessage2)
                {
                    _ethernetEntities.CMessageState = MessageStates.ServiceMessage3;
                }
                else
               if (_ethernetEntities.CMessageState == MessageStates.ServiceMessage3)
                {
                    _ethernetEntities.CMessageState = MessageStates.ControllerCheck;
                }
                else
               if (_ethernetEntities.CMessageState == MessageStates.ControllerCheck)
                {
                    _ethernetEntities.CMessageState = MessageStates.UserMessage;
                }
                else
                    _ethernetEntities.CMessageState = MessageStates.ServiceMessage1;
            }
            if (_ethernetEntities.PagesTab == 2)
            {
                if (_mqttEntitty.MQTTInited == 1)
                {
                    _ethernetEntities.CMessageState = MessageStates.MQTTMessage;
                }
                else
                {
                    _ethernetEntities.CMessageState = MessageStates.UserMessage;
                }
            }

        }

        private string GetMessageToServer()
        {
            string messToClient = MessageToServer;

            if (String.IsNullOrEmpty(messToClient) || _ethernetEntities.CMessageState == MessageStates.UpdaterMessage)
            {
                switch (_ethernetEntities.CMessageState)
                {
                    case MessageStates.UserMessage:
                        {
                            //167
                            _readValuesArr = new byte[] { 1, 3, 0, 1, 0, 167 };
                            // messToClient = "0100,058\r\n";
                        }
                        break;
                    case MessageStates.ServiceMessage1:
                        {
                            //180
                            _readValuesArr = new byte[] { 1, 3, 1, 44, 0, 180 };

                        }
                        break;
                    case MessageStates.ServiceMessage2:
                        {
                            //
                            _readValuesArr = new byte[] { 1, 3, 1, 224, 0, 180 };
                        }
                        break;
                    case MessageStates.ServiceMessage3:
                        {
                            // _readValuesArr = new byte[] { 1, 3, 2, 38, 0, 250 };
                            _readValuesArr = new byte[] { 1, 3, 2, 148, 0, 172 };
                        }
                        break;
                    case MessageStates.ControllerCheck:
                        {
                            _readValuesArr = new byte[] { 1, 3, 3, 64, 0, 68 };
                        }
                        break;
                    case MessageStates.UpdaterMessage:
                        {
                            messToClient = "";
                            for (int i = 0; i < _fbs.CUpdater.UseCharData.GetLength(1); i++)
                            {
                                messToClient += _fbs.CUpdater.UseCharData[_fbs.CUpdater.CurrentPacket - 1, i];

                            }
                            messToClient += "\r\n";
                        }
                        break;
                    case MessageStates.MQTTMessage:
                        {
                            messToClient = String.Empty;
                            // "," + _mqttEntitty.CRC + 
                            if (_mqttEntitty.Tag == 1)
                            {
                                messToClient = _mqttEntitty.Tag.ToString() + "," + _mqttEntitty.server + ","
                                    + _mqttEntitty.port;
                                byte[] bytes = System.Text.Encoding.ASCII.GetBytes(messToClient);
                                byte result = _mathService.CalculateChecksum(bytes);
                                _mqttEntitty.CRC = result;
                                char[] crcChar = _mathService.GetHexCharsFromByte(result);
                                messToClient += "," + crcChar[0] + crcChar[1] + "\r\n";
                            }
                            else
                            if (_mqttEntitty.Tag == 2)
                            {
                                messToClient = _mqttEntitty.Tag.ToString() + "," + _mqttEntitty.user + "," + _mqttEntitty.password;
                                byte[] bytes = System.Text.Encoding.ASCII.GetBytes(messToClient);
                                byte result = _mathService.CalculateChecksum(bytes);
                                _mqttEntitty.CRC = result;
                                char[] crcChar = _mathService.GetHexCharsFromByte(result);
                                messToClient += "," + crcChar[0] + crcChar[1] + "\r\n";
                            }
                        }
                        break;
                }
            }
            return messToClient;
        }

        private int _trySendcounter = 0;
        public async Task<bool> SendCommand(string command)
        {
            _isSending = true;
            sbResult = new StringBuilder();
            _trySendcounter = 0;
            do
            {
                try
                {
                    _stream = _ethernetEntities.Client.GetStream();
                    ushort startAddress = 300;
                    //Работа прошивки
                    if (command.Length > 0 && _ethernetEntities.CMessageState == MessageStates.UpdaterMessage)
                    {
                        byte[] buffer = new byte[2200];
                        StreamWriter writer = new StreamWriter(_stream, Encoding.ASCII);
                        writer.WriteLine(command);
                        writer.Flush();
                        byte[] respData = new byte[2200];
                        int sBytes = _stream.Read(respData, 0, respData.Length);
                        string result = string.Empty;
                        do
                        {
                            result += (Encoding.ASCII.GetString(respData, 0, sBytes));
                        }
                        while (_stream.DataAvailable);

                        //Парсинг ответа
                        var result2 = result.Split(",");
                        byte id0 = 0;
                        byte id1 = 0;
                        ushort id = 0;
                        bool isRightResponse = false;
                        if (result2.Length == 2)
                        {
                            id0 = _mathService.GetByteFromHexChar(result2[0][0], result2[0][1]);
                            id1 = _mathService.GetByteFromHexChar(result2[0][2], result2[0][3]);
                            id = (ushort)((id0 << 8) | id1);
                        }

                        bool isRightPacket = false;
                        bool isAllDataSender = false;
                        if (result2.Length == 2 && result2[1].Contains("OK") && id == _fbs.CUpdater.CurrentPacket)
                        {
                            isRightResponse = true;
                            if (_fbs.CUpdater.CurrentPacket < _fbs.CUpdater.PacketsCount.Value)
                            {
                                isRightPacket = true;
                            }
                            else
                            {
                                isAllDataSender = true;
                            }
                        }
                        if (isAllDataSender)
                        {
                            _fbs.CUpdater.PacketsCount.Value = 0;
                            _fbs.CUpdater.IsUpdate = 0;
                            _fbs.CUpdater.CurrentPacket = 0;
                            _fbs.CUpdater.ResultPackets = "Успешно скопровано";
                        }
                        else
                        if (isRightPacket)
                        {
                            if (_fbs.CUpdater.CurrentPacket < _fbs.CUpdater.PacketsCount.Value)
                            {
                                _fbs.CUpdater.CurrentPacket += 1;
                                _fbs.CUpdater.ResendCounter = 0;
                                _fbs.CUpdater.ResultPackets = _fbs.CUpdater.CurrentPacket + "/" + _fbs.CUpdater.PacketsCount.Value;
                            }
                        }
                        else
                        {
                            _fbs.CUpdater.ResendCounter += 1;
                            if (_fbs.CUpdater.ResendCounter > 100)
                            {
                                _fbs.CUpdater.PacketsCount.Value = 0;
                                _fbs.CUpdater.IsUpdate = 0;
                                _fbs.CUpdater.CurrentPacket = 0;
                            }
                        }
                        if (!isRightResponse)
                        {
                            _trySendcounter += 1;
                            _ethernetEntities.SystemMessage = $"количество попыток {_trySendcounter}";
                            await Task.Delay(80);
                        }
                        else
                        {
                            ResieveCounter += 1;
                            _isSending = false;
                            return true;
                        }
                    }
                    else
                    {
                        //Запись в контроллер
                        if (WriteValuesList.Count > 0)
                        {
                            byte[] buffer = new byte[8 + (WriteValuesList.Count - 1) * 2];
                            buffer[0] = 1;
                            buffer[1] = 16;
                            //Начальный регистр
                            buffer[2] = (byte)(WriteValuesList[0] >> 8);
                            buffer[3] = (byte)(WriteValuesList[0]);
                            //Количество регистров
                            buffer[4] = (byte)((WriteValuesList.Count - 1) >> 8);
                            buffer[5] = (byte)(WriteValuesList.Count - 1);
                            byte addressIndex = 6;
                            for (int i = 1; i < WriteValuesList.Count; i++)
                            {
                                buffer[addressIndex++] = (byte)(WriteValuesList[i] >> 8);
                                buffer[addressIndex++] = (byte)(WriteValuesList[i]);
                            }
                            ushort crc = GetCRC(buffer, (ushort)(buffer.Length - 2));
                            buffer[buffer.Length - 2] = (byte)(crc & 0xff);
                            buffer[buffer.Length - 1] = (byte)(crc >> 8);
                            _stream.Write(buffer, 0, buffer.Length);
                        }
                        else
                        {
                            //Чтение из контроллера
                            ushort crc = GetCRC(_readValuesArr, (ushort)_readValuesArr.Length);
                            byte[] sendData = new byte[_readValuesArr.Length + 2];
                            for (int i = 0; i < _readValuesArr.Length; i++)
                            {
                                sendData[i] = _readValuesArr[i];
                            }
                            sendData[sendData.Length - 2] = (byte)(crc & 0xff);
                            sendData[sendData.Length - 1] = (byte)(crc >> 8);
                            // _sendRecieveCts.Token
                            _stream.Write(sendData, 0, sendData.Length);
                        }
                        //Принятие после отправленного пакета
                        byte[] data = new byte[2200];
                        int bytes = _stream.Read(data, 0, data.Length);
                        while (_stream.DataAvailable) { }
                        ;
                        if (IsModbusDataRight(data, (ushort)(bytes)))
                        {
                            byte func = data[1];
                            ushort addr1 = (ushort)(data[2] << 8);
                            ushort addr2 = data[3];
                            startAddress = (ushort)(data[2] << 8 | data[3]); //(ushort)(addr1 | addr2);//(ushort)(data[2] << 8) | (ushort)(data[3]);
                            ushort regsCount = (ushort)(data[4] << 8 | data[5]);
                            if (func == 3)
                            {
                                ushort bufferLength = 6;
                                for (ushort i = startAddress; i < startAddress + regsCount; i++)
                                {
                                    bufferLength = await _readWriteService.EthernetData_Read(data, i, bufferLength, func);
                                }
                            }
                            else if (func == 16)
                            {
                                int addrCount = WriteValuesList.Count - 1;
                                data = new byte[addrCount * 2];
                                int index = 0;
                                for (int j = 1; j < WriteValuesList.Count; j++)
                                {
                                    data[index++] = (byte)(WriteValuesList[j] >> 8);
                                    data[index++] = (byte)WriteValuesList[j];
                                }
                                ushort startIndex = 0;
                                for (ushort i = startAddress; i < startAddress + addrCount; i++)
                                {
                                    startIndex = await _readWriteService.EthernetData_Read(data, i + _menusEntities.WriteOffset, startIndex, func);
                                }
                                WriteValuesList.Clear();
                                if (_servActivePageEntities.IsLoadingPage)
                                {
                                    _servActivePageEntities.SetActivePageState(SActivePageState.BaseSettingsPage);
                                }
                            }
                            ResieveCounter += 1;
                            _isSending = false;
                            return true;
                        }
                        else
                        {
                            _trySendcounter += 1;
                            _ethernetEntities.SystemMessage = $"Не совпадает контрольная сумма " + _trySendcounter;
                            await Task.Delay(80);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _trySendcounter += 1;
                    _ethernetEntities.SystemMessage = $"Ошибка соединения {_trySendcounter}";
                    // WriteValuesList.Clear();
                    await Task.Delay(80);
                }
                // && _ethernetEntities.MessageToServer==String.Empty
            }
            while (_isSending && _trySendcounter < 15 && MessageToServer == String.Empty && !_filesEntities.FileIsReading);
            _isSending = false;
            if (_trySendcounter == 15)
            {
                WriteValuesList.Clear();
                _pictureSet.SetPicureSetIfNeed(_pictureSet.LinkHeader, _pictureSet.LinkHeader.Default);
                if (_ethernetEntities.IsConnected == true)
                {
                    _ethernetEntities.SystemMessage = "Превышено максимальное количество попыток - 15";
                    _ethernetEntities.EthernetMessage = "Превышено максимальное количество попыток передачи данных.\r\nПодключитесь повторно.";
                    ClientDisconnected?.Invoke();
                    _activePageEntities.SetActivePageState(ActivePageState.StartPage);
                    Disconnect();
                }
                else
                {
                    Disconnect();
                }
            }
            return false;
        }



        public bool SendMQTTCommand(string command)
        {
            if (_mqttEntitty.MQTTInited == 1)
            {
                bool success = true;
                string responseCheck = String.Empty;
                try
                {
                    byte[] buffer = new byte[2200];
                    _stream = _ethernetEntities.Client.GetStream();
                    StreamWriter writer = new StreamWriter(_stream, Encoding.ASCII);
                    writer.WriteLine(command);
                    writer.Flush();
                    byte[] respData = new byte[2200];
                    int sBytes = _stream.Read(respData, 0, respData.Length);
                    while (_stream.DataAvailable) { }
                    ;
                    string result = (Encoding.ASCII.GetString(respData, 0, sBytes));
                    //Парсинг ответа
                    if (_mqttEntitty.Tag == 1)
                    {
                        responseCheck = _mqttEntitty.Tag.ToString() + "," + _mqttEntitty.server + ","
                                                                                        + _mqttEntitty.CRC.ToString("X") + "\r\n"; //"\r\n";
                        ushort crc = GetCRC(buffer, (ushort)(buffer.Length - 2));
                        var res = result.Split(",");
                        if (res.Length == 2 && res[1].Contains("OK"))
                        {
                            _mqttEntitty.MQTTInited = 0;
                        }
                    }
                    _ethernetEntities.SystemMessage = responseCheck + "=" + result + " ожидаем " + responseCheck.Length + " получаем " + result.Length;
                    //else
                    //if (_mqttEntitty.Tag == 2)
                    //{
                    //    responseCheck = _mqttEntitty.Tag.ToString() + "," + _mqttEntitty.port + "," + _mqttEntitty.user + "," + _mqttEntitty.password + ","
                    //        + _mqttEntitty.CRC.ToString("X") + "\r\n";//\r\n";
                    //    //ushort crc = GetCRC(buffer, (ushort)(buffer.Length - 2));

                    //    if (result == responseCheck)
                    //    {
                    //        _mqttEntitty.Tag = 3;
                    //    }
                    //}
                }
                catch (Exception ex)
                {
                    _ethernetEntities.SystemMessage = ex.Message;
                    // throw;
                }
            }
            else
            {

            }
            return true;
        }

        private void SendModbusCommand()
        {
        }


        public void Disconnect()
        {
            _fbs.CUpdater.IsUpdate = 0;
            _fbs.CUpdater.CurrentPacket = 0;
            _fbs.CUpdater.PacketsCount.Value = 0;
            _ethernetEntities.IsConnected = false;
            _fbs.CUpdater.ReadyToWriteUpdate = true;
            _isSending = false;
            _calibrationEntity.ResetIsChecked();
            //SystemMessage = "Соединение разорвано";
            if (_ethernetEntities.Client != null)
            {
                _ethernetEntities.Client.Close();
                _ethernetEntities.Client.Dispose();
            }

            if (_stream != null)
            {
                _stream.Close();
                _stream.Dispose();
            }
        }

        /// <summary>
        /// Основной метод передачи данных на сервер
        /// </summary>
        /// <param name="address"></param>
        /// <param name="values"></param>
        public void SendCommandToServer(int address, int[] values)
        {
            if (_ethernetEntities.CMessageState != MessageStates.UpdaterMessage)
            {
                WriteValuesList.Clear();
                WriteValuesList.Add((ushort)address);
                for (int i = 0; i < values.Length; i++)
                {
                    WriteValuesList.Add((ushort)values[i]);
                }
            }
        }

        #region OtherSettings callbacks
        private void SpecModeCallback(bool val)
        {
            int specActive = val ? 1 : 0;
            int[] vals = { specActive };
            SendCommandToServer(166, vals);
        }
        #endregion
    }
}
