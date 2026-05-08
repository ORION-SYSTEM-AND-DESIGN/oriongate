using OrionGate.DBL.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Models
{
    [Table("AcctReqAck")]
    public class AcctReqAck : BaseEntity
    {
        [NotMapped]
        public string TableName { get { return "AcctReqAck"; } }
        [Column("Id"), Display(Name = "Id")]
        public int Id { get; set; }
        [Column("Reference"), Display(Name = "Reference")]
        [StringLength(50)]
        public string Reference { get; set; }
        [Column("ReqTp"), Display(Name = "Req Type")]
        [StringLength(50)]
        public string ReqTp { get; set; }
        [Column("MsgId"), Display(Name = "Msg Id")]
        [StringLength(50)]
        public string MsgId { get; set; }
        [Column("MsgCreDtTm"), Display(Name = "CreDtTm")]
        public DateTime MsgCreDtTm { get; set; }
        [Column("PrcId"), Display(Name = "PrcId")]
        [StringLength(50)]
        public string PrcId { get; set; }
        [Column("PrcCreDtTm"), Display(Name = "PrcCreDtTm")]
        public DateTime PrcCreDtTm { get; set; }
        [Column("AckdMsgId"), Display(Name = "AckdMsgId")]
        [StringLength(50)]
        public string AckdMsgId { get; set; }
        [Column("AckdMsgCreDtTm"), Display(Name = "AckdMsgCreDtTm")]
        public DateTime AckdMsgCreDtTm { get; set; }
        [Column("Sts"), Display(Name = "Status")]
        [StringLength(200)]
        public string Sts { get; set; }
        [Column("AcctId"), Display(Name = "Account Id")]
        [StringLength(200)]
        public string AcctId { get; set; }
        [Column("Ccy"), Display(Name = "Ccy")]
        [StringLength(50)]
        public string Ccy { get; set; }
        [Column("FrId"), Display(Name = "FrId")]
        [StringLength(50)]
        public string FrId { get; set; }
        [Column("OrgId"), Display(Name = "Organization")]
        [StringLength(50)]
        public string OrgId { get; set; }
        [Column("FinInstnId"), Display(Name = "Organization code")]
        [StringLength(50)]
        public string FinInstnId { get; set; }
        [Column("CallBackCreDtTm"), Display(Name = "CallBackCreDtTm")]
        public DateTime CallBackCreDtTm { get; set; }
    }
}
