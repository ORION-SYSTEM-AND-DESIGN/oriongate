using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Entities
{
    [Table("APISettings")]
    public class APISetting : BaseEntity
    {
        [NotMapped]
        public string TableName { get { return "APISettings"; } }
        [Column("Id"), Display(Name = "Id")]
        public int Id { get; set; }
        [Column("EndPointName"), Display(Name = "End-Point Name")]
        [StringLength(100), Required()]
        public string EndPointName { get; set; }
        [Column("EndPointValue"), Display(Name = "Post URL")]
        [StringLength(300), Required()]
        public string EndPointValue { get; set; }

        [Column("EndPointAuthValue"), Display(Name = "Auth. URL")]
        [StringLength(300), Required()]
        public string EndPointAuthValue { get; set; }
        [Column("EndPointUsr"), Display(Name = "App. Id")]
        [StringLength(300), Required()]
        public string EndPointUsr { get; set; }
        [Column("EndPointPwd"), Display(Name = "App. Key")]
        [StringLength(300), Required()]
        public string EndPointPwd { get; set; }
        [Column("Descr"), Display(Name = "Descr")]
        [StringLength(500), Required()]
        public string Descr { get; set; }
        [Column("MakerId"), Display(Name = "MakerId")]
        public int MakerId { get; set; }
        [Column("CreatedDate"), Display(Name = "CreatedDate")]
        public DateTime CreatedDate { get; set; }
        [Column("ModifierId"), Display(Name = "ModifierId")]
        public int ModifierId { get; set; }
        [Column("ModifyDate"), Display(Name = "ModifyDate")]
        public DateTime ModifyDate { get; set; }
        [Column("StatusId"), Display(Name = "StatusId")]
        public int StatusId { get; set; }
    }

}
