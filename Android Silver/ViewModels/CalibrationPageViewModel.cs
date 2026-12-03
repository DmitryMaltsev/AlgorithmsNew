using Android_Silver.Entities;
using Android_Silver.Entities.ExcelEntities;
using Android_Silver.Entities.FBEntities;
using Android_Silver.Entities.Visual;
using Android_Silver.Entities.Visual.Menus;
using Android_Silver.Services;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Timers;
using System.Windows.Input;


namespace Android_Silver.ViewModels
{
    public class CalibrationPageViewModel : BindableBase
    {

        #region Rising properties
        private ObservableCollection<BaseEntity> _baseEntities;
        public ObservableCollection<BaseEntity> BaseEntities
        {
            get { return _baseEntities; }
            set
            {
                _baseEntities = value;
                OnPropertyChanged(nameof(BaseEntities));
            }
        }

        private BaseEntity _cBaseEntity;
        public BaseEntity CBaseEntity
        {
            get { return _cBaseEntity; }
            set
            {
                _cBaseEntity = value;
                OnPropertyChanged(nameof(CBaseEntity));
            }
        }

        private ObservableCollection<string> _inspectorNames = new();

        public ObservableCollection<string> InspectorNames
        {
            get { return _inspectorNames; }
            set
            {
                _inspectorNames = value;
                OnPropertyChanged(nameof(InspectorNames));
            }
        }

        private string _cInspectorName;

        public string CInspectorName
        {
            get { return _cInspectorName; }
            set
            {
                _cInspectorName = value;
                OnPropertyChanged(nameof(CInspectorName));
            }
        }

        private string _systemMessage;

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

        public ICommand CreateReportCommand { get; set; }

        public ICommand StartPageConnectCommand { get; set; }
        public ICommand HomeCommand { get; set; }

        public ICommand SendDefaultCommand { get; set; }
        ExcelService _excelService { get; set; }

        public PicturesSet CPictureSet { get; set; }
        public EthernetEntities CEthernetEntities { get; set; }

        public ServiceActivePagesEntities CActivePagesEntities { get; set; }

        public TcpClientService CTcpClientService { get; set; }
        private FileSystemService _fileSystemService { get; set; }
        private MenusEntities _menuEntities { get; set; }
        private FBs _fbs;

        CalibrationEntity _calibrationEntity;

        System.Timers.Timer _sendTimer;
        public CalibrationPageViewModel()
        {
            CreateReportCommand = new Command(ExecuteCreateReport);
            HomeCommand = new Command(ExecuteHome);
            SendDefaultCommand = new Command(ExecuteSendDefault);
            StartPageConnectCommand = new Command(ExecuteStartPageConnect);
            _excelService = DIContainer.Resolve<ExcelService>();
            CActivePagesEntities = DIContainer.Resolve<ServiceActivePagesEntities>();
            CPictureSet = DIContainer.Resolve<PicturesSet>();
            CEthernetEntities = DIContainer.Resolve<EthernetEntities>();
            _fbs = DIContainer.Resolve<FBs>();
            CTcpClientService = DIContainer.Resolve<TcpClientService>();
            _fileSystemService = DIContainer.Resolve<FileSystemService>();
            _menuEntities = DIContainer.Resolve<MenusEntities>();
            _calibrationEntity = DIContainer.Resolve<CalibrationEntity>();
            string path = "E:\\Projects\\Algoritms\\AlgorithmsNewBase\\Android Silver\\Docs\\Калибровка_чеклист.xlsx";
            string sheet = "Матрица установок";
            string range = "A5:EA50";
            _baseEntities = new();
            List<List<string>> baseData = _excelService.GetCellsValue(path, sheet, range);
            SetBaseDatasValue(baseData);
            sheet = "Проверяющие";
            range = "A1:A40";
            List<List<string>> names = _excelService.GetCellsValue(path, sheet, range);
            InspectorNames.Clear();
            foreach (var name in names)
            {
                InspectorNames.Add(name[0]);
            }
            CInspectorName = InspectorNames[0];
            CTcpClientService.ClientDisconnected -= ClientDisconnectedCallback;
            CTcpClientService.ClientDisconnected += ClientDisconnectedCallback;
            _sendTimer = new System.Timers.Timer(1000);
            _sendTimer.Elapsed += _sendTimer_Elapsed;
        }


        private void _sendTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_sendTimer.Enabled)
                _sendTimer.Stop();
            if (_calibrationEntity.FanAccepted && _calibrationEntity.DefaultSendStep == 0 && _calibrationEntity.DataSended)
            {
                _calibrationEntity.DefaultSendStep = 1;
                _calibrationEntity.DataSended = false;
                SystemMessage = "Данные для вентилятора отправлены";
            }
            else
              if (_calibrationEntity.FanAccepted && _calibrationEntity.DefaultSendStep == 1 && _calibrationEntity.DataSended)
            {

            }
            else
            if (_calibrationEntity.FanAccepted && _calibrationEntity.DefaultSendStep == 2 && _calibrationEntity.DataSended)
            {

            }

