using System;

namespace OrionGate.DBL.Models
{
    public class OTCQuery
    {
        public string query { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string MakerId { get; set; }

    }

    public class OTCAccountLookUp
    {
        public string txnid { get; set; }
        public string acctid { get; set; }

    }

    public class OTCAccountLookUpView : APIBaseEntity
    {
        public int Id { get; set; }
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string ReqTpId { get; set; }
        public string AcctId { get; set; }
        public string MobNb { get; set; }
        public string RMsgId { get; set; }
        public string RStatId { get; set; }
        public string RStatDesc { get; set; }
        public string data1 { get; set; }
        public string data2 { get; set; }
        public string data3 { get; set; }

    }

}
