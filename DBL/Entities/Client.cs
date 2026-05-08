using OrionGate.DBL.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Entities
{
    [Table("Clients")]
    public class Client : GenericModel
    {
        [NotMapped]
        public static string TableName { get { return "Clients"; } }

        [Column("Id")]
        public int Id { get; set; }

        [Column("ClientCode")]
        public int ClientCode { get; set; }

        [Column("ClientName")]
        [Required()]
        [StringLength(35)]
        [Display(Name = "Client App. Name")]
        public string ClientName { get; set; }

        [Column("EMail")]
        [Required()]
        [StringLength(50)]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "E-Mail Address")]
        public string EMail { get; set; }

        [Column("Contacts")]
        [Required()]
        [StringLength(35)]
        public string Contacts { get; set; }

        [Column("PAddress")]
        [Required()]
        [StringLength(150)]
        [Display(Name = "Physical Address")]
        public string PAddress { get; set; }


        [Column("ClientStat")]
        public int ClientStat { get; set; }

        public string ClientStatName { get; set; }
        public int CreatedBy { get; set; }
    }
}
