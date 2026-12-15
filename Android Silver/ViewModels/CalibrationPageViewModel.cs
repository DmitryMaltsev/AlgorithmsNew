using Android_Silver.Entities;
using Android_Silver.Entities.ExcelEntities;
using Android_Silver.Entities.FBEntities;
using Android_Silver.Entities.Visual;
using Android_Silver.Entities.Visual.Menus;
using Android_Silver.Services;

using CommunityToolkit.Maui.Storage;

using OxyPlot;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Timers;
using System.Windows.Input;
namespace Android_Silver.ViewModels
{
    public class CalibrationPageViewModel : BindableBase
    {
        #region Rising properties
        private string _ehName;

        public string EHName
        {
            get { return _ehName; }
            set
            {
                _ehName = value;
                OnPropertyChanged(nameof(EHName));
            }
        }


        private bool _buttonsEnabled = true;

        public bool ButtonsEnabled
        {
            get { return _buttonsEnabled; }
            set
            {
                _buttonsEnabled = value;
                OnPropertyChanged(nameof(ButtonsEnabled));
            }
        }

        private ObservableCollection<BaseEntity> _baseEntities = new();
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
        private string _serialNumber;

        public string SerialNumber
        {
            get { return _serialNumber; }
            set
            {
                _serialNumber = value;
                OnPropertyChanged(nameof(SerialNumber));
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

        private string _path = "E:\\Projects\\Algoritms\\AlgorithmsNewBase\\Android Silver\\Docs\\Калибровка_чеклист.xlsx";

        public string Path
        {
            get { return _path; }
            set
            {
                _path = value;
                OnPropertyChanged(nameof(Path));
            }
        }

        private bool _setOnOff;

        public bool SetOnOff
        {
            get { return _setOnOff; }
            set
            {
                _setOnOff = value;
                if (value)
                {
                    ExecuteSetOnFans();
                }
                else
                {
                    ExecuteSetOffFans();
                }

            }
        }

        private PlotModel _plotModel;

        public PlotModel CPlotModel
        {
            get { return _plotModel; }
            set
            {
                _plotModel = value;
                OnPropertyChanged(nameof(CPlotModel));
            }
        }


        #endregion

        public ICommand CreateReportCommand { get; set; }
        public ICommand StartPageConnectCommand { get; set; }
        public ICommand HomeCommand { get; set; }
        public ICommand SendDefaultCommand { get; set; }
        public ICommand CheckTaRecupCommand { get; set; }
        public ICommand FindCalibratePathCommand { get; set; }
        public ICommand FindReportPathCommand { get; set; }
        public ICommand CalibrateCommand { get; set; }
        public ICommand SendEHeaterCommand { get; set; }
        public ICommand ResetDefaultCommand { get; set; }

        ExcelService _excelService { get; set; }

        public PicturesSet CPictureSet { get; set; }
        public EthernetEntities CEthernetEntities { get; set; }

        public ServiceActivePagesEntities CActivePagesEntities { get; set; }

        public TcpClientService CTcpClientService { get; set; }
        private FileSystemService _fileSystemService { get; set; }
        private MenusEntities _menuEntities { get; set; }
        public FBs CFBs { get; set; }
        private FilesEntities _filesEntities { get; set; }
        public CalibrationEntity CCalibrationEntity { get; set; }
        private OxyplotService _oxyPlotService { get; set; }
        private ExcelData _excelData { get; set; }
        EthernetEntities _ethernetEntities { get; set; }

        System.Timers.Timer _sendTimer;
        System.Timers.Timer _taTimer;
        System.Timers.Timer _fansOnTimer;
        System.Timers.Timer _fansOffTimer;
        System.Timers.Timer _calibrateTimer;
        System.Timers.Timer _eHeaterTimer;
        System.Timers.Timer _resetDefaultTimer;
        private IDispatcherTimer _calibrateSettingsTimer { get; set; }
        private IDispatcherTimer _reportResultTimer { get; set; }
        private IDispatcherTimer _createReportTimer { get; set; }
        private IDispatcherTimer _defaultTimer { get; set; }

        public CalibrationPageViewModel()
        {
            CreateReportCommand = new Command(ExecuteCreateReport);
            HomeCommand = new Command(ExecuteHome);
            SendDefaultCommand = new Command(ExecuteSendDefault);
            StartPageConnectCommand = new Command(ExecuteStartPageConnect);
            CheckTaRecupCommand = new Command(ExecuteCheckTaRecup);
            FindCalibratePathCommand = new Command(ExecuteFindCalibrate);
            FindReportPathCommand = new Command(ExecuteFindReportPath);
            CalibrateCommand = new Command(ExecuteCalibrate);
            SendEHeaterCommand = new Command(ExecuteSendEHeater);
            ResetDefaultCommand = new Command(ExecuteResetDefault);
            _excelService = DIContainer.Resolve<ExcelService>();
            CActivePagesEntities = DIContainer.Resolve<ServiceActivePagesEntities>();
            CPictureSet = DIContainer.Resolve<PicturesSet>();
            CEthernetEntities = DIContainer.Resolve<EthernetEntities>();
            CFBs = DIContainer.Resolve<FBs>();
            CTcpClientService = DIContainer.Resolve<TcpClientService>();
            _fileSystemService = DIContainer.Resolve<FileSystemService>();
            _menuEntities = DIContainer.Resolve<MenusEntities>();
            CCalibrationEntity = DIContainer.Resolve<CalibrationEntity>();
            _filesEntities = DIContainer.Resolve<FilesEntities>();
            _oxyPlotService = DIContainer.Resolve<OxyplotService>();
            _excelData = DIContainer.Resolve<ExcelData>();
            _ethernetEntities = DIContainer.Resolve<EthernetEntities>();
            GetCalibrateSettingsValues();
            CTcpClientService.ClientDisconnected -= ClientDisconnectedCallback;
            CTcpClientService.ClientDisconnected += ClientDisconnectedCallback;
            #region Инициализация таймеров
            _sendTimer = new System.Timers.Timer(1000);
            _sendTimer.Elapsed += _sendTimer_Elapsed;
            _taTimer = new System.Timers.Timer(1000);
            _taTimer.Elapsed += _taTimer_Elapsed;
            _fansOnTimer = new System.Timers.Timer(1000);
            _fansOnTimer.Elapsed += _fansOnTimer_Elapsed;
            _fansOffTimer = new System.Timers.Timer(1000);
            _fansOffTimer.Elapsed += _fansOffTimer_Elapsed;
            _calibrateTimer = new System.Timers.Timer(1000);
            _calibrateTimer.Elapsed += _calibrateTimer_Elapsed;
            _eHeaterTimer = new System.Timers.Timer(1000);
            _eHeaterTimer.Elapsed += _eHeaterTimer_Elapsed;
            _resetDefaultTimer = new System.Timers.Timer(1000);
            _resetDefaultTimer.Elapsed += _resetDefaultTimer_Elapsed;
            _defaultTimer = Dispatcher.GetForCurrentThread().CreateTimer();
            _defaultTimer.Interval = TimeSpan.FromSeconds(2);
            _defaultTimer.Tick -= _defaultTimer_Tick;
            _defaultTimer.Tick += _defaultTimer_Tick;
            _defaultTimer.Start();
            #endregion
            CPlotModel = _oxyPlotService.CreatePlot();
            CFBs.SupCalibrateThm.CalibrateEndedAction -= CalibratedActionCallback;
            CFBs.SupCalibrateThm.CalibrateEndedAction += CalibratedActionCallback;
            //Сброс флагов  ступеней проверки
            CCalibrationEntity.ResetIsChecked();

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

        #region Функции работы с файлами и excel
        private void GetCalibrateSettingsValues()
        {
            (List<List<string>> baseData, string message) = GetDataFromExcel(true, sheet: _excelData.DataMatrixSheet, range: _excelData.DataMatrixRange);
            if (message == "ok")
            {
                GetBaseDatasValue(baseData);
                SystemMessage = "Файл '" + _excelData.CalibrateName + "' успешно загружен";
            }
            else
            {
                SystemMessage = message;
            }
            (baseData, message) = GetDataFromExcel(true, sheet: _excelData.NameSheet, range: _excelData.NamesRange);
            if (message == "ok")
            {
                SetNamesValue(baseData);
                SystemMessage = "Файл '" + _excelData.CalibrateName + "' успешно загружен";
            }
            else
            {
                SystemMessage = message;
            }
        }

        private void GetReportDataValue(List<List<string>> reportsData)
        {
            List<string> modelData = reportsData.FirstOrDefault(data => data[1] == "Модель установки");
            if (modelData != null)
            {
                BaseEntities.Clear();
                BaseEntity baseEntity = new();
                baseEntity.Model = new ExcelEntity<string>() { ID = int.Parse(modelData[0]), Title = modelData[1], Value = modelData[2] };
                baseEntity.ExcelEntities = new();
                foreach (var reportData in reportsData)
                {
                    if (int.TryParse(reportData[0], out int id))
                    {
                        if (id > 0)
                        {
                            string val = reportData[2].Trim().Replace(",", ".");
                            baseEntity.ExcelEntities.Add(new ExcelEntity<float>()
                            { ID = id, Title = reportData[1], Value = float.Parse(val, CultureInfo.InvariantCulture) });
                        }
                    }
                    else
                    {
                        SystemMessage = "Ошибка в ID" + reportData[0];
                    }
                }
                BaseEntities.Add(baseEntity);
                CBaseEntity = baseEntity;
            }
            else
            {
                SystemMessage = "В отчета не найдена модель установки";
            }
        }

        private void GetBaseDatasValue(List<List<string>> bData)
        {
            List<string> ids = bData[0];
            List<string> names = bData[1];
            BaseEntities.Clear();
            for (int i = 2; i < bData.Count; i++)
            {
                BaseEntities.Add(GetBaseDataValue(ids, names, bData[i]));
            }
            CBaseEntity = BaseEntities[0];
        }

        BaseEntity GetBaseDataValue(List<string> ids, List<string> names, List<string> data)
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

        void SetNamesValue(List<List<string>> data)
        {
            InspectorNames.Clear();
            foreach (List<string> name in data)
            {
                InspectorNames.Add(name[0]);
            }
            CInspectorName = InspectorNames[0];
            SystemMessage = "Файл 'Калибровка_чеклист.xlsx' успешно загружен";
        }
        #endregion

        #region Execute methods
        private void CalibratedActionCallback()
        {
            MainThread.InvokeOnMainThreadAsync(() =>
            {
                int j = 0;
                //Калибровочные дельты притока
                for (int i = 84; i < 91; i++)
                {
                    ExcelEntity<float> excelEntity = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == i);
                    if (excelEntity != null)
                    {
                        excelEntity.Value = CFBs.SupCalibrateThm.DeltaHCalibrates[j++];
                    }
                    else
                    {
                        SystemMessage = "Элемент с индексом" + j + "не найден. Ошибка сохранения калибровочных данных притока";
                        return;
                    }
                }
                //Калибровочные дельты вытяжки
                j = 0;
                for (int i = 98; i < 105; i++)
                {
                    ExcelEntity<float> excelEntity = CBaseEntity.ExcelEntities.FirstOrDefault(e => e.ID == i);
                    if (excelEntity != null)
                    {
                        excelEntity.Value = CFBs.ExhaustCalibrateThm.DeltaHCalibrates[j++];
                    }
                    else
                    {
                        SystemMessage = "Элемент с индексом" + j + "не найден. Ошибка сохранения калибровочных данных вытяжки";
                        return;
                    }

                }

                _oxyPlotService.SetPointsByIndex(CPlotModel, 1, CFBs.SupCalibrateThm.DeltaHCalibrates, 6);
                _oxyPlotService.SetPointsByIndex(CPlotModel, 3, CFBs.ExhaustCalibrateThm.DeltaHCalibrates, 6);
                CCalibrationEntity.CalibrateChecked = true;
                SystemMessage = "Калибровка окончена. Тпр1=" + CFBs.SupCalibrateThm.DeltaHCalibrates[1] +
                ", Тпр2=" + CFBs.SupCalibrateThm.DeltaHCalibrates[2] +
                ", Тпр3=" + CFBs.SupCalibrateThm.DeltaHCalibrates[3] +
                ", Тпр4=" + CFBs.SupCalibrateThm.DeltaHCalibrates[4] +
                ", Тпр5=" + CFBs.SupCalibrateThm.DeltaHCalibrates[5] +
                ", Твыт1" + CFBs.ExhaustCalibrateThm.DeltaHCalibrates[1] +
                ", Твыт2=" + CFBs.ExhaustCalibrateThm.DeltaHCalibrates[2] +
                ", Твыт3=" + CFBs.ExhaustCalibrateThm.DeltaHCalibrates[3] +
                ", Твыт4=" + CFBs.ExhaustCalibrateThm.DeltaHCalibrates[4] +
                ", Твыт5=" + CFBs.ExhaustCalibrateThm.DeltaHCalibrates[5];
            });
        }
        private void ExecuteFindCalibrate(object obj)
        {
            var pickOptions = new PickOptions
            {
                PickerTitle = "Выберите файл",
            };
            _filesEntities.CFileResult = FilePicker.Default.PickAsync(pickOptions);
            // Создаем таймер
            _calibrateSettingsTimer = Dispatcher.GetForCurrentThread().CreateTimer();
            _calibrateSettingsTimer.Interval = TimeSpan.FromSeconds(1);
            _calibrateSettingsTimer.Tick -= _calibrateSettingsTimerTick;
            _calibrateSettingsTimer.Tick += _calibrateSettingsTimerTick;
            _filesEntities.FileIsReading = true;
            _calibrateSettingsTimer.Start();
        }
        private void ExecuteFindReportPath(object obj)
        {
            var pickOptions = new PickOptions
            {
                PickerTitle = "Выберите файл"
            };
            _filesEntities.CFileResult = FilePicker.Default.PickAsync(pickOptions);
            // Создаем таймер
            _reportResultTimer = Dispatcher.GetForCurrentThread().CreateTimer();
            _reportResultTimer.Interval = TimeSpan.FromSeconds(1);
            _reportResultTimer.Tick -= _reportResultTimer_Tick;
            _reportResultTimer.Tick += _reportResultTimer_Tick;
            _filesEntities.FileIsReading = true;
            _reportResultTimer.Start();
        }
        private void ExecuteCreateReport(object obj)
        {
            PickOptions pickOptions = new PickOptions
            {
                PickerTitle = "Выберите файл"
            };

            _filesEntities.CFolderPickerResult = FolderPicker.Default.PickAsync(CancellationToken.None);
            _createReportTimer = Dispatcher.GetForCurrentThread().CreateTimer();
            _createReportTimer.Interval = TimeSpan.FromSeconds(1);
            _createReportTimer.Tick -= _createReportTimer_Tick;
            _createReportTimer.Tick += _createReportTimer_Tick;
            _filesEntities.FileIsReading = true;
            _createReportTimer.Start();

        }
        private void ExecuteSendEHeater(object obj)
        {
            CCalibrationEntity.Reset();
            SystemMessage = "Запуск электрического калорифера";
            ButtonsEnabled = false;
            _eHeaterTimer.Start();
        }

        private void ExecuteResetDefault(object obj)
        {
            CCalibrationEntity.Reset();
            SystemMessage = "Восстановление данных по-умолчанию";
            ButtonsEnabled = false;
            _resetDefaultTimer.Start();
        }

        private void ExecuteSendDefault(object obj)
        {
            CCalibrationEntity.Reset();
            SystemMessage = "Отправка данных по умолчанию";
            ButtonsEnabled = false;
            _sendTimer.Start();
        }

        private void ExecuteCheckTaRecup(object obj)
        {
            CCalibrationEntity.Reset();
            SystemMessage = "Проверка датчиков температуры и рекуператора";
            ButtonsEnabled = false;
            _taTimer.Start();
        }

        private void ExecuteSetOnFans()
        {
            CCalibrationEntity.Reset();
            SystemMessage = "Включение вентиляторов";
            ButtonsEnabled = false;
            _fansOnTimer.Start();
        }
        private void ExecuteSetOffFans()
        {
            CCalibrationEntity.Reset();
            SystemMessage = "Выключение вентиляторов";
            ButtonsEnabled = false;
            _fansOffTimer.Start();
        }

        private void ExecuteCalibrate(object obj)
        {
            CCalibrationEntity.Reset();
            SystemMessage = "Калибровка вентиляторов";
            ButtonsEnabled = false;
            _calibrateTimer.Start();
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

        #region Timers callback
        private void _defaultTimer_Tick(object sender, EventArgs e)
        {
            _defaultTimer.Stop();
            CCalibrationEntity.EHStep1Enabled = CFBs.CEConfig.EHeaterConfig > 0 && CActivePagesEntities.IsBaseSettingsPage;
            CCalibrationEntity.EHStep2Enabled = CFBs.CEConfig.EHeaterConfig > 1 && CActivePagesEntities.IsBaseSettingsPage;
            CCalibrationEntity.Thermostat150Enabled = CFBs.CEConfig.EHeaterConfig > 0 && CActivePagesEntities.IsBaseSettingsPage;
            CCalibrationEntity.Thermostat90Enabled = CFBs.CEConfig.ThermostatAlarmConfig > 0 && CActivePagesEntities.IsBaseSettingsPage;

            if (_ethernetEntities.IsConnected)
            {
                CCalibrationEntity.Thermostat150Checked = CFBs.CAlarms.IsEHAlarm() ? true : CCalibrationEntity.Thermostat150Checked;
                #region 90 checked
                bool isChecked = CFBs.CEHSetPoints.ThermostatAlarmCounter > 0;
                CCalibrationEntity.Thermostat90Checked = isChecked ? true : CCalibrationEntity.Thermostat90Checked;
                #endregion
                if (CFBs.CEConfig.EHeaterConfig == 0)
                    EHName = "Нет эл калорифера";
                if (CFBs.CEConfig.EHeaterConfig == 1)
                    EHName ="Эл кал 1 ступень";
                if (CFBs.CEConfig.EHeaterConfig == 2)
                    EHName = "Эл кал 2 ступени";
            }
            else
            {
                CFBs.CEHSetPoints.CPower = 0;
                CFBs.CEHSetPoints.ThermostatAlarmCounter = 0;
                CFBs.CAlarms.ResetAlarms();
            }
            _defaultTimer.Start();
        }
        private void _eHeaterTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_eHeaterTimer.Enabled)
                _eHeaterTimer.Stop();

            int status = GetStepResults();
            if (status == 2)
            {
                ButtonsEnabled = true;
                return;
            }
            if (!CCalibrationEntity.DataSended)
            {
                switch (CCalibrationEntity.DefaultSendStep)
                {
                    case 0:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_COMMON_SETTINGS_ADDR + 5, new int[] { 1 });
                            SystemMessage = "Перевод установки в зимний режим";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 1:
                        {
                            CTcpClientService.SendCommandToServer(41, new int[] { 30 });
                            SystemMessage = "Задание уставки температуры 30 градусов";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 2:
                        {
                            CTcpClientService.SendCommandToServer(19, new int[] { 2 });
                            SystemMessage = "Включение установки в нормальный режим";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 3:
                        {
                            SystemMessage = "Установка c электрическим калорифером запущена";
                            ButtonsEnabled = true;
                            return;
                        }
                }
            }
            if (!_eHeaterTimer.Enabled)
                _eHeaterTimer.Start();
        }

        private void _resetDefaultTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_resetDefaultTimer.Enabled)
                _resetDefaultTimer.Stop();
            int status = GetStepResults();
            if (status == 2)
            {
                ButtonsEnabled = true;
                return;
            }
            if (!CCalibrationEntity.DataSended)
            {
                switch (CCalibrationEntity.DefaultSendStep)
                {
                    case 0:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_COMMON_SETTINGS_ADDR + 5, new int[] { 0 });
                            SystemMessage = "Перевод установки в автосезон ";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 1:
                        {
                            CTcpClientService.SendCommandToServer(41, new int[] { 20 });
                            SystemMessage = "Задание уставки температуры в нормальном режиме 20 градусов";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 2:
                        {
                            SystemMessage = "Установка и сезон сброшены на по умолчанию";
                            ButtonsEnabled = true;
                            return;
                        }
                }
            }
            if (!_resetDefaultTimer.Enabled)
                _resetDefaultTimer.Start();
        }

