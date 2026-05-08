using OrionGate.DBL.Entities;
using System;

namespace OrionGate.DBL.Models
{
    public class AccountView : BaseEntity
    {
        public int Id { get; set; }
        public string AccountNo { get; set; }
        public string Ccy { get; set; }
        public string NamePrfx { get; set; }
        public string FullNames { get; set; }
        public string PhoneNo { get; set; }
        public string EmailAdr { get; set; }
        public DateTime DOB { get; set; }
        public string COB { get; set; }
        public string NationIdNo { get; set; }
        public string OtherDet { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
