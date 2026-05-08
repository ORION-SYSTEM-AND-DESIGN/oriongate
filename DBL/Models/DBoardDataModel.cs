using Newtonsoft.Json;
using OrionGate.DBL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OrionGate.DBL.Models
{
    public class DBoardDataModel
    {
        [JsonProperty("lookuptxns")]
        public string LookupTxns { get; set; }

        [JsonProperty("txnCount")]
        public string TotalTxns { get; set; }

        [JsonProperty("outCount")]
        public string OutgoingTxns { get; set; }

        [JsonProperty("inCount")]
        public string IncomingTxns { get; set; }

        [JsonProperty("ltxns")]
        public List<DBoardLatestTxn> LatestTxns { get; set; }

        [JsonProperty("lksucess")]
        public string LookupTxnsSuccess { get; set; }

        [JsonProperty("lkfailed")]
        public string LookupTxnsFailed { get; set; }

        [JsonProperty("outtxnsucess")]
        public string OutTxnsSuccess { get; set; }

        [JsonProperty("outtxnfailed")]
        public string OutTxnsFailed { get; set; }

        [JsonProperty("intxnsucess")]
        public string InTxnsSuccess { get; set; }

        [JsonProperty("intxnfailed")]
        public string InTxnsFailed { get; set; }
    }

    public class DBoardLatestTxn
    {
        [JsonProperty("dt")]
        public string TxnDate { get; set; }

        [JsonProperty("refno")]
        public string RefNo { get; set; }

        [JsonProperty("amt")]
        public string Amount { get; set; }

        [JsonProperty("typ")]
        public string TxnType { get; set; }

        [JsonProperty("code")]
        public string TxnCode { get; set; }
    }

    public class MonitorsummaryFilterModel
    {
        [Display(Name = "Date From"), Required]
        public DateTime DateFrom { get; set; }

        [Display(Name = "Date To"), Required]
        public DateTime DateTo { get; set; }

        public int CreatedBy { get; set; }
    }
    public class MonitorsummaryListModel : BaseEntity
    {

        public DateTime TxnDate { get; set; }
        public int Count { get; set; }
        public string Type { get; set; }
        public string TypeDesc { get; set; }
        public string Status { get; set; }

        //public int CreatedBy { get; set; }
    }


}
