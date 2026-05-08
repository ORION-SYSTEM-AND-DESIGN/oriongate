namespace OrionGateSTPA.Models
{
    public class ReqResult
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public dynamic Data { get; set; }
    }
    public class ApiUser
    {
        public string appId { get; set; }
        public string appKey { get; set; }
    }
}
