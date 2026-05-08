using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace OrionGate.DBL.Entities
{
    [Table("FSPAccounts")]
    public class FSPAccount : BaseEntity
    {
        [NotMapped]
        public string TableName { get { return "FSPAccounts"; } }
        [Column("Id"), Display(Name = "Id")]
        public int Id { get; set; }
        //[Column("Code"), Display(Name = "Code")]       
        //[StringLength(50)]
        //public string Code { get; set; }
        [Column("AccountNo"), Display(Name = "Account No")]
        [Required()]
        [StringLength(50)]
        public string AccountNo { get; set; }
        [Column("Ccy"), Display(Name = "Currency")]
        [Required()]
        [StringLength(50)]
        public string Ccy { get; set; }
        [Column("NamePrfx"), Display(Name = "Prefx")]
        [Required()]
        [StringLength(50)]
        public string NamePrfx { get; set; }
        [Column("FullNames"), Display(Name = "Full Names")]
        [Required()]
        [StringLength(100)]
        public string FullNames { get; set; }
        [Column("PhoneNo"), Display(Name = "Phone No")]
        [Required()]
        [StringLength(50)]
        public string PhoneNo { get; set; }
        [Column("EmailAdr"), Display(Name = "Email")]
        [Required()]
        [StringLength(100)]
        public string EmailAdr { get; set; }
        [Column("DOB"), Display(Name = "D.O.B")]
        [Required()]
        public DateTime DOB { get; set; }
        [Column("COB"), Display(Name = "Country")]
        [Required()]
        [StringLength(50)]
        public string COB { get; set; }
        [Column("NationIdNo"), Display(Name = "NationId No")]
        [Required()]
        [StringLength(50)]
        public string NationIdNo { get; set; }
        [Column("OtherDet"), Display(Name = "Other Details")]
        [StringLength(100)]
        public string OtherDet { get; set; }
        //[Column("MakerId"), Display(Name = "MakerId")]       
        //public int MakerId { get; set; }
        [Column("CreatedDate"), Display(Name = "CreatedDate")]
        public DateTime CreatedDate { get; set; }
    }
}