using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Entities
{
    [Table("Users")]
    public class User : BaseEntity
    {
        [NotMapped]
        public static string TableName { get { return "Users"; } }

        [Column("Id")]
        public int Id { get; set; }

        [Column("UserCode")]
        public int UserCode { get; set; }

        [Column("UserName")]
        [Required()]
        [StringLength(20)]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        [Column("FullNames")]
        [Required()]
        [StringLength(35)]
        [Display(Name = "Full Names")]
        public string FullNames { get; set; }

        [Column("PhoneNo")]
        [Required()]
        [StringLength(20)]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Phone No")]
        public string PhoneNo { get; set; }

        [Column("Email")]
        [Required()]
        [StringLength(50)]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "E-Mail Address")]
        public string Email { get; set; }

        [Column("Pwd")]
        [StringLength(100), Required(), DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Pwd { get; set; }

        [Column("Salt")]
        [StringLength(100)]
        public string Salt { get; set; }

        [Column("UserStat")]
        public int UserStat { get; set; }

        [Column("ProfileCode")]
        [Required()]
        public int ProfileCode { get; set; }

        [Column("LastLogin")]
        public DateTime LastLogin { get; set; }

        [Column("CreateDate")]
        public DateTime CreateDate { get; set; }

        [Column("ChangePwd")]
        public bool ChangePwd { get; set; }

        [Column("Attempts")]
        public int Attempts { get; set; }

        public int CreatedBy { get; set; }

        [Display(Name = "Profile Name")]
        public string ProfileName { get; set; }
    }
}
