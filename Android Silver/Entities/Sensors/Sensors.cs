using Android_Silver.Entities.ValuesEntities;
using Android_Silver.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.Entities.Srs
{
    public class Sensors:BindableBase
    {
        private TempSenor _outdoorTemp;

        public TempSenor OutdoorTemp
        {
            get { return _outdoorTemp; }
            set {
                _outdoorTemp = value;
                OnPropertyChanged(nameof(OutdoorTemp));
            }
        }

        private TempSenor _supTemp;

        public TempSenor SupTemp
        {
            get { return _supTemp; }
            set { 
                _supTemp = value;
                OnPropertyChanged(nameof(SupTemp));
            }
        }

        private TempSenor _exhaustTemp;

        public TempSenor ExhaustTemp
        {
            get { return _exhaustTemp; }
            set {
                _exhaustTemp = value;
                OnPropertyChanged(nameof(ExhaustTemp));
            }
        }

        private TempSenor _roomTemp;

        public TempSenor RoomTemp
        {
            get { return _roomTemp; }
            set { _roomTemp = value;
                OnPropertyChanged(nameof(RoomTemp));
            }
        }

        private TempSenor _returnTemp;

        public TempSenor ReturnTemp
        {
            get { return _returnTemp; }
            set { 
                _returnTemp = value;
                OnPropertyChanged(nameof(ReturnTemp));
            }
        }

        private ushort _airQualityPerc;
        Sensor HumiditySensor { get; set; }
        private ushort _airQualitySensor;

        public ushort AirQualitySensor
        {
            get { return _airQualitySensor; }
            set { 
                _airQualitySensor = value;
                OnPropertyChanged(nameof(AirQualitySensor));
            }
        }

        private TempSenor _tempH1;

        public TempSenor TempH1
        {
            get { return _tempH1; }
            set {
                _tempH1 = value;
                OnPropertyChanged(nameof(TempH1));
            }
        }

        private TempSenor _tempC1;

        public TempSenor TempC1
        {
            get { return _tempC1; }
            set {
                _tempC1 = value;
                OnPropertyChanged(nameof(TempC1));
            }
        }
        private TempSenor _tempH2;
        public TempSenor TempH2
        {
            get { return _tempH2; }
            set
            {
                _tempH2 = value;
                OnPropertyChanged(nameof(TempH2));
            }
        }

        private TempSenor _tempC2;

        public TempSenor TempC2
        {
            get { return _tempC2; }
            set
            {
                _tempC2 = value;
                OnPropertyChanged(nameof(TempC2));
            }
        }


        public Sensors()
        {
            OutdoorTemp = new TempSenor(-150,150,1);
            SupTemp = new TempSenor(-150,150,1);  
            ExhaustTemp = new TempSenor(-150, 150, 1);
            RoomTemp = new TempSenor(-150, 150, 1);
            ReturnTemp = new TempSenor(-150, 150, 1);
            HumiditySensor = new Sensor(0,100,1);   

            TempH1 = new TempSenor(-100, 120, 1);
            TempC1 = new TempSenor(-100, 120, 1);
            TempH2 = new TempSenor(-100, 120, 1);
            TempC2 = new TempSenor(-100, 120, 1);
        }

    }
}
