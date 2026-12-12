using Android_Silver.Entities;
using Android_Silver.Entities.FBEntities;
using Android_Silver.Entities.Visual;
using Android_Silver.Entities.Visual.Menus;
using Android_Silver.Services;

using System.Globalization;
using System.Windows.Input;

namespace Android_Silver.ViewModels
{
    class ServicePageViewModel : BindableBase
    {
        #region Rising properties



        private int _entryPass = 1111;
        public int EntryPass
        {
            get { return _entryPass; }
            set
            {
                _entryPass = value;
                OnPropertyChanged(nameof(EntryPass));
            }
        }

        private string _entryMessage = "Введите пароль для входа";

        public string EntryMessage
        {
            get { return _entryMessage; }
            set
            {
                _entryMessage = value;
                OnPropertyChanged(nameof(EntryMessage));
            }
        }

        private string _cString;
        public string CString
        {
            get { return _cString; }
            set
            {
                _cString = value;
                OnPropertyChanged(nameof(CString));
            }
        }

        private int _menuNum;
        public int MenuNum
        {
            get { return _menuNum; }
            set
            {
                _menuNum = value;
                OnPropertyChanged(nameof(MenuNum));
            }
        }
        private int _mainMenuHeight;

        public int MainMenuHeight
        {
            get { return _mainMenuHeight; }
            set
            {
                _mainMenuHeight = value;
                OnPropertyChanged(nameof(MainMenuHeight));
            }
        }

        private int _menuHeight;

        public int MenuHeight
        {
            get { return _menuHeight; }
            set
            {
                _menuHeight = value;
                OnPropertyChanged($"{nameof(MenuHeight)}");
            }
        }
        #endregion

        #region Commands
        public ICommand EntryPassedCommand { get; private set; }
        public ICommand StartPageConnectCommand { get; private set; }
        public ICommand StartPageDisconnectCommand { get; private set; }
        public ICommand DamperSettingsCommand { get; private set; }
        public ICommand FanSettingsCommand { get; private set; }
        public ICommand WHSettingsCommand { get; private set; }
        public ICommand EHSettingsCommand { get; private set; }
        public ICommand FreonCoolerSettingsCommand { get; private set; }
        public ICommand RecupSettingsCommand { get; private set; }
        public ICommand HumSettingsCommand { get; private set; }
        public ICommand SensorsSettingsCommand { get; private set; }
        public ICommand HomeCommand { get; private set; }
        public ICommand FanReturnCommand { get; private set; }
        public ICommand FansAcceptCommand { get; private set; }
        public ICommand CommonSettingsCommand { get; private set; }
        public ICommand ToSettingsCommand { get; private set; }
        public ICommand SetSettingsCommand { get; private set; }
        public ICommand SetEntryCommand { get; private set; }
        #endregion

        public TcpClientService CTcpClientService { get; set; }
        public PicturesSet CPictureSet { get; set; }
        public ServiceActivePagesEntities CActivePagesEntities { get; set; }

        public EthernetEntities EthernetEntities { get; set; }

        public MenusEntities CMenusEntities { get; set; }

        public FBs CFBs { get; set; }

        private FileSystemService _fileSystemService;
        public ServicePageViewModel()
        {
            CPictureSet = DIContainer.Resolve<PicturesSet>();
            CActivePagesEntities = DIContainer.Resolve<ServiceActivePagesEntities>();
            EthernetEntities = DIContainer.Resolve<EthernetEntities>();
            CTcpClientService = DIContainer.Resolve<TcpClientService>();
            CFBs = DIContainer.Resolve<FBs>();
            CMenusEntities = DIContainer.Resolve<MenusEntities>();
            foreach (StrSet strSet in CMenusEntities.StartMenuCollection[16].StrSetsCollection)
            {
                strSet.SwitchIsOnAction -= ExecuteSetSwitch;
                strSet.SwitchIsOnAction += ExecuteSetSwitch;
            }


            _fileSystemService = DIContainer.Resolve<FileSystemService>();
            EntryPassedCommand = new Command(ExecuteEntryPass);
            StartPageConnectCommand = new Command(ExecuteConnect);
            StartPageDisconnectCommand = new Command(ExecuteDisconnect);
            EHSettingsCommand = new Command(ExecuteEHSettings);
            FreonCoolerSettingsCommand = new Command(ExecuteFreonCoolerSettings);
            RecupSettingsCommand = new Command(ExecuteRecupSettings);
            HumSettingsCommand = new Command(ExecuteHumSettings);
            SensorsSettingsCommand = new Command(ExecuteSensorsSettings);
            FanReturnCommand = new Command(ExecuteFanReturn);
            HomeCommand = new Command(ExecuteHome);
            DecreseMenuItemsCommand = new Command(ExecuteDecreaseMenus);
            IncreaseMenuItemsCommand = new Command(ExecuteIncrease);
            ToSettingsCommand = new Command(ExecuteToSettingsWindow);
            SetSettingsCommand = new Command(ExecuteSetSettings);
            SetEntryCommand = new Command<StrSet>(ExecuteSetEntry);
            CTcpClientService.ClientDisconnected -= ClientDisconnectedCallback;
            CTcpClientService.ClientDisconnected += ClientDisconnectedCallback;
            _fileSystemService.GetIPFromFile();
            //StartTimer();
        }

