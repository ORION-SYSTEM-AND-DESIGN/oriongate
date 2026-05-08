using System;
using System.ComponentModel.DataAnnotations;

namespace OrionGate.DBL.Models
{

    public class RptFilterModel
    {
        [Display(Name = "Date From"), Required]
        public DateTime DateFrom { get; set; }

        [Display(Name = "Date To"), Required]
        public DateTime DateTo { get; set; }

        [Display(Name = "Report Name"), Required]
        public int Code { get; set; }

        public int CreatedBy { get; set; }
    }

}
