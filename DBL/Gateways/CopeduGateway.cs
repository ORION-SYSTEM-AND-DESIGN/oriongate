using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Gateways
{
    public class CopeduGateway
    {
        public string logFile { get; set; }
        public CopeduGateway(string logfile)
        {
            logFile = logfile;
        }
        #region public methods
        public async Task<Copedu_AccountstatusresponseModel> CustomeraccountStatusRequestAsync(Copedu_AccountstatusrequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new Copedu_AccountstatusresponseModel();
                try
                {
                    //CopeduGateway.CustomeraccountStatusRequestAsync()
                    string xmlDataReceive = "";
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    HttpWebRequest Copedurequest = (HttpWebRequest)WebRequest.Create(new Uri(req.Post_Url.Trim()));
                    Copedurequest.Method = "POST";
                    Copedurequest.ContentType = "application/json";
                    Copedurequest.ContentLength = byteArray.Length;
                    try
                    {
                        using (Stream os = Copedurequest.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        try
                        {
                            HttpWebResponse response = (HttpWebResponse)Copedurequest.GetResponse();
                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                xmlDataReceive = reader.ReadToEnd();
                            }
                            //DeSerialization
                            if (!string.IsNullOrEmpty(xmlDataReceive))
                            {
                                Log.Infor(logFile, "CopeduGateway.CustomeraccountStatusRequestAsync()-Response", xmlDataReceive);
                                resp = JsonConvert.DeserializeObject<Copedu_AccountstatusresponseModel>(xmlDataReceive);
                                resp.respdata = xmlDataReceive;
                                //return resp;
                            }
                            else
                                throw new Exception("No Response from CBS");
                        }
                        catch (WebException wex)
                        {
                            if (wex.Response == null)
                            {
                                resp.respMessage = wex.Message;
                                resp.respdata = wex.Message;
                                resp.respStatus = 2;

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
                                            resp.respMessage = respContent;
                                            resp.respStatus = 2;
                                            resp.respdata = respContent;
                                        }
                                        else
                                        {
                                            //xmlDataReceive = wex.Message;
                                            resp.respMessage = wex.Message;
                                            resp.respdata = wex.Message;
                                            resp.respStatus = 2;
                                        }
                                    }
                                }
                            }
                            resp.respdata = xmlDataReceive;
                            resp.respStatus = 2;
                            resp.respMessage = wex.Message;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(logFile, "CopeduGateway.CustomeraccountStatusRequestAsync()-Error :1 ", ex);
                        resp.respMessage = ex.Message;
                        resp.respdata = ex.Message;
                        resp.respStatus = 2;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "CopeduGateway.CustomeraccountStatusRequestAsync()-Error : 2", ex);
                    resp.respStatus = 2;
                    resp.respMessage = ex.Message;
                    resp.respdata = ex.Message;
                }
                return resp;
            });
        }

        public async Task<Copedu_PaymentResponseModel> PostTxnToCBSAsync(Copedu_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new Copedu_PaymentResponseModel();
                try
                {
                    string xmlDataReceive = string.Empty;
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    StreamWriter writer = null;
                    HttpWebRequest Copedurequest = (HttpWebRequest)WebRequest.Create(new Uri(req.Post_Url.Trim()));
                    Copedurequest.Method = "POST";
                    Copedurequest.ContentType = "application/json";
                    Copedurequest.ContentLength = byteArray.Length;
                    try
                    {
                        using (Stream os = Copedurequest.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        try
                        {
                            HttpWebResponse response = (HttpWebResponse)Copedurequest.GetResponse();
                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                xmlDataReceive = reader.ReadToEnd();
                            }
                            //DeSerialization
                            if (!string.IsNullOrEmpty(xmlDataReceive))
                            {
                                Log.Infor(logFile, "CopeduGateway.PostTxnToCBSAsync()-Response", xmlDataReceive);
                                resp = JsonConvert.DeserializeObject<Copedu_PaymentResponseModel>(xmlDataReceive);
                                resp.respdata = xmlDataReceive;
                                //return resp;
                            }
                            else
                                throw new Exception("No Response from CBS");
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
                        Log.Error(logFile, "CopeduGateway.PostTxnToCBSAsync()-Error : 1", ex2);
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
                    Log.Error(logFile, "CopeduGateway.PostTxnToCBSAsync()-Error :2 ", ex);
                    resp.RespStatus = 3;
                    resp.respdata = ex.Message;
                    resp.RespMessage = ex.Message;
                }
                return resp;
            });
        }


        public async Task<BaseResponse> CallbackRequestAsync(Copedu_PaymentRequestModel req)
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
                                Log.Infor(logFile, "CopeduGateway.CallbackRequestAsync()-Response", xmlDataReceive);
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
                        Log.Error(logFile, "CopeduGateway.CallbackRequestAsync()-Error :1 ", ex);
                        resp.RespMessage = ex.Message;
                        resp.respdata = ex.Message;
                        resp.RespStatus = 2;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "CopeduGateway.CallbackRequestAsync()-Error : 2", ex);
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
        public class Copedu_PaymentRequestModel
        {
            public string Post_Url { get; set; }
            public string PostData { get; set; }


        }
        public class Copedu_PaymentResponseModel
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
        }
        public class Copedu_AccountstatusrequestModel
        {
            public string Post_Url { get; set; }
            public string PostData { get; set; }
        }

        public class Copedu_AccountstatusresponseModel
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
        #endregion
    }
}