        public ICommand IncreaseMenuItemsCommand { get; private set; }
        private void ExecuteIncrease(object obj)
        {
            if (CMenusEntities.MenusCollection.Count > 0)
            {
                var menu = CMenusEntities.MenusCollection.FirstOrDefault(menu => menu.ID == MenuNum);
                if (menu != null)
                {
                    menu.MenuIsVisible = true;
                }
            }
        }

        private void ExecuteDecreaseMenus(object obj)
        {
            if (CMenusEntities.MenusCollection.Count > 0)
            {
                var menu = CMenusEntities.MenusCollection.FirstOrDefault(menu => menu.ID == MenuNum);
                if (menu != null)
                {
                    menu.MenuIsVisible = false;
                }
            }
        }

        public ICommand DecreseMenuItemsCommand { get; private set; }

        async private void ExecuteConnect()
        {
            EthernetEntities.ConnectIP =
                      $"{EthernetEntities.IP1}.{EthernetEntities.IP2}.{EthernetEntities.IP3}.{EthernetEntities.IP4}";
            EthernetEntities.SystemMessage = "Check";
            EthernetEntities.CanTryToConnect = false;
            if (!CTcpClientService.IsConnecting)
            {
                await CTcpClientService.Connect();
                if (EthernetEntities.IsConnected)
                {
                    // CActivePagesEntities.SetActivePageState(SActivePageState.LoadingPage);
                    CPictureSet.SetPicureSetIfNeed(CPictureSet.LinkHeader, CPictureSet.LinkHeader.Selected);
                    CTcpClientService.MessageToServer = "";
                    //CTcpClientService.SendRecieveTask("299,56");
                    CTcpClientService.SendRecieveTask();
                    await _fileSystemService.SaveToFileAsync("ConnectIP", EthernetEntities.ConnectIP);
                    // TcpClientService.SendRecieveTask("137,4");
                }
            }
            else
            {

                CPictureSet.SetPicureSetIfNeed(CPictureSet.LinkHeader, CPictureSet.LinkHeader.Default);
                EthernetEntities.SystemMessage = "В данный момент подключаемся";
            }
        }

        private void ExecuteDisconnect(object obj)
        {
            CTcpClientService.Disconnect();
            //   CPictureSet.SetPicureSetIfNeed(CPictureSet.LinkHeader, CPictureSet.LinkHeader.Default);
        }


        #region Execute entry

        private void ExecuteEntryPass(object obj)
        {
            if (EntryPass == 4444)
            {
                CActivePagesEntities.EntryIsEntered = true;
                EntryMessage = "Пароль введен верно";
                SetActivePageIfNeed();

            }
            else
            {
                EntryMessage = "Пароль введен неверно";
            }
        }

