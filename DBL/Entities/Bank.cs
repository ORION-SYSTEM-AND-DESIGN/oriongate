using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Entities
{
    [Table("Banks")]
    public class Bank
    {
        [NotMapped]
        public static string TableName { get { return "Banks"; } }
        [Column("idxno")]
        public int idxno { get; set; }

        [Column("BkCode")]
        public int BkCode { get; set; }

        [Column("BkName")]
        public string BkName { get; set; }

        [Column("SWIFTCode")]
        public string SWIFTCode { get; set; }

    }
}
