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
        internal bool FanAccepted = false;
        internal bool RecupAccepted = false;
        internal bool ConfigAccepted = false;
        internal bool TaSpAccepted = false;
        internal bool TaCalibrateAccepted = false;
        internal bool RecupCurrentAccepted = false;
        internal bool DataSended = false;
        internal bool ModesAccepted = false;
        internal int DefaultSendStep = 0;
        internal bool RecupOvrAccepted = false;
        internal bool RecupOverStarted = false;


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
            RecupOvrAccepted = false;
            RecupOverStarted = false;
        }
    }
}
