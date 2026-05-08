using OrionGate.DBL.Models;

namespace OrionGate.DBL.Entities
{
    public class SysParam : GenericModel
    {
        public string ParamName { get; set; }
        public string ParamValue { get; set; }
    }
}
