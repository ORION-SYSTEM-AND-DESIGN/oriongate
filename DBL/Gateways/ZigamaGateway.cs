using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;


namespace OrionGate.DBL.Gateways
{
    public class ZigamaGateway
    {
        public string logFile { get; set; }
        public ZigamaGateway(string logfile)
        {
            logFile = logfile;
        }
        #region public methods
        public async Task<ZCSS_AccountstatusresponseModel> CustomerAccountStatusRequestAsync(ZCSS_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new ZCSS_AccountstatusresponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    string jsonDataReceive = "";
                    ZCSS_AccountstatusresponseModel respData = new ZCSS_AccountstatusresponseModel();
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.AccUrl))
                        throw new Exception("Account Validaytion URL is Null");
                    if (string.IsNullOrEmpty(req.AccData))
                        throw new Exception("Account Validation Request is Null");
                    if (string.IsNullOrEmpty(req.LoginData))
                        throw new Exception("Null Login Request Body");
                    if (string.IsNullOrEmpty(req.CertPathpfx_))
                        throw new Exception("Certificate Path is Null");
                    if (string.IsNullOrEmpty(req.CertPwdpfx_))
                        throw new Exception("certificate Password is Null");
                    try
                    {
                        //Post to CBS
                        Log.Infor(logFile, "ZigamaGateway.CustomerAccountStatusRequestAsync()-User: ", req.AccUrl + Environment.NewLine + req.LoginData);
                        string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(req.LoginData));
                        byte[] byteArray = Encoding.UTF8.GetBytes(req.AccUrl);
                        X509Certificate2 cert = new X509Certificate2(req.CertPathpfx_, req.CertPwdpfx_);
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.AccUrl));
                        request.Method = "GET";
                        request.ContentType = "application/json";
                        request.Headers.Add("Authorization", "Basic " + encoded);
                        request.KeepAlive = true;
                        request.ClientCertificates.Add(cert);
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                        using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                        {
                            jsonDataReceive = reader.ReadToEnd();
                        }
                        if (string.IsNullOrEmpty(jsonDataReceive))
                        {
                            Log.Error(logFile, "ZigamaGateway.CustomerAccountStatusRequestAsync()-Error: ", "Null Response from API");
                            return new ZCSS_AccountstatusresponseModel
                            {
                                RespMessage = "Null Response from API",
                                RespStatus = 1,
                                ClientAccount = "",
                                Name = "",
                                Success = false,
                                ErrorMessage = "Null Response from API",
                                respdata = "Null Response from API"
                            };
                        }
                        else
                        {
                            Log.Infor(logFile, "ZigamaGateway.CustomerAccountStatusRequestAsync()-Response: ", jsonDataReceive);
                            respData = JsonConvert.DeserializeObject<ZCSS_AccountstatusresponseModel>(jsonDataReceive);
                            //Successful Posting
                            if ((respData.Success) & (!string.IsNullOrEmpty(respData.Name)))
                            {
                                Log.Error(logFile, "ZigamaGateway.CustomerAccountStatusRequestAsync()-Success : ", jsonDataReceive.ToString());
                                resp = new ZCSS_AccountstatusresponseModel
                                {
                                    RespMessage = respData.ErrorMessage,
                                    RespStatus = 0,
                                    ClientAccount = respData.ClientAccount,
                                    Name = respData.Name,
                                    Success = respData.Success,
                                    ErrorMessage = "",
                                    respdata = jsonDataReceive.Trim()
                                };
                            }
                            else
                            {
                                Log.Error(logFile, "ZigamaGateway.CustomerAccountStatusRequestAsync()-Failure : ", jsonDataReceive);
                                resp = new ZCSS_AccountstatusresponseModel
                                {
                                    RespMessage = respData.ErrorMessage,
                                    RespStatus = 1,
                                    ClientAccount = respData.ClientAccount,
                                    Name = respData.Name,
                                    Success = respData.Success,
                                    ErrorMessage = respData.ErrorMessage,
                                    respdata = jsonDataReceive.Trim()
                                };
                            }

                        }
                    }
                    catch (WebException wex)
                    {
                        Log.Error(logFile, "ZigamaGateway.CustomerAccountStatusRequestAsync()-Error : ", "TxnId-" + req.TxnId + " " + wex);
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
                    Log.Error(logFile, "ZigamaGateway.CustomerAccountStatusRequestAsync()-Error : " + ex, "TxnId-" + req.TxnId);
                    resp = new ZCSS_AccountstatusresponseModel
                    {
                        RespStatus = 1,
                        RespMessage = ex.Message,
                        respdata = ex.Message,
                        Success = false,
                        ClientAccount = "",
                        Name = "",
                        ErrorMessage = ""
                    };
                }
                return resp;
            });
        }
        public async Task<ZCSS_PaymentResponseModel> PostTxnToCBSAsync(ZCSS_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new ZCSS_PaymentResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    //ZigamaGateway.PostTxnToCBSAsync()
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.PostUrl))
                        throw new Exception("Posting URL is Null");
                    if (string.IsNullOrEmpty(req.PostData))
                        throw new Exception("Posting Request is Null");
                    if (string.IsNullOrEmpty(req.LoginData))
                        throw new Exception("Null Login Request Body");
                    if (string.IsNullOrEmpty(req.CertPathpfx_))
                        throw new Exception("Certificate Path is Null");
                    if (string.IsNullOrEmpty(req.CertPwdpfx_))
                        throw new Exception("certificate Password is Null");
                    try
                    {
                        string jsonDataReceive = "";
                        ZCSS_PaymentResponseModel respData = new ZCSS_PaymentResponseModel();
                        Log.Infor(logFile, "ZigamaGateway.PostTxnToCBSAsync()-Request: ", req.LoginData + Environment.NewLine + req.PostUrl + Environment.NewLine + req.PostData);
                        //Post to CBS
                        string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(req.LoginData));
                        byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                        X509Certificate2 cert = new X509Certificate2(req.CertPathpfx_, req.CertPwdpfx_);
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.PostUrl));
                        request.Method = "POST";
                        request.ContentType = "application/json";
                        request.Headers.Add("Authorization", "Basic " + encoded);
                        request.ContentLength = byteArray.Length;
                        request.KeepAlive = true;
                        request.ClientCertificates.Add(cert);
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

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
                            Log.Error(logFile, "ZigamaGateway.PostTxnToCBSAsync()-Error: ", "TxnId-" + req.TxnId + " " + "Null Response from API");
                            return new ZCSS_PaymentResponseModel
                            {
                                RespMessage = "Null Response from API",
                                RespStatus = 1,
                                Balance = 0,
                                Success = false,
                                ErrorMessage = "Null Response from API",
                                respdata = "Null Response from API",
                                TransactionReference = ""
                            };
                        }
                        else
                        {

                            respData = JsonConvert.DeserializeObject<ZCSS_PaymentResponseModel>(jsonDataReceive);
                            //Successful Posting 
                            if ((respData.Success) & (!string.IsNullOrEmpty(respData.TransactionReference)))
                            {
                                Log.Error(logFile, "ZigamaGateway.PostTxnToCBSAsync()-Post-Success : ", jsonDataReceive.ToString());
                                resp = new ZCSS_PaymentResponseModel
                                {
                                    RespMessage = "Successful",
                                    RespStatus = 0,
                                    TransactionReference = respData.TransactionReference.Trim(),
                                    Balance = respData.Balance,
                                    Success = respData.Success,
                                    ErrorMessage = respData.ErrorMessage,
                                    respdata = jsonDataReceive.Trim()
                                };
                            }
                            else
                            {
                                Log.Error(logFile, "ZigamaGateway.PostTxnToCBSAsync()-Failure : ", jsonDataReceive.ToString());
                                resp = new ZCSS_PaymentResponseModel
                                {
                                    RespMessage = respData.ErrorMessage == null ? "Failed" : respData.ErrorMessage,
                                    RespStatus = 1,
                                    Balance = respData.Balance,
                                    Success = respData.Success,
                                    ErrorMessage = respData.ErrorMessage,
                                    TransactionReference = "",
                                    respdata = jsonDataReceive.Trim()
                                };
                            }

                        }
                    }
                    catch (WebException wex)
                    {
                        Log.Error(logFile, "ZigamaGateway.PostTxnToCBSAsync()-Error : ", wex);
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
                    Log.Error(logFile, "ZigamaGateway.PostTxnToCBSAsync()-Error : ", "TxnId-" + req.TxnId + " " + ex);
                    resp = new ZCSS_PaymentResponseModel
                    {
                        RespStatus = 1,
                        RespMessage = ex.Message,
                        respdata = ex.Message,
                        Balance = 0,
                        Success = false,
                        ErrorMessage = ex.Message,
                        TransactionReference = "",
                    };
                }
                return resp;
            });

        }

        public async Task<BaseResponse> CallbackRequestAsync(ZCSS_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new BaseResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
                try
                {
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.PostUrl))
                        throw new Exception("Posting URL is Null");
                    if (string.IsNullOrEmpty(req.PostData))
                        throw new Exception("Posting Request is Null");
                    if (string.IsNullOrEmpty(req.LoginData))
                        throw new Exception("Null Login Request Body");
                    if (string.IsNullOrEmpty(req.CertPathpfx_))
                        throw new Exception("Certificate Path is Null");
                    if (string.IsNullOrEmpty(req.CertPwdpfx_))
                        throw new Exception("certificate Password is Null");
                    try
                    {
                        string jsonDataReceive = "";
                        ZCSS_CallBackResponseModel respData = new ZCSS_CallBackResponseModel();
                        //Post to CBS
                        Log.Infor(logFile, "ZigamaGateway.CallbackRequestAsync()_Post: ", req.LoginData + Environment.NewLine + req.PostUrl + Environment.NewLine + req.PostData);
                        string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(req.LoginData));
                        byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                        X509Certificate2 cert = new X509Certificate2(req.CertPathpfx_, req.CertPwdpfx_);
                        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.PostUrl));
                        request.Method = "POST";
                        request.ContentType = "application/json";
                        request.Headers.Add("Authorization", "Basic " + encoded);
                        request.ContentLength = byteArray.Length;
                        request.KeepAlive = true;
                        request.ClientCertificates.Add(cert);
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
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
                            Log.Error(logFile, "ZigamaGateway.CallbackRequestAsync()-Error: ", "TxnId-" + req.TxnId + " " + "Null Response from API");
                            return new BaseResponse
                            {
                                RespMessage = "Null Response from API",
                                RespStatus = 1,
                                respdata = "Null Response from API"
                            };
                        }
                        else
                        {
                            //Log.Infor(logFile, "ZCSS_CallbackRequest-Result: ", jsonDataReceive);
                            respData = JsonConvert.DeserializeObject<ZCSS_CallBackResponseModel>(jsonDataReceive);
                            //Successful Posting 
                            if (respData.Success)
                            {
                                Log.Error(logFile, "ZigamaGateway.CallbackRequestAsync()-Post-Success : ", jsonDataReceive.ToString());
                                return new BaseResponse
                                {
                                    RespMessage = jsonDataReceive.Trim(),
                                    RespStatus = respData.Success == true ? 0 : 1,
                                    respdata = jsonDataReceive.Trim()
                                };
                            }
                            else
                            {
                                Log.Error(logFile, "ZigamaGateway.CallbackRequestAsync()-Failure : ", jsonDataReceive.ToString());
                                return new BaseResponse
                                {
                                    RespMessage = jsonDataReceive.Trim(),
                                    RespStatus = respData.Success == false ? 1 : 0,
                                    respdata = jsonDataReceive.Trim()
                                };
                            }
                        }
                    }
                    catch (WebException wex)
                    {
                        Log.Error(logFile, "ZigamaGateway.CallbackRequestAsync()-Error : ", "TxnId-" + req.TxnId + " " + wex);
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
                    Log.Error(logFile, "ZigamaGateway.CallbackRequestAsync()-Error : ", "TxnId-" + req.TxnId + " " + ex);
                    resp = new BaseResponse
                    {
                        RespStatus = 1,
                        RespMessage = ex.Message,
                        respdata = ex.Message
                    };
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
        public class ZCSS_PaymentRequestModel
        {
            public string TxnId { get; set; }
            public string LoginData { get; set; }

            public string AccUrl { get; set; }
            public string AccData { get; set; }

            public string PostUrl { get; set; }
            public string PostData { get; set; }
            public string CertPathpfx_ { get; set; }
            public string CertPwdpfx_ { get; set; }

        }
        public class ZCSS_PaymentResponseModel
        {

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [JsonProperty("TransactionReference")]
            public string TransactionReference { get; set; }

            [JsonProperty("Balance")]
            public decimal Balance { get; set; }

            [JsonProperty("Success")]
            public bool Success { get; set; }

            [JsonProperty("ErrorMessage")]
            public string ErrorMessage { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }
        }


        public class ZCSS_AccountstatusresponseModel
        {

            [JsonProperty("ClientAccount")]
            public string ClientAccount { get; set; }

            [JsonProperty("Name")]
            public string Name { get; set; }

            [JsonProperty("Success")]
            public bool Success { get; set; }

            [JsonProperty("ErrorMessage")]
            public string ErrorMessage { get; set; }

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }

        }
        public class ZCSS_CallBackResponseModel
        {
            [JsonProperty("txnno")]
            public string txnno { get; set; }

            [JsonProperty("Success")]
            public bool Success { get; set; }

            [JsonProperty("ErrorMessage")]
            public string ErrorMessage { get; set; }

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