        private void _calibrateTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_calibrateTimer.Enabled)
                _calibrateTimer.Stop();
            int status = GetStepResults();
            if (status == 2)
            {
                ButtonsEnabled = true;
                return;
            }
            if (!CCalibrationEntity.DataSended)
            {
                switch (CCalibrationEntity.DefaultSendStep)
                {
                    case 0:
                        {
                            CTcpClientService.SendCommandToServer(19, new int[] { 1 });
                            SystemMessage = "Включение установки в режим минимальный";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 1:
                        {
                            CCalibrationEntity.CalibrateTimerCounter++;
                            if (CFBs.CFans.SPercent > 0)
                            {
                                CTcpClientService.SendCommandToServer(_menuEntities.ETH_CALIBRATE_THM_ADDR, new int[] { 1 });
                                SystemMessage = "Включение калибровки термоанемометров";
                                CCalibrationEntity.DataSended = true;
                            }
                            else
                            if (!CCalibrationEntity.CalibrateTimerInLimits())
                            {
                                SystemMessage = "Установка не включилась. Калибровка невозможна";
                                ButtonsEnabled = true;
                                return;
                            }
                        }
                        break;
                    case 2:
                        {
                            SystemMessage = "Калибровка термоанемометров запущена";
                            ButtonsEnabled = true;
                            return;
                        }
                }
            }
            if (!_calibrateTimer.Enabled)
                _calibrateTimer.Start();
        }

