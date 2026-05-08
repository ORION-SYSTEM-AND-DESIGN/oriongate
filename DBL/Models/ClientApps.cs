using OrionGate.DBL.Entities;
using System.ComponentModel.DataAnnotations;
namespace OrionGate.DBL.Models
{
    public class ClientApps : BaseEntity
    {
        [Display(Name = "Client Code")]
        public int ClientCode { get; set; }
        [Display(Name = "Client Name")]
        public string ClientName { get; set; }
        [Display(Name = "EMail")]
        public string EMail { get; set; }
        [Display(Name = "Contacts")]
        public string Contacts { get; set; }
        [Display(Name = "Postal Address")]
        public string PAddress { get; set; }
        [Display(Name = "Application Code")]
        public int AppCode { get; set; }
        [Display(Name = "Application Name")]
        public string AppName { get; set; }
        [Display(Name = "Application Id")]
        public string AppId { get; set; }
        [Display(Name = "Application Key")]
        public string AppKey { get; set; }
        [Display(Name = "Application Salt")]
        public string Salt { get; set; }

        [Display(Name = "Client Stat")]
        public int ClientStat { get; set; }
        [Display(Name = "Client Status")]
        public string ClientStatName { get; set; }
        [Display(Name = "AppStat")]
        public int AppStat { get; set; }
        [Display(Name = "Application Status")]
        public string AppStatName { get; set; }
    }
}
