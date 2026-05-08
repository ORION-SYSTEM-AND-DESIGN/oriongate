using OrionGate.DBL.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace OrionGate.DBL.Models
{
    public class BOAccountLookUpReq : BaseEntity
    {
        [Column("TxnId")]
        [StringLength(35)]
        [Display(Name = "Request Transaction Id")]
        public string TxnId { get; set; }

        [Column("AcctId")]
        [Required()]
        [StringLength(35)]
        [Display(Name = "Customer Account Number", Prompt = "Enter Account Number")]
        public string AcctId { get; set; }
    }
    public class BOAccountLookUpInfo : BaseEntity
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        [StringLength(100)]
        [Display(Name = "Message Id")]
        public string msgid { get; set; }
        [StringLength(100)]
        [Display(Name = "Original Message Id")]
        public string orgMsgId { get; set; }
        [StringLength(100)]
        [Display(Name = "Transaction No")]
        public string txnNo { get; set; }

        [StringLength(100)]
        [Display(Name = "Transaction Id")]
        public string txnId { get; set; }

        [StringLength(100)]
        [Display(Name = "Customer Account No")]
        public string AcctId { get; set; }
        [StringLength(100)]
        [Display(Name = "Customer FullName")]
        public string accname { get; set; }

        [StringLength(100)]
        [Display(Name = "Currency")]
        public string ccy { get; set; }
        [StringLength(35)]
        [Display(Name = "Bank")]
        public string bankid { get; set; }

        [StringLength(35)]
        [Display(Name = "Phone No")]
        public string mobnb { get; set; }
        [StringLength(100)]
        [Display(Name = "Email")]
        public string emailadr { get; set; }
        [StringLength(100)]
        [Display(Name = "Proxy/Alias Name")]
        public string proxyid { get; set; }

        [Display(Name = "Reason for Ammendment")]
        public string reason { get; set; }
        public int OperationType { get; set; }
        public int ClientAppCode { get; set; }
        public string ClientAppName { get; set; }

        public DateTime DateTo { get; set; }
        public DateTime DateFrom { get; set; }
        public string Data1 { get; set; }
        public string Data2 { get; set; }
        public string Data3 { get; set; }
        public string Data4 { get; set; }
        public string Data5 { get; set; }
        public string Data6 { get; set; }
        public string Data7 { get; set; }
        public string Data8 { get; set; }
        public string Data9 { get; set; }
        public string Data10 { get; set; }
    }
    public class LookUpFilterModel
    {
        [Display(Name = "Date From"), Required]
        public DateTime DateFrom { get; set; }

        [Display(Name = "Date To"), Required]
        public DateTime DateTo { get; set; }
        public int CreatedBy { get; set; }
    }

    public class AccountLookUpRequest : GenericModel
    {
        public int Id { get; set; }
        public string TxnNo { get; set; }
        public string MsgId { get; set; }
        public DateTime CreDtTm { get; set; }
        public string ReqTpId { get; set; }
        public string MobNb { get; set; }
        public string AcctId { get; set; }
        public string BankId { get; set; }
        public string RMsgId { get; set; }
        public string RStatId { get; set; }
        public string RStatDesc { get; set; }
        public string ReqMsg { get; set; }
        public string RespMsg { get; set; }
        public int ClientAppCode { get; set; }
        public string AppName { get; set; }

    }
}
