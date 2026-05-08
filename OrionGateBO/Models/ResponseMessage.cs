using System;

namespace OrionGateBO.Models
{
    public class ResponseMessage
    {
        public Boolean successful { get; set; }
        public string ErrorMessage { get; set; }
        public string redirecturl { get; set; }
    }
}
