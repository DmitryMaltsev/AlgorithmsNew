using Android_Silver.Entities.Modes;

using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Android_Silver.Entities.MQTT
{
    public class Roots
    {
        public List<MQTTDevice> devices { get; set; }
    }

    public class MQTTDevice
    {
        public int id { get; set; }
        public string name { get; set; }
        public int type { get; set; }
        public bool retain_flag { get; set; }
        public bool wait_execute { get; set; }
        public string room { get; set; } = string.Empty;
        public List<SensorsFloat> sensors_float { get; set; } = new();
        public List<OnOff> on_off { get; set; } = new();
        public List<Range> range { get; set; } = new();
        public List<Mode> mode { get; set; } = new();

        public MQTTDevice()
        {
            on_off = new List<OnOff>();
            range = new List<Range>();
            sensors_float = new List<SensorsFloat>();
            mode = new List<Mode>();
        }
    }

    public class MyData
    {
        public string server { get; set; }
        public int port { get; set; }
        public int port_tls { get; set; }
        public int websocket { get; set; }
        public string user { get; set; }
        public string password { get; set; }
    }

    public class OnOff
    {
        public string topic_cmd { get; set; }

        public string topic_state { get; set; }
        public string cmd_on { get; set; }
        public string cmd_off { get; set; }
    }

    public class Range
    {
        public int type { get; set; }
        public string topic_cmd { get; set; }
        public string topic_state { get; set; }
        public int max { get; set; }
        public int min { get; set; }
        public int precision { get; set; }
        public int multiplier { get; set; }
    }

    public class Mode
    {
        // public string name { get; set; } 
        public int type { get; set; } = 10;
        public string topic_cmd { get; set; }
        public string topic_state { get; set; }

        public string options { get; set; }
        //  public List<string> options2 { get; set; }

    }

    public class SensorsFloat
    {
        public int type { get; set; }
        public string topic { get; set; }
        public float multiplier { get; set; }
    }



}
