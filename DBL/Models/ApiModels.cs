using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrionGate.DBL.Models
{
    [Serializable]
    public class ApiRequest
    {
        [JsonProperty("tsp")]
        public string Timestamp { get; set; }

        [JsonProperty("action")]
        public int Action { get; set; }

        [JsonProperty("content")]
        public dynamic Content { get; set; }

        [JsonProperty("hdata")]
        public ApiRequestHeaderData HeaderData { get; set; }
        [JsonProperty("tkn")]
        public string SecurityToken { get; set; }

        [JsonProperty("rdata")]
        public ApiRequestInternalData ReservedData { get; set; }

        [JsonProperty("acode")]
        public int AppCode { get; set; }

    }

    public class ResponseData
    {
        [JsonProperty("stat")]
        public int RespStatus { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public dynamic Data { get; set; }
    }

    public class ApiRequestInternalData
    {
        [JsonProperty("acode")]
        public int AppCode { get; set; }

        [JsonProperty("scode")]
        public int ServiceCode { get; set; }

        [JsonProperty("tkn")]
        public int TokenCode { get; set; }
    }

    public class AuthApiUser
    {
        [JsonProperty("appid")]
        public string appId { get; set; }
        [JsonProperty("appkey")]
        public string appKey { get; set; }
    }
    public class ApiRequestModel
    {
        [JsonProperty("tsp")]
        public string Timestamp { get; set; }

        [JsonProperty("ver")]
        public int Version { get; set; }

        [JsonProperty("act")]
        public int Action { get; set; }

        [JsonProperty("content")]
        public dynamic Content { get; set; }

        [JsonProperty("hdata")]
        public ApiRequestHeaderData HeaderData { get; set; }

        [JsonProperty("rdata")]
        public ApiRequestInternalData ReservedData { get; set; }

        [JsonProperty("sid")]
        public string ServiceId { get; set; }
    }
    public class ApiRequestHeaderData
    {
        [JsonProperty("ref_no")]
        public string ReferenceNo { get; set; }

        [JsonProperty("user_id")]
        public string UserID { get; set; }

        [JsonProperty("src_id")]
        public string SourceID { get; set; }
    }

    public class APITokenModel
    {
        [JsonProperty("auth_token")]
        public string auth_token { get; set; }

        [JsonProperty("expiry")]
        public string expiry { get; set; }

        [JsonProperty("err_msg")]
        public string err_msg { get; set; }

        [JsonProperty("err_code")]
        public string err_code { get; set; }
        [JsonProperty("respStatus")]
        public int respStatus { get; set; }

        [JsonProperty("respMessage")]
        public string respMessage { get; set; }


    }
    public class APIBaseEntity
    {
        [NotMapped]
        public static string IDColumn { get { return "Id"; } }

        [NotMapped]
        public int RespStatus { get; set; }

        [NotMapped]
        public string RespMessage { get; set; }

        public string TxnNo { get; set; }
        public string OrgMsgId { get; set; }
        public string data1 { get; set; }
        public string data2 { get; set; }
        public string data3 { get; set; }
        public string data4 { get; set; }
        public string data5 { get; set; }
        public string data6 { get; set; }
        public string data7 { get; set; }
        public string data8 { get; set; }
        public string data9 { get; set; }
        public string data10 { get; set; }
        public string data11 { get; set; }
        public string data12 { get; set; }
        public string data13 { get; set; }
        public string data14 { get; set; }
        public string data15 { get; set; }
        public string data16 { get; set; }
        public string data17 { get; set; }
        public int CreatedBy { get; set; }

    }
    public class APIPostCallbackModel
    {
        [JsonProperty("RefId")]
        public string TxnRef { get; set; }

        [JsonProperty("BankRef")]
        public string CBSRef { get; set; }

        [JsonProperty("Successful")]
        public bool Successful { get; set; }

        [JsonProperty("Response")]
        public string Response { get; set; }

        [JsonProperty("Balance")]
        public decimal Balance { get; set; }
    }

    public class APICallbackRespModel
    {
        [JsonProperty("stat")]
        public int Status { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }
    }


    public class APITxnRequestModel
    {
        public string tpcode { get; set; }
        public string token { get; set; }
        public string ref_no { get; set; }
        public string ordering_acct { get; set; }
        public string ordering_customer { get; set; }
        //public string ordering_address { get; set; }
        public string beneficiary_acct { get; set; }
        public string beneficiary_name { get; set; }
        public string beneficiary_bank { get; set; }
        public string ccy { get; set; }
        public decimal amount { get; set; }
        public string msg_type { get; set; }
        public string payment_details1 { get; set; }

    }
    public class APITxnResponseModel
    {
        public int RespStatus { get; set; }
        public string RespMessage { get; set; }
    }

    public class APIAccountLookUpRequest : APIBaseEntity
    {

        [JsonProperty("txnid")]
        public string TxnId { get; set; }

        [JsonProperty("acctid")]
        public string AcctId { get; set; }

        [JsonProperty("phoneno")]
        public string PhoneNo { get; set; }
        [JsonProperty("acode")]
        public int AppCode { get; set; }

        //[JsonProperty("phoneno")]
        //public string PhoneNo { get; set; }

        //[JsonProperty("bankid")]
        //public string BankId { get; set; }
    }
    public class APIAccountLookUpMSISDNRequest : APIBaseEntity
    {

        [JsonProperty("txnid")]
        public string TxnId { get; set; }

        [JsonProperty("phoneno")]
        public string PhoneNo { get; set; }

        [JsonProperty("acode")]
        public int AppCode { get; set; }
    }
    public class APIAccountLookUpResponse : APIBaseEntity
    {
        [JsonProperty("msgid")]
        public string msgid { get; set; }
        [JsonProperty("accno")]
        public string accno { get; set; }
        [JsonProperty("ccy")]
        public string ccy { get; set; }
        [JsonProperty("bankid")]
        public string bankid { get; set; }

        [JsonProperty("accname")]
        public string accname { get; set; }

        [JsonProperty("mobnb")]
        public string mobnb { get; set; }

        [JsonProperty("proxyid")]
        public string proxyid { get; set; }

        [JsonProperty("emailadr")]
        public string emailadr { get; set; }

    }
    public class APIAccountLookUpResponseFinal
    {

        [JsonProperty("msgid")]
        public string msgid { get; set; }
        [JsonProperty("orgMsgId")]
        public string orgMsgId { get; set; }

        [JsonProperty("txnNo")]
        public string txnNo { get; set; }
        [JsonProperty("accno")]
        public string accno { get; set; }

        [JsonProperty("ccy")]
        public string ccy { get; set; }
        [JsonProperty("bankid")]
        public string bankid { get; set; }

        [JsonProperty("accname")]
        public string accname { get; set; }

        [JsonProperty("mobnb")]
        public string mobnb { get; set; }

        [JsonProperty("emailadr")]
        public string emailadr { get; set; }

        [JsonProperty("proxyid")]
        public string proxyid { get; set; }

        [JsonProperty("respStatus")]
        public int respStatus { get; set; }

        [JsonProperty("respMessage")]
        public string respMessage { get; set; }

    }
    public class APIAccountOpenRequest : APIBaseEntity
    {
        [JsonProperty("txnid")]
        public string TxnId { get; set; }
        [JsonProperty("acctid")]
        public string acctid { get; set; }
        [JsonProperty("acctnm")]
        public string acctnm { get; set; }
        [JsonProperty("ccy")]
        public string ccy { get; set; }

        [JsonProperty("idno")]
        public string Idno { get; set; }

        [JsonProperty("dob")]
        public string dateofBirth { get; set; }

        [JsonProperty("cityofbirth")]
        public string cityofbirth { get; set; }

        [JsonProperty("ctryofbirth")]
        public string ctryofbirth { get; set; }

        [JsonProperty("ctryofopr")]
        public string ctryofopr { get; set; }

        [JsonProperty("phoneno")]
        public string phoneno { get; set; }

        [JsonProperty("emailadr")]
        public string emailadr { get; set; }

        [JsonProperty("othrinfo")]
        public string othrinfo { get; set; }

        [JsonProperty("proxyid")]
        public string ProxyId { get; set; }

        [JsonProperty("acode")]
        public int AppCode { get; set; }
    }
    public class APIAccountOpenResponse : APIBaseEntity
    {
        [JsonProperty("msgid")]
        public string MsgId { get; set; }
        [JsonProperty("prcid")]
        public string TxnId { get; set; }

        [JsonProperty("accno")]
        public string AcctId { get; set; }

        [JsonProperty("bankid")]
        public string FinInstnId { get; set; }
    }

    public class APIAccountOpenResponseFinal
    {
        [JsonProperty("msgid")]
        public string msgid { get; set; }

        [JsonProperty("txnno")]
        public string txnno { get; set; }

        [JsonProperty("txnid")]
        public string txnid { get; set; }

        [JsonProperty("acctid")]
        public string acctid { get; set; }

        [JsonProperty("bkid")]
        public string bkid { get; set; }


        [JsonProperty("respstatus")]
        public int respstatus { get; set; }

        [JsonProperty("respmessage")]
        public string respmessage { get; set; }

    }

    public class APIAccountModifyRequest : APIBaseEntity
    {
        [JsonProperty("txnid")]
        public string txnid { get; set; }

        [JsonProperty("acctid")]
        public string acctid { get; set; }

        [JsonProperty("acctnm")]
        public string acctnm { get; set; }

        [JsonProperty("ccy")]
        public string ccy { get; set; }

        [JsonProperty("emailadr")]
        public string emailadr { get; set; }

        [JsonProperty("phoneno")]
        public string PhoneNo { get; set; }

        [JsonProperty("operationtype")]
        public int OperationType { get; set; }

        [JsonProperty("proxyid")]
        public string ProxyId { get; set; }

        [JsonProperty("reason")]
        public string reason { get; set; }
        [JsonProperty("acode")]
        public int AppCode { get; set; }

    }
    public class APIAccountModifyResponse : APIBaseEntity
    {
        [JsonProperty("msgid")]
        public string MsgId { get; set; }
        [JsonProperty("ref")]
        public string Ref { get; set; }

        [JsonProperty("Sts")]
        public string Status { get; set; }

        [JsonProperty("rsn")]
        public string Rsn { get; set; }

        [JsonProperty("addtlrsninf")]
        public string AddtlRsnInf { get; set; }

    }

    public class APIAccountModifyResponseFinal
    {
        [JsonProperty("msgid")]
        public string msgid { get; set; }

        [JsonProperty("txnno")]
        public string txnno { get; set; }

        [JsonProperty("txnid")]
        public string txnid { get; set; }

        [JsonProperty("status")]
        public string status { get; set; }

        [JsonProperty("rsn")]
        public string rsn { get; set; }

        [JsonProperty("addtlrsninf")]
        public string addtlrsninf { get; set; }

        //[JsonProperty("orgmsgid")]
        //public string orgmsgid { get; set; }

        [JsonProperty("respstatus")]
        public int respstatus { get; set; }

        [JsonProperty("respmessage")]
        public string respmessage { get; set; }

    }
    //public class APIAccountLookupRequestManual
    //{
    //    public string AccNo { get; set; }
    //    public string bankid { get; set; } 
    //}
    public class APICreditRequestManual
    {
        public string cracc { get; set; }
        public string destbk { get; set; }
        public decimal amount { get; set; }
        public string ccy { get; set; }
        public string dracc { get; set; }
        public string draccname { get; set; }
        public string payinfo { get; set; }
        public int MakerId { get; set; }
    }
    public class APICreditRequest : APIBaseEntity
    {
        //[JsonProperty("tpcode")]
        //public string tpcode { get; set; }
        //[JsonProperty("token")]
        //public string token { get; set; }
        [JsonProperty("txnid")]
        public string TxnId { get; set; }
        [JsonProperty("destbank")]
        public string DestBank { get; set; }
        [JsonProperty("amount")]
        public decimal Amount { get; set; }
        [JsonProperty("currency")]
        public string Currency { get; set; }
        [JsonProperty("settlementdate")]
        public string SettlementDate { get; set; }
        [JsonProperty("dbtrname")]
        public string DbtrName { get; set; }
        [JsonProperty("dbtracct")]
        public string DbtrAcct { get; set; }
        [JsonProperty("cdtrname")]
        public string CdtrName { get; set; }
        [JsonProperty("cdtracct")]
        public string CdtrAcct { get; set; }
        [JsonProperty("rmtinf")]
        public string RmtInf { get; set; }

        [JsonProperty("acode")]
        public int AppCode { get; set; }
    }

    public class APICreditResponse : APIBaseEntity
    {
        [JsonProperty("msgid")]
        public string MsgId { get; set; }

        [JsonProperty("txsts")]
        public string TxSts { get; set; }
    }

    public class APICreditResponseFinal
    {
        [JsonProperty("msgId")]
        public string MsgId { get; set; }

        [JsonProperty("txnNo")]
        public string TxnNo { get; set; }

        [JsonProperty("txSts")]
        public string TxSts { get; set; }

        [JsonProperty("orgMsgId")]
        public string OrgMsgId { get; set; }

        [JsonProperty("respStatus")]
        public int RespStatus { get; set; }

        [JsonProperty("respMessage")]
        public string RespMessage { get; set; }
    }
    public class APICreditStatusResponseFinal
    {

        [JsonProperty("msgid")]
        public string msgid { get; set; }

        [JsonProperty("txnno")]
        public string txnno { get; set; }

        [JsonProperty("status")]
        public string status { get; set; }

        [JsonProperty("txnid")]
        public string txnid { get; set; }

        [JsonProperty("orgnltxnid")]
        public string orgnltxnid { get; set; }

        [JsonProperty("respstatus")]
        public int RespStatus { get; set; }

        [JsonProperty("respmessage")]
        public string RespMessage { get; set; }

    }


    public class APIInCreditPaymentFeedbackRequest : APIBaseEntity
    {
        public string MsgId { get; set; }

        public DateTime CreDtTm { get; set; }
        public string OrgnlInstrId { get; set; }
        public string OrgnlEndToEndId { get; set; }
        public string OrgnlTxId { get; set; }
        public string TxSts { get; set; }
        public string StsId { get; set; }


    }

    public class APIInCreditPaymentFeedBackResponse : APIBaseEntity
    {
        [JsonProperty("msgid")]
        public string MsgId { get; set; }


        [JsonProperty("txsts")]
        public string TxSts { get; set; }

    }


    public class APIOutCreditPaymentCheckStatusRequest : APIBaseEntity
    {
        public string token { get; set; }
        [JsonProperty("txnid")]
        public string TxnId { get; set; }
        [JsonProperty("orgnltxnid")]
        public string orgnltxnid { get; set; }
        [JsonProperty("acode")]
        public int AppCode { get; set; }
    }

    public class APIOutCreditPaymentStatusResponse : APIBaseEntity
    {
        [JsonProperty("msgid")]
        public string MsgId { get; set; }

        [JsonProperty("txsts")]
        public string TxSts { get; set; }
    }

    public class APIRswitchResponse
    {
        public string TxnNo { get; set; }
        public string MsgId { get; set; }
        public string RespStatus { get; set; }
        public string RespMessage { get; set; }
        public string ReqMsgXML { get; set; }
        public string RespMsgXML { get; set; }
    }

    public class APIAccountOpenStatReq
    {
        [JsonProperty("tpcode")]
        public string tpcode { get; set; }
        [JsonProperty("token")]
        public string token { get; set; }
        [JsonProperty("txnid")]
        public string Txnid { get; set; }

        [JsonProperty("orgtxnid")]
        public string OrgTxnid { get; set; }
        [JsonProperty("acode")]
        public int AppCode { get; set; }
    }
    public class APIAccountOpenStatResp
    {
        [JsonProperty("txnno")]
        public string txnno { get; set; }
        [JsonProperty("txnid")]
        public string txnid { get; set; }

        [JsonProperty("orgtxnid")]
        public string orgtxnid { get; set; }

        [JsonProperty("respstatus")]
        public int respstatus { get; set; }

        [JsonProperty("respmessage")]
        public string respmessage { get; set; }
    }

    public class CallBackResponseData
    {
        [JsonProperty("stat")]
        public int RespStatus { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }

        [JsonProperty("data")]
        public dynamic Data { get; set; }
    }

    public class CallbackAccountManagementStatusReportResponse
    {

        [JsonProperty("txnno")]
        public string Txnno { get; set; }

        [JsonProperty("txnid")]
        public string Txnid { get; set; }

        [JsonProperty("OrgTxnId")]
        public string OrgTxnId { get; set; }

        [JsonProperty("respStatus")]
        public int RespStatus { get; set; }

        [JsonProperty("respMessage")]
        public string RespMessage { get; set; }

    }
    public class CallbackAccountManagementStatusReportResponseBPR
    {

        [JsonProperty("txnno")]
        public string txnno { get; set; }

        [JsonProperty("txnid")]
        public string txnid { get; set; }

        [JsonProperty("orgtxnid")]
        public string orgtxnid { get; set; }

        [JsonProperty("respStatus")]
        public string respStatus { get; set; }

        [JsonProperty("respMessage")]
        public string respMessage { get; set; }

    }
    public class CallbackPaymentConfirmationResponse
    {

        [JsonProperty("txnno")]
        public string Txnno { get; set; }

        [JsonProperty("txnid")]
        public string Txnid { get; set; }

        [JsonProperty("OrgTxnId")]
        //OrgTxnId
        public string OrgTxnId { get; set; }

        [JsonProperty("respStatus")]
        public int RespStatus { get; set; }

        [JsonProperty("respMessage")]
        public string RespMessage { get; set; }

    }
    public class CallbackPaymentReversalResponse
    {

        [JsonProperty("txnno")]
        public string Txnno { get; set; }

        [JsonProperty("txnid")]
        public string Txnid { get; set; }

        [JsonProperty("OrgTxnId")]
        public string Orgtxnid { get; set; }

        //[JsonProperty("Direction")]
        //public string Direction { get; set; }

        [JsonProperty("respStatus")]
        public int RespStatus { get; set; }

        [JsonProperty("respMessage")]
        public string RespMessage { get; set; }


    }
    public class CallBackAddResponse
    {
        [JsonProperty("msgId")]
        public string MsgId { get; set; }

        [JsonProperty("msgType")]
        public string MsgType { get; set; }

        [JsonProperty("respMsgjSON")]
        public string RespMsgjSON { get; set; }

        [JsonProperty("Rswitchcallxml")]
        public string Rswitchcallxml { get; set; }

        [JsonProperty("respStatus")]
        public int RespStatus { get; set; }

        [JsonProperty("respMessage")]
        public string RespMessage { get; set; }
    }

    public class ThirdPartyRequest
    {
        [JsonProperty("header")]
        public string Header { get; set; }

        [JsonProperty("body")]
        public string Body { get; set; }

        [JsonProperty("respStatus")]
        public int RespStatus { get; set; }

        [JsonProperty("respMessage")]
        public string RespMessage { get; set; }
    }

}
