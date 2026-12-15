using Android_Silver.ViewModels;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.Entities
{

    public class CalibrationEntity : BindableBase
    {
        internal bool DataRecieved = false;
        internal bool DataSended = false;
        internal bool Ta1Checked = false;
        internal bool Ta2Checked = false;
        internal bool RecupChecked = false;
        internal bool SFanChecked = false;
        internal bool EFanChecked = false;
        internal bool CalibrateChecked = false;


        #region Rising Property
        private bool _ehStep1Checked=false;
        public bool EHStep1Checked
        {
            get { return _ehStep1Checked; }
            set
            {
                _ehStep1Checked = value;
                OnPropertyChanged(nameof(EHStep1Checked));
            }
        }
        private bool _ehStep1Enabled=false;

        public bool EHStep1Enabled
        {
            get { return _ehStep1Enabled; }
            set
            {
                _ehStep1Enabled = value;
                OnPropertyChanged(nameof(EHStep1Enabled));
            }
        }

        private bool _ehStep2Checked = false;
        public bool EHStep2Checked
        {
            get { return _ehStep2Checked; }
            set
            {
                _ehStep2Checked = value;
                OnPropertyChanged(nameof(EHStep2Checked));
            }
        }

        private bool _ehStep2Enabled = false;

        public bool EHStep2Enabled
        {
            get { return _ehStep2Enabled; }
            set
            {
                _ehStep2Enabled = value;
                OnPropertyChanged(nameof(EHStep2Enabled));
            }
        }


        private bool _thermostat90Checked;
        public bool Thermostat90Checked
        {
            get { return _thermostat90Checked; }
            set
            {
                _thermostat90Checked = value;
                OnPropertyChanged(nameof(Thermostat90Checked));
            }
        }

        private bool _thermostat90Enabled;

        public bool Thermostat90Enabled
        {
            get { return _thermostat90Enabled; }
            set
            {
                _thermostat90Enabled = value;
                OnPropertyChanged(nameof(Thermostat90Enabled));
            }
        }


        private bool _thermostat150Checked;
        public bool Thermostat150Checked
        {
            get { return _thermostat150Checked; }
            set
            {
                _thermostat150Checked = value;
                OnPropertyChanged(nameof(Thermostat150Checked));
            }
        }

        private bool _thermostat150Enabled;

        public bool Thermostat150Enabled
        {
            get { return _thermostat150Enabled; }
            set
            {
                _thermostat150Enabled = value;
                OnPropertyChanged(nameof(Thermostat150Enabled));
            }
        }

        #endregion


        internal int DefaultSendStep = 0;
        internal int TimerCounter = 0;
        internal int TaTimerCounter = 0;
        internal int CalibrateTimerCounter = 0;
        internal int SupFanCounter = 0;
        internal float STaDelta = 0;
        internal float ETaDelta = 0;
        internal float TDelta = 0;


        internal int TimerCounterLimit { get; private set; } = 15;
        internal int TaTimerLimit { get; private set; } = 25;
        internal int CalibrateTimerLimit { get; private set; } = 100;
        internal int SupFanCounterLimit { get; private set; } = 15;
        internal void Reset()
        {
            DataSended = false;
            DefaultSendStep = 0;
            TimerCounter = 0;
            DataRecieved = false;
            TaTimerCounter = 0;
            CalibrateTimerCounter = 0;
            SupFanCounter = 0;
            STaDelta = 0;
            ETaDelta = 0;
            TDelta = 0;
        }

        internal void ResetIsChecked()
        {
            Ta1Checked = false;
            Ta2Checked = false;
            RecupChecked = false;
            SFanChecked = false;
            EFanChecked = false;
            CalibrateChecked = false;
            EHStep1Checked = false;
            EHStep2Checked = false;
            Thermostat90Checked = false;
            Thermostat150Checked = false;
        }

        internal bool TimerInLimits()
        {
            if (TimerCounter >= TimerCounterLimit)
                return false;
            return true;
        }

        internal bool TaTimerInLimits()
        {
            if (TimerCounter >= TaTimerLimit)
                return false;
            return true;
        }

        internal bool CalibrateTimerInLimits()
        {
            if (CalibrateTimerCounter >= CalibrateTimerLimit)
                return false;
            return true;
        }

        internal bool SupFanCounterInLimits()
        {
            {
                if (SupFanCounter >= SupFanCounterLimit)
                    return false;
                return true;
            }
        }

        internal void ResetTimers()
        {
            TimerCounter = 0;
            TaTimerCounter = 0;
            CalibrateTimerCounter = 0;
        }

    }
}
