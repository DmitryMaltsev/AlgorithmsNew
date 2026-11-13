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
        public Roots Roots { get; set; }
        public MQTTDevice Root { get; set; }
        public MQTTEntity()
        {
            Root = new MQTTDevice();
            States = MQTTStates.GetServerInfo;
        }
        public void CreateExample()
        {
            Root.name = "Вентиляция";
            Root.type = 29;
            Root.room = "";
            Root.on_off = new List<OnOff>();
            Root.on_off.Add(new OnOff() { cmd_on = "1", cmd_off = "0", topic_cmd = "Vent/Switch/Write", topic_state = "Vent/Switch/Read" });
            Root.range = new List<Range>();
            Root.range.Add(new Range() { type = 4, topic_cmd = "Vent/TempSP/Write", topic_state = "Vent/TempSP/Read", max = 25, min = 17, precision = 1, multiplier = 1 });
            Root.sensors_float = new List<SensorsFloat>();
            Root.sensors_float.Add(new SensorsFloat() { multiplier = 0.1f, type = 0, topic = "SupplyTemp" });
            Root.mode = new List<Mode>();
            Mode mode1 = new Mode();
            mode1.options = "min=1,normal=2,max=3,multicooker=4,eco=5";
            mode1.topic_cmd = "Vent/Mode1/Write";
            mode1.topic_state = "Vent/Mode1/Read";
            Root.mode.Add(mode1);
        }

        public bool CompareToDevice(MQTTDevice device)
        {
            if (device.type != Root.type)
                return false;
            if (device.on_off.Count != Root.on_off.Count)
                return false;
            for (int i = 0; i < device.on_off.Count; i++)
            {
                if (device.on_off[i].cmd_on != Root.on_off[i].cmd_on)
                    return false;
                if (device.on_off[i].cmd_off != Root.on_off[i].cmd_off)
                    return false;
                if (device.on_off[i].topic_cmd != Root.on_off[i].topic_cmd)
                    return false;
                if (device.on_off[i].topic_state != Root.on_off[i].topic_state)
                    return false;
            }
            for (int i = 0; i < device.range.Count; i++)
            {
                if (device.range[i].type != Root.range[i].type)
                    return false;
                if (device.range[i].topic_cmd != Root.range[i].topic_cmd)
                    return false;
                if (device.range[i].topic_state != Root.range[i].topic_state)
                    return false;
                if (device.range[i].max != Root.range[i].max)
                    return false;
                if (device.range[i].min != Root.range[i].min)
                    return false;
                if (device.range[i].precision != Root.range[i].precision)
                    return false;
                if (device.range[i].multiplier != Root.range[i].multiplier)
                    return false;
            }
            if (device.mode.Count != Root.mode.Count)
                return false;
            for (int i = 0; i < device.mode.Count; i++)
            {
                if (device.mode[i].type != device.mode[i].type)
                    return false;
                if (device.mode[i].topic_cmd != device.mode[i].topic_cmd)
                    return false;
                if (device.mode[i].topic_state != device.mode[i].topic_state)
                    return false;
                if (device.mode[i].options != device.mode[i].options)
                    return false;
            }
                return true;
        }
    }
}
