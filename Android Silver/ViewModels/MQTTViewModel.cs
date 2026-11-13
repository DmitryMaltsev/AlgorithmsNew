using Android_Silver.Entities;
using Android_Silver.Entities.MQTT;
using Android_Silver.Entities.Visual;
using Android_Silver.Services;

using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows.Input;


namespace Android_Silver.ViewModels
{
    public class MQTTViewModel : BindableBase
    {

        #region Riging proprty
        MQTTDevice devicebuf { get; set; }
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
        }

        private void ExecuteSend()
        {
            //MyData result = Task.Run(() => AsyncSend()).GetAwaiter().GetResult();
        }

        public async void AsyncSend()
        {
            CTcpClientService.Disconnect();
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
            }
            if (EthernetEntities.IsConnected)
            {
                do
                {
                    switch (CMQTTEntity.States)
                    {
                        case MQTTStates.GetServerInfo:
                            {
                                MQTTEntity entity=new MQTTEntity();
                                bool taskResult = await MQTTSendGet("https://dash.wqtt.ru/api/broker", entity);
                                if (taskResult)
                                {
                                    CMQTTEntity.server = entity.server;
                                    CMQTTEntity.port=entity.port;
                                    CMQTTEntity.user=entity.user;
                                    CMQTTEntity.password=entity.password;
                                    CMQTTEntity.States = MQTTStates.SetControllerInit;
                                    SystemMessage = "Данные с сервера " + CMQTTEntity.server + " получены";
                                    counter = 0;
                                }
                                else
                                {
                                    EthernetEntities.EthernetMessage = "Нет доступа к сайту";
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
                                    //if (CMQTTEntity.MQTTInited == 1)
                                    //{
                                    //    CMQTTEntity.States = MQTTStates.SetServerInfo;
                                    //    SystemMessage = "Контроллер в режиме инициализации";
                                    //}
                                    //else
                                    //{
                                    //    counter++;
                                    //    SystemMessage = "Счетчик=" + counter.ToString();
                                    //}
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
                                //if (CMQTTEntity.Tag == 1)                           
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
                                if (await MQTTGetDevicesID("https://dash.wqtt.ru/api/devices"))
                                {
                                    if (CMQTTEntity.Roots.devices.Count == 0)
                                    {
                                        CMQTTEntity.States = MQTTStates.SetNewDevice;
                                    }
                                    else
                                    {
                                        CMQTTEntity.States = MQTTStates.GetDevicesinfo;
                                    }
                                    counter = 0;
                                }
                            }
                            break;
                        case MQTTStates.GetDevicesinfo:
                            {
                                bool isEqual = false;
                                int countChecker = 0;
                                foreach (MQTTDevice device in CMQTTEntity.Roots.devices)
                                {
                                    devicebuf = new MQTTDevice();
                                    if (await MQTTGetDeviceInfo(" https://dash.wqtt.ru/api/devices/" + device.id.ToString()))
                                    {
                                        if (CMQTTEntity.CompareToDevice(devicebuf))
                                        {
                                            isEqual = true;
                                            CMQTTEntity.States = MQTTStates.Colmpleted;
                                            break;
                                        }
                                        countChecker++;
                                        counter = 0;
                                    }
                                    else
                                    {
                                        counter++;
                                    }
                                }
                                if (!isEqual && countChecker == CMQTTEntity.Roots.devices.Count && counter == 0)
                                {
                                    CMQTTEntity.States = MQTTStates.SetNewDevice;
                                }
                            }
                            break;
                        case MQTTStates.SetNewDevice:
                            {
                                if (await ExecuteSendPost())
                                {
                                    CMQTTEntity.States = MQTTStates.Colmpleted;
                                    counter = 0;
                                }
                                else
                                {
                                    counter = 10;
                                    SystemMessage = "Счетчик=" + counter.ToString();
                                }
                            }
                            break;
                    }
                    await Task.Delay(800);
                }
                while (CMQTTEntity.States != MQTTStates.Colmpleted && counter < 10);
            }
        }

        async Task<bool> MQTTSendGet(string address,MQTTEntity entity)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return false;
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            try
            {
                SystemMessage = await client.GetStringAsync(address);
                var localEntity = await client.GetFromJsonAsync<MQTTEntity>(address);
                entity.server=localEntity.server;
                entity.port=localEntity.port;
                entity.user=localEntity.user;   
                entity.password=localEntity.password;
            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
                return false;
            }
            return true;
        }

        async Task<bool> MQTTGetDevicesID(string address)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return false;
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            try
            {
                SystemMessage = await client.GetStringAsync(address);
                CMQTTEntity.Roots = await client.GetFromJsonAsync<Roots>(address);
            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
                return false;
            }
            return true;
        }

        async Task<bool> MQTTGetDeviceInfo(string address)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return false;
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            try
            {
               // SystemMessage = await client.GetStringAsync(address);
                devicebuf = await client.GetFromJsonAsync<MQTTDevice>(address);
            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
                return false;
            }
            return true;
        }

        public async Task<bool> ExecuteSendPost()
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
            string jsonPayload = JsonSerializer.Serialize(CMQTTEntity.Root, _serializerOptions);
            StringContent content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");
            try
            {
                HttpResponseMessage resp = await client.PostAsync("https://dash.wqtt.ru/api/devices", content);
                resp.EnsureSuccessStatusCode();
                SystemMessage = await resp.Content.ReadAsStringAsync();
                return true;
            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
                return false;
            }
        }
    }



}
