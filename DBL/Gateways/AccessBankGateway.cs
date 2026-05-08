using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static OrionGate.DBL.Util;
namespace OrionGate.DBL.Gateways
{
    public class AccessBankGateway
    {
        public string logFile { get; set; }
        public AccessBankGateway(string logfile)
        {
            logFile = logfile;
        }

        #region public methods
        public async Task<Access_AccountstatusresponseModel> CustomerAccountStatusRequestAsync(Access_AccountstatusrequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new Access_AccountstatusresponseModel();
                //AccessBankGateway.CustomerAccountStatusRequestAsync()
                try
                {
                    string xmlDataReceive = "";
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    HttpWebRequest accessrequest = (HttpWebRequest)WebRequest.Create(new Uri(req.Post_Url.Trim()));
                    accessrequest.Method = "POST";
                    accessrequest.ContentType = "text/xml";
                    accessrequest.ContentLength = byteArray.Length;
                    ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    try
                    {
                        using (Stream os = accessrequest.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        try
                        {

                            HttpWebResponse response = (HttpWebResponse)accessrequest.GetResponse();
                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                xmlDataReceive = reader.ReadToEnd();
                            }
                            //DeSerialization 
                            if (xmlDataReceive == null)
                            {
                                throw new Exception("No Response from CBS");
                            }
                            else
                            {
                                Log.Infor(logFile, "Bl.AccessBankGateway.CustomerAccountStatusRequestAsync()-Response : ", xmlDataReceive.ToString());
                                XmlDocument docresp = new XmlDocument();
                                docresp.LoadXml(xmlDataReceive);
                                string Code = "";
                                string customerID = "";
                                string Message = "";

                                XmlNodeList CodeNode = docresp.GetElementsByTagName("Code");
                                if (CodeNode.Count == 1)
                                    Code = CodeNode[0].InnerText;

                                XmlNodeList customerIDNode = docresp.GetElementsByTagName("customerID");
                                if (customerIDNode.Count == 1)
                                    customerID = customerIDNode[0].InnerText;

                                XmlNodeList MessageNode = docresp.GetElementsByTagName("Message");
                                if (MessageNode.Count == 1)
                                    Message = MessageNode[0].InnerText;

                                if (Code.Trim() == "00") //Success
                                {
                                    resp.RespStatus = 0;
                                    resp.RespMessage = Message;
                                    resp.accno = customerID;
                                    resp.respdata = xmlDataReceive;
                                }
                                else //CBS Error
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = Message;
                                    resp.accno = customerID;
                                    resp.respdata = xmlDataReceive;
                                }
                            }
                        }
                        catch (WebException wex)
                        {
                            if (wex.Response == null)
                            {
                                resp.RespMessage = wex.Message;
                                resp.respdata = wex.Message;
                                resp.RespStatus = 2;

                            }
                            else
                            {
                                using (var stream = wex.Response.GetResponseStream())
                                {
                                    using (var reader = new StreamReader(stream))
                                    {
                                        string respContent = reader.ReadToEnd();
                                        if (!string.IsNullOrEmpty(respContent))
                                        {
                                            resp.RespMessage = respContent;
                                            resp.RespStatus = 2;
                                            resp.respdata = respContent;
                                        }
                                        else
                                        {
                                            //xmlDataReceive = wex.Message;
                                            resp.RespMessage = wex.Message;
                                            resp.respdata = wex.Message;
                                            resp.RespStatus = 2;
                                        }
                                    }
                                }
                            }
                            resp.respdata = xmlDataReceive;
                            resp.RespStatus = 2;
                            resp.RespMessage = wex.Message;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(logFile, "Bl.AccessBankGateway.CustomerAccountStatusRequestAsync()-Error :1 ", ex);
                        resp.RespMessage = ex.Message;
                        resp.respdata = ex.Message;
                        resp.RespStatus = 2;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.AccessBankGateway.CustomerAccountStatusRequestAsync()-Error : 2", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = ex.Message;
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }
        public async Task<Access_PaymentResponseModel> PostTxnToCBSAsync(Access_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new Access_PaymentResponseModel();
                try
                {
                    string xmlDataReceive = string.Empty;
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    StreamWriter writer = null;
                    HttpWebRequest AccessBankrequest = (HttpWebRequest)WebRequest.Create(new Uri(req.Post_Url.Trim()));
                    AccessBankrequest.Method = "POST";
                    AccessBankrequest.ContentType = "text/xml";
                    AccessBankrequest.ContentLength = byteArray.Length;
                    ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                    try
                    {
                        using (Stream os = AccessBankrequest.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        try
                        {
                            HttpWebResponse response = (HttpWebResponse)AccessBankrequest.GetResponse();
                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                xmlDataReceive = reader.ReadToEnd();
                            }
                            if (xmlDataReceive == null)
                            {
                                throw new Exception("No Response from CBS");
                            }
                            else
                            {
                                Log.Infor(logFile, "Bl.AccessBankGateway.PostTxnToCBSAsync()-Response", xmlDataReceive.ToString());
                                XmlDocument docresp = new XmlDocument();
                                docresp.LoadXml(xmlDataReceive);
                                string Code = "";
                                string Message = "";
                                string MsgId = "";

                                XmlNodeList CodeNode = docresp.GetElementsByTagName("Code");
                                if (CodeNode.Count == 1)
                                    Code = CodeNode[0].InnerText;
                                MsgId = Code;

                                XmlNodeList MessageNode = docresp.GetElementsByTagName("Message");
                                if (MessageNode.Count == 1)
                                    Message = MessageNode[0].InnerText;

                                if (Code.Trim() == "00") //Success
                                {
                                    resp.RespStatus = 0;
                                    resp.RespMessage = Message;
                                    resp.MsgId = MsgId;
                                    resp.respdata = xmlDataReceive;
                                }
                                else //CBS Error
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = Message;
                                    resp.MsgId = MsgId;
                                    resp.respdata = xmlDataReceive;
                                }
                            }
                        }
                        catch (WebException wex)
                        {
                            if (wex.Response == null)
                            {
                                resp.RespMessage = wex.Message;
                                resp.respdata = wex.Message;
                                resp.RespStatus = 2;
                            }
                            else
                            {
                                using (var stream = wex.Response.GetResponseStream())
                                {
                                    using (var reader = new StreamReader(stream))
                                    {
                                        string respContent = reader.ReadToEnd();
                                        if (!string.IsNullOrEmpty(respContent))
                                        {
                                            resp.RespMessage = respContent;
                                            resp.respdata = respContent;
                                            resp.RespStatus = 2;
                                        }
                                        else
                                        {
                                            resp.respdata = wex.Message;
                                            resp.RespMessage = wex.Message;
                                            resp.RespStatus = 2;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex2)
                    {
                        Log.Error(logFile, "Bl.AccessBankGateway.PostTxnToCBSAsync()-Error : ", ex2);
                        resp.RespMessage = ex2.Message;
                        resp.respdata = ex2.Message;
                        resp.RespStatus = 2;
                    }
                    finally
                    {
                        if (writer != null)
                            writer.Close();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.AccessBankGateway.PostTxnToCBSAsync()-Error ", ex);
                    resp.RespStatus = 3;
                    resp.respdata = ex.Message;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });
        }


        public async Task<BaseResponse> CallbackRequestAsync(Access_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new BaseResponse();
                try
                {
                    string xmlDataReceive = "";
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    HttpWebRequest accessrequest = (HttpWebRequest)WebRequest.Create(new Uri(req.Post_Url.Trim()));
                    accessrequest.Method = "POST";
                    accessrequest.ContentType = "application/json";
                    accessrequest.ContentLength = byteArray.Length;
                    ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    try
                    {

                        using (Stream os = accessrequest.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        try
                        {

                            HttpWebResponse response = (HttpWebResponse)accessrequest.GetResponse();
                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                xmlDataReceive = reader.ReadToEnd();
                            }
                            if (xmlDataReceive == null)
                            {
                                throw new Exception("No Response from CBS");
                            }
                            else
                            {
                                Log.Infor(logFile, "Bl.AccessBankGateway.CallbackRequestAsync()-Response : ", xmlDataReceive.ToString());
                                resp.RespStatus = 0;
                                resp.RespMessage = xmlDataReceive;
                                resp.respdata = xmlDataReceive;
                                return resp;
                            }
                        }
                        catch (WebException wex)
                        {
                            if (wex.Response == null)
                            {
                                resp.RespMessage = wex.Message;
                                resp.respdata = wex.Message;
                                resp.RespStatus = 2;

                            }
                            else
                            {
                                using (var stream = wex.Response.GetResponseStream())
                                {
                                    using (var reader = new StreamReader(stream))
                                    {
                                        string respContent = reader.ReadToEnd();
                                        if (!string.IsNullOrEmpty(respContent))
                                        {
                                            resp.RespMessage = respContent;
                                            resp.RespStatus = 2;
                                            resp.respdata = respContent;
                                        }
                                        else
                                        {
                                            //xmlDataReceive = wex.Message;
                                            resp.RespMessage = wex.Message;
                                            resp.respdata = wex.Message;
                                            resp.RespStatus = 2;
                                        }
                                    }
                                }
                            }
                            resp.respdata = xmlDataReceive;
                            resp.RespStatus = 2;
                            resp.RespMessage = wex.Message;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(logFile, "Bl.AccessBankGateway.CallbackRequestAsync()-Error :1 ", ex);
                        resp.RespMessage = ex.Message;
                        resp.respdata = ex.Message;
                        resp.RespStatus = 2;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.AccessBankGateway.CallbackRequestAsync()-Error : 2", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = ex.Message;
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }

        #endregion

        #region Private methods

        #endregion

        #region Models
        public class BaseResponse
        {
            [NotMapped]
            public int RespStatus { get; set; }

            [NotMapped]
            public string RespMessage { get; set; }

            [NotMapped]
            public string respdata { get; set; }

            public int Code { get; set; }

        }
        public class Access_PaymentRequestModel
        {
            public string Post_Url { get; set; }
            public string PostData { get; set; }
        }
        public class Access_PaymentResponseModel
        {

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [JsonProperty("txnid")]
            public string txnid { get; set; }

            [JsonProperty("orgtxnid")]
            public string orgtxnid { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }

            [JsonProperty("msgId")]
            public string MsgId { get; set; }
        }
        public class Access_AccountstatusrequestModel
        {
            public string Post_Url { get; set; }
            public string PostData { get; set; }
        }

        public class Access_AccountstatusresponseModel
        {

            [JsonProperty("txnid")]
            public string txnid { get; set; }

            [JsonProperty("accno")]
            public string accno { get; set; }

            [JsonProperty("orgtxnid")]
            public string orgtxnid { get; set; }

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }

        }
        #endregion
    }
}
