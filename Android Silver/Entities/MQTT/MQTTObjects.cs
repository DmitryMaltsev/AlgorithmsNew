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
    public class MQTTDevices
    {
        public List<MQTTDevice> devices { get; set; }
    }

    public class ApiResponse
    {
        [JsonPropertyName("result")]
        public string? Result { get; set; }

        [JsonPropertyName("device")]
        public MQTTDevice Device { get; set; }

        public ApiResponse()
        {
            Result = String.Empty;
            Device = new MQTTDevice();
        }
    }

    public class MQTDevice
    {
        [JsonPropertyName("result")]
        public string? Result { get; set; } = String.Empty;
        [JsonPropertyName("device")]
        public MQTTDevice device { get; set; } = new MQTTDevice();
    }

    public class MQTTDevice
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public int Type { get; set; }

        [JsonPropertyName("retain_flag")]
        public bool RetainFlag { get; set; }

        [JsonPropertyName("wait_execute")]
        public bool WaitExecute { get; set; }

        [JsonPropertyName("sensors_float")]
        public List<SensorFloat> SensorsFloat { get; set; } = new();

        [JsonPropertyName("on_off")]
        public List<OnOff> OnOff { get; set; } = new();

        [JsonPropertyName("range")]
        public List<Range> Range { get; set; } = new();

        [JsonPropertyName("mode")]
        public List<Mode> Mode { get; set; } = new();

        public MQTTDevice()
        {
            OnOff = new List<OnOff>();
            Range = new List<Range>();
            SensorsFloat = new List<SensorFloat>();
            Mode = new List<Mode>();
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
        [JsonPropertyName("type")]
        public int Type { get; set; }

        [JsonPropertyName("topic_cmd")]
        public string TopicCmd { get; set; } = string.Empty;

        [JsonPropertyName("topic_state")]
        public string TopicState { get; set; } = string.Empty;

        [JsonPropertyName("max")]
        public double Max { get; set; }

        [JsonPropertyName("min")]
        public double Min { get; set; }

        [JsonPropertyName("precision")]
        public double Precision { get; set; }

        [JsonPropertyName("multiplier")]
        public double Multiplier { get; set; }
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

    public class SensorFloat
    {
        public int type { get; set; }
        public string topic { get; set; }
        public float multiplier { get; set; }
    }

    public class DeviceDetail
    {
        [JsonPropertyName("device_id")]
        public int DeviceId { get; set; }
    }

    public class AResponse
    {
        [JsonPropertyName("result")]
        public string Result { get; set; }

        [JsonPropertyName("detail")]
        public DeviceDetail Detail { get; set; }
    }



    public class NotifyResponce
    {
        [JsonPropertyName("result")]
        public string Result { get; set; }

        [JsonPropertyName("yandex_status_code")]
        public int NotifyStatusCode { get; set; }
    }

}
