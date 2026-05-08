using System.IO;
namespace OrionGate.DBL.Models
{
    public class MailAttachment
    {
        public Stream ItemStream { get; set; }
        public string ItemName { get; set; }
        public string MediaType { get; set; }
    }
}
