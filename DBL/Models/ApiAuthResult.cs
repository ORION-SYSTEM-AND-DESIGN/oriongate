namespace OrionGate.DBL.Models
{
    public class ApiAuthResult
    {
        public bool Successful { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public int AppCode { get; set; }
        public int ServiceCode { get; set; }
        public int TokenCode { get; set; }
        public bool CallLog { get; set; }
    }
}
