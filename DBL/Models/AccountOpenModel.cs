using System;
using System.ComponentModel.DataAnnotations;

namespace OrionGate.DBL.Models
{
    public class AccountOpenModel
    {

    }

    public class AccountOpenFilterModel
    {
        [Display(Name = "Date From"), Required]
        public DateTime DateFrom { get; set; }

        [Display(Name = "Date To"), Required]
        public DateTime DateTo { get; set; }
        public int CreatedBy { get; set; }
    }
    #region BackOffice Account Opening

    public class BOAccountOpeningRequest : GenericModel
    {
        public int Id { get; set; }

        [Display(Name = "Msg Id")]
        public string MsgId { get; set; }
        [Display(Name = "Created Date")]
        public DateTime CreDtTm { get; set; }
        [Display(Name = "Txn No")]
        public string TxnId { get; set; }
        public string TxnNo { get; set; }

        [Display(Name = "AccountId")]
        public string AcctId { get; set; }
        [Display(Name = "AccountName")]
        public string acctnm { get; set; }
        [Display(Name = "Currency")]
        public string ccy { get; set; }
        [Display(Name = "Bank Code")]
        public string bkId { get; set; }
        [Display(Name = "Bank Name")]
        public string bkNm { get; set; }
        [Display(Name = "Date of Birth")]
        public DateTime dob { get; set; }
        [Display(Name = "City of Birth")]
        public string cityofbirth { get; set; }
        [Display(Name = "Country of Birth")]
        public string ctryofbirth { get; set; }
        [Display(Name = "Country of Operation")]
        public string ctryofopr { get; set; }
        [Display(Name = "Id No")]
        public string idno { get; set; }
        [Display(Name = "Phone No")]
        public string phoneno { get; set; }
        [Display(Name = "Email")]
        public string emailadr { get; set; }
        [Display(Name = "Other Info")]
        public string othrinfo { get; set; }
        [Display(Name = "Proxy/Alias")]
        public string ProxyId { get; set; }
        [Display(Name = "RMsgId")]
        public string RMsgId { get; set; }
        [Display(Name = "StatusId")]
        public string RStatId { get; set; }
        [Display(Name = "StatusName")]
        public string RStatDesc { get; set; }
        public string ReqMsg { get; set; }
        public string RespMsg { get; set; }
        public int ClientAppCode { get; set; }
        public string AppName { get; set; }

    }

    public class BOAccountModifyRequestData : GenericModel
    {
        public int Id { get; set; }
        public string TxnNo { get; set; }
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string AcctId { get; set; }
        public string AcctName { get; set; }
        public string AcctEmail { get; set; }
        public string AcctPhoneNo { get; set; }
        public string BankId { get; set; }
        public string PlcAndNm { get; set; }
        public string TxtMsg { get; set; }
        public string RMsgId { get; set; }
        public string RStatId { get; set; }
        public string RStatDesc { get; set; }
        public string ReqMsg { get; set; }
        public string RespMsg { get; set; }
        public DateTime DateTo { get; set; }
        public DateTime DateFrom { get; set; }
        public string SearchText { get; set; }
        public int ClientAppCode { get; set; }
        public string AppName { get; set; }

    }


    #endregion
}
