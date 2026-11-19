using Android_Silver.Entities.FBEntities;
using Android_Silver.Entities.Modes;
using Android_Silver.Entities.Visual.Menus;
using Android_Silver.ViewModels;

namespace Android_Silver.Entities.Visual
{
    #region MyRegion

    #endregion

    public enum SActivePageState
    {
        EntryPage,
        StartPage,
        MainMenuPage,
        BaseSettingsPage,
        DamperSettingsPage,
        FanSettingsPage,
        WHSettingsPage,
        EHSettingsPage,
        FreonSettingsPage,
        RecupSettingsPage,
        HumSettingsPage,
        CommonSettingsPage,
        SensorsSettingPage,
        TmhSettingsPage,
        ThmCalibratePage,
        TConstThmPage,
        MBRecupSettingsPage,
        FiltersSettingsPage,
        SpecModeSettingsPage,
        ConfigPage,
        RecupCurrentPage,
        ThmHSettingsPage,
        ControllerCheckPage,
        Mb2SettingsPage,
        LoadingPage
    }

    public class ServiceActivePagesEntities : BindableBase
    {
        MenusEntities _menusEntities;
        FBs _fbs;
        ModesEntities _modesEntities;
        public bool EntryIsEntered = false;
        public bool NewPolls=false;
        public SActivePageState LastActivePageState { get; set; } = SActivePageState.EntryPage;

        #region Rising properties
        private bool _isLoadingPage;

        public bool IsLoadingPage
        {
            get { return _isLoadingPage; }
            set
            {
                _isLoadingPage = value;
                OnPropertyChanged(nameof(IsLoadingPage));
            }
        }

        private bool _isFBSettingsPage;

        public bool IsFBSettingsPage
        {
            get { return _isFBSettingsPage; }
            set
            {
                _isFBSettingsPage = value;
                OnPropertyChanged(nameof(IsFBSettingsPage));
            }
        }



        private bool _isStartPage;

        public bool IsStartPage
        {
            get { return _isStartPage; }
            set
            {
                _isStartPage = value;
                OnPropertyChanged(nameof(IsStartPage));
            }
        }

        private bool _isEntryPage;

        public bool IsEntryPage
        {
            get { return _isEntryPage; }
            set
            {
                _isEntryPage = value;
                OnPropertyChanged(nameof(IsEntryPage));
            }
        }

        private bool _isDamperSettingsPage;

        public bool IsDamperSettingsPage
        {
            get { return _isDamperSettingsPage; }
            set
            {
                _isDamperSettingsPage = value;
                OnPropertyChanged(nameof(IsDamperSettingsPage));
            }
        }

        private bool _isWHSettingsPage;

        public bool IsWHSettingsPage
        {
            get { return _isWHSettingsPage; }
            set
            {
                _isWHSettingsPage = value;
                OnPropertyChanged(nameof(IsWHSettingsPage));
            }
        }

        private bool _isEHSettingsPage;

        public bool IsEHSettingsPage
        {
            get { return _isEHSettingsPage; }
            set
            {
                _isEHSettingsPage = value;
                OnPropertyChanged(nameof(IsEHSettingsPage));
            }
        }

        private bool _isFreonSettingsPage;

        public bool IsFreonSettingsPage
        {
            get { return _isFreonSettingsPage; }
            set
            {
                _isFreonSettingsPage = value;
                OnPropertyChanged(nameof(IsFreonSettingsPage));
            }
        }


        private bool _isRecupSettingsPage;

        public bool IsRecupSettingsPage
        {
            get { return _isRecupSettingsPage; }
            set
            {
                _isRecupSettingsPage = value;
                OnPropertyChanged(nameof(IsRecupSettingsPage));
            }
        }

        private bool _isHumSettingsPage;
        public bool IsHumSettingsPage
        {
            get { return _isHumSettingsPage; }
            set
            {
                _isHumSettingsPage = value;
                OnPropertyChanged(nameof(IsHumSettingsPage));
            }
        }

        private bool _isSensorsSettingsPage;
        public bool IsSensorsSettingsPage
        {
            get { return _isSensorsSettingsPage; }
            set
            {
                _isSensorsSettingsPage = value;
                OnPropertyChanged(nameof(IsSensorsSettingsPage));
            }
        }


        private bool _isMainMenuPage;

        public bool IsMainMenuPage
        {
            get { return _isMainMenuPage; }
            set
            {
                _isMainMenuPage = value;
                OnPropertyChanged(nameof(IsMainMenuPage));
            }
        }

        private bool _isBaseSettingsPage;

        public bool IsBaseSettingsPage
        {
            get { return _isBaseSettingsPage; }
            set
            {
                _isBaseSettingsPage = value;
                OnPropertyChanged(nameof(IsBaseSettingsPage));
            }
        }

        private bool _isFanSettingsPage;
        public bool IsFanSettingsPage
        {
            get { return _isFanSettingsPage; }
            set
            {
                _isFanSettingsPage = value;
                OnPropertyChanged(nameof(IsFanSettingsPage));
            }
        }

        private bool _isCommonSettingsPage;

        public bool IsCommonSettingsPage
        {
            get { return _isCommonSettingsPage; }
            set
            {
                _isCommonSettingsPage = value;
                OnPropertyChanged(nameof(IsCommonSettingsPage));
            }
        }

        private bool _istmhSettingsPage;

        public bool IsTmhSettingsPage
        {
            get { return _istmhSettingsPage; }
            set
            {
                _istmhSettingsPage = value;
                OnPropertyChanged(nameof(IsTmhSettingsPage));
            }
        }


        private bool _isConfigPage;
        public bool IsConfigPage
        {
            get { return _isConfigPage; }
            set
            {
                _isConfigPage = value;
                OnPropertyChanged(nameof(IsConfigPage));
            }
        }

        private bool _isMBRecupSettingsPage;

        public bool IsMBRecupSettingsPage
        {
            get { return _isMBRecupSettingsPage; }
            set
            {
                _isMBRecupSettingsPage = value;
                OnPropertyChanged(nameof(IsMBRecupSettingsPage));
            }
        }

        private bool _isFiltersSettingsPage;

        public bool IsFiltersSettingsPage
        {
            get { return _isFiltersSettingsPage; }
            set
            {
                _isFiltersSettingsPage = value;
                OnPropertyChanged($"{nameof(IsFiltersSettingsPage)}");
            }
        }

        private bool _isSpecModesSettingsPage;

