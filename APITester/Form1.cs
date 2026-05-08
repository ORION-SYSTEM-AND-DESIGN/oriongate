using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Windows.Forms;
using System.Xml;
namespace APITester
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void cmdHGenerateToken_Click(object sender, EventArgs e)
        {
            try
            {
                this.txtHHeaderToken.Clear();
                if (string.IsNullOrEmpty(this.txtHappId.Text))
                    throw new Exception("App Id is Missing");
                if (string.IsNullOrEmpty(this.txtHAppKey.Text))
                    throw new Exception("App Key is Missing");
                var header = Util.GenerateAuthHeader(this.txtHappId.Text, this.txtHAppKey.Text);
                this.txtHHeaderToken.Text = header;
            }
            catch (Exception ex)
            {
                this.txtHHeaderToken.Text = "Error " + ex.ToString();
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(txtXml.Text))
            //{ 

            //} 
            var resp = new AcctMgmtStsRpt { RespStatus = 1, RespMessage = "Request was not executed!" };
            if (!string.IsNullOrEmpty(txtXml.Text))
            {
                //XmlDocument docresp = new XmlDocument();
                string xmlfile = txtXml.Text.Trim();
                try
                {
                    string xmlData = xmlfile; // Replace this with the XML content you provided

                    // Load the XML data into an XmlDocument
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(xmlData);
                    XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06");

                    // Parse and extract information from the XML
                    XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:MsgId/iso:Id", nsManager);
                    XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:MsgId/iso:CreDtTm", nsManager);
                    XmlNode RltdRefNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:RltdRef/iso:Ref", nsManager);
                    XmlNode stsNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:StsRpt/iso:Sts/iso:Sts", nsManager);
                    XmlNode rjctdRsnNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:StsRpt/iso:Sts/iso:Rjctd/iso:Rsn/iso:Cd", nsManager);
                    XmlNode addtlRsnInfNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:StsRpt/iso:Sts/iso:Rjctd/iso:AddtlRsnInf", nsManager);
                    string statusData = stsNode == null ? addtlRsnInfNode.InnerText : stsNode.InnerText;

                    if (msgIdNode != null && creDtTmNode != null)
                    {
                        resp = new AcctMgmtStsRpt
                        {
                            MsgId = msgIdNode.InnerText,
                            CreDtTm = creDtTmNode.InnerText,
                            RltdRef = RltdRefNode.InnerText,
                            Sts = statusData == null || statusData == "" ? "Invalid Status/Missing" : statusData,
                            RespStatus = 0,
                            RespMessage = "Success",
                        };

                    }
                    else
                        throw new Exception("Error parsing the XML. Required elements not found.");

                    ////// Parse and extract information from the XML 
                    ////// Parse and extract information from the XML
                    ////// Create a namespace manager to handle XML namespaces
                    ////XmlNamespaceManager nsManager = new XmlNamespaceManager(xmlDoc.NameTable);
                    ////nsManager.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
                    ////nsManager.AddNamespace("iso", "urn:iso:std:iso:20022:tech:xsd:acmt.006.001.06");

                    ////// Parse and extract information from the XML
                    ////XmlNode msgIdNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:MsgId/iso:Id", nsManager);
                    ////XmlNode creDtTmNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:MsgId/iso:CreDtTm", nsManager);
                    ////XmlNode RltdRefNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:RltdRef/iso:Ref", nsManager);
                    ////XmlNode stsNode = xmlDoc.SelectSingleNode("//iso:Document/iso:AcctMgmtStsRpt/iso:StsRpt/iso:Sts/iso:Sts", nsManager);


                    ////if (msgIdNode != null && creDtTmNode != null && stsNode != null)
                    ////{
                    ////    string messageId = msgIdNode.InnerText;
                    ////    string creationDateTime = creDtTmNode.InnerText;
                    ////    string RltdRef  = RltdRefNode.InnerText;
                    ////    string status = stsNode.InnerText;

                    ////    Console.WriteLine("Message ID: " + messageId);
                    ////    Console.WriteLine("Rltd Ref: " + RltdRef);
                    ////    Console.WriteLine("Creation Date and Time: " + creationDateTime);
                    ////    Console.WriteLine("Status: " + status);

                    ////}
                    ////else
                    ////{
                    ////    Console.WriteLine("Error parsing the XML. Required elements not found.");
                    ////}
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Test");
                }
                ////var resp = new Access_Accountstatusresponse();
                ////string xmlfile = txtXml.Text.Trim();
                ////string xmlDataReceive = txtXml.Text.Trim();
                ////XmlDocument docresp = new XmlDocument();
                ////try
                ////{
                ////    docresp.LoadXml(xmlfile);
                ////}
                ////catch(Exception ex)
                ////{
                ////    MessageBox.Show(ex.ToString(), "Test");
                ////}
                ////XmlNodeList MsgIdNode = docresp.GetElementsByTagName("MsgId");
                ////string MessageId = "";
                ////if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].InnerText;
                ////XmlNodeList AcctIdNode = docresp.GetElementsByTagName("AcctId");
                ////string AccountNo = "";
                ////if (AcctIdNode.Count == 1) AccountNo = AcctIdNode[0].InnerText;
                ////XmlNodeList AcctCcyNode = docresp.GetElementsByTagName("Ccy");
                ////string Ccy = "";
                ////if (AcctCcyNode.Count == 1) Ccy = AcctCcyNode[0].InnerText;
                ////XmlNodeList FinInstnIdNode = docresp.GetElementsByTagName("FinInstnId");
                ////string BankCode = "";
                ////if (FinInstnIdNode.Count == 1) BankCode = FinInstnIdNode[0].InnerText;
                ////XmlNodeList AcctNameNode = docresp.GetElementsByTagName("Nm");
                ////string AccountName = "";
                ////if (AcctNameNode.Count == 1) AccountName = AcctNameNode[0].InnerText;
                ////XmlNodeList MobNbNode = docresp.GetElementsByTagName("MobNb");
                ////string MobileNo = "";
                ////if (MobNbNode.Count == 1) MobileNo = MobNbNode[0].InnerText;
                ////XmlNodeList EmailAdrNode = docresp.GetElementsByTagName("EmailAdr");
                ////string EmailAddress = "";
                ////if (EmailAdrNode.Count == 1) EmailAddress = EmailAdrNode[0].InnerText;

                //////Proxyname
                ////string proxyName = "";
                ////var ProxyNodeList = docresp.GetElementsByTagName("PrvtId");
                ////foreach (XmlNode ProxyNode in ProxyNodeList)
                ////{
                ////    var ProxyOtherNodeList = ProxyNode.SelectSingleNode("Othr");
                ////    proxyName = "";
                ////    if (ProxyOtherNodeList != null)
                ////    {
                ////        proxyName = ProxyOtherNodeList.FirstChild.InnerText;
                ////    }
                ////}

                ////XmlNodeList PrtryNode = docresp.GetElementsByTagName("Prtry");
                ////string RespMessage = "Successful";
                ////if (PrtryNode.Count == 1) RespMessage = PrtryNode[0].InnerText;

                ////var resp2 = new APIAccountLookUpResponse2
                ////{
                ////    OrgMsgId = MessageId,
                ////    TxnNo = "",
                ////    msgid = MessageId,
                ////    accno = AccountNo,
                ////    ccy = Ccy,
                ////    accname = AccountName,
                ////    mobnb = MobileNo,
                ////    emailadr = EmailAddress,
                ////    bankid = BankCode,
                ////    RespMessage = RespMessage,
                ////    proxyid = proxyName,
                ////    RespStatus = AccountNo == null || AccountNo == "" ? 2 : 0
                ////};
                //string Code = "";
                //string customerID = "";
                //string Message = "";

                //XmlNodeList CodeNode = docresp.GetElementsByTagName("Code");
                //if (CodeNode.Count == 1)
                //    Code = CodeNode[0].InnerText;

                //XmlNodeList customerIDNode = docresp.GetElementsByTagName("customerID");
                //if (customerIDNode.Count == 1)
                //    customerID = customerIDNode[0].InnerText;

                //XmlNodeList MessageNode = docresp.GetElementsByTagName("Message");
                //if (MessageNode.Count == 1)
                //    Message = MessageNode[0].InnerText;

                //if (Code.Trim() == "00") //Success
                //{
                //    resp.respStatus = 0;
                //    resp.respMessage = Message;
                //    resp.accno = customerID;
                //    resp.respdata = xmlDataReceive;
                //}
                //else //CBS Error
                //{
                //    resp.respStatus = 1;
                //    resp.respMessage = Message;
                //    resp.accno = customerID;
                //    resp.respdata = xmlDataReceive;
                //}


                //XmlNodeList AcctIdNode = docresp.GetElementsByTagName("AcctId");
                //string AccountNo = "";
                //if (AcctIdNode.Count == 1) AccountNo = AcctIdNode[0].InnerText;
                //XmlNodeList AcctCcyNode = docresp.GetElementsByTagName("Ccy");
                //string Ccy = "";
                //if (AcctCcyNode.Count == 1) Ccy = AcctCcyNode[0].InnerText;
                //XmlNodeList FinInstnIdNode = docresp.GetElementsByTagName("FinInstnId");
                //string BankCode = "";
                //if (FinInstnIdNode.Count == 1) BankCode = FinInstnIdNode[0].InnerText;
                //XmlNodeList AcctNameNode = docresp.GetElementsByTagName("Nm");
                //string AccountName = "";
                //if (AcctNameNode.Count == 1) AccountName = AcctNameNode[0].InnerText;
                //XmlNodeList MobNbNode = docresp.GetElementsByTagName("MobNb");
                //string MobileNo = "";
                //if (MobNbNode.Count == 1) MobileNo = MobNbNode[0].InnerText;
                //XmlNodeList EmailAdrNode = docresp.GetElementsByTagName("EmailAdr");
                //string EmailAddress = "";
                //if (EmailAdrNode.Count == 1) EmailAddress = EmailAdrNode[0].InnerText;


                //Proxyname
                //string proxyName = "";
                //XmlNodeList ProxyNodeList = docresp.SelectNodes("Document//RtrAcct//RptOrErr//AcctRpt//AcctOrErr//Acct//Ownr//Id//PrvtId//Othr");
                //foreach (XmlNode ProxyNode in ProxyNodeList)
                //{ 
                //    proxyName = ProxyNode.Name; 
                //}

                //var ProxyNodeList = docresp.GetElementsByTagName("PrvtId");
                //foreach (XmlNode ProxyNode in ProxyNodeList)
                //{
                //    var ProxyNodeList2 = ProxyNode.SelectSingleNode("Othr");
                //    proxyName = ProxyNodeList2.FirstChild.InnerText;

                //}

                //XmlNodeList PrtryNode = docresp.GetElementsByTagName("Prtry");
                //string RespMessage = "Successful";
                //if (PrtryNode.Count == 1) RespMessage = PrtryNode[0].InnerText;

                ////proxyName = PrtryNode[0].InnerText;
                //var resp = new APIAccountLookUpResponse
                //{
                //    OrgMsgId = MessageId,
                //    TxnNo = MessageId,
                //    msgid = MessageId,
                //    accno = AccountNo,
                //    ccy = Ccy,
                //    accname = AccountName,
                //    mobnb = MobileNo,
                //    emailadr = EmailAddress,
                //    bankid = BankCode,
                //    RespMessage = RespMessage,
                //    proxyid = proxyName,
                //    RespStatus = AccountNo == null || AccountNo == "" ? 2 : 0
                //};
            }

        }

        public class FIToFICstmrCdtTrf : BaseResponse
        {
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string NbOfTxs { get; set; }
            public string SttlmInf { get; set; }
            public string InstgAgt { get; set; }
            public string InstdAgt { get; set; }
            public string InstrId { get; set; }
            public string EndToEndId { get; set; }
            public string TxId { get; set; }
            public string CtgyPurp { get; set; }
            public string IntrBkSttlmAmt { get; set; }
            public string Ccy { get; set; }
            public string IntrBkSttlmDt { get; set; }
            public string ChrgBr { get; set; }
            public string InitgPtyNm { get; set; }
            public string InitgPtyId { get; set; }
            public string InitgPtySchmeNm { get; set; }
            public string DbtrNm { get; set; }
            public string DbtrAcctId { get; set; }
            public string DbtrAgt { get; set; }
            public string CdtrAgt { get; set; }
            public string CdtrNm { get; set; }
            public string CdtrAcct { get; set; }
            public string Purp { get; set; }
            public string Ustrd { get; set; }
            public string StrdCdOrPrtry { get; set; }
            public string StrdNb { get; set; }
            public string RltdDt { get; set; }
        }
        public class BaseResponse
        {
            [NotMapped, JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [NotMapped, JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [NotMapped, JsonProperty("respdata")]
            public string respdata { get; set; }

            public int Code { get; set; }

        }
        #region  acmt_006_001_06
        public class AppHdr
        {
            public string xmlns;
        }

        public class MsgId
        {
            public string Id;
            public DateTime CreDtTm;
        }

        public class RltdRef
        {
            public string Ref;
        }

        public class Status
        {
            public string Sts;
        }

        public class StsRpt
        {
            public Status Sts;
        }

        public class AcctMgmtStsRpt : APIBaseEntity
        {
            public string MsgId { get; set; }
            public string CreDtTm { get; set; }
            public string RltdRef { get; set; }
            public string Sts { get; set; }
        }

        public class Document
        {
            public AcctMgmtStsRpt AcctMgmtStsRpt;
            public string xmlns;
            public string xsi;
            public string schemaLocation;
            public string text;
        }

        public class BusinessMessage : BaseResponse
        {
            public AppHdr AppHdr;
            public Document Document;
        }
        #endregion

        public class APIAccountLookUpResponse2 : APIBaseEntity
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
        public class Access_Accountstatusresponse
        {

            [JsonProperty("txnid")]
            public string txnid { get; set; }

            [JsonProperty("accno")]
            public string accno { get; set; }

            [JsonProperty("orgtxnid")]
            public string orgtxnid { get; set; }

            [JsonProperty("respStatus")]
            public int respStatus { get; set; }

            [JsonProperty("respMessage")]
            public string respMessage { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }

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
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void cmdsignaturevalid_Click(object sender, EventArgs e)
        {

            try
            {
                ////--- Generate signature
                ////Encoding encoding = Encoding.GetEncoding("iso-8859-1"); 
                //string signature = DateTime.UtcNow.ToString("yyMMddHHmmss") + appKey;
                //signature = Convert.ToBase64String(encoding.GetBytes(signature));

                ////    //--- Creare auth header
                //var authHeader = string.Format("{0}{1}{2}", appId.Length.ToString().PadLeft(3, '0'), appId, signature);

                //var authHeaderData = Convert.ToBase64String(encoding.GetBytes(authHeader));

                var header = txtsignature.Text.Trim();

                Encoding encoding = Encoding.GetEncoding("iso-8859-1");

                //////--- Get raw header
                ////string authHeader = encoding.GetString(Convert.FromBase64String(header));

                //////--- Get token details
                ////string tokenLen = authHeader.Substring(0, 2);
                ////string tokenCode = authHeader.Substring(2, Convert.ToInt32(tokenLen));
                ////string authToken = authHeader.Substring((2 + tokenCode.Length)); 

                ////--- Get App Id
                //string authHeader = encoding.GetString(Convert.FromBase64String(header));
                //string appIdLen = authHeader.Substring(0, 3);
                //string appId = authHeader.Substring(3, Convert.ToInt32(appIdLen));

                ////--- Get and decode signature
                //string signature = authHeader.Substring((3 + appId.Length));
                //signature = encoding.GetString(Convert.FromBase64String(signature));
                //string timestamp = signature.Substring(0, 12);
                //string appKey = signature.Substring(12);

                //Encoding encoding = Encoding.GetEncoding("iso-8859-1");
                //string signature = DateTime.UtcNow.ToString("yyMMddHHmmss") + appKey;
                // string signature1 = "2211161454007Ue4mlyY3wPj9OGBuwb3ccYs46xXxJ+CgH9G/MafIRA=";
                // string appId = "9ab2db5a29644f49bcc1b5ec0552f663";
                // var signature2 = encoding.GetBytes(signature1);
                //string  signature = Convert.ToBase64String(signature2);

                // var authHeader = string.Format("{0}{1}{2}", appId.Length.ToString().PadLeft(3, '0'), appId, signature);

                // var authHeader2=Convert.ToBase64String(encoding.GetBytes(authHeader));

                //Encoding encoding = Encoding.GetEncoding("iso-8859-1");

                //--- Get App Id
                string authHeader = encoding.GetString(Convert.FromBase64String(header));
                string appIdLen = authHeader.Substring(0, 3);
                string appId = authHeader.Substring(3, Convert.ToInt32(appIdLen));

                //--- Get and decode signature
                string signature = authHeader.Substring((3 + appId.Length));
                signature = encoding.GetString(Convert.FromBase64String(signature));
                string timestamp = signature.Substring(0, 12);
                string appKey = signature.Substring(12);

                //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:authHeader ", authHeader);
                //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:appIdLen ", appIdLen);
                //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:appId ", appId);
                //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:appKey ", appKey);
                //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:timestamp ", timestamp);
                //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:signature ", signature);
            }
            catch (Exception ex)
            {

            }
        }
    }
}
