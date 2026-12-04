using Android_Silver.Entities;
using Android_Silver.Entities.ExcelEntities;
using Android_Silver.Entities.FBEntities;
using Android_Silver.Entities.Visual;
using Android_Silver.Entities.Visual.Menus;
using Android_Silver.Services;

using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;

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


        #region Timer callback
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
              if (_calibrationEntity.ConfigAccepted && _calibrationEntity.DefaultSendStep == 1 && _calibrationEntity.DataSended)
            {
                _calibrationEntity.DefaultSendStep = 2;
                _calibrationEntity.DataSended = false;
                SystemMessage = "Данные для конфигурации отправлены";
            }
            else
            if (_calibrationEntity.RecupAccepted && _calibrationEntity.DefaultSendStep == 2 && _calibrationEntity.DataSended)
            {
                _calibrationEntity.DefaultSendStep = 3;
                _calibrationEntity.DataSended = false;
                SystemMessage = "Данные для рекуператора отправлены";
            }
            if (_calibrationEntity.TaSpAccepted && _calibrationEntity.DefaultSendStep == 3 && _calibrationEntity.DataSended)
            {
                _calibrationEntity.DefaultSendStep = 4;
                _calibrationEntity.DataSended = false;
                SystemMessage = "Данные для настроек термоанемометров отправлены";
            }
            if (_calibrationEntity.ModesAccepted && _calibrationEntity.DefaultSendStep == 4 && _calibrationEntity.DataSended)
            {
                _calibrationEntity.DefaultSendStep = 5;
                _calibrationEntity.DataSended = false;
                SystemMessage = "Данные для уставок режимов отправлены";
            }
            if (_calibrationEntity.TaCalibrateAccepted && _calibrationEntity.DefaultSendStep == 5 && _calibrationEntity.DataSended)
            {
                _calibrationEntity.DefaultSendStep = 6;
                _calibrationEntity.DataSended = false;
                SystemMessage = "Данные для калибровки термоанемометров отправлены";
            }
            if (_calibrationEntity.RecupCurrentAccepted && _calibrationEntity.DefaultSendStep == 4 && _calibrationEntity.DataSended)
            {
                _calibrationEntity.DefaultSendStep = 7;
                _calibrationEntity.DataSended = false;
                SystemMessage = "Данные профилей рекуператоров отправлены";
            }

            switch (_calibrationEntity.DefaultSendStep)
            {
                case 0:
                    {
                        if (!_calibrationEntity.DataSended)
                        {
                            bool sucess = false;
                            (sucess, int fanFlow) = ReturnValueByIndex(id: 2, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка номинального расхода. ID=" + 2;
                                return;
                            }
                            int sFanFlow = fanFlow;
                            int eFanFlow = fanFlow;
                            (sucess, int decrFanConfig) = ReturnValueByIndex(id: 3, min: 0, max: 1, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка функция снижения оборотов. ID=" + 3;
                                return;
                            }
                            int[] data = { sFanFlow,eFanFlow, _fbs.CFans.LowLimitBan,_fbs.CFans.HighLimitBan,_fbs.CFans.PressureFailureDelay,
                            _fbs.CFans.FanFailureDelay,decrFanConfig};
                            CTcpClientService.SetCommandToServer(_menuEntities.ETH_FAN_SETTINGS_ADDR, data);
                            _calibrationEntity.DataSended = true;
                        }
                    }
                    break;
                case 1:
                    {
                        if (!_calibrationEntity.DataSended)
                        {
                            bool sucess = false;
                            (sucess, int ET1) = ReturnValueByIndex(id: 13, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналоговыого выхода ET1. ID=" + 13;
                                return;
                            }
                            (sucess, int ET2) = ReturnValueByIndex(id: 14, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового выхода ET2. ID=" + 14;
                                return;
                            }
                            (sucess, int OUT1) = ReturnValueByIndex(id: 15, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дискретного выхода OUT1. ID=" + 15;
                                return;
                            }
                            (sucess, int OUT2) = ReturnValueByIndex(id: 16, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дискретного выхода OUT2. ID=" + 16;
                                return;
                            }
                            (sucess, int AR1) = ReturnValueByIndex(id: 17, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового входа AR1. ID=" + 17;
                                return;
                            }
                            (sucess, int AR2) = ReturnValueByIndex(id: 18, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового входа AR2. ID=" + 18;
                                return;
                            }
                            (sucess, int AR3) = ReturnValueByIndex(id: 19, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового входа AR3. ID=" + 19;
                                return;
                            }
                            (sucess, int ehConfig) = ReturnValueByIndex(id: 20, min: 0, max: 2, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка эл. калорифера в работе. ID=" + 20;
                                return;
                            }
                            (sucess, int recupConfig) = ReturnValueByIndex(id: 21, min: 0, max: 3, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка конфигурации рекуператора. ID=" + 21;
                                return;
                            }
                            (sucess, int eFanConfig) = ReturnValueByIndex(id: 22, min: 0, max: 1, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка в наличии вытяжного вентилятора. ID=" + 22;
                                return;
                            }
                            (sucess, int thermostatConfig) = ReturnValueByIndex(id: 23, min: 0, max: 1, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка в наличии предаварийного термостата. ID=" + 23;
                                return;
                            }
                            int[] data = { ET1, ET2, OUT1, OUT2, AR1, AR2, AR3, ehConfig, recupConfig, eFanConfig, thermostatConfig };
                            CTcpClientService.SetCommandToServer(_menuEntities.ETH_CONFIG_SETTINGS_ADDR, data);
                            _calibrationEntity.DataSended = true;
                        }
                    }
                    break;
                case 2:
                    {
                        if (!_calibrationEntity.DataSended)
                        {
                            bool sucess = false;
                            (sucess, int reductKoef) = ReturnValueByIndex(id: 34, min: _fbs.CRecup.ReductKoef.Min, max: _fbs.CRecup.ReductKoef.Max,
                                scale: _fbs.CRecup.ReductKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка коэффициента редукции. ID=" + 34;
                                return;
                            }
                            (sucess, int maxHz) = ReturnValueByIndex(id: 35, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка  Максимальной частоты рекуператора. ID=" + 35;
                                return;
                            }
                            int tEffSP = ReturnRoundedData(_fbs.CRecup.TEffSP.Value, _fbs.CRecup.TEffSP.NumChr);
                            int[] data = { reductKoef, tEffSP, _fbs.CRecup.EffFailValue, _fbs.CRecup.EffFailDelay, maxHz };
                            CTcpClientService.SetCommandToServer(_menuEntities.ETH_RECUP_SETTINGS_ADDR + 2, data);
                            _calibrationEntity.DataSended = true;
                        }
                    }
                    break;
                case 3:
                    {
                        if (!_calibrationEntity.DataSended)
                        {
                            bool sucess = false;
                            (sucess, int fanControlType) = ReturnValueByIndex(id: 45, min: _fbs.SupCalibrateThm.FanControlType.Min,
                                                                            max: _fbs.SupCalibrateThm.FanControlType.Max,
                                                                            scale: _fbs.SupCalibrateThm.FanControlType.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка режима работы вентиляторов CAV/DC. ID=" + 45;
                                return;
                            }
                            (sucess, int kPolKoef) = ReturnValueByIndex(id: 46, min: _fbs.ThmSps.KPolKoef.Min,
                                                max: _fbs.ThmSps.KPolKoef.Max,
                                                scale: _fbs.ThmSps.KPolKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. К грязного фильтра. ID=" + 46;
                                return;
                            }
                            (sucess, int bPolKoef) = ReturnValueByIndex(id: 47, min: _fbs.ThmSps.BPolKoef.Min,
                                              max: _fbs.ThmSps.BPolKoef.Max,
                                              scale: _fbs.ThmSps.BPolKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. B грязного фильтра. ID=" + 47;
                                return;
                            }
                            (sucess, int kClKoef) = ReturnValueByIndex(id: 48, min: _fbs.ThmSps.KClKoef.Min,
                                               max: _fbs.ThmSps.KClKoef.Max,
                                               scale: _fbs.ThmSps.KClKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. К чистого фильтра. ID=" + 48;
                                return;
                            }
                            (sucess, int bClKoef) = ReturnValueByIndex(id: 49, min: _fbs.ThmSps.BClKoef.Min,
                                              max: _fbs.ThmSps.BClKoef.Max,
                                              scale: _fbs.ThmSps.BClKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. B чистого фильтра. ID=" + 49;
                                return;
                            }
                            int[] data = { fanControlType, 0, 0, 0, 0, 0, 0, 0, 0, 0, _fbs.ThmSps.ITaReg.Value, kPolKoef, bPolKoef, kClKoef, bClKoef };
                            CTcpClientService.SetCommandToServer(_menuEntities.ETH_THM_SETTINGS_ADDR, data);
                            _calibrationEntity.DataSended = true;
                        }
                    }
                    break;
                case 4:
                    {
                        if (!_calibrationEntity.DataSended)
                        {
                            bool sucess = false;
                            (sucess, int sFanSpMin) = ReturnValueByIndex(id: 59, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (мин). ID=" + 59;
                                return;
                            }
                            (sucess, int eFanSpMin) = ReturnValueByIndex(id: 60, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (мин). ID=" + 60;
                                return;
                            }
                            (sucess, int tempSpMin) = ReturnValueByIndex(id: 61, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (мин). ID=" + 61;
                                return;
                            }
                            (sucess, int ehThreshholdMin) = ReturnValueByIndex(id: 62, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (мин). ID=" + 62;
                                return;
                            }
                            //Нормальный режим
                            (sucess, int sFanSpNorm) = ReturnValueByIndex(id: 63, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (норм). ID=" + 63;
                                return;
                            }
                            (sucess, int eFanSpNorm) = ReturnValueByIndex(id: 64, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (норм). ID=" + 64;
                                return;
                            }
                            (sucess, int tempSpNorm) = ReturnValueByIndex(id: 65, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (норм). ID=" + 65;
                                return;
                            }
                            (sucess, int ehThreshholdNorm) = ReturnValueByIndex(id: 66, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (норм). ID=" + 66;
                                return;
                            }
                            //Максимальный режим
                            (sucess, int sFanSpMax) = ReturnValueByIndex(id: 67, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (макс). ID=" + 67;
                                return;
                            }
                            (sucess, int eFanSpMax) = ReturnValueByIndex(id: 68, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (макс). ID=" + 68;
                                return;
                            }
                            (sucess, int tempSpMax) = ReturnValueByIndex(id: 69, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (макс). ID=" + 69;
                                return;
                            }
                            (sucess, int ehThreshholdMax) = ReturnValueByIndex(id: 70, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (макс). ID=" + 70;
                                return;
                            }
                            //Кухня режим
                            (sucess, int sFanSpKitchen) = ReturnValueByIndex(id: 71, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (кухня). ID=" + 71;
                                return;
                            }
                            (sucess, int eFanSpKitchen) = ReturnValueByIndex(id: 72, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (кухня). ID=" + 72;
                                return;
                            }
                            (sucess, int tempSpKitchen) = ReturnValueByIndex(id: 73, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (кухня). ID=" + 73;
                                return;
                            }
                            (sucess, int ehThreshholdKitchen) = ReturnValueByIndex(id: 74, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (кухня). ID=" + 74;
                                return;
                            }
                            int[] data = { sFanSpMin,eFanSpMin, tempSpMin, ehThreshholdMin,0,0,
                                sFanSpNorm,eFanSpNorm, tempSpNorm, ehThreshholdNorm,0,0,
                                sFanSpMax, eFanSpMax, tempSpMax, ehThreshholdMax,0,0,
                                sFanSpKitchen, eFanSpKitchen, tempSpKitchen,ehThreshholdKitchen };
                            CTcpClientService.SetCommandToServer(33, data);
                            _calibrationEntity.DataSended = true;
                        }
                    }
                    break;
                case 5:
                    {
                        if (!_calibrationEntity.DataSended)
                        {
                            bool sucess = false;
                            //Калибровочные дельты притока
                            (sucess, int sDeltaCalibrate0) = ReturnValueByIndex(id: 84, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 0, c. ID=" + 84;
                                return;
                            }
                            (sucess, int sDeltaCalibrate1) = ReturnValueByIndex(id: 85, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 1, c. ID=" + 85;
                                return;
                            }
                            (sucess, int sDeltaCalibrate2) = ReturnValueByIndex(id: 86, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 2, c. ID=" + 86;
                                return;
                            }
                            (sucess, int sDeltaCalibrate3) = ReturnValueByIndex(id: 87, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 3, c. ID=" + 87;
                                return;
                            }
                            (sucess, int sDeltaCalibrate4) = ReturnValueByIndex(id: 88, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 4, c. ID=" + 88;
                                return;
                            }
                            (sucess, int sDeltaCalibrate5) = ReturnValueByIndex(id: 89, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 5, c. ID=" + 89;
                                return;
                            }
                            (sucess, int sDeltaCalibrate6) = ReturnValueByIndex(id: 90, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока Max, c. ID=" + 90;
                                return;
                            }
                            //Калибровочные расходы притока
                            (sucess, int sFlowCalibrate0) = ReturnValueByIndex(id: 91, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 0, м3/ч, c. ID=" + 91;
                                return;
                            }
                            (sucess, int sFlowCalibrate1) = ReturnValueByIndex(id: 92, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 1, м3/ч, c. ID=" + 92;
                                return;
                            }
                            (sucess, int sFlowCalibrate2) = ReturnValueByIndex(id: 93, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 2, м3/ч, c. ID=" + 93;
                                return;
                            }
                            (sucess, int sFlowCalibrate3) = ReturnValueByIndex(id: 94, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 3, м3/ч, c. ID=" + 94;
                                return;
                            }
                            (sucess, int sFlowCalibrate4) = ReturnValueByIndex(id: 95, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 4, м3/ч, c. ID=" + 95;
                                return;
                            }
                            (sucess, int sFlowCalibrate5) = ReturnValueByIndex(id: 96, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 5, м3/ч, c. ID=" + 96;
                                return;
                            }
                            (sucess, int sFlowCalibrate6) = ReturnValueByIndex(id: 97, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока Max, м3/ч, c. ID=" + 97;
                                return;
                            }
                            //Калибровочные дельты вытяжки
                            (sucess, int eDeltaCalibrate0) = ReturnValueByIndex(id: 98, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 0, c. ID=" + 98;
                                return;
                            }
                            (sucess, int eDeltaCalibrate1) = ReturnValueByIndex(id: 99, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 1, c. ID=" + 99;
                                return;
                            }
                            (sucess, int eDeltaCalibrate2) = ReturnValueByIndex(id: 100, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 2, c. ID=" + 100;
                                return;
                            }
                            (sucess, int eDeltaCalibrate3) = ReturnValueByIndex(id: 101, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 3, c. ID=" + 101;
                                return;
                            }
                            (sucess, int eDeltaCalibrate4) = ReturnValueByIndex(id: 102, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 4, c. ID=" + 102;
                                return;
                            }
                            (sucess, int eDeltaCalibrate5) = ReturnValueByIndex(id: 103, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 5, c. ID=" + 103;
                                return;
                            }
                            (sucess, int eDeltaCalibrate6) = ReturnValueByIndex(id: 104, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки Max, c. ID=" + 104;
                                return;
                            }
                            //Калибровочные расходы вытяжки
                            (sucess, int eFlowCalibrate0) = ReturnValueByIndex(id: 105, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 0, м3/ч, c. ID=" + 105;
                                return;
                            }
                            (sucess, int eFlowCalibrate1) = ReturnValueByIndex(id: 106, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 1, м3/ч, c. ID=" + 106;
                                return;
                            }
                            (sucess, int eFlowCalibrate2) = ReturnValueByIndex(id: 107, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 2, м3/ч, c. ID=" + 107;
                                return;
                            }
                            (sucess, int eFlowCalibrate3) = ReturnValueByIndex(id: 108, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 3, м3/ч, c. ID=" + 108;
                                return;
                            }
                            (sucess, int eFlowCalibrate4) = ReturnValueByIndex(id: 109, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 4, м3/ч, c. ID=" + 109;
                                return;
                            }
                            (sucess, int eFlowCalibrate5) = ReturnValueByIndex(id: 110, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 5, м3/ч, c. ID=" + 110;
                                return;
                            }
                            (sucess, int eFlowCalibrate6) = ReturnValueByIndex(id: 111, min: 0, max: 65535, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки Max, м3/ч, c. ID=" + 111;
                                return;
                            }
                            int[] data = {sDeltaCalibrate0,sDeltaCalibrate1,sDeltaCalibrate2,sDeltaCalibrate3,sDeltaCalibrate4,sDeltaCalibrate5,sDeltaCalibrate6,
                            sFlowCalibrate0,sFlowCalibrate1,sFlowCalibrate2,sFlowCalibrate3,sFlowCalibrate4,sFlowCalibrate5,sFlowCalibrate6,
                            eDeltaCalibrate0,sDeltaCalibrate1,sDeltaCalibrate2,eDeltaCalibrate3,eDeltaCalibrate4,eDeltaCalibrate5,eDeltaCalibrate6,
                            eFlowCalibrate0,eFlowCalibrate1,eFlowCalibrate2,eFlowCalibrate3,eFlowCalibrate4,eFlowCalibrate5,eFlowCalibrate6};
                            CTcpClientService.SetCommandToServer(_menuEntities.ETH_CALIBRATE_THM_ADDR, data);
                            _calibrationEntity.DataSended = true;
                        }
                    }
                    break;
                case 6:
                    {
                        return;
                    }
            }
            if (!_sendTimer.Enabled)
                _sendTimer.Start();
        }

        private (bool, int) ReturnValueByIndex(int id, float min, float max, int scale)
        {
            ExcelEntity<float> excelEntity = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == id);
            if (excelEntity != null && excelEntity.Value >= min && excelEntity.Value <= max)
            {
                int result = ReturnRoundedData(excelEntity.Value, scale);
                return (true, result);
            }
            return (false, 0);
        }

        int ReturnRoundedData(float val, int scale)
        {
            int result = 0;
            if (val > 0)
                result = (int)((val + 0.5 / Math.Pow(10, scale)) * Math.Pow(10, scale));
            else
                result = (int)((val - 0.5 / Math.Pow(10, scale)) * Math.Pow(10, scale));
            return result;
        }
    }
    #endregion
}
