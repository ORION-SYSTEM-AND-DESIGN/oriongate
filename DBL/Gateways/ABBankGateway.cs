using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Gateways
{

    public class ABBankGateway
    {
        public string logFile { get; set; }
        public ABBankGateway(string logfile)
        {
            logFile = logfile;
        }
        #region public methods

        public async Task<AB_AccountstatusresponseModel> CustomerAccountStatusRequestAsync(AB_PaymentRequestModel req)
        {
            var resp = new AB_AccountstatusresponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                string jsonDataReceive = "";
                AB_AccountstatusresponseModel respData = new AB_AccountstatusresponseModel();
                if (req == null)
                    throw new Exception("Posting Null Request Body");
                if (string.IsNullOrEmpty(req.AccUrl))
                    throw new Exception("Account Validation URL is Null");
                if (string.IsNullOrEmpty(req.AccData))
                    throw new Exception("Account Validation Request is Null");
                if (string.IsNullOrEmpty(req.token))
                    throw new Exception("Null token");
                //Post to CBS  
                var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate };
                using (var httpClient = new HttpClient(handler))
                {
                    ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    var contentType = new MediaTypeWithQualityHeaderValue("application/json");
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Get,
                        RequestUri = new Uri(req.AccUrl),
                        Content = new StringContent(req.AccData, Encoding.UTF8, "application/json"),
                    };
                    request.Headers.Add("Authorization", "Bearer " + req.token.Trim());
                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    httpClient.DefaultRequestHeaders.Accept.Add(contentType);
                    Log.Infor(logFile, "Bl.ABBankGateway.HttpClient: CustomerAccountStatusRequestAsync_Request -> ", JsonConvert.SerializeObject(request));
                    //var response = httpClient.SendAsync(request);
                    var response = await httpClient.SendAsync(request);
                    Log.Infor(logFile, "Bl.ABBankGateway.HttpClient: CustomerAccountStatusRequestAsync_Response -> ", JsonConvert.SerializeObject(response));
                    if (response.IsSuccessStatusCode) //response.Result.IsSuccessStatusCode
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        jsonDataReceive = responseData;
                        //Log.Infor(logFile, "HttpClient: CustomerAccountStatusRequestAsync_Response_Success -> ", jsonDataReceive);
                    }
                    else
                    {
                        var responseData = await response.Content.ReadAsStringAsync();
                        jsonDataReceive = responseData;
                        //Log.Error(logFile, "HttpClient: CustomerAccountStatusRequestAsync_Response_Failed -> ", jsonDataReceive);
                    }
                    if (string.IsNullOrEmpty(jsonDataReceive))
                    {
                        Log.Error(logFile, "Bl.ABBankGateway.CustomerAccountStatusRequestAsync()-Error: ", "Null Response from API");
                        return new AB_AccountstatusresponseModel
                        {
                            RespMessage = "Null Response from API",
                            RespStatus = 1,
                            Code = 201,
                            body = new AB_AccountstatusresponseBodyModel { account_number = "", name = "", phone_number = "", status = "" },
                            error = true,
                            message = "Null Response from API",
                            status_code = 201,
                            respdata = "Null Response from API"
                        };
                    }
                    else
                    {
                        respData = JsonConvert.DeserializeObject<AB_AccountstatusresponseModel>(jsonDataReceive);
                        //Successful Posting
                        if (respData.status_code == 200)
                        {
                            Log.Error(logFile, "Bl.ABBankGateway.CustomerAccountStatusRequestAsync()-Success : ", jsonDataReceive.ToString());
                            resp = new AB_AccountstatusresponseModel
                            {
                                body = new AB_AccountstatusresponseBodyModel
                                {
                                    account_number = respData.body == null ? "" : respData.body.account_number,
                                    name = respData.body == null ? "" : respData.body.name,
                                    phone_number = respData.body == null ? "" : respData.body.phone_number,
                                    status = respData.body == null ? "" : respData.body.status
                                },
                                error = respData.error,
                                message = respData.message,
                                RespMessage = respData.message,
                                RespStatus = 0,
                                status_code = respData.status_code,
                                respdata = jsonDataReceive,
                            };
                        }
                        else
                        {
                            Log.Error(logFile, "Bl.ABBankGateway.CustomerAccountStatusRequestAsync()-Failure : ", jsonDataReceive);
                            resp = new AB_AccountstatusresponseModel
                            {
                                body = new AB_AccountstatusresponseBodyModel
                                {
                                    account_number = respData.body == null ? "" : respData.body.account_number,
                                    name = respData.body == null ? "" : respData.body.name,
                                    phone_number = respData.body == null ? "" : respData.body.phone_number,
                                    status = respData.body == null ? "" : respData.body.status
                                },
                                error = respData.error,
                                message = respData.message,
                                RespMessage = respData.message,
                                RespStatus = 2,
                                status_code = respData.status_code,
                                respdata = jsonDataReceive,
                            };
                        };
                    }

                }

            }
            catch (WebException wex)
            {
                Log.Error(logFile, "Bl.ABBankGateway.CustomerAccountStatusRequestAsync()-Error : ", "TxnId-" + req.TxnId + " " + wex);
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
            return resp;

        }

        public async Task<AB_PaymentResponseModel> PostTxnToCBSAsync(AB_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new AB_PaymentResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {

                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.PostUrl))
                        throw new Exception("Posting URL is Null");
                    if (string.IsNullOrEmpty(req.PostData))
                        throw new Exception("Posting Request is Null");
                    if (string.IsNullOrEmpty(req.token))
                        throw new Exception("Null token");
                    try
                    {
                        string jsonDataReceive = "";
                        AB_PaymentResponseModel respData = new AB_PaymentResponseModel();
                        //Post to CBS 
                        byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.PostUrl));
                        request.Method = "POST";
                        request.ContentType = "application/json";
                        request.Headers.Add("Authorization", "Bearer " + req.token.Trim());
                        request.ContentLength = byteArray.Length;
                        request.KeepAlive = true;
                        ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                        using (Stream os = request.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }

                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            jsonDataReceive = reader.ReadToEnd();
                        }

                        if (string.IsNullOrEmpty(jsonDataReceive))
                        {
                            Log.Error(logFile, "Bl.ABBankGateway.PostTxnToCBSAsync()-Error: ", "Null Response from API");
                            return new AB_PaymentResponseModel
                            {
                                RespMessage = "Null Response from API",
                                RespStatus = 1,
                                error = true,
                                status_code = 201,
                                body = "Error",
                                respdata = "Null Response from API"
                            };
                        }
                        else
                        {
                            respData = JsonConvert.DeserializeObject<AB_PaymentResponseModel>(jsonDataReceive);
                            //Successful Posting 
                            if (respData.status_code == 200)
                            {
                                Log.Error(logFile, "Bl.ABBankGateway.PostTxnToCBSAsync()-Success : ", jsonDataReceive.ToString());
                                resp = new AB_PaymentResponseModel
                                {
                                    RespMessage = respData.body == null || respData.body == "" ? respData.message : respData.body,
                                    RespStatus = 0,
                                    body = respData.body,
                                    error = respData.error,
                                    message = respData.message,
                                    status_code = respData.status_code,
                                    Code = respData.status_code,
                                    respdata = jsonDataReceive.Trim()
                                };
                            }
                            else
                            {
                                Log.Error(logFile, "Bl.ABBankGateway.PostTxnToCBSAsync()-Failure : ", jsonDataReceive.ToString());
                                resp = new AB_PaymentResponseModel
                                {
                                    RespMessage = respData.body == null || respData.body == "" ? respData.message : respData.body,
                                    RespStatus = 2,
                                    body = respData.body,
                                    error = respData.error,
                                    message = respData.message,
                                    status_code = respData.status_code,
                                    Code = respData.status_code,
                                    respdata = jsonDataReceive.Trim()
                                };
                            }

                        }
                    }
                    catch (WebException wex)
                    {
                        Log.Error(logFile, "Bl.ABBankGateway.PostTxnToCBSAsync()-Error : ", "TxnId-" + req.TxnId + " " + wex);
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
                    Log.Error(logFile, "Bl.ABBankGateway.PostTxnToCBSAsync()-Error : ", "TxnId-" + req.TxnId + " " + ex);
                    resp = new AB_PaymentResponseModel
                    {
                        RespStatus = 1,
                        RespMessage = ex.Message,
                        respdata = ex.Message
                    };
                }
                return resp;
            });
        }
        public async Task<AB_CallBackResponseModel> CallbackRequestAsync(AB_CallBackRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new AB_CallBackResponseModel();
                try
                {
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.PostUrl))
                        throw new Exception("Posting URL is Null");
                    if (string.IsNullOrEmpty(req.PostData))
                        throw new Exception("Posting Request is Null");
                    if (string.IsNullOrEmpty(req.token))
                        throw new Exception("Null token");
                    string jsonDataReceive = "";
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.PostUrl.Trim()));
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    request.Headers.Add("Authorization", "Bearer " + req.token.Trim());
                    request.ContentLength = byteArray.Length;
                    request.KeepAlive = true;
                    ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    try
                    {

                        using (Stream os = request.GetRequestStream())
                        {
                            os.Write(byteArray, 0, byteArray.Length);
                        }
                        try
                        {

                            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                            {
                                jsonDataReceive = reader.ReadToEnd();
                            }
                            if (jsonDataReceive == null)
                            {
                                throw new Exception("No Response from CBS");
                            }
                            else
                            {
                                //Log.Error(logFile, "ABBankGateway.CallbackRequestAsync()-Response : ", xmlDataReceive.ToString());
                                //resp.RespStatus = 0;
                                //resp.RespMessage = xmlDataReceive;
                                //resp.respdata = xmlDataReceive;
                                //return resp;
                                var respData = JsonConvert.DeserializeObject<AB_CallBackResponseModel>(jsonDataReceive);
                                //Successful Posting 
                                if (respData.status_code == 200)
                                {
                                    Log.Error(logFile, "Bl.ABBankGateway.CallbackRequestAsync()-Success : ", jsonDataReceive.ToString());
                                    resp = new AB_CallBackResponseModel
                                    {
                                        RespMessage = respData.body == null || respData.body == "" ? respData.message : respData.body,
                                        RespStatus = 0,
                                        body = respData.body,
                                        error = respData.error,
                                        message = respData.message,
                                        status_code = respData.status_code,
                                        Code = respData.status_code,
                                        respdata = jsonDataReceive.Trim()
                                    };
                                }
                                else
                                {
                                    Log.Error(logFile, "Bl.ABBankGateway.CallbackRequestAsync()-Failure : ", jsonDataReceive.ToString());
                                    resp = new AB_CallBackResponseModel
                                    {
                                        RespMessage = respData.body == null || respData.body == "" ? respData.message : respData.body,
                                        RespStatus = 2,
                                        body = respData.body,
                                        error = respData.error,
                                        message = respData.message,
                                        status_code = respData.status_code,
                                        Code = respData.status_code,
                                        respdata = jsonDataReceive.Trim()
                                    };
                                }
                            }
                        }
                        catch (WebException wex)
                        {
                            Log.Error(logFile, "Bl.ABBankGateway.CallbackRequestAsync()-Error :0 ", wex);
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
                            resp.respdata = jsonDataReceive;
                            resp.RespStatus = 2;
                            resp.RespMessage = wex.Message;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(logFile, "Bl.ABBankGateway.CallbackRequestAsync()-Error :1 ", ex);
                        resp.RespMessage = ex.Message;
                        resp.respdata = ex.Message;
                        resp.RespStatus = 2;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.ABBankGateway.CallbackRequestAsync()-Error : 2", ex);
                    resp.RespStatus = 2;
                    resp.RespMessage = ex.Message;
                    resp.respdata = ex.Message;
                }
                return resp;

            });
        }

        #endregion
        #region Private methods
        public class HttpResult
        {
            public bool Success { get; set; }
            public string Data { get; set; }
            public Exception Exception { get; set; }
            public int StatusCode { get; set; }
        }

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
        public class AB_PaymentRequestModel
        {
            public string TxnId { get; set; }
            //public string LoginUrl { get; set; }
            //public string LoginData { get; set; }

            public string token { get; set; }

            public string AccUrl { get; set; }
            public string AccData { get; set; }

            public string PostUrl { get; set; }
            public string PostData { get; set; }
        }

        public class AB_AccountstatusresponseBodyModel
        {
            [JsonProperty("account_number")]
            public string account_number { get; set; }

            [JsonProperty("name")]
            public string name { get; set; }

            [JsonProperty("phone_number")]
            public string phone_number { get; set; }

            [JsonProperty("status")]
            public string status { get; set; }
        }

        public class AB_AccountstatusresponseModel : BaseResponse
        {
            [JsonProperty("body")]
            public AB_AccountstatusresponseBodyModel body { get; set; }

            [JsonProperty("error")]
            public bool error { get; set; }

            [JsonProperty("message")]
            public string message { get; set; }

            [JsonProperty("status_code")]
            public int status_code { get; set; }
        }



        public class AB_PaymentResponseModel : BaseResponse
        {
            [JsonProperty("body")]
            public string body;

            [JsonProperty("error")]
            public bool error;

            [JsonProperty("message")]
            public string message;

            [JsonProperty("status_code")]
            public int status_code;
        }

        public class AB_CallBackRequestModel
        {
            public string token { get; set; }
            public string PostUrl { get; set; }
            public string PostData { get; set; }
        }
        public class AB_CallBackResponseModel : BaseResponse
        {
            [JsonProperty("body")]
            public string body;

            [JsonProperty("error")]
            public bool error;

            [JsonProperty("message")]
            public string message;

            [JsonProperty("status_code")]
            public int status_code;
        }
        #endregion
    }

}
