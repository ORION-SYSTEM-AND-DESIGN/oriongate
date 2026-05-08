using Newtonsoft.Json;

namespace OrionGateBO.Models
{
    public class ReqResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public dynamic Data { get; set; }
    }
    public class ResultModel
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("success")]
        public bool Successfull { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }

        [JsonProperty("data1")]
        public string Data1 { get; set; }
    }
}
