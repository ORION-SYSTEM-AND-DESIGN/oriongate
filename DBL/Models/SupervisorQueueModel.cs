using OrionGate.DBL.Entities;
using System;

namespace OrionGate.DBL.Models
{
    public class SupervisorQueueModel : BaseEntity
    {
        public int ActionCode { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreateTime { get; set; }
        public string ActionType { get; set; }
        public string GroupName { get; set; }
        public string Maker { get; set; }
        public int RoleCode { get; set; }
        public int MCCaategory { get; set; }
        public string Details { get; set; }
    }
}