        private void _fansOnTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_fansOnTimer.Enabled)
                _fansOnTimer.Stop();
            int status = GetStepResults();
            if (status == 2)
            {
                ButtonsEnabled = true;
                return;
            }
            if (!CCalibrationEntity.DataSended)
            {
                switch (CCalibrationEntity.DefaultSendStep)
                {
                    case 0:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 1, new int[] { 3 });
                            SystemMessage = "Перевод вентиляторов в оверрайд";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 1:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 36, new int[] { 60 });
                            SystemMessage = "Включение вентилятора притока";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 2:
                        {
                            CCalibrationEntity.SupFanCounter++;
                            if (!CCalibrationEntity.SupFanCounterInLimits())
                            {
                                CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 38, new int[] { 60 });
                                SystemMessage = "Включение вентилятора вытяжки";
                                CCalibrationEntity.DataSended = true;
                            }
                        }
                        break;
                    case 3:
                        {
                            SystemMessage = "Вентиляторы в работе";
                            ButtonsEnabled = true;
                            CCalibrationEntity.SFanChecked = true;
                            CCalibrationEntity.EFanChecked = true;
                            return;
                        }
                }
            }

            if (!_fansOnTimer.Enabled)
                _fansOnTimer.Start();
        }
        private void _fansOffTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_fansOffTimer.Enabled)
                _fansOffTimer.Stop();
            int status = GetStepResults();
            if (status == 2)
            {
                ButtonsEnabled = true;
                return;
            }
            if (!CCalibrationEntity.DataSended)
            {
                switch (CCalibrationEntity.DefaultSendStep)
                {
                    case 0:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 1, new int[] { 0 });
                            SystemMessage = "Выход вентиляторов из оверрайд";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 1:
                        {
                            SystemMessage = "Вентиляторы выключены";
                            ButtonsEnabled = true;
                            return;
                        }
                }
            }

            if (!_fansOffTimer.Enabled)
                _fansOffTimer.Start();
        }
        private void _taTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_taTimer.Enabled)
                _taTimer.Stop();

            int status = GetStepResults();
            if (status == 2)
            {
                ButtonsEnabled = true;
                return;
            }
            if (!CCalibrationEntity.DataSended)
            {
                switch (CCalibrationEntity.DefaultSendStep)
                {
                    case 0:
                        {
                            List<float> tempsList = new List<float>();
                            if (CFBs.CEConfig.ET1 == 1 || CFBs.CEConfig.ET1 == 2
                                || CFBs.CEConfig.ET2 == 1 || CFBs.CEConfig.ET2 == 2)
                                tempsList.Add(CFBs.CSensors.ReturnTemp.Value.Value);
                            if (CFBs.CEConfig.FanExhaustConfig == 1)
                            {
                                tempsList.Add(CFBs.CSensors.TempH2.Value.Value);
                                tempsList.Add(CFBs.CSensors.TempC2.Value.Value);
                                tempsList.Add(CFBs.CSensors.RoomTemp.Value.Value);
                            }
                            tempsList.Add(CFBs.CSensors.OutdoorTemp.Value.Value);
                            tempsList.Add(CFBs.CSensors.SupTemp.Value.Value);
                            tempsList.Add(CFBs.CSensors.TempH1.Value.Value);
                            tempsList.Add(CFBs.CSensors.TempC1.Value.Value);
                            float minval = tempsList.Min();
                            float maxval = tempsList.Max();
                            CCalibrationEntity.TDelta = maxval - minval;
                            SystemMessage = "Датчики температуры находятся в диапазоне " + CCalibrationEntity.TDelta.ToString();
                            CCalibrationEntity.DefaultSendStep = 1;
                        }
                        break;
                    case 1:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 1, new int[] { 4 });
                            SystemMessage = "Перевод рекуператора в оверрайд";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 2:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 40, new int[] { 33 });
                            SystemMessage = "Запуск рекуператора";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 3:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR, new int[] { 9216 });
                            SystemMessage = "Перевод термоанемометров в оверрайд";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 4:
                        {

                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 24, new int[] { 1000 });
                            SystemMessage = "Включение термоанемоментра притока";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 5:
                        {
                            CCalibrationEntity.TaTimerCounter++;
                            if (!CCalibrationEntity.TaTimerInLimits())
                            {
                                CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 24, new int[] { 0 });
                                CCalibrationEntity.STaDelta = CFBs.CSensors.TempH1.Value.Value - CFBs.CSensors.TempC1.Value.Value;
                                SystemMessage = "Дельта температур=" + CCalibrationEntity.STaDelta.ToString() + " Выключение. термоанемоментра притока";
                                CCalibrationEntity.DataSended = true;
                                CCalibrationEntity.ResetTimers();
                            }
                        }
                        break;
                    case 6:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 30, new int[] { 1000 });
                            SystemMessage = "Включение термоанемометра вытяжки";
                            CCalibrationEntity.DataSended = true;
                            CCalibrationEntity.ResetTimers();
                        }
                        break;
                    case 7:
                        {
                            CCalibrationEntity.TaTimerCounter++;
                            if (!CCalibrationEntity.TaTimerInLimits())
                            {
                                CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 30, new int[] { 0 });
                                CCalibrationEntity.ETaDelta = CFBs.CSensors.TempH2.Value.Value - CFBs.CSensors.TempC2.Value.Value;
                                SystemMessage = "Дельта температур=" + CCalibrationEntity.ETaDelta.ToString() + ". Выключение термоанемоментра вытяжки";
                                CCalibrationEntity.DataSended = true;
                                CCalibrationEntity.ResetTimers();
                            }
                        }
                        break;
                    case 8:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR, new int[] { 0 });
                            SystemMessage = "Перевод термоанемометров из оверрайд";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 9:
                        {
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONTROLLER_CHECK_ADDR + 1, new int[] { 0 });
                            SystemMessage = "Выключение оверрайда рекуператора";
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 10:
                        {
                            SystemMessage = "Результат: Макс дельта=" + CCalibrationEntity.TDelta + ". Дельта Ta1=" + CCalibrationEntity.STaDelta.ToString()
                                + ". Дельта Та2=" + CCalibrationEntity.ETaDelta.ToString();
                            CCalibrationEntity.Ta1Checked = true;
                            CCalibrationEntity.Ta2Checked = true;
                            CCalibrationEntity.RecupChecked = true;
                            ButtonsEnabled = true;
                            return;
                        }
                }
            }
            CCalibrationEntity.TimerCounter++;
            if (!_taTimer.Enabled)
                _taTimer.Start();
        }
        private void _calibrateSettingsTimerTick(object sender, EventArgs e)
        {
            if (_filesEntities.CFileResult != null && _filesEntities.CFileResult.IsCompleted)
            {
                try
                {
                    string path = _filesEntities.CFileResult.Result.FullPath;
                    if (path.EndsWith("Калибровка_чеклист.xlsx"))
                    {
                        SystemMessage = "Файл найден";
                        _fileSystemService.SaveToFileAsync("Calibrate", path).GetAwaiter().GetResult();
                        Path = path;
                        GetCalibrateSettingsValues();
                    }
                    else
                    {
                        SystemMessage = "Неверный файл";
                    }
                }
                catch
                {
                    SystemMessage = "Ошибка поиска файла";
                    _calibrateSettingsTimer.Stop();
                }
                finally
                {
                    _filesEntities.FileIsReading = false;
                    _calibrateSettingsTimer.Stop();
                }
            }
        }
        private void _reportResultTimer_Tick(object sender, EventArgs e)
        {
            if (_filesEntities.CFileResult != null && _filesEntities.CFileResult.IsCompleted)
            {
                try
                {
                    string path = _filesEntities.CFileResult.Result.FullPath;
                    if (path.EndsWith(_excelData.ReportName))
                    {
                        SystemMessage = "Файл найден";
                        Path = path;
                        (List<List<string>> baseData, string message) = GetDataFromExcel(false, sheet: _excelData.DataMatrixSheet, range: _excelData.ReportResultRange);
                        if (message == "ok")
                        {
                            GetReportDataValue(baseData);
                            SystemMessage = "Файл '" + _filesEntities.CFileResult.Result.FileName + "' успешно загружен";
                        }
                        else
                        {
                            SystemMessage = message;
                        }
                    }
                    else
                    {
                        SystemMessage = "Название файла не совпадает с " + _excelData.ReportName;
                    }
                }
                catch (Exception ex)
                {
                    SystemMessage = ex.Message;
                    _reportResultTimer.Stop();
                }
                finally
                {
                    _filesEntities.FileIsReading = false;
                    _reportResultTimer.Stop();
                }
            }
        }
        private void _createReportTimer_Tick(object sender, EventArgs e)
        {
            if (_filesEntities.CFolderPickerResult != null && _filesEntities.CFolderPickerResult.IsCompleted)
            {
                try
                {
                    List<string> header = new List<string>() { "ID", "Наименование", "Значение" };
                    List<string> serNum = new List<string>() { "0", "Серийный номер", SerialNumber };
                    List<string> data = new List<string>() { "0", "Дата сохранения", DateTime.Now.ToString() };
                    string ver = CFBs.CUpdater.FWVerCur[0] + "." + CFBs.CUpdater.FWVerCur[1] + "." + CFBs.CUpdater.FWVerCur[2] + "." + CFBs.CUpdater.FWVerCur[3];
                    List<string> version = new List<string>() { "0", "Версия контроллера", ver };
                    List<string> model = new List<string>() { "0", "Модель установки", CBaseEntity.Model.Value }; ;
                    List<string> responsed = new List<string>() { "0", "Ответственный", CInspectorName };
                    int check = CCalibrationEntity.Ta1Checked ? 1 : 0;
                    List<string> ta1Checked = new List<string>() { "0", "Та1 проверен", check.ToString() };
                    check = CCalibrationEntity.Ta2Checked ? 1 : 0;
                    check = CFBs.CEConfig.FanExhaustConfig > 0 ? check : -1;
                    List<string> ta2Checked = new List<string>() { "0", "Та2 проверен", check.ToString() };
                    check = CCalibrationEntity.RecupChecked ? 1 : 0;
                    check = CFBs.CEConfig.Recup > 0 ? check : -1;
                    List<string> recupChecked = new List<string>() { "0", "Рекуператор проверен", check.ToString() };
                    check = CCalibrationEntity.SFanChecked ? 1 : 0;
                    List<string> sFanChecked = new List<string>() { "0", "Вент притока проверен", check.ToString() };
                    check = CCalibrationEntity.EFanChecked ? 1 : 0;
                    check = CFBs.CEConfig.FanExhaustConfig > 0 ? check : -1;
                    List<string> eFanChecked = new List<string>() { "0", "Вент вытяжки проверен", check.ToString() };
                    check = CCalibrationEntity.CalibrateChecked ? 1 : 0;
                    List<string> calibrated = new List<string>() { "0", "Калибровка проведена", check.ToString() };
                    check = CCalibrationEntity.EHStep1Checked ? 1 : 0;
                    check = CFBs.CEConfig.EHeaterConfig > 0 ? check : -1;
                    List<string> eh1Cheked = new List<string>() { "0", "Эл кал ступень 1 проверена", check.ToString() };
                    check = CCalibrationEntity.EHStep2Checked ? 1 : 0;
                    check = CFBs.CEConfig.EHeaterConfig > 1 ? check : -1;
                    List<string> eh2Cheked = new List<string>() { "0", "Эл кал ступень 2 проверена", check.ToString() };
                    check = CCalibrationEntity.Thermostat90Checked ? 1 : 0;
                    check = CFBs.CEConfig.ThermostatAlarmConfig > 0 ? check : -1;
                    List<string> th90Cheked = new List<string>() { "0", "Термоатат 90 проверен", check.ToString() };
                    check = CCalibrationEntity.Thermostat150Checked ? 1 : 0;
                    check = CFBs.CEConfig.EHeaterConfig > 0 ? check : -1;
                    List<string> th150Checked = new List<string>() { "0", "Термостат 150 проверен", check.ToString() };
                    List<List<string>> result = new List<List<string>>() { header, serNum,data, version, model,
                    responsed, ta1Checked,ta2Checked,recupChecked,sFanChecked,eFanChecked,calibrated,eh1Cheked,
                    eh2Cheked,th90Cheked,th150Checked};
                    for (int i = 0; i < CBaseEntity.ExcelEntities.Count; i++)
                    {
                        List<string> parameter = new List<string>() { CBaseEntity.ExcelEntities[i].ID.ToString(), CBaseEntity.ExcelEntities[i].Title,
                        CBaseEntity.ExcelEntities[i].Value.ToString()};
                        result.Add(parameter);
                    }
                    string name = SerialNumber + "_" + CBaseEntity.Model.Value + "_Калибровочные данные.xlsx";
                    string path = _filesEntities.CFolderPickerResult.Result.Folder.Path + "\\" + name;
                    _excelService.SetCellsValue(path, _excelData.DataMatrixSheet, "A1", result);
                    SystemMessage = "Отчет " + name + " успешно сформирован";
                }
                catch (Exception ex)
                {
                    SystemMessage = ex.Message;
                    _createReportTimer.Stop();
                }
                finally
                {
                    _filesEntities.FileIsReading = false;
                    _createReportTimer.Stop();
                }
            }
        }
        private void _sendTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_sendTimer.Enabled)
                _sendTimer.Stop();
            int status = GetStepResults();
            if (status == 2)
            {
                ButtonsEnabled = true;
                return;
            }
            if (!CCalibrationEntity.DataSended)
            {
                switch (CCalibrationEntity.DefaultSendStep)
                {
                    case 0:
                        {
                            SystemMessage = "Запись настроек вентиляторов";
                            bool sucess = false;
                            (sucess, int fanFlow) = ReturnValueByIndex(id: 2, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка номинального расхода. ID=" + 2;
                                ButtonsEnabled = true;
                                return;
                            }
                            int sFanFlow = fanFlow;
                            int eFanFlow = fanFlow;
                            (sucess, int decrFanConfig) = ReturnValueByIndex(id: 3, min: 0, max: 1, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка функция снижения оборотов. ID=" + 3;
                                ButtonsEnabled = true;
                                return;
                            }
                            int[] data = { sFanFlow,eFanFlow, CFBs.CFans.LowLimitBan,CFBs.CFans.HighLimitBan,CFBs.CFans.PressureFailureDelay,
                            CFBs.CFans.FanFailureDelay,decrFanConfig};
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_FAN_SETTINGS_ADDR, data);
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 1:
                        {
                            SystemMessage = "Запись настроек конфигурации";
                            bool sucess = false;
                            (sucess, int ET1) = ReturnValueByIndex(id: 13, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналоговыого выхода ET1. ID=" + 13;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ET2) = ReturnValueByIndex(id: 14, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового выхода ET2. ID=" + 14;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int OUT1) = ReturnValueByIndex(id: 15, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дискретного выхода OUT1. ID=" + 15;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int OUT2) = ReturnValueByIndex(id: 16, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дискретного выхода OUT2. ID=" + 16;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int AR1) = ReturnValueByIndex(id: 17, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового входа AR1. ID=" + 17;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int AR2) = ReturnValueByIndex(id: 18, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового входа AR2. ID=" + 18;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int AR3) = ReturnValueByIndex(id: 19, min: 0, max: 20, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка аналогового входа AR3. ID=" + 19;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ehConfig) = ReturnValueByIndex(id: 20, min: 0, max: 2, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка эл. калорифера в работе. ID=" + 20;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int recupConfig) = ReturnValueByIndex(id: 21, min: 0, max: 3, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка конфигурации рекуператора. ID=" + 21;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFanConfig) = ReturnValueByIndex(id: 22, min: 0, max: 1, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка в наличии вытяжного вентилятора. ID=" + 22;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int thermostatConfig) = ReturnValueByIndex(id: 23, min: 0, max: 1, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка в наличии предаварийного термостата. ID=" + 23;
                                ButtonsEnabled = true;
                                return;
                            }
                            int[] data = { ET1, ET2, OUT1, OUT2, AR1, AR2, AR3, ehConfig, recupConfig, eFanConfig, thermostatConfig };
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CONFIG_SETTINGS_ADDR, data);
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 2:
                        {
                            SystemMessage = "Запись настроек конфигурации";
                            bool sucess = false;
                            (sucess, int reductKoef) = ReturnValueByIndex(id: 34, min: CFBs.CRecup.ReductKoef.Min, max: CFBs.CRecup.ReductKoef.Max,
                                scale: CFBs.CRecup.ReductKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка коэффициента редукции. ID=" + 34;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int maxHz) = ReturnValueByIndex(id: 35, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка  Максимальной частоты рекуператора. ID=" + 35;
                                ButtonsEnabled = true;
                                return;
                            }
                            int tEffSP = ReturnRoundedData(CFBs.CRecup.TEffSP.Value, CFBs.CRecup.TEffSP.NumChr);
                            int[] data = { reductKoef, tEffSP, CFBs.CRecup.EffFailValue, CFBs.CRecup.EffFailDelay, maxHz };
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_RECUP_SETTINGS_ADDR + 2, data);
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 3:
                        {
                            SystemMessage = "Запись настроек термоанемометров";
                            bool sucess = false;
                            (sucess, int fanControlType) = ReturnValueByIndex(id: 45, min: CFBs.SupCalibrateThm.FanControlType.Min,
                                                                            max: CFBs.SupCalibrateThm.FanControlType.Max,
                                                                            scale: CFBs.SupCalibrateThm.FanControlType.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка режима работы вентиляторов CAV/DC. ID=" + 45;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kPolKoef) = ReturnValueByIndex(id: 46, min: CFBs.ThmSps.KPolKoef.Min,
                                                max: CFBs.ThmSps.KPolKoef.Max,
                                                scale: CFBs.ThmSps.KPolKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. К грязного фильтра. ID=" + 46;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int bPolKoef) = ReturnValueByIndex(id: 47, min: CFBs.ThmSps.BPolKoef.Min,
                                              max: CFBs.ThmSps.BPolKoef.Max,
                                              scale: CFBs.ThmSps.BPolKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. B грязного фильтра. ID=" + 47;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kClKoef) = ReturnValueByIndex(id: 48, min: CFBs.ThmSps.KClKoef.Min,
                                               max: CFBs.ThmSps.KClKoef.Max,
                                               scale: CFBs.ThmSps.KClKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. К чистого фильтра. ID=" + 48;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int bClKoef) = ReturnValueByIndex(id: 49, min: CFBs.ThmSps.BClKoef.Min,
                                              max: CFBs.ThmSps.BClKoef.Max,
                                              scale: CFBs.ThmSps.BClKoef.NumChr);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка Коэф. B чистого фильтра. ID=" + 49;
                                ButtonsEnabled = true;
                                return;
                            }
                            int[] data = { fanControlType, 0, 0, 0, 0, 0, 0, 0, 0, 0, CFBs.ThmSps.ITaReg.Value, kPolKoef, bPolKoef, kClKoef, bClKoef };
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_THM_SETTINGS_ADDR, data);
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 4:
                        {
                            SystemMessage = "Запись уставок режимов";
                            bool sucess = false;
                            (sucess, int sFanSpMin) = ReturnValueByIndex(id: 59, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (мин). ID=" + 59;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFanSpMin) = ReturnValueByIndex(id: 60, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (мин). ID=" + 60;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int tempSpMin) = ReturnValueByIndex(id: 61, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (мин). ID=" + 61;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ehThreshholdMin) = ReturnValueByIndex(id: 62, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (мин). ID=" + 62;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Нормальный режим
                            (sucess, int sFanSpNorm) = ReturnValueByIndex(id: 63, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (норм). ID=" + 63;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFanSpNorm) = ReturnValueByIndex(id: 64, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (норм). ID=" + 64;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int tempSpNorm) = ReturnValueByIndex(id: 65, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (норм). ID=" + 65;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ehThreshholdNorm) = ReturnValueByIndex(id: 66, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (норм). ID=" + 66;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Максимальный режим
                            (sucess, int sFanSpMax) = ReturnValueByIndex(id: 67, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (макс). ID=" + 67;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFanSpMax) = ReturnValueByIndex(id: 68, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (макс). ID=" + 68;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int tempSpMax) = ReturnValueByIndex(id: 69, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (макс). ID=" + 69;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ehThreshholdMax) = ReturnValueByIndex(id: 70, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (макс). ID=" + 70;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Кухня режим
                            (sucess, int sFanSpKitchen) = ReturnValueByIndex(id: 71, min: 20, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки притока, % (кухня). ID=" + 71;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFanSpKitchen) = ReturnValueByIndex(id: 72, min: -30, max: 30, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дисбаланса вытяжки, % (кухня). ID=" + 72;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int tempSpKitchen) = ReturnValueByIndex(id: 73, min: 18, max: 28, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка уставки температуры, °С (кухня). ID=" + 73;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ehThreshholdKitchen) = ReturnValueByIndex(id: 74, min: 0, max: 100, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка ограничения эл кал, % (кухня). ID=" + 74;
                                ButtonsEnabled = true;
                                return;
                            }
                            int[] data = { sFanSpMin,eFanSpMin, tempSpMin, ehThreshholdMin,0,0,
                                sFanSpNorm,eFanSpNorm, tempSpNorm, ehThreshholdNorm,0,0,
                                sFanSpMax, eFanSpMax, tempSpMax, ehThreshholdMax,0,0,
                                sFanSpKitchen, eFanSpKitchen, tempSpKitchen,ehThreshholdKitchen };
                            CTcpClientService.SendCommandToServer(33, data);
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 5:
                        {
                            SystemMessage = "Запись настроек калибровки термоанемометров";
                            bool sucess = false;
                            //Калибровочные дельты притока
                            (sucess, int sDeltaCalibrate0) = ReturnValueByIndex(id: 84, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 0, c. ID=" + 84;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sDeltaCalibrate1) = ReturnValueByIndex(id: 85, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 1, c. ID=" + 85;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sDeltaCalibrate2) = ReturnValueByIndex(id: 86, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 2, c. ID=" + 86;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sDeltaCalibrate3) = ReturnValueByIndex(id: 87, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 3, c. ID=" + 87;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sDeltaCalibrate4) = ReturnValueByIndex(id: 88, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 4, c. ID=" + 88;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sDeltaCalibrate5) = ReturnValueByIndex(id: 89, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока 5, c. ID=" + 89;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sDeltaCalibrate6) = ReturnValueByIndex(id: 90, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t притока Max, c. ID=" + 90;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Калибровочные расходы притока
                            (sucess, int sFlowCalibrate0) = ReturnValueByIndex(id: 91, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 0, м3/ч, c. ID=" + 91;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sFlowCalibrate1) = ReturnValueByIndex(id: 92, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 1, м3/ч, c. ID=" + 92;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sFlowCalibrate2) = ReturnValueByIndex(id: 93, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 2, м3/ч, c. ID=" + 93;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sFlowCalibrate3) = ReturnValueByIndex(id: 94, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 3, м3/ч, c. ID=" + 94;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sFlowCalibrate4) = ReturnValueByIndex(id: 95, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 4, м3/ч, c. ID=" + 95;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sFlowCalibrate5) = ReturnValueByIndex(id: 96, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока 5, м3/ч, c. ID=" + 96;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int sFlowCalibrate6) = ReturnValueByIndex(id: 97, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода притока Max, м3/ч, c. ID=" + 97;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Калибровочные дельты вытяжки
                            (sucess, int eDeltaCalibrate0) = ReturnValueByIndex(id: 98, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 0, c. ID=" + 98;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eDeltaCalibrate1) = ReturnValueByIndex(id: 99, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 1, c. ID=" + 99;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eDeltaCalibrate2) = ReturnValueByIndex(id: 100, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 2, c. ID=" + 100;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eDeltaCalibrate3) = ReturnValueByIndex(id: 101, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 3, c. ID=" + 101;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eDeltaCalibrate4) = ReturnValueByIndex(id: 102, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 4, c. ID=" + 102;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eDeltaCalibrate5) = ReturnValueByIndex(id: 103, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки 5, c. ID=" + 103;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eDeltaCalibrate6) = ReturnValueByIndex(id: 104, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка дельты t вытяжки Max, c. ID=" + 104;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Калибровочные расходы вытяжки
                            (sucess, int eFlowCalibrate0) = ReturnValueByIndex(id: 105, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 0, м3/ч, c. ID=" + 105;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFlowCalibrate1) = ReturnValueByIndex(id: 106, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 1, м3/ч, c. ID=" + 106;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFlowCalibrate2) = ReturnValueByIndex(id: 107, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 2, м3/ч, c. ID=" + 107;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFlowCalibrate3) = ReturnValueByIndex(id: 108, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 3, м3/ч, c. ID=" + 108;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFlowCalibrate4) = ReturnValueByIndex(id: 109, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 4, м3/ч, c. ID=" + 109;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFlowCalibrate5) = ReturnValueByIndex(id: 110, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки 5, м3/ч, c. ID=" + 110;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int eFlowCalibrate6) = ReturnValueByIndex(id: 111, min: 0, max: 65535, scale: 0);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка калиб. расхода вытяжки Max, м3/ч, c. ID=" + 111;
                                ButtonsEnabled = true;
                                return;
                            }
                            int[] data = {sDeltaCalibrate0,sDeltaCalibrate1,sDeltaCalibrate2,sDeltaCalibrate3,sDeltaCalibrate4,sDeltaCalibrate5,sDeltaCalibrate6,
                            sFlowCalibrate0,sFlowCalibrate1,sFlowCalibrate2,sFlowCalibrate3,sFlowCalibrate4,sFlowCalibrate5,sFlowCalibrate6,
                            eDeltaCalibrate0,eDeltaCalibrate1,eDeltaCalibrate2,eDeltaCalibrate3,eDeltaCalibrate4,eDeltaCalibrate5,eDeltaCalibrate6,
                            eFlowCalibrate0,eFlowCalibrate1,eFlowCalibrate2,eFlowCalibrate3,eFlowCalibrate4,eFlowCalibrate5,eFlowCalibrate6};
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_CALIBRATE_THM_ADDR + 6, data);
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 6:
                        {
                            SystemMessage = "Запись настроек профилей рекуператора";
                            //запись графиков после записи калибровочных данных
                            _oxyPlotService.SetPointsByIndex(CPlotModel, 0, CFBs.SupCalibrateThm.DeltaHCalibrates, 6);
                            _oxyPlotService.SetPointsByIndex(CPlotModel, 2, CFBs.ExhaustCalibrateThm.DeltaHCalibrates, 6);
                            bool sucess = false;
                            //Коэффициенты профиля 0
                            (sucess, int iStart0) = ReturnValueByIndex(id: 136, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 0, c. ID=" + 136;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont0) = ReturnValueByIndex(id: 137, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 0, c. ID=" + 137;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp0) = ReturnValueByIndex(id: 138, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 0, c. ID=" + 138;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki0) = ReturnValueByIndex(id: 139, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 0, c. ID=" + 139;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 1
                            (sucess, int iStart1) = ReturnValueByIndex(id: 140, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 1, c. ID=" + 140;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont1) = ReturnValueByIndex(id: 141, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 1, c. ID=" + 141;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp1) = ReturnValueByIndex(id: 142, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 1, c. ID=" + 142;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki1) = ReturnValueByIndex(id: 143, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 1, c. ID=" + 143;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 2
                            (sucess, int iStart2) = ReturnValueByIndex(id: 144, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 2, c. ID=" + 144;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont2) = ReturnValueByIndex(id: 145, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 2, c. ID=" + 145;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp2) = ReturnValueByIndex(id: 146, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 2, c. ID=" + 146;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki2) = ReturnValueByIndex(id: 147, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 2, c. ID=" + 147;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 3
                            (sucess, int iStart3) = ReturnValueByIndex(id: 148, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 3, c. ID=" + 148;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont3) = ReturnValueByIndex(id: 149, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 3, c. ID=" + 149;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp3) = ReturnValueByIndex(id: 150, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 3, c. ID=" + 150;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki3) = ReturnValueByIndex(id: 151, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 3, c. ID=" + 151;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 4
                            (sucess, int iStart4) = ReturnValueByIndex(id: 152, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 4, c. ID=" + 152;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont4) = ReturnValueByIndex(id: 153, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 4, c. ID=" + 153;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp4) = ReturnValueByIndex(id: 154, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 4, c. ID=" + 154;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki4) = ReturnValueByIndex(id: 155, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 4, c. ID=" + 155;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 5
                            (sucess, int iStart5) = ReturnValueByIndex(id: 156, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 5, c. ID=" + 156;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont5) = ReturnValueByIndex(id: 157, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 5, c. ID=" + 157;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp5) = ReturnValueByIndex(id: 158, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 5, c. ID=" + 158;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki5) = ReturnValueByIndex(id: 159, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 5, c. ID=" + 159;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 6
                            (sucess, int iStart6) = ReturnValueByIndex(id: 160, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 6, c. ID=" + 160;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont6) = ReturnValueByIndex(id: 161, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 6, c. ID=" + 161;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp6) = ReturnValueByIndex(id: 162, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 6, c. ID=" + 162;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki6) = ReturnValueByIndex(id: 163, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 6, c. ID=" + 163;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 7
                            (sucess, int iStart7) = ReturnValueByIndex(id: 164, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 7, c. ID=" + 164;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont7) = ReturnValueByIndex(id: 165, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 7, c. ID=" + 165;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp7) = ReturnValueByIndex(id: 166, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 7, c. ID=" + 166;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki7) = ReturnValueByIndex(id: 167, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 7, c. ID=" + 167;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 8
                            (sucess, int iStart8) = ReturnValueByIndex(id: 168, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 8, c. ID=" + 168;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont8) = ReturnValueByIndex(id: 169, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 8, c. ID=" + 169;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp8) = ReturnValueByIndex(id: 170, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 8, c. ID=" + 170;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki8) = ReturnValueByIndex(id: 171, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 8, c. ID=" + 171;
                                ButtonsEnabled = true;
                                return;
                            }
                            //Коэффициенты профиля 9
                            (sucess, int iStart9) = ReturnValueByIndex(id: 172, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока запуска профиля 9, c. ID=" + 172;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int iCont9) = ReturnValueByIndex(id: 173, min: 0, max: 4, scale: 1);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка cилы тока работы профиля 9, c. ID=" + 173;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int kp9) = ReturnValueByIndex(id: 174, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка P коэф профиля 9, c. ID=" + 174;
                                ButtonsEnabled = true;
                                return;
                            }
                            (sucess, int ki9) = ReturnValueByIndex(id: 175, min: 0, max: 100, scale: 2);
                            if (!sucess)
                            {
                                SystemMessage = "Ошибка I коэф профиля 9, c. ID=" + 175;
                                ButtonsEnabled = true;
                                return;
                            }
                            int[] data = {iStart0,iCont0,kp0,ki0, iStart1, iCont1, kp1, ki1,
                            iStart2,iCont2,kp2,ki2,iStart3,iCont3,kp3,ki3,iStart4,iCont4,kp4,ki4,iStart5,iCont5,kp5,ki5,
                            iStart6,iCont6,kp6,ki6,iStart7,iCont7,kp7,ki7,iStart8,iCont8,kp8,ki8,iStart9,iCont9,kp9,ki9,};
                            CTcpClientService.SendCommandToServer(_menuEntities.ETH_RECUP_CURRENTSETTINGS_ADDR, data);
                            CCalibrationEntity.DataSended = true;
                        }
                        break;
                    case 7:
                        {
                            SystemMessage = "Все данные успешно отправлены";
                            ButtonsEnabled = true;
                            //CFBs.SupCalibrateThm.CalibrateEndedAction?.Invoke();
                            return;
                        }
                }
            }
            if (!_sendTimer.Enabled)
                _sendTimer.Start();
        }

        private (List<List<string>>, string) GetDataFromExcel(bool needToGetFromFile, string sheet, string range)
        {
            if (needToGetFromFile)
            {
                string result = _fileSystemService.ReadFromFile(_excelData.CalibrateFileName);
                if (!result.Contains("Could not find file"))
                {
                    Path = result;
                }
            }
            (List<List<string>> baseData, string message) = _excelService.GetCellsValue(Path, sheet, range);
            return (baseData, message);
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

        private int ReturnRoundedData(float val, int scale)
        {
            int result = 0;
            if (val > 0)
                result = (int)((val + 0.5 / Math.Pow(10, scale)) * Math.Pow(10, scale));
            else
                result = (int)((val - 0.5 / Math.Pow(10, scale)) * Math.Pow(10, scale));
            return result;
        }

        private int GetStepResults()
        {
            List<string> acceptMessageList = new List<string>() { "", "", "Рекуператор переведен в режим овр", "Рекуператор запущен" };
            List<string> diclineMessageList = new List<string>() { "", "", "Рекуператор переведен в режим овр выход по таймеру ошибки",
                                                                                        "Рекуператор запущен выход по таймеру ошибки",
                                                                                         "Термоанемометр онлайн ошибка"};
            int statusNum = SetStep();
            if (statusNum == 0)
            {
                //SystemMessage = acceptMessageList[_calibrationEntity.DefaultSendStep];
                return 0;
            }
            else
            if (statusNum == 2)
            {
                //SystemMessage = diclineMessageList[_calibrationEntity.DefaultSendStep];
                return 2;
            }
            return 1;
        }

        private int SetStep()
        {
            if (CCalibrationEntity.DataSended)
            {
                CCalibrationEntity.TimerCounter++;
                if (!CCalibrationEntity.TimerInLimits())
                {
                    return 2;
                }
                if (CCalibrationEntity.DataRecieved)
                {

                    CCalibrationEntity.DefaultSendStep++;
                    CCalibrationEntity.ResetTimers();
                    CCalibrationEntity.DataSended = false;
                    CCalibrationEntity.DataRecieved = false;
                    return 0;
                }
            }
            return 1;
        }
    }
    #endregion
}