            switch (_calibrationEntity.DefaultSendStep)
            {
                case 0:
                    {
                        if (!_calibrationEntity.DataSended)
                        {
                            ExcelEntity<float> fanFlow = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 2);
                            int sFanFlow = (int)fanFlow.Value;
                            int eFanFlow = (int)fanFlow.Value;
                            ExcelEntity<float> decrFanConfig = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 3);
                            int[] data = { sFanFlow,eFanFlow, _fbs.CFans.LowLimitBan,_fbs.CFans.HighLimitBan,_fbs.CFans.PressureFailureDelay,
                            _fbs.CFans.FanFailureDelay,(int)decrFanConfig.Value};
                            CTcpClientService.SetCommandToServer(_menuEntities.ETH_FAN_SETTINGS_ADDR, data);
                            _calibrationEntity.DataSended = true;
                        }
                    }
                    break;
                case 1:
                    {
                        ExcelEntity<float> ET1Config = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 13);
                        ExcelEntity<float> ET2Config = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 14);
                        ExcelEntity<float> Out1Config = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 16);
                        ExcelEntity<float> Out2Config = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 17);
                        ExcelEntity<float> AR1Config = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 18);
                        ExcelEntity<float> AR2Config = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 19);
                        ExcelEntity<float> AR3Config = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 20);
                        ExcelEntity<float> EHeaterConfig = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 21);
                        ExcelEntity<float> RecupConfig = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 22);
                        ExcelEntity<float> FanExhaustConfig = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 23);
                        ExcelEntity<float> ThermostatAlarmConfig = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == 24);
                        //int[] data = { sFanFlow,eFanFlow, _fbs.CFans.LowLimitBan,_fbs.CFans.HighLimitBan,_fbs.CFans.PressureFailureDelay,
                        //    _fbs.CFans.FanFailureDelay,(int)decrFanConfig.Value};
                        CTcpClientService.SetCommandToServer(_menuEntities.ETH_CONFIG_SETTINGS_ADDR, data);
                        _calibrationEntity.DataSended = true;

                    }
                    break;
                case 2:
                    {
                        return;
                    }
                    break;
            }
            if (!_sendTimer.Enabled)
                _sendTimer.Start();
        }

        int ReturnRoundedData(float val, int scale)
        {
            int result = 0;
            if (val > 0)
                result = (int)(val + 0.5 / Math.Pow(10, scale) * Math.Pow(10, scale));
            else
                result = (int)(val - 0.5 / Math.Pow(10, scale) * Math.Pow(10, scale));
            return result;
        }

        public void SetActivePageIfNeed()
        {
            if (!CEthernetEntities.IsConnected)
            {
                CActivePagesEntities.SetActivePageState(SActivePageState.StartPage);
                CPictureSet.Background = CPictureSet.Background;
            }
            else
            {
                CActivePagesEntities.SetActivePageState(SActivePageState.LoadingPage);
                CActivePagesEntities.NewPolls = true;
            }
            //   CActivePagesEntities.SetActivePageState(SActivePageState.LoadingPage);
        }

        void SetBaseDatasValue(List<List<string>> bData)
        {
            List<string> ids = bData[0];
            List<string> names = bData[1];
            BaseEntities = new();
            for (int i = 2; i < bData.Count; i++)
            {
                BaseEntities.Add(SetBaseDataValue(ids, names, bData[i]));
            }
            CBaseEntity = BaseEntities[0];
        }

        BaseEntity SetBaseDataValue(List<string> ids, List<string> names, List<string> data)
        {
            BaseEntity baseEntity = new();
            baseEntity.Model = new ExcelEntity<string>() { ID = int.Parse(ids[0]), Title = names[0], Value = data[0] };
            baseEntity.ExcelEntities = new();
            for (int i = 1; i < data.Count; i++)
            {
                data[i] = data[i].Trim().Replace(",", ".");
                baseEntity.ExcelEntities.Add(new ExcelEntity<float>()
                { ID = int.Parse(ids[i]), Title = names[i], Value = float.Parse(data[i], CultureInfo.InvariantCulture) });
            }
            return baseEntity;
        }

        #region Execute methods
        private void ExecuteCreateReport(object obj)
        {
            throw new NotImplementedException();
        }

        private void ExecuteSendDefault(object obj)
        {
            _calibrationEntity.Reset();
            SystemMessage = "Отправка данных по умолчанию";
            _sendTimer.Start();
        }

        async private void ExecuteStartPageConnect()
        {
            CEthernetEntities.ConnectIP =
                      $"{CEthernetEntities.IP1}.{CEthernetEntities.IP2}.{CEthernetEntities.IP3}.{CEthernetEntities.IP4}";
            CEthernetEntities.SystemMessage = "Check";
            CEthernetEntities.CanTryToConnect = false;
            if (!CTcpClientService.IsConnecting)
            {
                await CTcpClientService.Connect();
                if (CEthernetEntities.IsConnected)
                {
                    // CActivePagesEntities.SetActivePageState(SActivePageState.LoadingPage);
                    CPictureSet.SetPicureSetIfNeed(CPictureSet.LinkHeader, CPictureSet.LinkHeader.Selected);
                    CTcpClientService.MessageToServer = "";
                    //CTcpClientService.SendRecieveTask("299,56");
                    CTcpClientService.SendRecieveTask();
                    await _fileSystemService.SaveToFileAsync("ConnectIP", CEthernetEntities.ConnectIP);
                    // TcpClientService.SendRecieveTask("137,4");
                }
            }
            else
            {

                CPictureSet.SetPicureSetIfNeed(CPictureSet.LinkHeader, CPictureSet.LinkHeader.Default);
                CEthernetEntities.SystemMessage = "В данный момент подключаемся";
            }
        }

        private void ExecuteHome(object obj)
        {
            CActivePagesEntities.SetActivePageState(SActivePageState.BaseSettingsPage);
        }

        private void ClientDisconnectedCallback()
        {

            if (CActivePagesEntities != null)
            {
                CActivePagesEntities.SetActivePageState(SActivePageState.StartPage);
            }
        }

        #endregion
    }
}
