using Android_Silver.ViewModels;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Android_Silver.Entities.MQTT
{
    public enum MQTTStates
    {
        GetServerInfo,
        SetControllerInit,
        SetServerInfo,
        GetDevicesID,
        GetDevicesinfo,
        SetNewDevice,
        UpdateDevice,
        NotifyDevice,
        Colmpleted
    };

    public class MQTTEntity : BindableBase
    {
        public MQTTStates States { get; set; }
        public int DeviceID { get; set; }
        public int Tag { get; set; }

        public int MQTTInited;
        public string server { get; set; }
        public int port { get; set; }
        public byte CRC { get; set; }
        private string _token { get; set; } = "gTKZKsSHJeTdbmEWOpNEF4Ntk81YJf4Hhtv2LaYUBxkTcocCzEWM4MQc";
        public string Token
        {
            get { return _token; }
            set
            {
                _token = value;
                OnPropertyChanged(nameof(Token));
            }
        }

        public string user { get; set; }
        public string password { get; set; }
        public MQTTDevices CMQTTDevices { get; set; }
        public MQTTDevice CMQTTDevice { get; set; }

        public MQTTEntity()
        {
            CMQTTDevice = new MQTTDevice();
            States = MQTTStates.GetServerInfo;
        }
        public void CreateExample()
        {
            CMQTTDevice.Name = "Вентиляция";
            CMQTTDevice.Type = 29;
            // CMQTTDevice.Room = "";
            CMQTTDevice.OnOff = new List<OnOff>();
            CMQTTDevice.OnOff.Add(new OnOff() { cmd_on = "1", cmd_off = "0", topic_cmd = "Vent/Switch/Write", topic_state = "Vent/Switch/Read" });
            CMQTTDevice.Range = new List<Range>();
            CMQTTDevice.Range.Add(new Range()
            {
                Type = 4,
                TopicCmd = "Vent/TempSP/Write",
                TopicState = "Vent/TempSP/Read",
                Max = 25,
                Min = 17,
                Precision = 1,
                Multiplier = 1
            });
            CMQTTDevice.SensorsFloat = new List<SensorFloat>();
            CMQTTDevice.SensorsFloat.Add(new SensorFloat() { multiplier = 0.1f, type = 0, topic = "SupplyTemp" });
            CMQTTDevice.Mode = new List<Mode>();
            Mode mode1 = new Mode();
            mode1.options = "min=1,normal=2,max=3,multicooker=4,eco=5";
            mode1.topic_cmd = "Vent/Mode1/Write";
            mode1.topic_state = "Vent/Mode1/Read";
            CMQTTDevice.RetainFlag = false;
            CMQTTDevice.Mode.Add(mode1);
        }

        public bool CompareToDevice(MQTTDevice device)
        {
            if (device.Type != CMQTTDevice.Type)
                return false;
            if (device.OnOff.Count != CMQTTDevice.OnOff.Count)
                return false;
            for (int i = 0; i < device.OnOff.Count; i++)
            {
                if (device.OnOff[i].cmd_on != CMQTTDevice.OnOff[i].cmd_on)
                    return false;
                if (device.OnOff[i].cmd_off != CMQTTDevice.OnOff[i].cmd_off)
                    return false;
                if (device.OnOff[i].topic_cmd != CMQTTDevice.OnOff[i].topic_cmd)
                    return false;
                if (device.OnOff[i].topic_state != CMQTTDevice.OnOff[i].topic_state)
                    return false;
            }
            for (int i = 0; i < device.Range.Count; i++)
            {
                if (device.Range[i].Type != CMQTTDevice.Range[i].Type)
                    return false;
                if (device.Range[i].TopicCmd != CMQTTDevice.Range[i].TopicCmd)
                    return false;
                if (device.Range[i].TopicState != CMQTTDevice.Range[i].TopicState)
                    return false;
                if (device.Range[i].Max != CMQTTDevice.Range[i].Max)
                    return false;
                if (device.Range[i].Min != CMQTTDevice.Range[i].Min)
                    return false;
                if (device.Range[i].Precision != CMQTTDevice.Range[i].Precision)
                    return false;
                if (device.Range[i].Multiplier != CMQTTDevice.Range[i].Multiplier)
                    return false;
            }
            if (device.Mode.Count != CMQTTDevice.Mode.Count)
                return false;
            for (int i = 0; i < device.Mode.Count; i++)
            {
                if (device.Mode[i].type != CMQTTDevice.Mode[i].type)
                    return false;
                if (device.Mode[i].topic_cmd != CMQTTDevice.Mode[i].topic_cmd)
                    return false;
                if (device.Mode[i].topic_state != CMQTTDevice.Mode[i].topic_state)
                    return false;
                if (device.Mode[i].options != CMQTTDevice.Mode[i].options)
                    return false;
            }
            if (device.SensorsFloat.Count != CMQTTDevice.SensorsFloat.Count)
                return false;
            for (int i = 0; i < device.SensorsFloat.Count; i++)
            {
                if (device.SensorsFloat[i].type != CMQTTDevice.SensorsFloat[i].type)
                    return false;
                if (device.SensorsFloat[i].topic != CMQTTDevice.SensorsFloat[i].topic)
                    return false;
                if (device.SensorsFloat[i].multiplier != CMQTTDevice.SensorsFloat[i].multiplier)
                    return false;
            }
            if(device.RetainFlag!=CMQTTDevice.RetainFlag)
                return false;

            return true;
        }
    }
}
