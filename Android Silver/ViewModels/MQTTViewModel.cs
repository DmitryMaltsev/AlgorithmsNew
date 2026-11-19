using Android_Silver.Entities;
using Android_Silver.Entities.MQTT;
using Android_Silver.Entities.Visual;
using Android_Silver.Services;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Input;


namespace Android_Silver.ViewModels
{
    public class MQTTViewModel : BindableBase
    {

        #region Riging proprty
        private string _systemMessage = "";
        //"{\r\n    " +
        //    "\"server\": \"m8.wqtt.ru\",\r\n   " +
        //    " \"port\": 21710,\r\n    \"port_tls\": 21711,\r\n    " +
        //    "\"websocket\": 21713,\r\n    \"user\": \"u_I59LTD\",\r\n    " +
        //    "\"password\": \"HojKCWkv\"\r\n}";
        public string SystemMessage
        {
            get { return _systemMessage; }
            set
            {
                _systemMessage = value;
                OnPropertyChanged(nameof(SystemMessage));
            }
        }

        private bool _initEnabled = true;

        public bool InitEnabled
        {
            get { return _initEnabled; }
            set
            {
                _initEnabled = value;
                OnPropertyChanged(nameof(InitEnabled));
            }
        }

        #endregion

        public ICommand SendCommand { get; private set; }
        public ICommand SendPostCommand { get; private set; }

        public MQTTEntity CMQTTEntity { get; set; }
        public EthernetEntities EthernetEntities { get; }
        public TcpClientService CTcpClientService { get; }
        public PicturesSet CPictureSet { get; }

        private FileSystemService _fileSystemService { get; set; }

        private MathService _mathService { get; set; }

        public MQTTViewModel()
        {
            //  testData = new MyData();
            SendCommand = new Command(AsyncSend);
            // SendPostCommand = new Command(ExecuteSendPost);
            CMQTTEntity = DIContainer.Resolve<MQTTEntity>();
            EthernetEntities = DIContainer.Resolve<EthernetEntities>();
            CTcpClientService = DIContainer.Resolve<TcpClientService>();
            CPictureSet = DIContainer.Resolve<PicturesSet>();
            _fileSystemService = DIContainer.Resolve<FileSystemService>();
            _mathService = DIContainer.Resolve<MathService>();
            //   ConnectCommand = new Command(ExecuteConnect);
            CMQTTEntity.server = "m8.wqtt.ru";
            CMQTTEntity.port = 21710;
            CMQTTEntity.CRC = 23;
            CMQTTEntity.user = "u_I59LTD";
            CMQTTEntity.password = "HojKCWkv";
            CMQTTEntity.DeviceID = 83738;
            CMQTTEntity.Tag = 1;
            CMQTTEntity.CreateExample();
            string result = _fileSystemService.ReadFromFile("Token");
            if (!result.Contains("Could not find file"))
            {
                CMQTTEntity.Token = result;
            }
            else
            {
                CMQTTEntity.Token = "";
            }

        }

        private void ExecuteSend()
        {
            //MyData result = Task.Run(() => AsyncSend()).GetAwaiter().GetResult();
        }

        public async void AsyncSend()
        {
            CTcpClientService.Disconnect();
            InitEnabled = false;
            await ExecuteConnect();
            if (EthernetEntities.IsConnected)
            {
                CMQTTEntity.MQTTInited = 0;
                // int[] index = { 1 };
                //  CTcpClientService.SetCommandToServer(149, index);
            }
            //MQTTSendGet("");
            ////MQTTSendGet("https://dash.wqtt.ru/api/devices/82116");
            //MQTTSendGet("https://dash.wqtt.ru/api/broker");
            //// MQTTSendGet("https://dash.wqtt.ru/api/devices");
        }