        public bool IsSpecModeSettingsPage
        {
            get { return _isSpecModesSettingsPage; }
            set
            {
                _isSpecModesSettingsPage = value;
                OnPropertyChanged(nameof(IsSpecModeSettingsPage));
            }
        }

        private bool _isThmCalibratePage;

        public bool IsThmCalibratePage
        {
            get { return _isThmCalibratePage; }
            set
            {
                _isThmCalibratePage = value;
                OnPropertyChanged(nameof(IsThmCalibratePage));
            }
        }

        private bool _isTConstThmPage;

        public bool IsTConstThmPage
        {
            get { return _isTConstThmPage; }
            set
            {
                _isTConstThmPage = value;
                OnPropertyChanged(nameof(IsTConstThmPage));
            }
        }


        private bool _isRecupCurrentPage;
        public bool IsRecupCurrentPage
        {
            get { return _isRecupCurrentPage; }
            set
            {
                _isRecupCurrentPage = value;
                OnPropertyChanged(nameof(IsRecupCurrentPage));
            }
        }

        private bool _isThmHSettingsPage;

        public bool IsThmHSettingsPage
        {
            get { return _isThmHSettingsPage; }
            set
            {
                _isThmHSettingsPage = value;
                OnPropertyChanged(nameof(IsThmHSettingsPage));
            }
        }


        private bool _isControllerCheckPage;

        public bool IsControllerCheckPage
        {
            get { return _isControllerCheckPage; }
            set
            {
                _isControllerCheckPage = value;
                OnPropertyChanged(nameof(IsControllerCheckPage));
            }
        }

        private bool _isMbSettingsPage;

        public bool IsMbSettingsPage
        {
            get { return _isMbSettingsPage; }
            set
            {
                _isMbSettingsPage = value;
                OnPropertyChanged(nameof(IsMbSettingsPage));
            }
        }

        #endregion

        public ServiceActivePagesEntities()
        {
            _menusEntities = DIContainer.Resolve<MenusEntities>();
            _fbs = DIContainer.Resolve<FBs>();
            _modesEntities = DIContainer.Resolve<ModesEntities>();
        }

