using OrionGate.DBL.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Models
{
    [Table("AcctReqRjctn")]
    public class AcctReqRjctn : BaseEntity
    {
        [NotMapped]
        public string TableName { get { return "AcctReqRjctn"; } }
        [Column("Id"), Display(Name = "Id")]
        public int Id { get; set; }
        [Column("Reference"), Display(Name = "Reference")]
        [StringLength(50)]
        public string Reference { get; set; }
        [Column("RjctdReqTp"), Display(Name = "RjctdReqTp")]
        [StringLength(50)]
        public string RjctdReqTp { get; set; }
        [Column("RjctnRsn"), Display(Name = "RjctnRsn")]
        [StringLength(50)]
        public string RjctnRsn { get; set; }
        [Column("RjctdReqId"), Display(Name = "RjctdReqId")]
        [StringLength(50)]
        public string RjctdReqId { get; set; }
        [Column("RjctdReqCreDtTm"), Display(Name = "RjctdReqCreDtTm")]
        public DateTime RjctdReqCreDtTm { get; set; }
        [Column("MsgId"), Display(Name = "MsgId")]
        [StringLength(50)]
        public string MsgId { get; set; }
        [Column("MsgCreDtTm"), Display(Name = "MsgCreDtTm")]
        public DateTime MsgCreDtTm { get; set; }
        [Column("PrcId"), Display(Name = "PrcId")]
        [StringLength(50)]
        public string PrcId { get; set; }
        [Column("PrcCreDtTm"), Display(Name = "PrcCreDtTm")]
        public DateTime PrcCreDtTm { get; set; }
        [Column("AttchdDocNm"), Display(Name = "AttchdDocNm")]
        [StringLength(50)]
        public string AttchdDocNm { get; set; }
        [Column("FinInstnId"), Display(Name = "FinInstnId")]
        [StringLength(50)]
        public string FinInstnId { get; set; }
        [Column("OrgId"), Display(Name = "OrgId")]
        [StringLength(50)]
        public string OrgId { get; set; }
        [Column("CallBackCreDtTm"), Display(Name = "CallBackCreDtTm")]
        public DateTime CallBackCreDtTm { get; set; }
    }
}
