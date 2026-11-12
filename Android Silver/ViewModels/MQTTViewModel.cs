using Android_Silver.Entities;
using Android_Silver.Entities.Modes;
using Android_Silver.Entities.MQTT;
using Android_Silver.Entities.Visual;
using Android_Silver.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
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
            SendPostCommand = new Command(ExecuteSendPost);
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

            await CTcpClientService.Connect();
            if (EthernetEntities.IsConnected)
            {

                CPictureSet.SetPicureSetIfNeed(CPictureSet.LinkHeader, CPictureSet.LinkHeader.Selected);
                await _fileSystemService.SaveToFileAsync("ConnectIP", EthernetEntities.ConnectIP);
                string messToClient = String.Empty;
                int counter = 0;
                CMQTTEntity.Tag = 1;
                // "," + _mqttEntitty.CRC + 
                do
                {
                    if (CMQTTEntity.Tag == 1)
                    {
                        messToClient = CMQTTEntity.Tag.ToString() + "," + CMQTTEntity.server + "," + CMQTTEntity.port + "," + CMQTTEntity.user + "," + CMQTTEntity.password;
                        byte[] bytes = System.Text.Encoding.ASCII.GetBytes(messToClient);
                        byte result =  _mathService.CalculateChecksum(bytes);
                        CMQTTEntity.CRC = result;
                        char[] crcChar = _mathService.GetHexCharsFromByte(result);
                        messToClient += "," + crcChar[0] + crcChar[1];// + "\r\n";
                    }
                    SystemMessage = counter.ToString();
                    CTcpClientService.SendMQTTCommand(messToClient);
                    counter += 1;
                    await Task.Delay(800);
                }
                while (counter < 10 && CMQTTEntity.Tag < 3);
                if (counter == 10)
                    SystemMessage = "Переполнение счетчика";
                else if(CMQTTEntity.Tag==3)
                {
                    SystemMessage = "Успешно отправлено";
                }
            }
            else
            {
                SystemMessage = "Ошибка подключения";
            }
            CTcpClientService.Disconnect();
        }

        private void MQTTSendGet(string address)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return;
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string? tokenString = CMQTTEntity.Token.ToString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", tokenString);
            try
            {
                SystemMessage = client.GetStringAsync(address).GetAwaiter().GetResult();
                CMQTTEntity = client.GetFromJsonAsync<MQTTEntity>(address).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
            }
        }

        public void ExecuteSendPost()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
                return;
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
                HttpResponseMessage resp = client.PostAsync("https://dash.wqtt.ru/api/devices", content).GetAwaiter().GetResult();
                resp.EnsureSuccessStatusCode();
                SystemMessage = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                SystemMessage = ex.Message;
            }
        }
    }



}
