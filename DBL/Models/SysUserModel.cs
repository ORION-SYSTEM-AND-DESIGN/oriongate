using System;

namespace OrionGate.DBL.Models
{
    public class SysUserModel : GenericModel
    {
        public int UserCode { get; set; }
        public int ProfileCode { get; set; }
        public string UserName { get; set; }
        public string FullNames { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime LastLogin { get; set; }
        public int UserStat { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string ProfileName { get; set; }
        public DateTime? PwdChangeDate { get; set; }
        public bool? ChangePwd { get; set; }
        public int? Attempts { get; set; }
    }
}
