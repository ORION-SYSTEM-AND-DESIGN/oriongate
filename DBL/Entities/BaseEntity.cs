using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Entities
{
    public class BaseEntity
    {
        [NotMapped]
        public static string IDColumn { get { return "Id"; } }

        [NotMapped]
        public int RespStatus { get; set; }

        [NotMapped]
        public string RespMessage { get; set; }

        [NotMapped]
        public int Code { get; set; }

        [NotMapped]
        public string TxnNo { get; set; }

        [NotMapped]
        public int CreatedBy { get; set; }

        [NotMapped]
        public string Maker { get; set; }

        [NotMapped]
        public DateTime CreateDate { get; set; }

        [NotMapped]
        public string MessageType { get; set; }

    }
    public class SearchFilterModel
    {
        [Display(Name = "Date From"), Required]
        public DateTime DateFrom { get; set; }

        [Display(Name = "Date To"), Required]
        public DateTime DateTo { get; set; }

        public int CreatedBy { get; set; }
        public string SData { get; set; }
    }

}
