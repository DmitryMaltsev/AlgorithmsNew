using Android_Silver.Entities.FBEntities;
using Android_Silver.ViewModels;

using Microsoft.Maui.Layouts;

using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Android_Silver.Entities.Visual.Menus
{
    public class MenusEntities : BindableBase
    {
        public int WriteOffset { get; set; } = 5000;
        public int ETH_COMMON_SETTINGS_ADDR;
        public int ETH_COMMON_SETTINGS_LENGTH;

        public int ETH_DAMPER_SETTINGS_ADDR;
        public int ETH_DAMPER_SETTINGS_LENGTH;

        public int ETH_FAN_SETTINGS_ADDR;
        public int ETH_FAN_SETTINGS_LENGTH;

        public int ETH_WH_SETTINGS_ADDR;
        public int ETH_WH_SETTINGS_LENGTH;

        public int ETH_EH_SETTINGS_ADDR;
        public int ETH_EH_SETTINGS_LENGTH;

        public int ETH_FREON_SETTINGS_ADDR;
        public int ETH_FREON_SETTINGS_LENGTH;

        public int ETH_HUM_SETTINGS_ADDR;
        public int ETH_HUM_SETTINGS_LENGTH;

        public int ETH_RECUP_SETTINGS_ADDR;
        public int ETH_RECUP_SETTINGS_LENGTH;

        public int ETH_SENS_SETTINGS_ADDR;
        public int ETH_SENS_SETTINGS_LENGTH;

        public int ETH_CONFIG_SETTINGS_ADDR;
        public int ETH_CONFIG_SETTINGS_LENGTH;

        public int ETH_THM_SETTINGS_ADDR;
        public int ETH_THM_SETTINGS_LENGTH;

        public int ETH_MBRECUP_SETTINGS_ADDR;
        public int ETH_MBRECUP_SETTINGS_LENGTH;

        public int ETH_SPECMODE_SETTINGS_ADDR;
        public int ETH_SPECMODE_SETTINGS_LENGTH;

        public int ETH_CALIBRATE_THM_ADDR;
        public int ETH_CALIBRATE_THM_LENGTH;

        public int ETH_TCONST_THM_ADDR;
        public int ETH_TCONST_LENGTH;

        public int ETH_RECUP_CURRENTSETTINGS_ADDR;
        public int ETH_RECUP_CURRENTSETTINGS_LENGTH;

        public int ETH_MB2SETTINGS_ADDR;
        public int ETH_MB2SETTINGS_LENGTH;

        public int ETH_CONTROLLER_CHECK_ADDR;
        public int ETH_CONTROLLER_CHECK_LENGTH;

        public int ETH_CONTROLLER_SWITCH_ADDR;

        //Основная таблица 
        public List<MItem> StartMenuCollection { get; set; }

        private ObservableCollection<MItem> _menusCollection;
        public ObservableCollection<MItem> MenusCollection
        {
            get { return _menusCollection; }
            set
            {
                _menusCollection = value;
                OnPropertyChanged(nameof(MenusCollection));
            }
        }

        private ObservableCollection<StrSet> _interfaceStrCollecton;

        public ObservableCollection<StrSet> InterfaceStrCollection
        {
            get { return _interfaceStrCollecton; }
            set
            {
                _interfaceStrCollecton = value;
                OnPropertyChanged($"{nameof(InterfaceStrCollection)}");
            }
        }

        private string _title;
        public string Title
        {
            get { return _title; }
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }


        public void GenerateBaseTable()
        {
            MenusCollection = new ObservableCollection<MItem>();
            foreach (var item in StartMenuCollection)
            {
                if (item.MenuIsVisible)
                    MenusCollection.Add(item);
            }
            //  MenusCollection = collection;

        }

        public void GenerateInterfaceTable(int index)
        {
            InterfaceStrCollection = new ObservableCollection<StrSet>();
            foreach (var item in MenusCollection[index].StrSetsCollection)
            {
                if (item.IsVisible)
                    InterfaceStrCollection.Add(item);
            }
            // InterfaceStrCollection = collection;
        }

        private int PidMaxVal = 10_000;

        private PicturesSet _pictureSet { get; set; }

        FBs _fbEntities;
        public MenusEntities()
        {
            _fbEntities = DIContainer.Resolve<FBs>();
            ETH_COMMON_SETTINGS_ADDR = 300;
            ETH_COMMON_SETTINGS_LENGTH = 35;
            ETH_DAMPER_SETTINGS_ADDR = ETH_COMMON_SETTINGS_ADDR + ETH_COMMON_SETTINGS_LENGTH;
            ETH_DAMPER_SETTINGS_LENGTH = 35;
            ETH_FAN_SETTINGS_ADDR = ETH_DAMPER_SETTINGS_ADDR + ETH_DAMPER_SETTINGS_LENGTH;
            ETH_FAN_SETTINGS_LENGTH = 30;
            ETH_WH_SETTINGS_ADDR = ETH_FAN_SETTINGS_ADDR + ETH_FAN_SETTINGS_LENGTH;
            ETH_WH_SETTINGS_LENGTH = 35;
            ETH_EH_SETTINGS_ADDR = ETH_WH_SETTINGS_ADDR + ETH_WH_SETTINGS_LENGTH;
            ETH_EH_SETTINGS_LENGTH = 20;
            ETH_FREON_SETTINGS_ADDR = ETH_EH_SETTINGS_ADDR + ETH_EH_SETTINGS_LENGTH;
            ETH_FREON_SETTINGS_LENGTH = 25;
            ETH_HUM_SETTINGS_ADDR = ETH_FREON_SETTINGS_ADDR + ETH_FREON_SETTINGS_LENGTH;
            ETH_HUM_SETTINGS_LENGTH = 25;
            ETH_RECUP_SETTINGS_ADDR = ETH_HUM_SETTINGS_ADDR + ETH_HUM_SETTINGS_LENGTH;
            ETH_RECUP_SETTINGS_LENGTH = 30;
            ETH_SENS_SETTINGS_ADDR = ETH_RECUP_SETTINGS_ADDR + ETH_RECUP_SETTINGS_LENGTH;
            ETH_SENS_SETTINGS_LENGTH = 15;
            ETH_CONFIG_SETTINGS_ADDR = ETH_SENS_SETTINGS_ADDR + ETH_SENS_SETTINGS_LENGTH;
            ETH_CONFIG_SETTINGS_LENGTH = 30;
            ETH_THM_SETTINGS_ADDR = ETH_CONFIG_SETTINGS_ADDR + ETH_CONFIG_SETTINGS_LENGTH;
            ETH_THM_SETTINGS_LENGTH = 40;
            ETH_MBRECUP_SETTINGS_ADDR = ETH_THM_SETTINGS_ADDR + ETH_THM_SETTINGS_LENGTH;
            ETH_MBRECUP_SETTINGS_LENGTH = 40;
            ETH_SPECMODE_SETTINGS_ADDR = ETH_MBRECUP_SETTINGS_ADDR + ETH_MBRECUP_SETTINGS_LENGTH;
            ETH_SPECMODE_SETTINGS_LENGTH = 20;
            ETH_CALIBRATE_THM_ADDR = ETH_SPECMODE_SETTINGS_ADDR + ETH_SPECMODE_SETTINGS_LENGTH;
            ETH_CALIBRATE_THM_LENGTH = 82;
            ETH_RECUP_CURRENTSETTINGS_ADDR = ETH_CALIBRATE_THM_ADDR + ETH_CALIBRATE_THM_LENGTH;
            ETH_RECUP_CURRENTSETTINGS_LENGTH = 65;
            ETH_MB2SETTINGS_ADDR = ETH_RECUP_CURRENTSETTINGS_ADDR + ETH_RECUP_CURRENTSETTINGS_LENGTH;
            ETH_MB2SETTINGS_LENGTH = 5;
            ETH_CONTROLLER_CHECK_ADDR = ETH_MB2SETTINGS_ADDR + ETH_MB2SETTINGS_LENGTH;
            ETH_CONTROLLER_CHECK_LENGTH = 68;
            ETH_CONTROLLER_SWITCH_ADDR = ETH_CONTROLLER_CHECK_ADDR;
            InterfaceStrCollection = new ObservableCollection<StrSet>();
            _pictureSet = DIContainer.Resolve<PicturesSet>();
            StartMenuCollection = new List<MItem>();
            #region Пункты меню 
            MItem mItem = new MItem("Конфигурация", isVisible: true, _pictureSet.BaseSettings1ButCollection[0], SActivePageState.ConfigPage, id: 1, startAddress: ETH_CONFIG_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Общие", isVisible: true, _pictureSet.BaseSettings1ButCollection[1], SActivePageState.CommonSettingsPage, id: 2, startAddress: ETH_COMMON_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Жалюзи", isVisible: true, _pictureSet.BaseSettings1ButCollection[2], SActivePageState.DamperSettingsPage, id: 3, startAddress: ETH_DAMPER_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Вентилятор", isVisible: true, _pictureSet.BaseSettings1ButCollection[3], SActivePageState.FanSettingsPage, id: 4, startAddress: ETH_FAN_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Нагреватель водяной", isVisible: true, _pictureSet.BaseSettings1ButCollection[4], SActivePageState.WHSettingsPage, id: 5, startAddress: ETH_WH_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Нагреватель электрический", isVisible: true, _pictureSet.BaseSettings1ButCollection[5], SActivePageState.EHSettingsPage, id: 6, startAddress: ETH_EH_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Охладитель фреоновый", isVisible: true, _pictureSet.BaseSettings1ButCollection[6], SActivePageState.FreonSettingsPage, id: 7, startAddress: ETH_FREON_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Рекуператор", isVisible: true, _pictureSet.BaseSettings1ButCollection[7], SActivePageState.RecupSettingsPage, id: 8, startAddress: ETH_RECUP_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Увлажнитель", isVisible: true, _pictureSet.BaseSettings1ButCollection[8], SActivePageState.HumSettingsPage, id: 9, startAddress: ETH_HUM_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Настройка аналоговых датчиков", isVisible: true, _pictureSet.BaseSettings1ButCollection[9], SActivePageState.SensorsSettingPage, id: 10, startAddress: ETH_SENS_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Настройка термоанемометров", isVisible: true, _pictureSet.BaseSettings1ButCollection[10], SActivePageState.TmhSettingsPage, id: 11, startAddress: ETH_THM_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Настройка Modbus шагового мотора", isVisible: true, _pictureSet.BaseSettings1ButCollection[11], SActivePageState.MBRecupSettingsPage, id: 12, startAddress: ETH_MBRECUP_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Настройки спец режима", isVisible: true, _pictureSet.BaseSettings1ButCollection[12], SActivePageState.SpecModeSettingsPage, id: 13, startAddress: ETH_SPECMODE_SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Калибровка термоанемоетров", isVisible: true, _pictureSet.BaseSettings1ButCollection[13], SActivePageState.ThmCalibratePage, id: 14, startAddress: ETH_CALIBRATE_THM_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Настройка профилей шаг мотора", isVisible: true, _pictureSet.BaseSettings1ButCollection[14], SActivePageState.RecupCurrentPage, id: 15, startAddress: ETH_RECUP_CURRENTSETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Настройка канала мб 2", isVisible: true, _pictureSet.BaseSettings1ButCollection[15], SActivePageState.Mb2SettingsPage, id: 16, startAddress: ETH_MB2SETTINGS_ADDR);
            StartMenuCollection.Add(mItem);
            mItem = new MItem("Проверка работы контроллера", isVisible: true, _pictureSet.BaseSettings1ButCollection[16], SActivePageState.ControllerCheckPage, id: 17, startAddress: ETH_CONTROLLER_CHECK_ADDR);
            StartMenuCollection.Add(mItem);
            #endregion
            #region Конфигурация
            ObservableCollection<StrSet> strSets = new ObservableCollection<StrSet>();
            List<string> pickVals = new List<string>() { "Нет", "Вод нагр 1", "Вод нагр 2(Тест)", "Фр охл 1", "Фр охл 2", "Увл 1", "Увл 2" };
            StrSet sSet = new StrSet(0, 20, "Аналоговый выход ET1", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 20, "Аналоговый выход ET2", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 20, "Дискретный выход OUT1", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 20, "Дискретный выход OUT2", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "Кач-во возд", "Увл 1", "Увл 2" };
            sSet = new StrSet(0, 20, "Аналоговый вход 0-10В AR1", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 20, "Аналоговый вход 0-10В AR2", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 20, "Аналоговый вход 0-10В AR3", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "1 ступень", "2 ступени" };
            sSet = new StrSet(0, 2, "Эл. калорифер в работе", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "Драйвер", "Modbus", "MB1+MB2" };
            sSet = new StrSet(0, 3, "Рекуператор", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "Да" };
            sSet = new StrSet(0, 1, "Наличие вытяжного вентилятора", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "Да" };
            sSet = new StrSet(0, 1, "Наличие предаварийного термостата", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[0].StrSetsCollection = strSets;
            #endregion
            #region Общие
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Канал", "Комната" };
            sSet = new StrSet(_fbEntities.CCommonSetPoints.SPTempAlarm.Min, _fbEntities.CCommonSetPoints.SPTempAlarm.Max, "Уставка аварийной темп, °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CCommonSetPoints.SPTempAlarm.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Регулирование темп. по", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CCommonSetPoints.SPTempMaxCh.Min, _fbEntities.CCommonSetPoints.SPTempMaxCh.Max, "Уставка темп.кан.макс.,°C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CCommonSetPoints.SPTempMaxCh.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CCommonSetPoints.SPTempMinCh.Min, _fbEntities.CCommonSetPoints.SPTempMinCh.Max, "Уставка темп. кан. мин.,°C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CCommonSetPoints.SPTempMinCh.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Задержка аварии по темп, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Авто", "Зима", "Лето" };
            sSet = new StrSet(_fbEntities.CCommonSetPoints.SeasonMode.Min, _fbEntities.CCommonSetPoints.SeasonMode.Max, "Тип регулирования времени года", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: _fbEntities.CCommonSetPoints.SeasonMode.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CCommonSetPoints.SPSeason.Min, _fbEntities.CCommonSetPoints.SPSeason.Max, "Темп. перехода зима/лето, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CCommonSetPoints.SPSeason.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CCommonSetPoints.HystSeason.Min, _fbEntities.CCommonSetPoints.HystSeason.Max, "Гистерезис темп. перехода,°С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CCommonSetPoints.HystSeason.NumChr, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Откл", "Вкл" };
            sSet = new StrSet(0, 1, "Перезапуск по питанию", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Автосброс пожара", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.UFLeds.LEDsI.Min, _fbEntities.UFLeds.LEDsI.Max, "Сила тока УФ-светодиодов, А", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.UFLeds.LEDsI.NumChr, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Неактивен", "Активен" };
            sSet = new StrSet(0, 1, "Демо режим", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CCommonSetPoints.RoomSPPReg.Min, _fbEntities.CCommonSetPoints.RoomSPPReg.Max, "P коэф. комн температуры", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: true, valScale: _fbEntities.CCommonSetPoints.RoomSPPReg.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CCommonSetPoints.RoomSPIReg.Min, _fbEntities.CCommonSetPoints.RoomSPIReg.Max, "I коэф. комн температуры", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: true, valScale: _fbEntities.CCommonSetPoints.RoomSPIReg.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CCommonSetPoints.RoomSPDReg.Min, _fbEntities.CCommonSetPoints.RoomSPDReg.Max, "D коэф. комн температуры", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: true, valScale: _fbEntities.CCommonSetPoints.RoomSPDReg.NumChr, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[1].StrSetsCollection = strSets;
            #endregion
            #region Жалюзи
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Нет", "Да" };
            sSet = new StrSet(0, 65000, "Время открытия, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65000, "Время прогрева", isVisible: false, pickerIsVisible: false, entryIsVisible: false, isEnabled: false, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 60, "Время открытия серво, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 1 начальная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 1 конечная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 2 начальная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 2 конечная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 3 начальная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 3 конечная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 4 начальная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Сервопривод 4 конечная поз", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 1 положение закр градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 1 положение откр градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 2 положение закр градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 2 положение откр градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 3 положение закр градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 3 положение откр градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 4  положение закр градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 90, "Сервопривод 4 положение откр                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   градусов", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[2].StrSetsCollection = strSets;
            #endregion
            #region Вентилятор
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Откл", "Вкл" };
            //sSet = new StrSet(0, 1, "Вентилятор вытяжки", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
            //strStes.Add(sSet);
            sSet = new StrSet(0, 65535, "Номин.расход вент. прит, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Номин.расход вент. вытяжки, м3/ч", isVisible: false, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Нижняя граница запрета, %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Верхняя граница запрета, %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65000, "Задержка контроля давления, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65000, "Задержка контроля аварии вентилятора, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Функция снижения оборотов", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1000, "P коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1000, "I коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1000, "D коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Минимальный % вент", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CFans.EffFanTempSP.Min, _fbEntities.CFans.EffFanTempSP.Max, "Уставка темп регулирования по КПД", isVisible: true, pickerIsVisible: false,
                            entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CFans.EffFanTempSP.NumChr, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[3].StrSetsCollection = strSets;
            #endregion
            #region WHHeater
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Откл", "Вкл" };
            sSet = new StrSet(0, PidMaxVal, "P коэф. регулятора (работа)", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "I коэф. регулятора (работа)", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "D коэф. регулятора (работа)", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "P коэф. регулятора (огран)", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "I коэф. регулятора (огран)", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "D коэф. регулятора (огран)", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Max. темп. обратной воды, °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Min. темп. обратной воды, °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Дежурная темп. обратной воды, °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Авар. темп. обратной воды, °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Пусковая темп. обратной воды, °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CWHSetPoints.SPSeason.Min, _fbEntities.CWHSetPoints.SPSeason.Max, "Зимняя температура для вод нагр, °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65_000, "Время мягкого пуска, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Минимальный % КЗР", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Температура 'зимних процедур'", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Проба насоса летом", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[4].StrSetsCollection = strSets;
            #endregion 
            #region EHHeater
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Откл", "Вкл" };
            sSet = new StrSet(0, 65535, "Мощность нагревателя, Вт", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "P коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "I коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "D коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Время продувки, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 255, "Счетчик ошибок термостата", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[5].StrSetsCollection = strSets;
            #endregion
            #region FreonCooler
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Откл", "Вкл" };
            sSet = new StrSet(0, PidMaxVal, "P коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "I коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "D коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Задержка включения ступени, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Минимальное время работы ступени, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "Гистерезис вкл/выкл фреонового охладителя", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[6].StrSetsCollection = strSets;
            #endregion
            #region Recup
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Откл", "Вкл" };
            sSet = new StrSet(0, PidMaxVal, "P коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "I коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.ReductKoef.Min, _fbEntities.CRecup.ReductKoef.Max, "Коэффициент редукции", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.CRecup.ReductKoef.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.TEffSP.Min, _fbEntities.CRecup.TEffSP.Max, "Граница темп. авар. КПД, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CRecup.TEffSP.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Аварийный КПД, %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Задержка контроля КПД, мин", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Максимальная частота, Гц", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.TempA.Min, _fbEntities.CRecup.TempA.Max, "Температура А, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CRecup.TempA.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.TempB.Min, _fbEntities.CRecup.TempB.Max, "Температура В, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CRecup.TempB.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.TempC.Min, _fbEntities.CRecup.TempC.Max, "Температура C, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CRecup.TempC.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.TempD.Min, _fbEntities.CRecup.TempD.Max, "Температура D, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: _fbEntities.CRecup.TempD.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecInMeasureTrh.Min, _fbEntities.CRecup.RecInMeasureTrh.Max, "Гистерезис режима изм рекуп", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[7].StrSetsCollection = strSets;
            #endregion
            #region Humidity 
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Откл", "Вкл" };
            sSet = new StrSet(0, PidMaxVal, "P коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "I коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "D коэф. регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Задержка включения ступени, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 65535, "Минимальное. время работы ступени, сек", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, PidMaxVal, "Гистерезис вкл/выкл увлажнителя", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[8].StrSetsCollection = strSets;
            #endregion
            #region Sensors
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Нет", "Есть" };
            /*  sSet = new StrSet(0, 2, "Датчик уличной температуры", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
                 strSets.Add(sSet);
                 sSet = new StrSet(0, 2, "Датчик температуры приточного канала", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
                 strSets.Add(sSet);
                 sSet = new StrSet(0, 3, "Датчик температуры вытяжного канала", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
                 strSets.Add(sSet);
                 sSet = new StrSet(0, 2, "Датчик комнатной температуры", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
                 strSets.Add(sSet);
                 sSet = new StrSet(0, 2, "Датчик температуры обратной   воды", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
                 strSets.Add(sSet);
                 sSet = new StrSet(0, 1, "Датчик качества воздуха", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
                 strSets.Add(sSet);
                 sSet = new StrSet(0, 1, "Датчик влажности", isVisible: true, pickerIsVisible: true, entryIsVisible: false, pickVals);
                 strSets.Add(sSet);
               */
            sSet = new StrSet(-100, 100, "Коррекция датчика темп улицы", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, 100, "Коррекция датчика темп приточного канала", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, 100, "Коррекция датчика темп вытяжного канала", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, 100, "Коррекция датчика темп комнаты", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, 100, "Коррекция датчика темп обратной воды", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[9].StrSetsCollection = strSets;
            #endregion
            #region Термоанемометры
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "CAV", "DC" };
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FanControlType.Min, _fbEntities.SupCalibrateThm.FanControlType.Max, "Тип управления CAV/DC",
                isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: _fbEntities.SupCalibrateThm.FanControlType.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, +120, "Температура H1 °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, +120, "Температура C1 °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, +120, "Температура H2 °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(-100, +120, "Температура C2 °C", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.SupDeltaTime.Min, _fbEntities.ThmSps.SupDeltaTime.Max, "Время охл притока", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
             isEnabled: false, valScale: _fbEntities.ThmSps.SupDeltaTime.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.EDeltaTime.Min, _fbEntities.ThmSps.EDeltaTime.Max, "Время охл вытяжки", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: false, valScale: _fbEntities.ThmSps.EDeltaTime.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.SupPTa.Min, _fbEntities.ThmSps.SupPTa.Max, "Мощность Та притока", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: false, valScale: _fbEntities.ThmSps.SupPTa.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.EPTa.Min, _fbEntities.ThmSps.EPTa.Max, "Мощность Та вытяжки", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: false, valScale: _fbEntities.ThmSps.EPTa.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.FailMeasureCount.Min, _fbEntities.ThmSps.FailMeasureCount.Max, "Количество ошибок измерений", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: false, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.ITaReg.Min, _fbEntities.ThmSps.ITaReg.Max, "I коэф.регулятора", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.KPolKoef.Min, _fbEntities.ThmSps.KPolKoef.Max, "Коэф. К грязного фильтра", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.ThmSps.KPolKoef.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.BPolKoef.Min, _fbEntities.ThmSps.BPolKoef.Max, "Коэф. B грязного фильтра", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.ThmSps.BPolKoef.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.KClKoef.Min, _fbEntities.ThmSps.KClKoef.Max, "Коэф. К чистого фильтра", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.ThmSps.KClKoef.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.BClKoef.Min, _fbEntities.ThmSps.BClKoef.Max, "Коэф. B чистого фильтра", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.ThmSps.BClKoef.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.SupKCold.Min, _fbEntities.ThmSps.SupKCold.Max, "Коэф. K холодного Та притока", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
              isEnabled: true, valScale: _fbEntities.ThmSps.SupKCold.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.SupBCold.Min, _fbEntities.ThmSps.SupBCold.Max, "Коэф. B холодного Та притока", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.ThmSps.SupBCold.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.EKCold.Min, _fbEntities.ThmSps.EKCold.Max, "Коэф. K холодного Та вытяжки", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.ThmSps.EKCold.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.EBCold.Min, _fbEntities.ThmSps.EBCold.Max, "Коэф. B холодного Та вытяжки", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
                isEnabled: true, valScale: _fbEntities.ThmSps.EBCold.NumChr, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.ColdDeltaMax.Min, _fbEntities.ThmSps.ColdDeltaMax.Max, "Макс дельта хол датчика для расчета", isVisible: true, pickerIsVisible: false, entryIsVisible: true,
            isEnabled: true, valScale: _fbEntities.ThmSps.ColdDeltaMax.NumChr, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[10].StrSetsCollection = strSets;
            #endregion
            #region Modbus рекуператор
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "SR_OPEN", "SR_Close", "SR_vFoc" };
            sSet = new StrSet(0, 2, "Режим работы", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "Да" };
            sSet = new StrSet(0, 1, "Тест вращения 1", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "Да" };
            sSet = new StrSet(0, 1, "Тест вращения 2", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Пр часовой", "По часовой" };
            sSet = new StrSet(0, 1, "Направление вращения 1", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Пр часовой", "По часовой" };
            sSet = new StrSet(0, 1, "Направление вращения 2", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Нет", "Да" };
            sSet = new StrSet(0, 1, "Притирка ротора", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10_000, "Номинальный ток, ма", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Коэффициент редукции", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Номин. обороты 1, об в мин.", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Номин. обороты 2, об в мин.", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(-70, 70, "Темп для номинала 1, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(-70, 70, "Темп для номинала 2, °С", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 1, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10_000, "Притирочный ток, мА", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Притирочные обороты, об в мин.", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[11].StrSetsCollection = strSets;
            #endregion
            #region Спец режим 
            strSets = new ObservableCollection<StrSet>();
            sSet = new StrSet(0, 100, "Минимальная производительность притока", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Текущая производительность притока", isVisible: false, pickerIsVisible: true, entryIsVisible: false, isEnabled: false, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Максимальная производительность притока", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Минимальная производительность вытяжки", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Текущая производительность вытяжки", isVisible: false, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Максимальная производительность вытяжки", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(15, 40, "Уставка температуры", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Ограничение мощности", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals, false);
            strSets.Add(sSet);
            StartMenuCollection[12].StrSetsCollection = strSets;
            #endregion
            #region Калибровка
            strSets = new ObservableCollection<StrSet>();
            pickVals = new List<string>() { "Нет", "Горячий Ta" };
            sSet = new StrSet(_fbEntities.SupCalibrateThm.CalibrateMode.Min, _fbEntities.SupCalibrateThm.CalibrateMode.Max, "Режим калибровки",
            isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: _fbEntities.SupCalibrateThm.CalibrateMode.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.CalibrateStepsLimits.Min, _fbEntities.SupCalibrateThm.CalibrateStepsLimits.Max,
                "Cтупень калибровки 1,%", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                                                    valScale: _fbEntities.SupCalibrateThm.CalibrateStepsLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.CalibrateStepsLimits.Min, _fbEntities.SupCalibrateThm.CalibrateStepsLimits.Max,
                "Cтупень калибровки 2,%", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                                          valScale: _fbEntities.SupCalibrateThm.CalibrateStepsLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.CalibrateStepsLimits.Min, _fbEntities.SupCalibrateThm.CalibrateStepsLimits.Max,
                "Cтупень калибровки 3,%", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                                        valScale: _fbEntities.SupCalibrateThm.CalibrateStepsLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.CalibrateStepsLimits.Min, _fbEntities.SupCalibrateThm.CalibrateStepsLimits.Max,
                "Cтупень калибровки 4,%", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                                        valScale: _fbEntities.SupCalibrateThm.CalibrateStepsLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.CalibrateStepsLimits.Min, _fbEntities.SupCalibrateThm.CalibrateStepsLimits.Max,
                "Cтупень калибровки 5,%", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                                        valScale: _fbEntities.SupCalibrateThm.CalibrateStepsLimits.NumChr, pickVals);
            strSets.Add(sSet);
            //Калибровочные дельты темп притока
            sSet = new StrSet(_fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t притока 0, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Max,
                 "Дельта t притока 1, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t притока 2, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Max,
                 "Дельта t притока 3, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t притока 4, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t притока 5, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t притока Max, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                    valScale: _fbEntities.SupCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            //Калибровочные расходы притока
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.SupCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход притока 0, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                    valScale: _fbEntities.SupCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.SupCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход притока 1, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.SupCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.SupCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход притока 2, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.SupCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.SupCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход притока 3, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.SupCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.SupCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход притока 4, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.SupCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.SupCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход притока 5, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.SupCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.SupCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.SupCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход притока Max, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.SupCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            //Калибровочные дельты темп вытяжки
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t вытяжки 0, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Max,
                 "Дельта t вытяжки 1, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t вытяжки 2, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Max,
                 "Дельта t вытяжки 3, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t вытяжки 4, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t вытяжки 5, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                                valScale: _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.Max,
                "Дельта t вытяжки Max, c", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                    valScale: _fbEntities.ExhaustCalibrateThm.DeltaHCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            //Калибровочные расходы вытяжки
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход вытяжки 0, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                                    valScale: _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход вытяжки 1, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход вытяжки 2, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход вытяжки 3, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход вытяжки 4, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход вытяжки 5, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Min, _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.Max,
                "Калиб. расход вытяжки Max, м3/ч", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                        valScale: _fbEntities.ExhaustCalibrateThm.FlowCalibratesLimits.NumChr, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[13].StrSetsCollection = strSets;
            #endregion
            #region Профили шагового мотора
            strSets = new ObservableCollection<StrSet>();
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[0].I_Start.Min, _fbEntities.CRecup.RecProfiles[0].I_Start.Max,
            "Сила тока запуска профиль 0", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[0].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[0].I_Cont.Min, _fbEntities.CRecup.RecProfiles[0].I_Cont.Max,
            "Сила тока работы профиль 0", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[0].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[0].Kp.Min, _fbEntities.CRecup.RecProfiles[0].Kp.Max,
            "P коэф профиль 0", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[0].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[0].Ki.Min, _fbEntities.CRecup.RecProfiles[0].Ki.Max,
            "I коэф профиль 0", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[0].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[1].I_Start.Min, _fbEntities.CRecup.RecProfiles[1].I_Start.Max,
            "Сила тока запуска профиль 1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
             valScale: _fbEntities.CRecup.RecProfiles[1].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[1].I_Cont.Min, _fbEntities.CRecup.RecProfiles[1].I_Cont.Max,
            "Сила тока работы профиль 1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[1].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[1].Kp.Min, _fbEntities.CRecup.RecProfiles[1].Kp.Max,
            "P коэф профиль 1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[1].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[1].Ki.Min, _fbEntities.CRecup.RecProfiles[1].Ki.Max,
            "I коэф профиль 1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[1].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[2].I_Start.Min, _fbEntities.CRecup.RecProfiles[2].I_Start.Max,
            "Сила тока запуска профиль 2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CRecup.RecProfiles[2].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[2].I_Cont.Min, _fbEntities.CRecup.RecProfiles[2].I_Cont.Max,
            "Сила тока работы профиль 2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[2].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[2].Kp.Min, _fbEntities.CRecup.RecProfiles[2].Kp.Max,
            "P коэф профиль 2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[2].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[2].Ki.Min, _fbEntities.CRecup.RecProfiles[2].Ki.Max,
            "I коэф профиль 2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[2].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[3].I_Start.Min, _fbEntities.CRecup.RecProfiles[3].I_Start.Max,
            "Сила тока запуска профиль 3", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CRecup.RecProfiles[3].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[3].I_Cont.Min, _fbEntities.CRecup.RecProfiles[3].I_Cont.Max,
            "Сила тока работы профиль 3", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[3].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[3].Kp.Min, _fbEntities.CRecup.RecProfiles[3].Kp.Max,
            "P коэф профиль 3", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[3].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[3].Ki.Min, _fbEntities.CRecup.RecProfiles[3].Ki.Max,
            "I коэф профиль 3", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[3].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[4].I_Start.Min, _fbEntities.CRecup.RecProfiles[4].I_Start.Max,
            "Сила тока запуска профиль 4", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CRecup.RecProfiles[4].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[4].I_Cont.Min, _fbEntities.CRecup.RecProfiles[4].I_Cont.Max,
            "Сила тока работы профиль 4", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[4].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[4].Kp.Min, _fbEntities.CRecup.RecProfiles[4].Kp.Max,
            "P коэф профиль 4", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[4].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[4].Ki.Min, _fbEntities.CRecup.RecProfiles[4].Ki.Max,
            "I коэф профиль 4", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[4].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[5].I_Start.Min, _fbEntities.CRecup.RecProfiles[5].I_Start.Max,
            "Сила тока запуска профиль 5", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CRecup.RecProfiles[5].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[5].I_Cont.Min, _fbEntities.CRecup.RecProfiles[5].I_Cont.Max,
            "Сила тока работы профиль 5", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[5].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[5].Kp.Min, _fbEntities.CRecup.RecProfiles[5].Kp.Max,
            "P коэф профиль 5", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[5].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[5].Ki.Min, _fbEntities.CRecup.RecProfiles[5].Ki.Max,
            "I коэф профиль 5", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[5].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[6].I_Start.Min, _fbEntities.CRecup.RecProfiles[6].I_Start.Max,
            "Сила тока запуска профиль 6", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CRecup.RecProfiles[6].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[6].I_Cont.Min, _fbEntities.CRecup.RecProfiles[6].I_Cont.Max,
            "Сила тока работы профиль 6", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[6].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[6].Kp.Min, _fbEntities.CRecup.RecProfiles[6].Kp.Max,
            "P коэф профиль 6", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[6].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[6].Ki.Min, _fbEntities.CRecup.RecProfiles[6].Ki.Max,
            "I коэф профиль 6", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[6].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[7].I_Start.Min, _fbEntities.CRecup.RecProfiles[7].I_Start.Max,
            "Сила тока запуска профиль 7", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CRecup.RecProfiles[7].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[7].I_Cont.Min, _fbEntities.CRecup.RecProfiles[7].I_Cont.Max,
            "Сила тока работы профиль 7", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[7].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[7].Kp.Min, _fbEntities.CRecup.RecProfiles[7].Kp.Max,
            "P коэф профиль 7", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[7].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[7].Ki.Min, _fbEntities.CRecup.RecProfiles[7].Ki.Max,
            "I коэф профиль 7", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[7].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[8].I_Start.Min, _fbEntities.CRecup.RecProfiles[8].I_Start.Max,
            "Сила тока запуска профиль 8", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CRecup.RecProfiles[8].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[8].I_Cont.Min, _fbEntities.CRecup.RecProfiles[8].I_Cont.Max,
            "Сила тока работы профиль 8", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[8].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[8].Kp.Min, _fbEntities.CRecup.RecProfiles[8].Kp.Max,
            "P коэф профиль 8", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[8].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[8].Ki.Min, _fbEntities.CRecup.RecProfiles[8].Ki.Max,
            "I коэф профиль 8", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[8].Ki.NumChr, pickVals);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[9].I_Start.Min, _fbEntities.CRecup.RecProfiles[9].I_Start.Max,
               "Сила тока запуска профиль 9", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
             valScale: _fbEntities.CRecup.RecProfiles[9].I_Start.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[9].I_Cont.Min, _fbEntities.CRecup.RecProfiles[9].I_Cont.Max,
            "Сила тока работы профиль 9", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CRecup.RecProfiles[9].I_Cont.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[9].Kp.Min, _fbEntities.CRecup.RecProfiles[9].Kp.Max,
            "P коэф профиль 9", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[9].Kp.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CRecup.RecProfiles[9].Ki.Min, _fbEntities.CRecup.RecProfiles[9].Ki.Max,
            "I коэф профиль 9", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                valScale: _fbEntities.CRecup.RecProfiles[9].Ki.NumChr, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[14].StrSetsCollection = strSets;
            #endregion
            #region Настройка канала модбас 2
            strSets = new ObservableCollection<StrSet>();
            sSet = new StrSet(0, 255,
                 "Модбас адрес", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "9600", "19200", "38400", "57600", "115200" };
            sSet = new StrSet(0, 4,
                 "Скорость", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "Четный", "Нечетный", "Нет четности" };
            sSet = new StrSet(0, 2,
                "Четность", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            pickVals = new List<string>() { "1", "2" };
            sSet = new StrSet(0, 1,
                "Стоп бит", isVisible: true, pickerIsVisible: true, entryIsVisible: false, isEnabled: true, valScale: 0, pickVals);
            strSets.Add(sSet);
            StartMenuCollection[15].StrSetsCollection = strSets;
            #endregion
            #region Проверка контроллера
            strSets = new ObservableCollection<StrSet>();
            sSet = new StrSet(0, 100, "Угол серво 1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
             valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Поз серво 1 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
             valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 4, switchIndex: 0);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Угол серво 2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
             valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Поз серво 2 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 6, switchIndex: 1);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Угол серво 3", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Поз серво 3 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 8, switchIndex: 2);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Угол серво 4", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Поз серво 4 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 10, switchIndex: 3);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Привод 220в 1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Привод 220в 1 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 12, switchIndex: 4);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Привод 220в 2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Привод 220в 2 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 14, switchIndex: 5);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CSensors.OutdoorTemp.Value.Min, _fbEntities.CSensors.OutdoorTemp.Value.Max,
            "Темп. улицы", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: _fbEntities.CSensors.OutdoorTemp.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.OutdoorTemp.Value.Min, _fbEntities.CSensors.OutdoorTemp.Value.Max,
           "Темп. улицы овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
                 valScale: _fbEntities.CSensors.OutdoorTemp.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 16, switchIndex: 6);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CSensors.SupTemp.Value.Min, _fbEntities.CSensors.SupTemp.Value.Max,
            "Темп. канала", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: _fbEntities.CSensors.SupTemp.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.SupTemp.Value.Min, _fbEntities.CSensors.SupTemp.Value.Max,
           "Темп. канала овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
               valScale: _fbEntities.CSensors.SupTemp.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 18, switchIndex: 7);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CSensors.RoomTemp.Value.Min, _fbEntities.CSensors.RoomTemp.Value.Max,
            "Темп. комнаты", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: _fbEntities.CSensors.RoomTemp.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.RoomTemp.Value.Min, _fbEntities.CSensors.RoomTemp.Value.Max,
           "Темп. комнаты овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CSensors.RoomTemp.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 20, switchIndex: 8);
            strSets.Add(sSet);

            sSet = new StrSet(_fbEntities.CSensors.TempH1.Value.Min, _fbEntities.CSensors.TempH1.Value.Max,
            "Темп. гор датч прит", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false, valScale: _fbEntities.CSensors.TempH1.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.TempH1.Value.Min, _fbEntities.CSensors.TempH1.Value.Max,
           "Темп. гор датч прит овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CSensors.TempH1.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 22, switchIndex: 9);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.SupPTa.Min, _fbEntities.ThmSps.SupPTa.Max, "Мощн Та прит %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
           valScale: _fbEntities.ThmSps.SupPTa.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.SupPTa.Min, _fbEntities.ThmSps.SupPTa.Max, "Мощн Та прит % овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
             valScale: _fbEntities.ThmSps.SupPTa.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 24, switchIndex: 10);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.TempC1.Value.Min, _fbEntities.CSensors.TempC1.Value.Max,
            "Темп. хол датч прит", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: _fbEntities.CSensors.TempC1.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.TempC1.Value.Min, _fbEntities.CSensors.TempC1.Value.Max,
           "Темп. хол датч прит овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
          valScale: _fbEntities.CSensors.TempC1.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 26, switchIndex: 11);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.TempH2.Value.Min, _fbEntities.CSensors.TempH2.Value.Max,
            "Темп. гор датч выт", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: _fbEntities.CSensors.TempH2.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.TempH2.Value.Min, _fbEntities.CSensors.TempH2.Value.Max,
           "Темп. гор датч выт овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CSensors.TempH2.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 28, switchIndex: 12);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.EPTa.Min, _fbEntities.ThmSps.EPTa.Max, "Мощн Та выт %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: _fbEntities.ThmSps.EPTa.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.ThmSps.EPTa.Min, _fbEntities.ThmSps.EPTa.Max, "Мощн Та выт % овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.ThmSps.EPTa.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 30, switchIndex: 13);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.TempC2.Value.Min, _fbEntities.CSensors.TempC2.Value.Max,
            "Темп. хол датч выт", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: _fbEntities.CSensors.TempC2.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.TempC2.Value.Min, _fbEntities.CSensors.TempC2.Value.Max,
           "Темп. хол датч выт овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
           valScale: _fbEntities.CSensors.TempC2.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 32, switchIndex: 14);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.ReturnTemp.Value.Min, _fbEntities.CSensors.ReturnTemp.Value.Max,
            "Темп. обр. воды", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: _fbEntities.CSensors.ReturnTemp.Value.NumChr, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(_fbEntities.CSensors.ReturnTemp.Value.Min, _fbEntities.CSensors.ReturnTemp.Value.Max,
            "Темп. обр. воды овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: _fbEntities.CSensors.ReturnTemp.Value.NumChr, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 34, switchIndex: 15);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Вент прит %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Вент прит % овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 36, switchIndex: 16);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Вент выт %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Вент выт % овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 38, switchIndex: 17);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Рекуператор %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Рекуператор % овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 40, switchIndex: 18);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Эл нагреватель %", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 100, "Эл нагреватель % овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 42, switchIndex: 19);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DI 1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DI 1 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
             valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 44, switchIndex: 20);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DI 2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DI 2 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 46, switchIndex: 21);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DI термореле", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DI термореле овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 48, switchIndex: 22);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DOut1", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DOut1 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 50, switchIndex: 23);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DOut2", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "DOut2 овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 52, switchIndex: 24);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI1,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI1 овр,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 1, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 54, switchIndex: 25);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI2,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI2 овр,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 1, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 56, switchIndex: 26);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI3,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI3 овр,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 1, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 58, switchIndex: 27);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI4,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AI4 овр,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 1, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 60, switchIndex: 28);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AOut1,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AOut1 овр,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 1, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 62, switchIndex: 29);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AOut2,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 1, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 10, "AOut2 овр,В", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 1, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 64, switchIndex: 30);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "УФ лампа в работе", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: false,
            valScale: 0, pickVals);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "УФ лампа в работе овр", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: true, startAddress: ETH_CONTROLLER_CHECK_ADDR + 66, switchIndex: 31);
            strSets.Add(sSet);
            sSet = new StrSet(0, 1, "Сброс EEprom и перезагрузка", isVisible: true, pickerIsVisible: false, entryIsVisible: true, isEnabled: true,
            valScale: 0, pickVals, switchIsActive: false, startAddress: ETH_CONTROLLER_CHECK_ADDR + 67);
            strSets.Add(sSet);
            StartMenuCollection[16].StrSetsCollection = strSets;

            #endregion
        }
    }
}
