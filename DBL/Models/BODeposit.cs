using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Models
{
    [Table("BODeposit")]
    public class BODeposit : GenericModel
    {
        [NotMapped]
        public string TableName { get { return "BODeposit"; } }
        [Column("Id"), Display(Name = "Id")]
        public int Id { get; set; }

        [Column("TxnNo"), Display(Name = "Payment Txn Id#:")]
        [StringLength(100)]
        public string TxnNo { get; set; }

        [Column("TxnId"), Display(Name = "Txn Id:")]
        [StringLength(100)]
        public string TxnId { get; set; }

        [Column("CreDtTm"), Display(Name = "Date/Time:")]
        public DateTime CreDtTm { get; set; }
        [Column("DbtrNm"), Display(Name = "Debitor Full Name:")]
        [StringLength(100)]
        public string DbtrNm { get; set; }
        [Column("DbtrAcct"), Display(Name = "Debitor Account Number:")]
        [StringLength(100)]
        public string DbtrAcct { get; set; }
        [Column("DbtrAgt"), Display(Name = "Debitor BankName:")]
        [StringLength(100)]
        public string DbtrAgt { get; set; }
        [Column("DbtrStat"), Display(Name = "Status:")]
        public int DbtrStat { get; set; }
        [Column("DbtrMsg"), Display(Name = "Final Status:")]
        [StringLength(200)]
        public string DbtrMsg { get; set; }
        [Column("CdtrNm"), Display(Name = "Beneficiary FullName:")]
        [StringLength(100)]
        public string CdtrNm { get; set; }
        [Column("CdtrAcct"), Display(Name = "Beneficiary Account No:")]
        [StringLength(100)]
        public string CdtrAcct { get; set; }
        [Column("CdtrAgt"), Display(Name = "Beneficiary BankName:")]
        [StringLength(100)]
        public string CdtrAgt { get; set; }
        [Column("CdtrStat"), Display(Name = "Status:")]
        public int CdtrStat { get; set; }
        [Column("CdtrMsg"), Display(Name = "Final Status:")]
        [StringLength(200)]
        public string CdtrMsg { get; set; }
        [Column("Amnt"), Display(Name = "Amount:")]
        public decimal Amnt { get; set; }
        [Column("Charge"), Display(Name = "Charge:")]
        public decimal Charge { get; set; }
        [Column("AmntStat"), Display(Name = "AmntStat")]
        public int AmntStat { get; set; }
        [Column("Ccy"), Display(Name = "Ccy:")]
        [StringLength(10)]
        public string Ccy { get; set; }
        [Column("CcyStat"), Display(Name = "CcyStat")]
        public int CcyStat { get; set; }
        [Column("Descr"), Display(Name = "Narration:")]
        [StringLength(100)]
        public string Descr { get; set; }
        [Column("DescrStat"), Display(Name = "DescrStat")]
        public int DescrStat { get; set; }
        [Column("CbsRef"), Display(Name = "Cbs Reference:")]
        [StringLength(100)]
        public string CbsRef { get; set; }
        [Column("CbsMsg"), Display(Name = "Cbs Response:")]
        [StringLength(100)]
        public string CbsMsg { get; set; }
        [Column("CbsStat"), Display(Name = "CbsStat")]
        public int CbsStat { get; set; }
        [Column("CbsCnt"), Display(Name = "CbsCnt")]
        public int CbsCnt { get; set; }
        [Column("RStatId"), Display(Name = "RStatId")]
        public int RStatId { get; set; }
        [Column("RStatDesc"), Display(Name = "Rswitch Response:")]
        [StringLength(10000)]
        public string RStatDesc { get; set; }
        [Column("RCnt"), Display(Name = "RCnt")]
        public int RCnt { get; set; }
        [Column("CheckerStat"), Display(Name = "CheckerStat")]
        public int CheckerStat { get; set; }

        [Column("CheckerStatName"), Display(Name = "CheckerStatName")]
        public string CheckerStatName { get; set; }

        [Column("CreatedBy"), Display(Name = "Created By")]
        public int CreatedBy { get; set; }

        [Column("CheckerBy"), Display(Name = "CheckerBy:")]
        public int CheckerBy { get; set; }

        [Column("CheckerMsg"), Display(Name = "Approver Message")]
        [StringLength(100)]
        public string CheckerMsg { get; set; }
        [Column("CheckerDtTm"), Display(Name = "CheckerDtTm")]
        public DateTime CheckerDtTm { get; set; }
        [Column("ArcDtTm"), Display(Name = "ArcDtTm")]
        public DateTime ArcDtTm { get; set; }

        [Display(Name = "Date From")]
        public DateTime DateFrom { get; set; }

        [Display(Name = "Date To")]
        public DateTime DateTo { get; set; }

        [NotMapped]
        public int NextStage { get; set; }
        [NotMapped, Display(Name = "Maker:")]
        public string Maker { get; set; }

        [NotMapped, Display(Name = "Checker:")]
        public string CheckerByName { get; set; }

        [NotMapped, Display(Name = "Intructing Agent:")]
        public string DbtrAgtName { get; set; }

        [NotMapped, Display(Name = "Intructed Agent:")]
        public string CdtrAgtName { get; set; }



    }
}