        public void SetActivePageIfNeed()
        {
            if (!CActivePagesEntities.EntryIsEntered)
            {
                CActivePagesEntities.SetActivePageState(SActivePageState.EntryPage);
                CPictureSet.Background = CPictureSet.Background;
            }
            else
            if (!EthernetEntities.IsConnected)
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


        #endregion

        #region Base settings
        private void ExecuteEHSettings(object obj)
        {
            CActivePagesEntities.SetActivePageState(SActivePageState.EHSettingsPage);
        }
        private void ExecuteFreonCoolerSettings(object obj)
        {
            CActivePagesEntities.SetActivePageState(SActivePageState.FreonSettingsPage);
        }

        private void ExecuteRecupSettings(object obj)
        {
            CActivePagesEntities.SetActivePageState(SActivePageState.RecupSettingsPage);
        }

        private void ExecuteHumSettings(object obj)
        {
            CActivePagesEntities.SetActivePageState(SActivePageState.HumSettingsPage);
        }

        private void ExecuteSensorsSettings(object obj)
        {
            CActivePagesEntities.SetActivePageState(SActivePageState.SensorsSettingPage);
        }

        private void ExecuteToSettingsWindow(object obj)
        {
            ushort id = (ushort)obj;
            //CMenusEntities.StartMenuCollection[id - 1].MenuIsEnabled = false;
            SActivePageState page = CMenusEntities.StartMenuCollection[id - 1].CactivePageState;
            CActivePagesEntities.SetActivePageState(page);

        }

        private void ExecuteSetSettings(object obj)
        {
            switch (CActivePagesEntities.LastActivePageState)
            {
                case SActivePageState.ConfigPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[0]);
                    break;
                case SActivePageState.CommonSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[1]);
                    break;
                case SActivePageState.DamperSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[2]);
                    break;
                case SActivePageState.FanSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[3]);
                    break;
                case SActivePageState.WHSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[4]);
                    break;
                case SActivePageState.EHSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[5]);
                    break;
                case SActivePageState.FreonSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[6]);
                    break;
                case SActivePageState.RecupSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[7]);
                    break;
                case SActivePageState.HumSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[8]);
                    break;
                case SActivePageState.SensorsSettingPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[9]);
                    break;
                case SActivePageState.TmhSettingsPage:
                    SendMItemSettings(CMenusEntities.StartMenuCollection[10]);
                    break;
                case SActivePageState.MBRecupSettingsPage:
                    {
                        SendMItemSettings(CMenusEntities.StartMenuCollection[11]);
                    }
                    break;
                case SActivePageState.SpecModeSettingsPage:
                    {
                        SendMItemSettings(CMenusEntities.StartMenuCollection[12]);
                    }
                    break;
                case SActivePageState.ThmCalibratePage:
                    {
                        SendMItemSettings(CMenusEntities.StartMenuCollection[13]);
                    }
                    break;
                case SActivePageState.RecupCurrentPage:
                    {
                        SendMItemSettings(CMenusEntities.StartMenuCollection[14]);
                    }
                    break;
                case SActivePageState.Mb2SettingsPage:
                    {
                        SendMItemSettings(CMenusEntities.StartMenuCollection[15]);
                    }
                    break;
            }
            if (CActivePagesEntities.LastActivePageState != SActivePageState.ControllerCheckPage)
                CActivePagesEntities.SetActivePageState(SActivePageState.LoadingPage);
            else
                CActivePagesEntities.SetActivePageState(SActivePageState.BaseSettingsPage);
        }
        public void SendMItemSettings(MItem mItem)
        {
            if (mItem.StrSetsCollection.Count > 0)
            {
                int[] values = new int[mItem.StrSetsCollection.Count];
                for (int i = 0; i < mItem.StrSetsCollection.Count; i++)
                {
                    if (mItem.StrSetsCollection[i].EIsVisible)
                    {
                        string strVal = mItem.StrSetsCollection[i].CValString.Replace(',', '.');
                        if (float.TryParse(strVal, CultureInfo.InvariantCulture, out float value))
                        {
                            mItem.StrSetsCollection[i].CVal = value;
                        }
                        if (mItem.StrSetsCollection[i].CVal >= 0)
                            values[i] = (int)((mItem.StrSetsCollection[i].CVal + 0.5 / Math.Pow(10, mItem.StrSetsCollection[i].ValScale)) * Math.Pow(10, mItem.StrSetsCollection[i].ValScale));
                        else
                            values[i] = (int)((mItem.StrSetsCollection[i].CVal - 0.5 / Math.Pow(10, mItem.StrSetsCollection[i].ValScale)) * Math.Pow(10, mItem.StrSetsCollection[i].ValScale));
                    }
                    else
                      if (mItem.StrSetsCollection[i].PickerIsVisible)
                    {
                        values[i] = mItem.StrSetsCollection[i].CPickVal;
                    }
                }
                CTcpClientService.SendCommandToServer(mItem.Address, values);
            }
        }
        #endregion

        private void ExecuteHome(object obj)
        {
            CActivePagesEntities.SetActivePageState(SActivePageState.BaseSettingsPage);
        }

        private void ExecuteFanReturn(object obj)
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

        private void ExecuteSetEntry(StrSet cStroke)
        {
            string buffer = cStroke.CValString.Replace(",", ".");
            if (float.TryParse(buffer, CultureInfo.InvariantCulture, out float value))
            {
                cStroke.CVal = value;
            }
            int val = 0;
            if (cStroke.CVal >= 0)
                val = (int)((cStroke.CVal + 0.5 / Math.Pow(10, cStroke.ValScale)) * Math.Pow(10, cStroke.ValScale));
            else
                val = (int)((cStroke.CVal - 0.5 / Math.Pow(10, cStroke.ValScale)) * Math.Pow(10, cStroke.ValScale));
            int[] arr = { val };
            CTcpClientService.SendCommandToServer(cStroke.Entry2Address, arr);
        }

        private void ExecuteSetSwitch(StrSet cStroke)
        {
            //Совмесмтить ControllerCheck и StrSet
            CFBs.CControllerCheck.ServosOverridesList[cStroke.SwitchIndex] = cStroke.SwitchIsOn;
            CFBs.CControllerCheck.SetOverrides();
            int[] arr = { CFBs.CControllerCheck.OverrideIsActive1, CFBs.CControllerCheck.OverrideIsActive2 };
            CTcpClientService.SendCommandToServer(CMenusEntities.ETH_CONTROLLER_SWITCH_ADDR, arr);
        }
    }
}
