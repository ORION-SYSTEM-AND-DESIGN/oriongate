using System;
namespace OrionGate.DBL.Models
{
    public class AccountCallBackResponse : GenericModel
    {
        public int Id { get; set; }
        public string MsgId { get; set; }
        public string MsgType { get; set; }
        public string MsgTypeDesc { get; set; }
        public DateTime CreDtTm { get; set; }
        public string ResMsg { get; set; }
        public int StatuId { get; set; }
        public string StatDesc { get; set; }
        public string EndToEndId { get; set; }
    }

    public class CallBackModel : GenericModel
    {
        public int Id { get; set; }
        public int AppCode { get; set; }
        public int ClientCode { get; set; }
        public string PYMT_IN_GL { get; set; }
        public string ACC_OPEN_CALLBACK { get; set; }
        public string ACC_AMEND_CALLBACK { get; set; }
        public string PYMT_OUT_CALLBACK { get; set; }
        public string PYMT_RVS_CALLBACK { get; set; }
        public string PYMT_CUSTINFO_CALLBACK { get; set; }
        public string PYMT_IN_CALLBACK { get; set; }
        public string PYMT_CHECK_STAT_CALLBACK { get; set; }
        public string AUTH_TOKEN_CALLBACK { get; set; }
        public string CALLBACK_USER { get; set; }
        public string CALLBACK_PWD { get; set; }
        public string CALLBACK_BANKID { get; set; }
        public string CALLBACK_BRANCHID { get; set; }
        public string CBS_USER { get; set; }
        public string CBS_PWD { get; set; }
        public string CERT_PATH { get; set; }
        public string CERT_PWD { get; set; }
        public int CALLBACK_CODE { get; set; }
        public int OperationType { get; set; }
        public string TxnNo { get; set; }
    }
}
