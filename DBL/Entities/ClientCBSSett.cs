using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Entities
{
    [Table("ClientCBSSetts")]
    public class ClientCBSSett : BaseEntity
    {
        [NotMapped]
        public string TableName { get { return "ClientCBSSetts"; } }
        [Column("Id"), Display(Name = "Id")]
        public int Id { get; set; }
        [Required(), Column("AppCode"), Display(Name = "App. Code")]
        public int AppCode { get; set; }

        [Required(), Column("ClientCode"), Display(Name = "ClientCode. Code")]
        public int ClientCode { get; set; }

        [Column("CBSSettCode"), Display(Name = "CBS Sett. Code")]
        public int CBSSettCode { get; set; }
        [Required(), Column("CBSSettName"), Display(Name = "CBS Sett. Name")]
        [StringLength(50)]
        public string CBSSettName { get; set; }
        [Required(), Column("CBSSettEndPoint"), Display(Name = "CBS Sett. EndPoint")]
        [StringLength(1000)]
        public string CBSSettEndPoint { get; set; }
        [Column("CBSSettDescr"), Display(Name = "CBS Sett. Description")]
        [StringLength(1000)]
        public string CBSSettDescr { get; set; }
        [Column("CBSSettUsr"), Display(Name = "CBS Sett. User")]
        [StringLength(50)]
        public string CBSSettUsr { get; set; }
        [Column("CBSSettPwd"), DataType(DataType.Password), Display(Name = "CBS Sett. Password")]
        [StringLength(100)]
        public string CBSSettPwd { get; set; }
        [Column("CBSSettCertPath"), Display(Name = "CBS Sett. Certificate Path[Local]")]
        [StringLength(1000)]
        public string CBSSettCertPath { get; set; }
        [Column("CBSSettCertPwd"), DataType(DataType.Password), Display(Name = "CBS Sett. Certificate Password")]
        [StringLength(1000)]
        public string CBSSettCertPwd { get; set; }
        [Column("CreDtTm"), Display(Name = "CreDtTm")]
        public DateTime CreDtTm { get; set; }

        [Column("CBSSettStat"), Display(Name = "CBSSettStat")]
        public int CBSSettStat { get; set; }

        public string CBSSettStatName { get; set; }
        public string ClientName { get; set; }

    }
}
