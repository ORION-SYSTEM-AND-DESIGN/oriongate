using OrionGate.DBL.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Models
{
    public class OutwardPaymentModel : BaseEntity
    {

        [NotMapped]
        public string TableName { get { return "OutwardPayments"; } }

        [Column("Id")]
        public int Id { get; set; }

        [Column("TransId")]
        public string TxId { get; set; }

        [Column("TransCode")]
        public int TransCode { get; set; }

        [Column("Acoount Cr")]
        [Display(Name = "AccountCr")]
        public string CdtrAcct { get; set; }

        [Column("Acoount Dr")]
        [Display(Name = "AccountDr")]
        public string DbtrAcct { get; set; }

        [Column("Amount")]
        public string Amount { get; set; }

        [Column("SettlementCurrency")]
        public string Ccy { get; set; }

        [Column("CreateDate")]
        public DateTime DateTo { get; set; }

        [Column("TransRef")]
        [Required()]
        [StringLength(20)]
        [Display(Name = "TransRef")]
        public string TransRef { get; set; }
        public string CbsStat { get; set; }
        public string CBSRef { get; set; }
        public string CBSMessage { get; set; }
        public string RmtInf { get; set; }
        public string EndToEndId { get; set; }
        public string InstrId { get; set; }
        public int BankId { get; set; }
        public string MsgId { get; set; }

        public DateTime IntrBkSttlmDt { get; set; }
        public string DbtrAgt { get; set; }
        public string DbtrNm { get; set; }
        public string CdtrAgt { get; set; }
        public string CdtrNm { get; set; }
        public DateTime DateFrom { get; set; }

        public string SearchText { get; set; }
        public DateTime CreDtTm { get; set; }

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

        public string ReqData { get; set; }
        public string RespData { get; set; }
        public string CBReqMsg { get; set; }
        public string CBRespMsg { get; set; }
        public string CBContentMsg { get; set; }

    }
    public class OutTxnFilterModel
    {
        [Display(Name = "Date From"), Required]
        public DateTime DateFrom { get; set; }

        [Display(Name = "Date To"), Required]
        public DateTime DateTo { get; set; }
        public int CreatedBy { get; set; }

    }
}
