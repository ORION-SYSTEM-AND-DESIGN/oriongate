namespace OrionGate.DBL.Models
{
    public class ApiTokenResult
    {
        public bool Successful { get; set; }
        public string Message { get; set; }
        public string AuthToken { get; set; }
        public string Expiry { get; set; }
        public string ErrorCode { get; set; }
    }
}
