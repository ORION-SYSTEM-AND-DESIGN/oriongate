using OrionGate.DBL.Entities;

namespace OrionGate.DBL.Models
{
    public class MCActionRawData : BaseEntity
    {
        public int ItemType { get; set; }
        public int ItemCat { get; set; }
        public string Data1 { get; set; }
        public string Data2 { get; set; }
        public string Data3 { get; set; }
        public string Data4 { get; set; }
        public string Data5 { get; set; }
    }
}
