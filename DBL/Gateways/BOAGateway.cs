using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Gateways
{
    public class BOAGateway
    {

        public string logFile { get; set; }
        public BOAGateway(string logfile)
        {
            logFile = logfile;
        }

        #region public methods

        public async Task<GetAccountInfoResponseModel> CustomerAccountStatusRequestAsync(BOAPaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new GetAccountInfoResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    string xmlDataReceive = "";
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.AccUrl))
                        throw new Exception("Account Validation URL is Null");
                    if (string.IsNullOrEmpty(req.AccData))
                        throw new Exception("Account Validation Request is Null");
                    try
                    {
                        //Post to CBS
                        Log.Infor(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync() " + req.TxnId, req.AccUrl + "-" + req.AccData);
                        byte[] byteArray = Encoding.UTF8.GetBytes(req.AccData);
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.AccUrl));
                        request.Method = "POST";
                        request.ContentType = "text/xml;charset=\"utf-8\"";
                        request.Accept = "text/xml";
                        request.ContentLength = byteArray.Length;
                        request.KeepAlive = true;
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                        using (Stream os = request.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            xmlDataReceive = reader.ReadToEnd();
                        }
                        if (string.IsNullOrEmpty(xmlDataReceive))
                        {
                            Log.Error(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync()-Error: " + req.TxnId, "Null Response from API");
                            return new GetAccountInfoResponseModel
                            {
                                RespMessage = "Null Response from API",
                                RespStatus = 1,
                                respdata = "Null Response from API",
                                account = new account
                                {
                                    account_number = "",
                                    account_number2 = "",
                                    account_name = "",
                                    account_branch = "",
                                    account_curr = "",
                                    cptdeve_number = ""
                                }
                            };
                        }
                        else ////XmlSerializer
                        {
                            Log.Infor(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync-Response: " + req.TxnId, xmlDataReceive);
                            try
                            {
                                XmlDocument respserializer = new XmlDocument();
                                respserializer.LoadXml(xmlDataReceive);
                                XmlNodeList cptdeve_number = respserializer.GetElementsByTagName("cptdeve_number");
                                XmlNodeList account_number = respserializer.GetElementsByTagName("account_number");
                                XmlNodeList account_name = respserializer.GetElementsByTagName("account_name");
                                XmlNodeList account_curr = respserializer.GetElementsByTagName("account_curr");
                                XmlNodeList account_branch = respserializer.GetElementsByTagName("account_branch");
                                XmlNodeList account_number2 = respserializer.GetElementsByTagName("account_number2");
                                if (cptdeve_number[0].InnerXml != null)
                                {
                                    resp.RespStatus = 0;
                                    resp.RespMessage = "OK";
                                    resp.respdata = xmlDataReceive;
                                    resp.account = new account
                                    {
                                        account_number = cptdeve_number[0].InnerXml,
                                        account_number2 = account_number[0].InnerXml,
                                        account_name = account_name[0].InnerXml,
                                        account_branch = account_branch[0].InnerXml,
                                        account_curr = account_curr[0].InnerXml,
                                        cptdeve_number = cptdeve_number[0].InnerXml
                                    };
                                    Log.Infor(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync()-Post-Success : " + req.TxnId, "OK");
                                }
                                else
                                {
                                    resp.RespStatus = 2;
                                    resp.RespMessage = "Account Not Found";
                                    resp.respdata = xmlDataReceive;
                                    resp.account = new account
                                    {
                                        account_number = "",
                                        account_number2 = "",
                                        account_name = "",
                                        account_branch = "",
                                        account_curr = "",
                                        cptdeve_number = ""
                                    };
                                    Log.Error(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync()-Failure : " + req.TxnId, "ERROR");
                                }
                            }
                            catch (Exception ex)
                            {
                                resp.RespMessage = ex.Message;
                                resp.RespStatus = 2;
                                Log.Error(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync-Response Serialization " + req.TxnId, ex);
                            }
                        }
                        resp.respdata = xmlDataReceive;
                    }
                    catch (WebException wex)
                    {
                        Log.Error(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync-Error : " + req.TxnId, wex);
                        if (wex.Response == null)
                        {
                            resp.RespMessage = wex.Message;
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
                                    }
                                    else
                                    {
                                        resp.RespMessage = wex.Message;
                                        resp.RespStatus = 2;
                                    }
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.BOAGateway.CustomerAccountStatusRequestAsync-Error : " + req.TxnId, ex);
                    resp = new GetAccountInfoResponseModel
                    {
                        RespStatus = 1,
                        RespMessage = ex.Message,
                        respdata = ex.Message,
                        account = new account
                        {
                            account_number = "",
                            account_number2 = "",
                            account_name = "",
                            account_branch = "",
                            account_curr = "",
                            cptdeve_number = ""
                        }
                    };
                }
                return resp;
            });
        }
        public async Task<TransferIncomingResponseModel> PostTxnToCBSAsync(BOAPaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new TransferIncomingResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.PostUrl))
                        throw new Exception("Account Validation URL is Null");
                    if (string.IsNullOrEmpty(req.PostData))
                        throw new Exception("Account Validation Request is Null");
                    try
                    {
                        string xmlDataReceive = "";
                        Log.Infor(logFile, "Bl.BOAGateway.PostTxnToCBSAsync() " + req.TxnId, req.PostUrl + "-" + req.PostData);
                        //Post to CBS 
                        byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.PostUrl));
                        request.Method = "POST";
                        request.ContentType = "text/xml;charset=\"utf-8\"";
                        request.Accept = "text/xml";
                        request.ContentLength = byteArray.Length;
                        request.KeepAlive = true;
                        ServicePointManager.Expect100Continue = true;
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                        // System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

                        using (Stream os = request.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            xmlDataReceive = reader.ReadToEnd();
                        }
                        if (string.IsNullOrEmpty(xmlDataReceive))
                        {
                            Log.Error(logFile, "Bl.BOAGateway.PostTxnToCBSAsync()-Error: " + req.TxnId, "Null Response from API");
                            return new TransferIncomingResponseModel
                            {
                                RespMessage = "Null Response from API",
                                RespStatus = 1,
                                respdata = "Null Response from API",
                                nooper_ref = "",
                                response_code = "",
                                transfer_ref = req.TxnId,
                                response_description = "Null Response from API",
                            };
                        }
                        else
                        {
                            Log.Infor(logFile, "Bl.BOAGateway.PostTxnToCBSAsync-Result: " + req.TxnId, xmlDataReceive);
                            try
                            {

                                XmlDocument respserializer = new XmlDocument();
                                respserializer.LoadXml(xmlDataReceive);
                                XmlNodeList codeTag = respserializer.GetElementsByTagName("response_code");
                                XmlNodeList messageTag = respserializer.GetElementsByTagName("response_description");
                                XmlNodeList cbsReference = respserializer.GetElementsByTagName("nooper_ref");
                                XmlNodeList transferref = respserializer.GetElementsByTagName("transfer_ref");
                                if ((codeTag[0].InnerXml != null && codeTag[0].InnerXml == "0200"))
                                {
                                    resp.RespStatus = 0;
                                    resp.RespMessage = messageTag[0].InnerXml;
                                    resp.transfer_ref = transferref[0].InnerXml;
                                    resp.nooper_ref = cbsReference[0].InnerXml;
                                    resp.response_code = codeTag[0].InnerXml; ;
                                    resp.response_description = messageTag[0].InnerXml;
                                    resp.respdata = xmlDataReceive;
                                    Log.Infor(logFile, "Bl.BOAGateway.PostTxnToCBSAsync()-Post-Success : " + req.TxnId, "OK");
                                }
                                else
                                {
                                    resp.RespStatus = 2;
                                    resp.RespMessage = messageTag[0].InnerXml;
                                    resp.transfer_ref = transferref[0].InnerXml;
                                    resp.nooper_ref = cbsReference[0] == null ? codeTag[0].InnerXml : cbsReference[0].InnerXml;
                                    resp.response_code = codeTag[0].InnerXml; ;
                                    resp.response_description = messageTag[0].InnerXml;
                                    resp.respdata = xmlDataReceive;
                                    Log.Error(logFile, "Bl.BOAGateway.PostTxnToCBSAsync()-Failure : " + req.TxnId, "ERROR");
                                }
                            }
                            catch (Exception ex)
                            {
                                resp.RespMessage = ex.Message;
                                resp.RespStatus = 2;
                                Log.Error(logFile, "Bl.BOAGateway.PostTxnToCBSAsync()-Response Serialization " + req.TxnId, ex);
                            }
                        }
                        resp.respdata = xmlDataReceive.Trim();
                    }
                    catch (WebException wex)
                    {
                        Log.Error(logFile, "Bl.BOAGateway.PostTxnToCBSAsync()-Error : " + req.TxnId, wex);
                        if (wex.Response == null)
                        {
                            resp.RespMessage = wex.Message;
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
                                    }
                                    else
                                    {
                                        resp.RespMessage = wex.Message;
                                        resp.RespStatus = 2;
                                    }
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.BOAGateway.PostTxnToCBSAsync()-Error : " + req.TxnId, ex);
                    resp = new TransferIncomingResponseModel
                    {
                        RespStatus = 1,
                        RespMessage = ex.Message,
                        respdata = ex.Message,
                    };
                }
                return resp;
            });

        }

        public async Task<BOABaseResponse> CallbackRequestAsync(BOAPaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new BOABaseResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.CallBackUrl))
                        throw new Exception("Account Validation URL is Null");
                    if (string.IsNullOrEmpty(req.CallBackData))
                        throw new Exception("Account Validation Request is Null");
                    try
                    {
                        string xmlDataReceive = "";
                        //Post to CBS 
                        Log.Infor(logFile, "Bl.BOAGateway.CallbackRequestAsync()-URL: " + req.TxnId, req.CallBackUrl + "-" + req.CallBackData);
                        byte[] byteArray = Encoding.UTF8.GetBytes(req.CallBackData);
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.CallBackUrl));
                        request.Method = "POST";
                        request.ContentType = "application/xml";
                        request.ContentLength = byteArray.Length;
                        request.KeepAlive = true;
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                        using (Stream os = request.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            xmlDataReceive = reader.ReadToEnd();
                        }
                        if (string.IsNullOrEmpty(xmlDataReceive))
                        {
                            Log.Error(logFile, "Bl.BOAGateway.CallbackRequestAsync()-Error: " + req.TxnId, "Null Response from API");
                            return new BOABaseResponse
                            {
                                RespMessage = "Null Response from API",
                                RespStatus = 1,
                                respdata = "Null Response from API"
                            };
                        }
                        else
                        {
                            Log.Infor(logFile, "Bl.BOAGateway.CallbackRequestAsync()-Result: " + req.TxnId, xmlDataReceive);
                            try
                            {
                                XmlSerializer serializer = new XmlSerializer(typeof(BOABaseResponse));
                                using (StringReader reader = new StringReader(xmlDataReceive))
                                {
                                    resp = (BOABaseResponse)serializer.Deserialize(reader);
                                }
                            }
                            catch (Exception ex)
                            {
                                resp.RespMessage = ex.Message;
                                resp.RespStatus = 2;
                                Log.Error(logFile, "Bl.BOAGateway.CallbackRequestAsync()-Response Serialization " + req.TxnId, ex);
                            }
                        }
                        resp.respdata = xmlDataReceive.Trim();
                    }
                    catch (WebException wex)
                    {
                        Log.Error(logFile, "Bl.BOAGateway.CallbackRequestAsync()-Error : " + req.TxnId, wex);
                        if (wex.Response == null)
                        {
                            resp.RespMessage = wex.Message;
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
                                    }
                                    else
                                    {
                                        resp.RespMessage = wex.Message;
                                        resp.RespStatus = 2;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.BOAGateway.CallbackRequestAsync()-Error : " + req.TxnId, ex);
                    resp.RespStatus = 1;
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
        public class BOABaseResponse
        {
            public int RespStatus { get; set; }
            public string RespMessage { get; set; }
            public string respdata { get; set; }
        }




        public class GetAccountInfoResponseModel : BOABaseResponse
        {
            public account account;
        }
        public class account
        {
            public string account_number { get; set; }
            public string cptdeve_number { get; set; }
            public string account_curr { get; set; }
            public string account_branch { get; set; }
            public string account_name { get; set; }
            public string account_number2 { get; set; }
        }

        public class BOAPaymentRequestModel
        {
            public string TxnId { get; set; }
            public string AccUrl { get; set; }
            public string AccData { get; set; }
            public string PostUrl { get; set; }
            public string PostData { get; set; }
            public string CallBackUrl { get; set; }
            public string CallBackData { get; set; }
        }
        public class TransferIncomingResponseModel : BOABaseResponse
        {
            public string transfer_ref { get; set; }
            public string nooper_ref { get; set; }
            public string response_code { get; set; }
            public string response_description { get; set; }
        }



        #endregion

    }

}