        public void SetActivePageState(SActivePageState activePageState, int pageState = 0)
        {
            switch (activePageState)
            {
                case SActivePageState.StartPage:
                    {
                        IsStartPage = true;
                        IsEntryPage = false;
                        IsMainMenuPage = false;
                        IsBaseSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsFBSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsMbSettingsPage = false;
                        IsControllerCheckPage = false;
                    }
                    break;
                case SActivePageState.EntryPage:
                    {
                        IsEntryPage = true;
                        IsStartPage = false;
                        IsMainMenuPage = false;
                        IsBaseSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsFBSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsMbSettingsPage = false;
                        IsControllerCheckPage = false;
                    }
                    break;
                case SActivePageState.MainMenuPage:
                    {
                        IsMainMenuPage = true;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsBaseSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsFBSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsMbSettingsPage = false;
                        IsControllerCheckPage = false;
                    }
                    break;
                case SActivePageState.BaseSettingsPage:
                    {
                        IsBaseSettingsPage = true;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsCommonSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsFBSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                        _menusEntities.GenerateBaseTable();
                    }
                    break;
                case SActivePageState.ConfigPage:
                    {
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[0].CPickVal = _fbs.CEConfig.ET1;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[1].CPickVal = _fbs.CEConfig.ET2;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[2].CPickVal = _fbs.CEConfig.OUT1;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[3].CPickVal = _fbs.CEConfig.OUT2;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[4].CPickVal = _fbs.CEConfig.AR1;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[5].CPickVal = _fbs.CEConfig.AR2;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[6].CPickVal = _fbs.CEConfig.AR3;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[7].CPickVal = _fbs.CEConfig.EHeaterConfig;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[8].CPickVal = _fbs.CEConfig.Recup;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[9].CPickVal = _fbs.CEConfig.FanExhaustConfig;
                        _menusEntities.StartMenuCollection[0].StrSetsCollection[10].CPickVal = _fbs.CEConfig.ThermostatAlarmConfig;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[0].Name;
                        _menusEntities.GenerateInterfaceTable(0);
                        IsConfigPage = true;
                        IsFBSettingsPage = true;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.CommonSettingsPage:
                    {
                        IsCommonSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsDamperSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[1].Name;
                        // _menuEntities.
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[0].CVal = _fbs.CCommonSetPoints.SPTempAlarm.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[0].CValString = _fbs.CCommonSetPoints.SPTempAlarm.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[1].CPickVal = _fbs.CEConfig.TregularCh_R;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[2].CVal = _fbs.CCommonSetPoints.SPTempMaxCh.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[2].CValString = _fbs.CCommonSetPoints.SPTempMaxCh.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[3].CVal = _fbs.CCommonSetPoints.SPTempMinCh.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[3].CValString = _fbs.CCommonSetPoints.SPTempMinCh.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[4].CVal = _fbs.CCommonSetPoints.TControlDelayS.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[4].CValString = _fbs.CCommonSetPoints.TControlDelayS.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[5].CPickVal = _fbs.CCommonSetPoints.SeasonMode.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[6].CVal = _fbs.CCommonSetPoints.SPSeason.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[6].CValString = _fbs.CCommonSetPoints.SPSeason.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[7].CVal = _fbs.CCommonSetPoints.HystSeason.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[7].CValString = _fbs.CCommonSetPoints.HystSeason.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[8].CPickVal = _fbs.CEConfig.AutoRestart;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[9].CPickVal = _fbs.CEConfig.AutoResetFire;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[10].CVal = _fbs.UFLeds.LEDsI.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[10].CValString = _fbs.UFLeds.LEDsI.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[11].CPickVal = _fbs.CEConfig.IsDemoConfig;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[12].CVal = _fbs.CCommonSetPoints.RoomSPPReg.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[12].CValString = _fbs.CCommonSetPoints.RoomSPPReg.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[13].CVal = _fbs.CCommonSetPoints.RoomSPIReg.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[13].CValString = _fbs.CCommonSetPoints.RoomSPIReg.Value.ToString();
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[14].CVal = _fbs.CCommonSetPoints.RoomSPDReg.Value;
                        _menusEntities.StartMenuCollection[1].StrSetsCollection[14].CValString = _fbs.CCommonSetPoints.RoomSPDReg.Value.ToString();
                        _menusEntities.GenerateInterfaceTable(1);
                    }
                    break;
                case SActivePageState.DamperSettingsPage:
                    {
                        _menusEntities.Title = _menusEntities.StartMenuCollection[2].Name;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[0].CVal = _fbs.CDamperSetPoints.DamperOpenTime;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[0].CValString = _fbs.CDamperSetPoints.DamperOpenTime.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[1].CVal = _fbs.CDamperSetPoints.DamperHeatingTime;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[1].CValString = _fbs.CDamperSetPoints.DamperHeatingTime.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[2].CVal = _fbs.CDamperSetPoints.ServoOpenTime;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[2].CValString = _fbs.CDamperSetPoints.ServoOpenTime.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[3].CVal = _fbs.CDamperSetPoints.ServoDampers[0].StartPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[3].CValString = _fbs.CDamperSetPoints.ServoDampers[0].StartPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[4].CVal = _fbs.CDamperSetPoints.ServoDampers[0].EndPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[4].CValString = _fbs.CDamperSetPoints.ServoDampers[0].EndPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[5].CVal = _fbs.CDamperSetPoints.ServoDampers[1].StartPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[5].CValString = _fbs.CDamperSetPoints.ServoDampers[1].StartPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[6].CVal = _fbs.CDamperSetPoints.ServoDampers[1].EndPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[6].CValString = _fbs.CDamperSetPoints.ServoDampers[1].EndPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[7].CVal = _fbs.CDamperSetPoints.ServoDampers[2].StartPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[7].CValString = _fbs.CDamperSetPoints.ServoDampers[2].StartPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[8].CVal = _fbs.CDamperSetPoints.ServoDampers[2].EndPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[8].CValString = _fbs.CDamperSetPoints.ServoDampers[2].EndPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[9].CVal = _fbs.CDamperSetPoints.ServoDampers[3].StartPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[9].CValString = _fbs.CDamperSetPoints.ServoDampers[3].StartPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[10].CVal = _fbs.CDamperSetPoints.ServoDampers[3].EndPos;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[10].CValString = _fbs.CDamperSetPoints.ServoDampers[3].EndPos.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[11].CVal = _fbs.CDamperSetPoints.ServoDampers[0].CloseAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[11].CValString = _fbs.CDamperSetPoints.ServoDampers[0].CloseAngle.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[12].CVal = _fbs.CDamperSetPoints.ServoDampers[0].OpenAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[12].CValString = _fbs.CDamperSetPoints.ServoDampers[0].OpenAngle.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[13].CVal = _fbs.CDamperSetPoints.ServoDampers[1].CloseAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[13].CValString = _fbs.CDamperSetPoints.ServoDampers[1].CloseAngle.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[14].CVal = _fbs.CDamperSetPoints.ServoDampers[1].OpenAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[14].CValString = _fbs.CDamperSetPoints.ServoDampers[1].OpenAngle.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[15].CVal = _fbs.CDamperSetPoints.ServoDampers[2].CloseAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[15].CValString = _fbs.CDamperSetPoints.ServoDampers[2].CloseAngle.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[16].CVal = _fbs.CDamperSetPoints.ServoDampers[2].OpenAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[16].CValString = _fbs.CDamperSetPoints.ServoDampers[2].OpenAngle.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[17].CVal = _fbs.CDamperSetPoints.ServoDampers[3].CloseAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[17].CValString = _fbs.CDamperSetPoints.ServoDampers[3].CloseAngle.ToString();
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[18].CVal = _fbs.CDamperSetPoints.ServoDampers[3].OpenAngle;
                        _menusEntities.StartMenuCollection[2].StrSetsCollection[18].CValString = _fbs.CDamperSetPoints.ServoDampers[3].OpenAngle.ToString();
                        //   _menusEntities.StartMenuCollection[1].StrSetsCollection[1].CValString = _fbs.CDamperSetPoints.DamperHeatingTime;
                        _menusEntities.GenerateInterfaceTable(2);
                        IsDamperSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFanSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.FanSettingsPage:
                    {
                        _menusEntities.Title = _menusEntities.StartMenuCollection[3].Name;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[0].CVal = _fbs.CFans.SFanNominalFlow;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[0].CValString = _fbs.CFans.SFanNominalFlow.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[1].CVal = _fbs.CFans.EFanNominalFlow;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[1].CValString = _fbs.CFans.EFanNominalFlow.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[2].CVal = _fbs.CFans.LowLimitBan;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[2].CValString = _fbs.CFans.LowLimitBan.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[3].CVal = _fbs.CFans.HighLimitBan;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[3].CValString = _fbs.CFans.HighLimitBan.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[4].CVal = _fbs.CFans.PressureFailureDelay;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[4].CValString = _fbs.CFans.PressureFailureDelay.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[5].CVal = _fbs.CFans.FanFailureDelay;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[5].CValString = _fbs.CFans.FanFailureDelay.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[6].CPickVal = _fbs.CFans.DecrFanConfig;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[7].CVal = _fbs.CFans.PDecrFan;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[7].CValString = _fbs.CFans.PDecrFan.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[8].CVal = _fbs.CFans.IDecrFan;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[8].CValString = _fbs.CFans.IDecrFan.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[9].CVal = _fbs.CFans.DDecrFan;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[9].CValString = _fbs.CFans.DDecrFan.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[10].CVal = _fbs.CFans.MinFanPercent;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[10].CValString = _fbs.CFans.MinFanPercent.ToString();
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[11].CVal = _fbs.CFans.EffFanTempSP.Value;
                        _menusEntities.StartMenuCollection[3].StrSetsCollection[11].CValString = _fbs.CFans.EffFanTempSP.Value.ToString();
                        _menusEntities.GenerateInterfaceTable(3);
                        IsFanSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsWHSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.WHSettingsPage:
                    {
                        _menusEntities.Title = _menusEntities.StartMenuCollection[4].Name;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[0].CVal = _fbs.CWHSetPoints.PWork;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[0].CValString = _fbs.CWHSetPoints.PWork.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[1].CVal = _fbs.CWHSetPoints.IWork;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[1].CValString = _fbs.CWHSetPoints.IWork.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[2].CVal = _fbs.CWHSetPoints.DWork;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[2].CValString = _fbs.CWHSetPoints.DWork.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[3].CVal = _fbs.CWHSetPoints.PRet;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[3].CValString = _fbs.CWHSetPoints.PRet.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[4].CVal = _fbs.CWHSetPoints.IRet;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[4].CValString = _fbs.CWHSetPoints.IRet.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[5].CVal = _fbs.CWHSetPoints.DRet;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[5].CValString = _fbs.CWHSetPoints.DRet.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[6].CVal = _fbs.CWHSetPoints.TRetMax.Value;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[6].CValString = _fbs.CWHSetPoints.TRetMax.Value.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[7].CVal = _fbs.CWHSetPoints.TRetMin.Value;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[7].CValString = _fbs.CWHSetPoints.TRetMin.Value.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[8].CVal = _fbs.CWHSetPoints.TRetStb.Value;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[8].CValString = _fbs.CWHSetPoints.TRetStb.Value.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[9].CVal = _fbs.CWHSetPoints.TRetF.Value;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[9].CValString = _fbs.CWHSetPoints.TRetF.Value.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[10].CVal = _fbs.CWHSetPoints.TRetStart.Value;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[10].CValString = _fbs.CWHSetPoints.TRetStart.Value.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[11].CVal = _fbs.CWHSetPoints.SPSeason.Value;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[11].CValString = _fbs.CWHSetPoints.SPSeason.Value.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[12].CVal = _fbs.CWHSetPoints.SSMaxIntervalS;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[12].CValString = _fbs.CWHSetPoints.SSMaxIntervalS.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[13].CVal = _fbs.CWHSetPoints.MinDamperPerc;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[13].CValString = _fbs.CWHSetPoints.MinDamperPerc.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[14].CVal = _fbs.CWHSetPoints.SPWinterProcess.Value;
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[14].CValString = _fbs.CWHSetPoints.SPWinterProcess.Value.ToString();
                        _menusEntities.StartMenuCollection[4].StrSetsCollection[15].CPickVal = _fbs.CWHSetPoints.IsSummerTestPump;
                        _menusEntities.GenerateInterfaceTable(4);
                        IsWHSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsEHSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;

                    }
                    break;
                case SActivePageState.EHSettingsPage:
                    {
                        _menusEntities.Title = _menusEntities.StartMenuCollection[5].Name;
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[0].CValString = _fbs.CEHSetPoints.NomPowerVT.ToString();
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[0].CValString = _fbs.CEHSetPoints.NomPowerVT.ToString();
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[1].CVal = _fbs.CEHSetPoints.PReg;
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[1].CValString = _fbs.CEHSetPoints.PReg.ToString();
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[2].CVal = _fbs.CEHSetPoints.IReg;
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[2].CValString = _fbs.CEHSetPoints.IReg.ToString();
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[3].CVal = _fbs.CEHSetPoints.DReg;
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[3].CValString = _fbs.CEHSetPoints.DReg.ToString();
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[4].CVal = _fbs.CEHSetPoints.BlowDownTime;
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[4].CValString = _fbs.CEHSetPoints.BlowDownTime.ToString();
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[5].CVal = _fbs.CEHSetPoints.ThermostatAlarmCounter;
                        _menusEntities.StartMenuCollection[5].StrSetsCollection[5].CValString = _fbs.CEHSetPoints.ThermostatAlarmCounter.ToString();
                        _menusEntities.GenerateInterfaceTable(5);
                        IsEHSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsRecupSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.FreonSettingsPage:
                    {
                        _menusEntities.Title = _menusEntities.StartMenuCollection[6].Name;
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[0].CVal = _fbs.CFreonCoolerSP.PReg;
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[0].CValString = _fbs.CFreonCoolerSP.PReg.ToString();
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[1].CVal = _fbs.CFreonCoolerSP.IReg;
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[1].CValString = _fbs.CFreonCoolerSP.IReg.ToString();
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[2].CVal = _fbs.CFreonCoolerSP.DReg;
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[2].CValString = _fbs.CFreonCoolerSP.DReg.ToString();
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[3].CVal = _fbs.CFreonCoolerSP.Stage1OnS;
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[3].CValString = _fbs.CFreonCoolerSP.Stage1OnS.ToString();
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[4].CVal = _fbs.CFreonCoolerSP.Stage1OffS;
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[4].CValString = _fbs.CFreonCoolerSP.Stage1OffS.ToString();
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[5].CVal = _fbs.CFreonCoolerSP.Hyst;
                        _menusEntities.StartMenuCollection[6].StrSetsCollection[5].CValString = _fbs.CFreonCoolerSP.Hyst.ToString();
                        _menusEntities.GenerateInterfaceTable(6);
                        IsFreonSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.RecupSettingsPage:
                    {
                        _menusEntities.Title = _menusEntities.StartMenuCollection[7].Name;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[0].CVal = _fbs.CRecup.PReg;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[0].CValString = _fbs.CRecup.PReg.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[1].CVal = _fbs.CRecup.IReg;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[1].CValString = _fbs.CRecup.IReg.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[2].CVal = _fbs.CRecup.ReductKoef.Value;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[2].CValString = _fbs.CRecup.ReductKoef.Value.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[3].CVal = _fbs.CRecup.TEffSP.Value;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[3].CValString = _fbs.CRecup.TEffSP.Value.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[4].CVal = _fbs.CRecup.EffFailValue;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[4].CValString = _fbs.CRecup.EffFailValue.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[5].CVal = _fbs.CRecup.EffFailDelay;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[5].CValString = _fbs.CRecup.EffFailDelay.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[6].CVal = _fbs.CRecup.HZMax;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[6].CValString = _fbs.CRecup.HZMax.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[7].CVal = _fbs.CRecup.TempA.Value;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[7].CValString = _fbs.CRecup.TempA.Value.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[8].CVal = _fbs.CRecup.TempB.Value;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[8].CValString = _fbs.CRecup.TempB.Value.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[9].CVal = _fbs.CRecup.TempC.Value;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[9].CValString = _fbs.CRecup.TempC.Value.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[10].CVal = _fbs.CRecup.TempD.Value;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[10].CValString = _fbs.CRecup.TempD.Value.ToString();
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[11].CVal = _fbs.CRecup.RecInMeasureTrh.Value;
                        _menusEntities.StartMenuCollection[7].StrSetsCollection[11].CValString = _fbs.CRecup.RecInMeasureTrh.Value.ToString();
                        _menusEntities.GenerateInterfaceTable(7);
                        IsRecupSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsHumSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.HumSettingsPage:
                    {
                        _menusEntities.Title = _menusEntities.StartMenuCollection[8].Name;
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[0].CVal = _fbs.CHumiditySP.PReg;
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[0].CValString = _fbs.CHumiditySP.PReg.ToString();
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[1].CVal = _fbs.CHumiditySP.IReg;
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[1].CValString = _fbs.CHumiditySP.IReg.ToString();
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[2].CVal = _fbs.CHumiditySP.DReg;
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[2].CValString = _fbs.CHumiditySP.DReg.ToString();
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[3].CVal = _fbs.CHumiditySP.Stage1OnS;
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[3].CValString = _fbs.CHumiditySP.Stage1OnS.ToString();
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[4].CVal = _fbs.CHumiditySP.Stage1OffS;
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[4].CValString = _fbs.CHumiditySP.Stage1OffS.ToString();
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[5].CVal = _fbs.CHumiditySP.Hyst;
                        _menusEntities.StartMenuCollection[8].StrSetsCollection[5].CValString = _fbs.CHumiditySP.Hyst.ToString();
                        _menusEntities.GenerateInterfaceTable(8);
                        IsHumSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsSensorsSettingsPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.SensorsSettingPage:
                    {
                        if (_fbs.CEConfig.TOutDoorConfig == 2 && _menusEntities.StartMenuCollection[8].StrSetsCollection[0].CPickVal == 2)
                        {
                            _fbs.CEConfig.TOutDoorConfig = 1;
                        }

                        //_menusEntities.StartMenuCollection[9].StrSetsCollection[0].CPickVal = _fbs.CEConfig.TOutDoorConfig;
                        //_menusEntities.StartMenuCollection[9].StrSetsCollection[1].CPickVal = _fbs.CEConfig.TSupplyFConfig;
                        //_menusEntities.StartMenuCollection[9].StrSetsCollection[2].CPickVal = _fbs.CEConfig.TExhaustFConfig;
                        //_menusEntities.StartMenuCollection[9].StrSetsCollection[3].CPickVal = _fbs.CEConfig.TRoomConfig;
                        //_menusEntities.StartMenuCollection[9].StrSetsCollection[4].CPickVal = _fbs.CEConfig.TReturnWaterConfig;
                        //_menusEntities.StartMenuCollection[9].StrSetsCollection[5].CPickVal = _fbs.CEConfig.AirQualityConfig;
                        //_menusEntities.StartMenuCollection[9].StrSetsCollection[6].CPickVal = _fbs.CEConfig.HumSensorConfig;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[9].Name;
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[0].CVal = _fbs.CSensors.OutdoorTemp.Correction.Value;
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[0].CValString = _fbs.CSensors.OutdoorTemp.Correction.Value.ToString();
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[1].CVal = _fbs.CSensors.SupTemp.Correction.Value;
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[1].CValString = _fbs.CSensors.SupTemp.Correction.Value.ToString();
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[2].CVal = _fbs.CSensors.ExhaustTemp.Correction.Value;
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[2].CValString = _fbs.CSensors.ExhaustTemp.Correction.Value.ToString();
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[3].CVal = _fbs.CSensors.RoomTemp.Correction.Value;
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[3].CValString = _fbs.CSensors.RoomTemp.Correction.Value.ToString();
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[4].CVal = _fbs.CSensors.ReturnTemp.Correction.Value;
                        _menusEntities.StartMenuCollection[9].StrSetsCollection[4].CValString = _fbs.CSensors.ReturnTemp.Correction.Value.ToString();
                        _menusEntities.GenerateInterfaceTable(9);
                        IsSensorsSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.TmhSettingsPage:
                    {
                        IsTmhSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsConfigPage = false;
                        IsFreonSettingsPage = false;
                        IsLoadingPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[10].Name;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[0].CPickVal = _fbs.SupCalibrateThm.FanControlType.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[1].CVal = _fbs.CSensors.TempH1.Value.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[1].CValString = _fbs.CSensors.TempH1.Value.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[2].CVal = _fbs.CSensors.TempC1.Value.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[2].CValString = _fbs.CSensors.TempC1.Value.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[3].CVal = _fbs.CSensors.TempH2.Value.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[3].CValString = _fbs.CSensors.TempH2.Value.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[4].CVal = _fbs.CSensors.TempC2.Value.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[4].CValString = _fbs.CSensors.TempC2.Value.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[5].CVal = _fbs.ThmSps.SupDeltaTime.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[5].CValString = _fbs.ThmSps.SupDeltaTime.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[6].CVal = _fbs.ThmSps.EDeltaTime.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[6].CValString = _fbs.ThmSps.EDeltaTime.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[7].CVal = _fbs.ThmSps.SupPTa.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[7].CValString = _fbs.ThmSps.SupPTa.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[8].CVal = _fbs.ThmSps.EPTa.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[8].CValString = _fbs.ThmSps.EPTa.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[9].CVal = _fbs.ThmSps.FailMeasureCount.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[9].CValString = _fbs.ThmSps.FailMeasureCount.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[10].CVal = _fbs.ThmSps.ITaReg.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[10].CValString = _fbs.ThmSps.ITaReg.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[11].CVal = _fbs.ThmSps.KPolKoef.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[11].CValString = _fbs.ThmSps.KPolKoef.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[12].CVal = _fbs.ThmSps.BPolKoef.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[12].CValString = _fbs.ThmSps.BPolKoef.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[13].CVal = _fbs.ThmSps.KClKoef.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[13].CValString = _fbs.ThmSps.KClKoef.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[14].CVal = _fbs.ThmSps.BClKoef.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[14].CValString = _fbs.ThmSps.BClKoef.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[15].CVal = _fbs.ThmSps.SupKCold.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[15].CValString = _fbs.ThmSps.SupKCold.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[16].CVal = _fbs.ThmSps.SupBCold.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[16].CValString = _fbs.ThmSps.SupBCold.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[17].CVal = _fbs.ThmSps.EKCold.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[17].CValString = _fbs.ThmSps.EKCold.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[18].CVal = _fbs.ThmSps.EBCold.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[18].CValString = _fbs.ThmSps.EBCold.Value.ToString();
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[19].CVal = _fbs.ThmSps.ColdDeltaMax.Value;
                        _menusEntities.StartMenuCollection[10].StrSetsCollection[19].CValString = _fbs.ThmSps.ColdDeltaMax.Value.ToString();

                        _menusEntities.GenerateInterfaceTable(10);
                    }
                    break;
                case SActivePageState.LoadingPage:
                    {
                        IsLoadingPage = true;
                        IsConfigPage = false;
                        IsFBSettingsPage = false;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsTmhSettingsPage = false;
                        IsMBRecupSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                    }
                    break;
                case SActivePageState.MBRecupSettingsPage:
                    {
                        IsMBRecupSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsLoadingPage = false;
                        IsConfigPage = false;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsTmhSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsSpecModeSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[11].Name;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[0].CPickVal = _fbs.MbRecSPs.MBRecMode;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[1].CPickVal = _fbs.MbRecSPs.IsRotTest1;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[2].CPickVal = _fbs.MbRecSPs.IsRotTest2;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[3].CPickVal = _fbs.MbRecSPs.IsForward1;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[4].CPickVal = _fbs.MbRecSPs.IsForward2;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[5].CPickVal = _fbs.MbRecSPs.IsGrindingMode;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[6].CVal = _fbs.MbRecSPs.NominalCurrent;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[6].CValString = _fbs.MbRecSPs.NominalCurrent.ToString();
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[7].CVal = _fbs.MbRecSPs.ReductKoef;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[7].CValString = _fbs.MbRecSPs.ReductKoef.ToString();
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[8].CVal = _fbs.MbRecSPs.NominalTurns1;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[8].CValString = _fbs.MbRecSPs.NominalTurns1.ToString();
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[9].CVal = _fbs.MbRecSPs.NominalTurns2;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[9].CValString = _fbs.MbRecSPs.NominalTurns2.ToString();
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[10].CVal = _fbs.MbRecSPs.NominalTemp1;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[10].CValString = _fbs.MbRecSPs.NominalTemp1.ToString();
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[11].CVal = _fbs.MbRecSPs.NominalTemp2;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[11].CValString = _fbs.MbRecSPs.NominalTemp2.ToString();
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[12].CVal = _fbs.MbRecSPs.GrindingCurrent;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[12].CValString = _fbs.MbRecSPs.GrindingCurrent.ToString();
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[13].CVal = _fbs.MbRecSPs.GrindingTurns;
                        _menusEntities.StartMenuCollection[11].StrSetsCollection[13].CValString = _fbs.MbRecSPs.GrindingTurns.ToString();
                        _menusEntities.GenerateInterfaceTable(11);
                    }
                    break;
                case (SActivePageState.SpecModeSettingsPage):
                    {
                        IsSpecModeSettingsPage = true;
                        IsFBSettingsPage = true;
                        IsMBRecupSettingsPage = false;
                        IsLoadingPage = false;
                        IsConfigPage = false;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsTmhSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[12].Name;
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[0].CVal = _modesEntities.Mode1ValuesList[6].SupMinVal;
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[0].CValString = _modesEntities.Mode1ValuesList[6].SupMinVal.ToString();
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[2].CVal = _modesEntities.Mode1ValuesList[6].SupMaxVal;
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[2].CValString = _modesEntities.Mode1ValuesList[6].SupMaxVal.ToString();
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[3].CVal = _modesEntities.Mode1ValuesList[6].ExhaustMinVal;
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[3].CValString = _modesEntities.Mode1ValuesList[6].ExhaustMinVal.ToString();
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[5].CVal = _modesEntities.Mode1ValuesList[6].ExhaustMaxVal;
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[5].CValString = _modesEntities.Mode1ValuesList[6].ExhaustMaxVal.ToString();
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[6].CVal = _modesEntities.Mode1ValuesList[6].TempSP.Value;
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[6].CValString = _modesEntities.Mode1ValuesList[6].TempSP.Value.ToString();
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[7].CVal = _modesEntities.Mode1ValuesList[6].ThreshPerc.Value;
                        _menusEntities.StartMenuCollection[12].StrSetsCollection[7].CValString = _modesEntities.Mode1ValuesList[6].ThreshPerc.Value.ToString();
                        _menusEntities.GenerateInterfaceTable(12);
                    }
                    break;
                case (SActivePageState.ThmCalibratePage):
                    {
                        IsThmCalibratePage = true;
                        IsSpecModeSettingsPage = false;
                        IsFBSettingsPage = true;
                        IsMBRecupSettingsPage = false;
                        IsLoadingPage = false;
                        IsConfigPage = false;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsTmhSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[13].Name;

                        _menusEntities.StartMenuCollection[13].StrSetsCollection[0].CPickVal = _fbs.SupCalibrateThm.CalibrateMode.Value;
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[1].CVal = _fbs.SupCalibrateThm.CalibrateStepPercs[1];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[1].CValString = _fbs.SupCalibrateThm.CalibrateStepPercs[1].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[2].CVal = _fbs.SupCalibrateThm.CalibrateStepPercs[2];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[2].CValString = _fbs.SupCalibrateThm.CalibrateStepPercs[2].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[3].CVal = _fbs.SupCalibrateThm.CalibrateStepPercs[3];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[3].CValString = _fbs.SupCalibrateThm.CalibrateStepPercs[3].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[4].CVal = _fbs.SupCalibrateThm.CalibrateStepPercs[4];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[4].CValString = _fbs.SupCalibrateThm.CalibrateStepPercs[4].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[5].CVal = _fbs.SupCalibrateThm.CalibrateStepPercs[5];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[5].CValString = _fbs.SupCalibrateThm.CalibrateStepPercs[5].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[6].CVal = _fbs.SupCalibrateThm.DeltaHCalibrates[0];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[6].CValString = _fbs.SupCalibrateThm.DeltaHCalibrates[0].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[7].CVal = _fbs.SupCalibrateThm.DeltaHCalibrates[1];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[7].CValString = _fbs.SupCalibrateThm.DeltaHCalibrates[1].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[8].CVal = _fbs.SupCalibrateThm.DeltaHCalibrates[2];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[8].CValString = _fbs.SupCalibrateThm.DeltaHCalibrates[2].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[9].CVal = _fbs.SupCalibrateThm.DeltaHCalibrates[3];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[9].CValString = _fbs.SupCalibrateThm.DeltaHCalibrates[3].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[10].CVal = _fbs.SupCalibrateThm.DeltaHCalibrates[4];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[10].CValString = _fbs.SupCalibrateThm.DeltaHCalibrates[4].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[11].CVal = _fbs.SupCalibrateThm.DeltaHCalibrates[5];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[11].CValString = _fbs.SupCalibrateThm.DeltaHCalibrates[5].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[12].CVal = _fbs.SupCalibrateThm.DeltaHCalibrates[6];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[12].CValString = _fbs.SupCalibrateThm.DeltaHCalibrates[6].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[13].CVal = _fbs.SupCalibrateThm.FlowCalibrates[0];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[13].CValString = _fbs.SupCalibrateThm.FlowCalibrates[0].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[14].CVal = _fbs.SupCalibrateThm.FlowCalibrates[1];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[14].CValString = _fbs.SupCalibrateThm.FlowCalibrates[1].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[15].CVal = _fbs.SupCalibrateThm.FlowCalibrates[2];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[15].CValString = _fbs.SupCalibrateThm.FlowCalibrates[2].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[16].CVal = _fbs.SupCalibrateThm.FlowCalibrates[3];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[16].CValString = _fbs.SupCalibrateThm.FlowCalibrates[3].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[17].CVal = _fbs.SupCalibrateThm.FlowCalibrates[4];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[17].CValString = _fbs.SupCalibrateThm.FlowCalibrates[4].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[18].CVal = _fbs.SupCalibrateThm.FlowCalibrates[5];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[18].CValString = _fbs.SupCalibrateThm.FlowCalibrates[5].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[19].CVal = _fbs.SupCalibrateThm.FlowCalibrates[6];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[19].CValString = _fbs.SupCalibrateThm.FlowCalibrates[6].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[20].CVal = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[0];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[20].CValString = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[0].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[21].CVal = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[1];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[21].CValString = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[1].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[22].CVal = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[2];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[22].CValString = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[2].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[23].CVal = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[3];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[23].CValString = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[3].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[24].CVal = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[4];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[24].CValString = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[4].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[25].CVal = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[5];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[25].CValString = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[5].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[26].CVal = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[6];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[26].CValString = _fbs.ExhaustCalibrateThm.DeltaHCalibrates[6].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[27].CVal = _fbs.ExhaustCalibrateThm.FlowCalibrates[0];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[27].CValString = _fbs.ExhaustCalibrateThm.FlowCalibrates[0].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[28].CVal = _fbs.ExhaustCalibrateThm.FlowCalibrates[1];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[28].CValString = _fbs.ExhaustCalibrateThm.FlowCalibrates[1].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[29].CVal = _fbs.ExhaustCalibrateThm.FlowCalibrates[2];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[29].CValString = _fbs.ExhaustCalibrateThm.FlowCalibrates[2].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[30].CVal = _fbs.ExhaustCalibrateThm.FlowCalibrates[3];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[30].CValString = _fbs.ExhaustCalibrateThm.FlowCalibrates[3].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[31].CVal = _fbs.ExhaustCalibrateThm.FlowCalibrates[4];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[31].CValString = _fbs.ExhaustCalibrateThm.FlowCalibrates[4].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[32].CVal = _fbs.ExhaustCalibrateThm.FlowCalibrates[5];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[32].CValString = _fbs.ExhaustCalibrateThm.FlowCalibrates[5].ToString();
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[33].CVal = _fbs.ExhaustCalibrateThm.FlowCalibrates[6];
                        _menusEntities.StartMenuCollection[13].StrSetsCollection[33].CValString = _fbs.ExhaustCalibrateThm.FlowCalibrates[6].ToString();
                        _menusEntities.GenerateInterfaceTable(13);
                    }
                    break;
                case SActivePageState.RecupCurrentPage:
                    {
                        IsThmCalibratePage = false;
                        IsSpecModeSettingsPage = false;
                        IsFBSettingsPage = true;
                        IsMBRecupSettingsPage = false;
                        IsLoadingPage = false;
                        IsConfigPage = false;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsTmhSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsRecupCurrentPage = true;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = false;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[14].Name;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[0].CVal = _fbs.CRecup.RecProfiles[0].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[0].CValString = _fbs.CRecup.RecProfiles[0].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[1].CVal = _fbs.CRecup.RecProfiles[0].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[1].CValString = _fbs.CRecup.RecProfiles[0].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[2].CVal = _fbs.CRecup.RecProfiles[0].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[2].CValString = _fbs.CRecup.RecProfiles[0].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[3].CVal = _fbs.CRecup.RecProfiles[0].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[3].CValString = _fbs.CRecup.RecProfiles[0].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[4].CVal = _fbs.CRecup.RecProfiles[1].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[4].CValString = _fbs.CRecup.RecProfiles[1].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[5].CVal = _fbs.CRecup.RecProfiles[1].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[5].CValString = _fbs.CRecup.RecProfiles[1].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[6].CVal = _fbs.CRecup.RecProfiles[1].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[6].CValString = _fbs.CRecup.RecProfiles[1].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[7].CVal = _fbs.CRecup.RecProfiles[1].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[7].CValString = _fbs.CRecup.RecProfiles[1].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[8].CVal = _fbs.CRecup.RecProfiles[2].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[8].CValString = _fbs.CRecup.RecProfiles[2].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[9].CVal = _fbs.CRecup.RecProfiles[2].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[9].CValString = _fbs.CRecup.RecProfiles[2].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[10].CVal = _fbs.CRecup.RecProfiles[2].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[10].CValString = _fbs.CRecup.RecProfiles[2].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[11].CVal = _fbs.CRecup.RecProfiles[2].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[11].CValString = _fbs.CRecup.RecProfiles[2].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[12].CVal = _fbs.CRecup.RecProfiles[3].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[12].CValString = _fbs.CRecup.RecProfiles[3].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[13].CVal = _fbs.CRecup.RecProfiles[3].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[13].CValString = _fbs.CRecup.RecProfiles[3].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[14].CVal = _fbs.CRecup.RecProfiles[3].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[14].CValString = _fbs.CRecup.RecProfiles[3].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[15].CVal = _fbs.CRecup.RecProfiles[3].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[15].CValString = _fbs.CRecup.RecProfiles[3].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[16].CVal = _fbs.CRecup.RecProfiles[4].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[16].CValString = _fbs.CRecup.RecProfiles[4].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[17].CVal = _fbs.CRecup.RecProfiles[4].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[17].CValString = _fbs.CRecup.RecProfiles[4].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[18].CVal = _fbs.CRecup.RecProfiles[4].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[18].CValString = _fbs.CRecup.RecProfiles[4].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[19].CVal = _fbs.CRecup.RecProfiles[4].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[19].CValString = _fbs.CRecup.RecProfiles[4].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[20].CVal = _fbs.CRecup.RecProfiles[5].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[20].CValString = _fbs.CRecup.RecProfiles[5].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[21].CVal = _fbs.CRecup.RecProfiles[5].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[21].CValString = _fbs.CRecup.RecProfiles[5].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[22].CVal = _fbs.CRecup.RecProfiles[5].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[22].CValString = _fbs.CRecup.RecProfiles[5].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[23].CVal = _fbs.CRecup.RecProfiles[5].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[23].CValString = _fbs.CRecup.RecProfiles[5].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[24].CVal = _fbs.CRecup.RecProfiles[6].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[24].CValString = _fbs.CRecup.RecProfiles[6].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[25].CVal = _fbs.CRecup.RecProfiles[6].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[25].CValString = _fbs.CRecup.RecProfiles[6].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[26].CVal = _fbs.CRecup.RecProfiles[6].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[26].CValString = _fbs.CRecup.RecProfiles[6].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[27].CVal = _fbs.CRecup.RecProfiles[6].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[27].CValString = _fbs.CRecup.RecProfiles[6].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[28].CVal = _fbs.CRecup.RecProfiles[7].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[28].CValString = _fbs.CRecup.RecProfiles[7].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[29].CVal = _fbs.CRecup.RecProfiles[7].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[29].CValString = _fbs.CRecup.RecProfiles[7].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[30].CVal = _fbs.CRecup.RecProfiles[7].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[30].CValString = _fbs.CRecup.RecProfiles[7].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[31].CVal = _fbs.CRecup.RecProfiles[7].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[31].CValString = _fbs.CRecup.RecProfiles[7].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[32].CVal = _fbs.CRecup.RecProfiles[8].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[32].CValString = _fbs.CRecup.RecProfiles[8].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[33].CVal = _fbs.CRecup.RecProfiles[8].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[33].CValString = _fbs.CRecup.RecProfiles[8].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[34].CVal = _fbs.CRecup.RecProfiles[8].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[34].CValString = _fbs.CRecup.RecProfiles[8].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[35].CVal = _fbs.CRecup.RecProfiles[8].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[35].CValString = _fbs.CRecup.RecProfiles[8].Ki.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[36].CVal = _fbs.CRecup.RecProfiles[9].I_Start.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[36].CValString = _fbs.CRecup.RecProfiles[9].I_Start.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[37].CVal = _fbs.CRecup.RecProfiles[9].I_Cont.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[37].CValString = _fbs.CRecup.RecProfiles[9].I_Cont.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[38].CVal = _fbs.CRecup.RecProfiles[9].Kp.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[38].CValString = _fbs.CRecup.RecProfiles[9].Kp.Value.ToString();
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[39].CVal = _fbs.CRecup.RecProfiles[9].Ki.Value;
                        _menusEntities.StartMenuCollection[14].StrSetsCollection[39].CValString = _fbs.CRecup.RecProfiles[9].Ki.Value.ToString();
                        _menusEntities.GenerateInterfaceTable(14);
                    }
                    break;
                case SActivePageState.Mb2SettingsPage:
                    {
                        IsThmCalibratePage = false;
                        IsSpecModeSettingsPage = false;
                        IsFBSettingsPage = true;
                        IsMBRecupSettingsPage = false;
                        IsLoadingPage = false;
                        IsConfigPage = false;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsTmhSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = false;
                        IsMbSettingsPage = true;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[15].Name;
                        _menusEntities.StartMenuCollection[15].StrSetsCollection[0].CVal = _fbs.CMb2Settings.MbAddress;
                        _menusEntities.StartMenuCollection[15].StrSetsCollection[0].CValString = _fbs.CMb2Settings.MbAddress.ToString();
                        _menusEntities.StartMenuCollection[15].StrSetsCollection[1].CPickVal = _fbs.CMb2Settings.MbSpeed.Value;
                        _menusEntities.StartMenuCollection[15].StrSetsCollection[2].CPickVal = _fbs.CMb2Settings.Parity;
                        _menusEntities.StartMenuCollection[15].StrSetsCollection[3].CPickVal = _fbs.CMb2Settings.StpBits;
                        _menusEntities.GenerateInterfaceTable(15);
                    }
                    break;
                case SActivePageState.ControllerCheckPage:
                    {
                        IsThmCalibratePage = false;
                        IsSpecModeSettingsPage = false;
                        IsFBSettingsPage = true;
                        IsMBRecupSettingsPage = false;
                        IsLoadingPage = false;
                        IsConfigPage = false;
                        IsSensorsSettingsPage = false;
                        IsHumSettingsPage = false;
                        IsRecupSettingsPage = false;
                        IsEHSettingsPage = false;
                        IsWHSettingsPage = false;
                        IsFanSettingsPage = false;
                        IsDamperSettingsPage = false;
                        IsCommonSettingsPage = false;
                        IsBaseSettingsPage = false;
                        IsMainMenuPage = false;
                        IsEntryPage = false;
                        IsStartPage = false;
                        IsFreonSettingsPage = false;
                        IsTmhSettingsPage = false;
                        IsFiltersSettingsPage = false;
                        IsRecupCurrentPage = false;
                        IsTConstThmPage = false;
                        IsThmHSettingsPage = false;
                        IsControllerCheckPage = true;
                        IsMbSettingsPage = false;
                        _menusEntities.Title = _menusEntities.StartMenuCollection[16].Name;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[0].CValString = _fbs.CDamperSetPoints.ServoDampers[0].CAngle;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[1].CValString = _fbs.CControllerCheck.Servo1Pos.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[2].CValString = _fbs.CDamperSetPoints.ServoDampers[1].CAngle;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[3].CValString = _fbs.CControllerCheck.Servo2Pos.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[4].CValString = _fbs.CDamperSetPoints.ServoDampers[2].CAngle;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[5].CValString = _fbs.CControllerCheck.Servo3Pos.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[6].CValString = _fbs.CDamperSetPoints.ServoDampers[3].CAngle;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[7].CValString = _fbs.CControllerCheck.Servo4Pos.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[4].CValString = _fbs.CSensors.OutdoorTemp.Value.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[5].CValString = _fbs.CSensors.SupTemp.Value.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[6].CValString = _fbs.CSensors.RoomTemp.Value.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[7].CValString = _fbs.CSensors.TempH1.Value.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[8].CValString = _fbs.CSensors.TempC1.Value.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[9].CValString = _fbs.CSensors.TempH2.Value.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[10].CValString = _fbs.CSensors.TempC2.Value.Value;
                        //_menusEntities.StartMenuCollection[15].StrSetsCollection[11].CValString = _fbs.CSensors.ReturnTemp.Value.Value;
                        _menusEntities.GenerateInterfaceTable(16);
                    }
                    break;
            }

            if (activePageState != SActivePageState.StartPage)
            {
                LastActivePageState = activePageState;
            }
        }


    }
}
