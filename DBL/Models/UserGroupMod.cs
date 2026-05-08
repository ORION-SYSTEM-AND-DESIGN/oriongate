namespace OrionGate.DBL.Models
{
    public class UserOrGroupModel
    {
        public int Scope { get; set; }
        public int UserCode { get; set; }
        public int GroupCode { get; set; }
        public int GroupRole { get; set; }
        public string GroupName { get; set; }
        public string Descr { get; set; }
        public string GroupEmail { get; set; }
        public string UserName { get; set; }
        public string FullNames { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
    }
}
