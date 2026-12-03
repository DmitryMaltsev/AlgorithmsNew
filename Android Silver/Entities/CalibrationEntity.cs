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
        internal bool DataSended = false;
        internal int DefaultSendStep = 0;

        internal void Reset()
        {
            FanAccepted = false;
            RecupAccepted = false;
            ConfigAccepted = false;
            DataSended = false;
            DefaultSendStep = 0;
        }
    }
}
