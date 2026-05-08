using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Entities
{
    public class DateEntity
    {
        [NotMapped, UIHint("DatePicker")]
        public DateTime dateFrom { get; set; }

        [NotMapped, UIHint("DatePicker")]
        public DateTime dateTo { get; set; }
    }
}