        async private Task ExecuteConnect()
        {
            await Task.Delay(500);
            EthernetEntities.ConnectIP =
                 $"{EthernetEntities.IP1}.{EthernetEntities.IP2}.{EthernetEntities.IP3}.{EthernetEntities.IP4}";
            CMQTTEntity.States = MQTTStates.GetServerInfo;

            int counter = 0;
            CMQTTEntity.Tag = 1;
            string messToClient = String.Empty;
            await CTcpClientService.Connect();
            if (EthernetEntities.IsConnected)
            {
                CPictureSet.SetPicureSetIfNeed(CPictureSet.LinkHeader, CPictureSet.LinkHeader.Selected);
                await _fileSystemService.SaveToFileAsync("ConnectIP", EthernetEntities.ConnectIP);
                SystemMessage = "Успешное подулючение";
            }
            else
            {
                SystemMessage = "Ошибка подключения к контроллеру";
            }
            if (EthernetEntities.IsConnected)
            {
                do
                {
                    switch (CMQTTEntity.States)
                    {
                        case MQTTStates.GetServerInfo:
                            {
                                (bool taskResult, MQTTEntity entity) = await Get<MQTTEntity>("https://dash.wqtt.ru/api/broker");
                                // bool taskResult = await MQTTSendGet("https://dash.wqtt.ru/api/broker", entity);
                                if (taskResult)
                                {
                                    CMQTTEntity.server = entity.server;
                                    CMQTTEntity.port = entity.port;
                                    CMQTTEntity.user = entity.user;
                                    CMQTTEntity.password = entity.password;
                                    CMQTTEntity.States = MQTTStates.SetControllerInit;
                                    SystemMessage = "Данные с сервера " + CMQTTEntity.server + " получены";
                                    counter = 0;
                                }
                                else
                                {
                                    counter++;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                        case MQTTStates.SetControllerInit:
                            {
                                int[] arr = { 1 };
                                CTcpClientService.SetCommandToServer(149, arr);
                                if (CTcpClientService.SendCommand(""))
                                {
                                    CMQTTEntity.States = MQTTStates.SetServerInfo;
                                    SystemMessage = "Контроллер в режиме инициализации";
                                }
                                else
                                {
                                    counter++;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                        case MQTTStates.SetServerInfo:
                            {
                                messToClient = CMQTTEntity.Tag.ToString() + "," + CMQTTEntity.server + "," + CMQTTEntity.port + ","
                                                                                            + CMQTTEntity.user + "," + CMQTTEntity.password;
                                byte[] bytes = System.Text.Encoding.ASCII.GetBytes(messToClient);
                                byte result = _mathService.CalculateChecksum(bytes);
                                CMQTTEntity.CRC = result;
                                char[] crcChar = _mathService.GetHexCharsFromByte(result);
                                messToClient += "," + crcChar[0] + crcChar[1];// + "\r\n";
                                if (CTcpClientService.SendMQTTCommand(messToClient))
                                {
                                    CMQTTEntity.States = MQTTStates.GetDevicesID;
                                    CMQTTEntity.MQTTInited = 0;
                                    counter = 0;
                                    SystemMessage = "Данные отправлены на сервер";
                                    CTcpClientService.Disconnect();
                                }
                                else
                                {
                                    counter++;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                        case MQTTStates.GetDevicesID:
                            {
                                (bool taskResult, MQTTDevices entity) = await Get<MQTTDevices>("https://dash.wqtt.ru/api/devices");
                                if (taskResult)
                                {
                                    CMQTTEntity.CMQTTDevices = entity;
                                    if (CMQTTEntity.CMQTTDevices.devices.Count == 0)
                                    {
                                        CMQTTEntity.States = MQTTStates.SetNewDevice;
                                        SystemMessage = "Устройств не обнаружено. Создаем устройство";
                                    }
                                    else
                                    {
                                        CMQTTEntity.States = MQTTStates.GetDevicesinfo;
                                        SystemMessage = "Устройства обнаружены";
                                    }
                                    counter = 0;
                                }
                                else
                                {
                                    counter++;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                        case MQTTStates.GetDevicesinfo:
                            {
                                bool isEqual = false;
                                int countChecker = 0;
                                foreach (MQTTDevice device in CMQTTEntity.CMQTTDevices.devices)
                                {
                                    (bool taskResult, ApiResponse apResp) =
                                                await Get<ApiResponse>(" https://dash.wqtt.ru/api/devices/" + device.Id.ToString());
                                    if (taskResult)
                                    {
                                        if (CMQTTEntity.CompareToDevice(apResp.Device))
                                        {
                                            isEqual = true;
                                            CMQTTEntity.States = MQTTStates.Colmpleted;
                                            SystemMessage = "Устройство с ID " + apResp.Device.Id + " cоответстует условиям";
                                            break;
                                        }
                                        countChecker++;
                                        counter = 0;
                                    }
                                    else
                                    {
                                        counter++;
                                        SystemMessage = "Счетчик=" + counter.ToString();
                                    }
                                }
                                if (!isEqual && countChecker == CMQTTEntity.CMQTTDevices.devices.Count && counter == 0)
                                {
                                    CMQTTEntity.States = MQTTStates.SetNewDevice;
                                    SystemMessage = "Найденные устройства не соответстуют условиям. Создаем новое устройство";
                                }
                            }
                            break;
                        case MQTTStates.SetNewDevice:
                            {
                                if (await ExecuteSendPost("https://dash.wqtt.ru/api/devices"))
                                {
                                    CMQTTEntity.States = MQTTStates.UpdateDevice;
                                    SystemMessage = "Создано новое устройство";
                                    counter = 0;
                                }
                                else
                                {
                                    counter = 10;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                        case MQTTStates.UpdateDevice:
                            {
                                if (await ExecuteSendPut("https://dash.wqtt.ru/api/devices/" + CMQTTEntity.CMQTTDevice.Id))
                                {
                                    CMQTTEntity.States = MQTTStates.NotifyDevice;
                                    SystemMessage = "Устройство обновлено";
                                    counter = 0;
                                }
                                else
                                {
                                    counter++;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                        case MQTTStates.NotifyDevice:
                            {
                                if (await ExecuteRefreshDevice("https://dash.wqtt.ru/api/devices/refresh"))
                                {
                                    CMQTTEntity.States = MQTTStates.Colmpleted;
                                    SystemMessage = "Оповещение отправлено";
                                    counter = 0;
                                }
                                else
                                {
                                    counter++;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                    }
                    await Task.Delay(800);
                }
                while (CMQTTEntity.States != MQTTStates.Colmpleted && counter < 10);
            }
            if (CMQTTEntity.States == MQTTStates.Colmpleted)
            {
                SystemMessage = "Инициализация MQTT завершена";
                await _fileSystemService.SaveToFileAsync("Token", CMQTTEntity.Token);
            }
            if (counter == 10)
                SystemMessage = "Ошибка инициализации. Количество попыток 10";
            InitEnabled = true;
        }

        async Task<(bool, T)> Get<T>(string address)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return (false, default);
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            try
            {
                //string mess = await client.GetStringAsync(address);
                var value = await client.GetFromJsonAsync<T>(address);
                return (true, value);
            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
                return (false, default);
            }
        }


        async Task<bool> ExecuteRefreshDevice(string address)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return false;
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            try
            {
                //SystemMessage = await client.GetStringAsync(address);
                NotifyResponce responce = await client.GetFromJsonAsync<NotifyResponce>(address);
                if (responce.Result != "ok")
                    return false;

            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
                return false;
            }
            return true;
        }

        public async Task<bool> ExecuteSendPost(string command)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return false;
            JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            string jsonPayload = JsonSerializer.Serialize(CMQTTEntity.CMQTTDevice, _serializerOptions);
            StringContent content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage resp = await client.PostAsync(command, content);
                resp.EnsureSuccessStatusCode();
                var res = await resp.Content.ReadFromJsonAsync<AResponse>();
                CMQTTEntity.CMQTTDevice.Id = res.Detail.DeviceId;
                return true;
            }
            catch (Exception ex)
            {
                //SystemMessage = ex.Message;
                return false;
            }
        }
        public async Task<bool> ExecuteSendPut(string command)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return false;
            JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            string jsonPayload = JsonSerializer.Serialize(CMQTTEntity.CMQTTDevice, _serializerOptions);
            StringContent content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");
            try
            {
                var resp = await client.PutAsync(command, content);
                resp.EnsureSuccessStatusCode();
                var res = await resp.Content.ReadFromJsonAsync<AResponse>();
                CMQTTEntity.CMQTTDevice.Id = res.Detail.DeviceId;
                return true;
            }
            catch (Exception ex)
            {
                //SystemMessage = ex.Message;
                return false;
            }
        }
    }

}
