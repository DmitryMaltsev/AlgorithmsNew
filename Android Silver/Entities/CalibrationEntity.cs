using Android_Silver.ViewModels;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Android_Silver.Entities
{

    internal class CalibrationEntity
    {
        internal bool DataRecieved = false;
        internal bool FanAccepted = false;
        internal bool RecupAccepted = false;
        internal bool ConfigAccepted = false;
        internal bool TaSpAccepted = false;
        internal bool TaCalibrateAccepted = false;
        internal bool RecupCurrentAccepted = false;
        internal bool DataSended = false;
        internal bool ModesAccepted = false;
        internal int DefaultSendStep = 0;
        internal int TimerCounter = 0;
        internal int TaTimerCounter = 0;
        internal int CalibrateTimerCounter = 0;
        internal float STaDelta = 0;
        internal float ETaDelta = 0;
        internal float TDelta = 0;
        internal int TimerCounterLimit { get; private set; } = 15;
        internal int TaTimerLimit { get; private set; } = 25;
        internal int CalibrateTimerLimit { get; private set; } = 100;
        internal void Reset()
        {
            FanAccepted = false;
            RecupAccepted = false;
            ConfigAccepted = false;
            TaSpAccepted = false;
            TaCalibrateAccepted = false;
            RecupCurrentAccepted = false;
            DataSended = false;
            ModesAccepted = false;
            DefaultSendStep = 0;
            TimerCounter = 0;
            DataRecieved = false;
            TaTimerCounter = 0;
            CalibrateTimerCounter = 0;
            STaDelta = 0;
            ETaDelta = 0;
            TDelta = 0;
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

        internal void ResetTimers()
        {
            TimerCounter = 0;
            TaTimerCounter = 0;
            CalibrateTimerCounter = 0;
        }

    }
}
