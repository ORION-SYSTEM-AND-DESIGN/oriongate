using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using static OrionGate.DBL.Util;


namespace OrionGate.DBL.Gateways
{
    public class MTNGateway
    {
        public string logFile { get; set; }
        public MTNGateway(string logfile)
        {
            logFile = logfile;
        }
        #region public methods

        public async Task<MTN_Gettransactionstatusresponse> ProcessTransactionStatusRequest(MTN_gettransactionstatusrequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new MTN_Gettransactionstatusresponse();
                try
                {
                    string xmlDataReceive = "";
                    string encoded = Convert.ToBase64String(System.Text.Encoding.GetEncoding("ISO-8859-1").GetBytes(req.MTN_Username.Trim() + ":" + req.MTN_Password.Trim()));
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.MTN_jsonData);
                    //Load Certs
                    X509Certificate2 cert = new X509Certificate2(req.CertPathpfx_, req.CertPwdpfx_);
                    HttpWebRequest MTNrequest = (HttpWebRequest)WebRequest.Create(new Uri(req.MTN_Url.Trim()));
                    MTNrequest.Method = "POST";
                    MTNrequest.ContentType = "application/xml";
                    MTNrequest.Headers.Add("Authorization", "Basic " + encoded);
                    MTNrequest.ContentLength = byteArray.Length;
                    MTNrequest.ClientCertificates.Add(cert);
                    ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    try
                    {
                        using (Stream os = MTNrequest.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        try
                        {
                            HttpWebResponse response = (HttpWebResponse)MTNrequest.GetResponse();
                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                xmlDataReceive = reader.ReadToEnd();
                            }
                            if (response.StatusCode == HttpStatusCode.OK)
                            {
                                resp.RespMessage = "SUCCESS";
                                resp.RespStatus = 0;
                                return resp;
                            }
                            //check reject response before serializaing
                            if (xmlDataReceive.Contains("Request Rejected"))
                            {
                                resp.RespMessage = xmlDataReceive;
                                resp.RespStatus = 2;
                            }
                            else //XmlSerializer
                            {
                                try
                                {
                                    XmlSerializer serializer = new XmlSerializer(typeof(MTN_Gettransactionstatusresponse));
                                    using (StringReader reader = new StringReader(xmlDataReceive))
                                    {
                                        try
                                        {
                                            resp = (MTN_Gettransactionstatusresponse)serializer.Deserialize(reader);
                                            resp.RespMessage = resp.Status == null ? "NO Status" : resp.Status;
                                        }
                                        catch
                                        {
                                            try
                                            {
                                                var resperror = new MTN_ErrorResponse();
                                                using (StringReader readererror = new StringReader(xmlDataReceive))
                                                {
                                                    XmlSerializer serializer2 = new XmlSerializer(typeof(MTN_ErrorResponse));
                                                    resperror = (MTN_ErrorResponse)serializer2.Deserialize(readererror);
                                                    resp.RespMessage = resperror.Errorcode == null ? "NO Status" : resperror.Errorcode;
                                                    resp.Status = resperror.Errorcode;
                                                }
                                            }
                                            catch (Exception exser)
                                            {
                                                resp.RespMessage = exser.Message;
                                                resp.RespStatus = 2;
                                            }
                                        }

                                    }
                                }
                                catch (Exception ex)
                                {
                                    resp.RespMessage = "Request failed due to an error!";
                                    resp.RespStatus = 2;
                                    Log.Error(logFile, "MTNGateway.ProcessTransactionStatusRequest()-Response Serialization", ex);
                                }
                            }
                            resp.respdata = xmlDataReceive;
                        }
                        catch (WebException wex)
                        {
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
                                            //xmlDataReceive = wex.Message;
                                            resp.RespMessage = wex.Message;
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
                        Log.Error(logFile, "MTNGateway.ProcessTransactionStatusRequest()-Error 1", ex);
                        resp.RespMessage = "Request failed due to an error!";
                        resp.RespStatus = 2;
                        resp.respdata = ex.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "MTNGateway.ProcessTransactionStatusRequest()-Error 2 : ", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = "Request failed due to an error!";
                    resp.respdata = ex.ToString();
                }
                return resp;
            });
        }
        public async Task<MTN_PaymentResponseModel> Payment_Confirmation_Inbound_CallAsync(MTN_PaymentRequestModel req)
        {
            var resp = new MTN_PaymentResponseModel();
            try
            {
                string agentURL = req.MTN_Url.Trim();
                string agentUser = req.MTN_Username.Trim();
                string agentPass = req.MTN_Password.Trim();
                //Log.Infor(logFile, "MTNGateway.Payment_Confirmation_Inbound_CallAsync()", req.MTN_Username + "->" + req.MTN_Password +
                //    ":" + req.MTN_Url + ":" + req.MTN_jsonData);
                X509Certificate2 cert = new X509Certificate2(req.CertPathpfx_, req.CertPwdpfx_);
                //Log.Infor(logFile, "MTNGateway.Payment_Confirmation_Inbound_CallAsync()-certificate", req.CertPathpfx_ + "->" + req.CertPwdpfx_);
                //Log.Infor(logFile, "MTNGateway.Payment_Confirmation_Inbound_CallAsync()-certificate", cert.ToString());

                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(agentUser + ":" + agentPass));
                byte[] byteArray = Encoding.UTF8.GetBytes(req.MTN_jsonData);

                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(req.MTN_Url, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = req.MTN_jsonData;

                    //--- Make request
                    var result = await restApi.SendRequestMTNAsync(postJson, cert, RestApiClient.ContentType.JSON);

                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        if (result.Data.Contains("Request Rejected"))
                        {
                            resp.RespMessage = result.Data;
                            resp.RespStatus = 2;
                            resp.respdata = result.Data;
                        }
                        else
                        {
                            resp.RespMessage = result.Data;
                            resp.RespStatus = 0;
                            resp.respdata = result.Data;
                        }
                        return resp;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "MTNGateway.Payment_Confirmation_Inbound_CallAsync()", result.Data + " " + result.Exception);
                        resp.RespMessage = "Request failed due to an error!";
                        resp.RespStatus = 1;
                        resp.respdata = result.Data + " " + result.Exception;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "MMTNGateway.Payment_Confirmation_Inbound_CallAsync()_Error", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.ToString();
            }
            return resp;
        }
        public async Task<MTN_PaymentResponseModel> Payment_Reversal_Inbound_CallAsync(MTN_PaymentRequestModel req)
        {
            var resp = new MTN_PaymentResponseModel();
            try
            {
                string agentURL = req.MTN_Url.Trim();
                string agentUser = req.MTN_Username.Trim();
                string agentPass = req.MTN_Password.Trim();
                X509Certificate2 cert = new X509Certificate2(req.CertPathpfx_, req.CertPwdpfx_);
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(agentUser + ":" + agentPass));
                byte[] byteArray = Encoding.UTF8.GetBytes(req.MTN_jsonData);

                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(req.MTN_Url, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = req.MTN_jsonData;

                    //--- Make request
                    var result = await restApi.SendRequestMTNAsync(postJson, cert, RestApiClient.ContentType.JSON);

                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        if (result.Data.Contains("Request Rejected"))
                        {
                            resp.RespMessage = result.Data;
                            resp.RespStatus = 2;
                            resp.respdata = result.Data;
                        }
                        else
                        {
                            resp.RespMessage = result.Data;
                            resp.RespStatus = 0;
                            resp.respdata = result.Data;
                        }

                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "MTNGateway.Payment_Reversal_Inbound_CallAsync()", result.Data + " " + result.Exception);
                        resp.RespMessage = "Request failed due to an error!";
                        resp.RespStatus = 1;
                        resp.respdata = result.Data + " " + result.Exception;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "MMTNGateway.Payment_Reversal_Inbound_CallAsync()_Error", ex);
                resp.RespStatus = 3;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.ToString();
            }
            return resp;

        }

        public async Task<MTN_PaymentResponseModel> Receiving_Money_from_Providers_Inbound_CallAsync(MTN_PaymentRequestModel req)
        {
            var resp = new MTN_PaymentResponseModel();
            try
            {
                string agentURL = req.MTN_Url.Trim();
                string agentUser = req.MTN_Username.Trim();
                string agentPass = req.MTN_Password.Trim();
                X509Certificate2 cert = new X509Certificate2(req.CertPathpfx_, req.CertPwdpfx_);
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(agentUser + ":" + agentPass));
                byte[] byteArray = Encoding.UTF8.GetBytes(req.MTN_jsonData);

                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(req.MTN_Url, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = req.MTN_jsonData;

                    //--- Make request
                    var result = await restApi.SendRequestMTNAsync(postJson, cert, RestApiClient.ContentType.JSON);

                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        if (result.Data.Contains("Request Rejected"))
                        {
                            resp.RespMessage = result.Data;
                            resp.RespStatus = 2;
                            resp.respdata = result.Data;
                        }
                        else
                        {
                            //resp.RespMessage = result.Data;
                            //resp.RespStatus = 0;
                            resp = JsonConvert.DeserializeObject<MTN_PaymentResponseModel>(result.Data);
                            resp.respdata = result.Data;
                        }

                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "MTNGateway.Receiving_Money_from_Providers_Inbound_CallAsync()", result.Data + " " + result.Exception);
                        resp.RespMessage = "Request failed due to an error!";
                        resp.RespStatus = 1;
                        resp.respdata = result.Data + " " + result.Exception;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "MMTNGateway.Receiving_Money_from_Providers_Inbound_CallAsync()_Error", ex);
                resp.RespStatus = 3;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.ToString();
            }
            return resp;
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
        public class MTN_PaymentRequestModel
        {

            public string MTN_Url { get; set; }
            public string MTN_Username { get; set; }
            public string MTN_Password { get; set; }
            public string MTN_jsonData { get; set; }
            public string CertPathpfx_ { get; set; }
            public string CertPwdpfx_ { get; set; }
        }
        public class MTN_PaymentResponseModel
        {

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [JsonProperty("msgId")]
            public string MsgId { get; set; }

            [JsonProperty("txSts")]
            public string TxSts { get; set; }
            [JsonProperty("txnNo")]
            public string TxnNo { get; set; }

            [JsonProperty("orgMsgId")]
            public string OrgMsgId { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }

        }
        public class MTN_gettransactionstatusrequestModel
        {
            public string CertPathpfx_ { get; set; }
            public string CertPwdpfx_ { get; set; }
            public string MTN_Url { get; set; }
            public string MTN_Username { get; set; }
            public string MTN_Password { get; set; }
            public string MTN_jsonData { get; set; }
        }


        [XmlRoot(ElementName = "gettransactionstatusresponse", Namespace = "http://www.ericsson.com/em/emm/financial/v1_2")]
        public class MTN_Gettransactionstatusresponse
        {

            [XmlElement(ElementName = "financialtransactionid", Namespace = "")]
            public string Financialtransactionid { get; set; }

            [XmlElement(ElementName = "status", Namespace = "")]
            public string Status { get; set; }

            [XmlElement(ElementName = "providertransactionid", Namespace = "")]
            public string Providertransactionid { get; set; }

            [XmlAttribute(AttributeName = "ns0", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string Ns0 { get; set; }

            [XmlText]
            public string Text { get; set; }

            public int RespStatus { get; set; }
            public string RespMessage { get; set; }
            public string respdata { get; set; }
        }


        [XmlRoot(ElementName = "errorResponse", Namespace = "http://www.ericsson.com/lwac")]
        public class MTN_ErrorResponse
        {

            [XmlAttribute(AttributeName = "ns0", Namespace = "http://www.w3.org/2000/xmlns/")]
            public string Ns0 { get; set; }

            [XmlAttribute(AttributeName = "errorcode", Namespace = "")]
            public string Errorcode { get; set; }
            public int RespStatus { get; set; }
            public string RespMessage { get; set; }
        }

        #endregion
    }
}
