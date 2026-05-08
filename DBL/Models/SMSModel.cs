using Newtonsoft.Json;
namespace OrionGate.DBL.Models
{
    public class SendSMSRequest
    {
        [JsonProperty("tsp")]
        public string TimeStamp { get; set; }

        [JsonProperty("typ")]
        public int BatchType { get; set; }

        [JsonProperty("data")]
        public dynamic MessageData { get; set; }
    }

    public class RequestMessageData
    {
        [JsonProperty("recipients")]
        public string[] Recipients { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
