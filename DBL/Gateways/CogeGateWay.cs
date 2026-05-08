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
    public class CogeGateWay
    {
        public string logFile { get; set; }
        public CogeGateWay(string logfile)
        {
            logFile = logfile;
        }


        #region public methods
        private async Task<COGE_LoginResponseModel> GetAuthTokenAsync(Coge_PaymentRequestModel req)
        {
            return await Task.Run(() =>
            {
                var resp = new COGE_LoginResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
                //CogeGateWay.GetAuthTokenAsync()
                if (string.IsNullOrEmpty(req.LoginUrl))
                    throw new Exception("Null Login URL");
                if (string.IsNullOrEmpty(req.LoginData))
                    throw new Exception("Null Login Request Body");
                string jsonDataReceive = string.Empty;
                Log.Infor(logFile, "Bl.CogeGateWay.GetAuthTokenAsync()", req.LoginUrl + "|" + req.LoginData);
                COGE_LoginResponseModel respData = new COGE_LoginResponseModel();
                try
                {
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.LoginData);
                    StreamWriter writer = null;
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.LoginUrl));
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    request.ContentLength = byteArray.Length;
                    request.KeepAlive = true;
                    try
                    {
                        try
                        {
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
                                throw new Exception("Null Response from API");
                            else
                            {
                                respData = JsonConvert.DeserializeObject<COGE_LoginResponseModel>(jsonDataReceive);
                                if (string.IsNullOrEmpty(respData.token))//Wrong Details    
                                    throw new Exception("Login Authentication Failed");
                                else//Success
                                {
                                    Log.Infor(logFile, "Bl.CogeGateWay.GetAuthTokenAsync():Token ", "Success");
                                    resp = new COGE_LoginResponseModel
                                    {
                                        token = respData.token,
                                        RespStatus = 0,
                                        RespMessage = "OK",
                                        respdata = jsonDataReceive
                                    };
                                }
                            }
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
                        Log.Error(logFile, "Bl.CogeGateWay.GetAuthTokenAsync():ERROR ", ex2);
                        resp.RespMessage = ex2.Message;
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
                    Log.Error(logFile, "Bl.CogeGateWay.GetAuthTokenAsync():ERROR: ", ex);
                    resp = new COGE_LoginResponseModel
                    {
                        RespStatus = 1,
                        RespMessage = ex.Message
                    };
                }
                return resp;
            });
        }

        public async Task<Coge_AccountstatusresponseModel> CustomerAccountStatusRequestAsync(Coge_PaymentRequestModel req)
        {
            var resp = new Coge_AccountstatusresponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                //CogeGateWay.CustomerAccountStatusRequest()
                string jsonDataReceive = "";
                Coge_AccountstatusresponseModel respData = new Coge_AccountstatusresponseModel();
                if (req == null)
                    throw new Exception("Posting Null Request Body");
                //if (string.IsNullOrEmpty(req.AccUrl))
                //    throw new Exception("Account Validaytion URL is Null");
                if (string.IsNullOrEmpty(req.AccData))
                    throw new Exception("Account Validation Request is Null");
                if (string.IsNullOrEmpty(req.LoginUrl))
                    throw new Exception("Null Login URL");
                if (string.IsNullOrEmpty(req.LoginData))
                    throw new Exception("Null Login Request Body");

                Log.Infor(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync() : ", "Account Validation Req-" + req.AccData);
                //----- Get Token
                var tokenreq = await GetAuthTokenAsync(req);
                if (tokenreq.RespStatus > 0)
                    return new Coge_AccountstatusresponseModel { RespStatus = tokenreq.RespStatus, RespMessage = tokenreq.RespMessage };
                if (string.IsNullOrEmpty(tokenreq.token))
                    return new Coge_AccountstatusresponseModel { RespStatus = 2, RespMessage = "No Token Received" };
                Log.Infor(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync() : ", "Token-" + tokenreq.token);
                try
                {
                    //Post to CBS
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.AccData);
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.AccData));
                    request.Method = "GET";
                    request.ContentType = "application/json";
                    request.Headers.Add("Authorization", "Bearer " + tokenreq.token.Trim());
                    request.ContentLength = byteArray.Length;
                    request.KeepAlive = true;
                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        jsonDataReceive = reader.ReadToEnd();

                    }
                    if (string.IsNullOrEmpty(jsonDataReceive))
                    {
                        Log.Error(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync()-Error: ", "Null Response from API");
                        return new Coge_AccountstatusresponseModel
                        {
                            RespMessage = "Null Response from API",
                            RespStatus = 1,
                            respdata = "Null Response from API"
                        };
                    }
                    else
                    {
                        Log.Infor(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync()-Response : ", jsonDataReceive);
                        respData = JsonConvert.DeserializeObject<Coge_AccountstatusresponseModel>(jsonDataReceive);
                        //Posting
                        if (string.IsNullOrEmpty(respData.client_id))
                        {
                            Log.Error(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync()-Failure : ", jsonDataReceive);
                            resp = new Coge_AccountstatusresponseModel
                            {
                                RespMessage = respData.error,
                                RespStatus = 1,
                                respdata = jsonDataReceive.Trim()
                            };
                        }
                        else
                        {
                            Log.Infor(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync()-Success : ", jsonDataReceive.ToString());
                            resp = new Coge_AccountstatusresponseModel
                            {
                                RespMessage = respData.status,
                                RespStatus = 0,
                                account_number = respData.account_number,
                                first_name = resp.first_name,
                                last_name = resp.last_name,
                                respdata = jsonDataReceive.Trim()
                            };
                        }
                    }
                }
                catch (WebException wex)
                {
                    Log.Error(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync()-Error : ", "Reference No-" + req.reference_number + " " + wex);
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
                Log.Error(logFile, "Bl.CogeGateWay.CustomerAccountStatusRequestAsync()-Error : " + ex, "Reference-" + req.reference_number);
                resp = new Coge_AccountstatusresponseModel
                {
                    RespStatus = 1,
                    RespMessage = ex.Message,
                    respdata = ex.Message
                };
            }
            return resp;
        }

        public async Task<Coge_PaymentResponseModel> PostTxnToCBSAsync(Coge_PaymentRequestModel req)
        {
            var resp = new Coge_PaymentResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                //CogeGateWay.PostTxnToCBSAsync()
                if (req == null)
                    throw new Exception("Posting Null Request Body");
                if (string.IsNullOrEmpty(req.PostUrl))
                    throw new Exception("Posting URL is Null");
                if (string.IsNullOrEmpty(req.PostData))
                    throw new Exception("Posting Request is Null");
                if (string.IsNullOrEmpty(req.LoginUrl))
                    throw new Exception("Null Login URL");
                if (string.IsNullOrEmpty(req.LoginData))
                    throw new Exception("Null Login Request Body");
                Log.Infor(logFile, "Bl.CogeGateWay.PostTxnToCBSAsync() ", req.PostUrl + "|" + req.PostData);
                //----- Get Token
                var tokenreq = await GetAuthTokenAsync(req);
                if (tokenreq.RespStatus > 0)
                    return new Coge_PaymentResponseModel { RespStatus = tokenreq.RespStatus, RespMessage = tokenreq.RespMessage };
                if (string.IsNullOrEmpty(tokenreq.token))
                    return new Coge_PaymentResponseModel { RespStatus = 2, RespMessage = "No Token Received" };
                //Log.Infor(logFile, "CogeGateWay.PostTxnToCBSAsync() : ", "Token-" + tokenreq.token);
                //Post to CBS            

                try
                {
                    string jsonDataReceive = "";
                    Coge_PaymentResponseModel respData = new Coge_PaymentResponseModel();
                    //Post to CBS
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.PostUrl));
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    request.Headers.Add("Authorization", "Bearer " + tokenreq.token.Trim());
                    request.ContentLength = byteArray.Length;
                    request.KeepAlive = true;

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
                        Log.Error(logFile, "Bl.CogeGateWay.PostTxnToCBSAsync()-Error: ", "Null Response from API");
                        return new Coge_PaymentResponseModel
                        {
                            RespMessage = "Null Response from API",
                            RespStatus = 1,
                            status = "Error",
                            transaction_id = req.reference_number,
                            reference_number = req.reference_number
                        };
                    }
                    else
                    {
                        Log.Infor(logFile, "Bl.CogeGateWay.PostTxnToCBSAsync()-Response : ", jsonDataReceive);
                        respData = JsonConvert.DeserializeObject<Coge_PaymentResponseModel>(jsonDataReceive);
                        //Successful Posting
                        if (respData.status.Trim().ToUpper() == "SUCCESS")
                        {
                            Log.Infor(logFile, "Bl.CogeGateWay.PostTxnToCBSAsync()-Success : ", jsonDataReceive);
                            return new Coge_PaymentResponseModel
                            {
                                RespMessage = respData.message,
                                RespStatus = 0,
                                status = respData.status,
                                transaction_id = respData.transaction_id,
                                reference_number = respData.reference_number,
                                respdata = jsonDataReceive.Trim()
                            };
                        }
                        else
                        {
                            Log.Error(logFile, "Bl.CogeGateWay.PostTxnToCBSAsync()-Failure : ", jsonDataReceive);
                            return new Coge_PaymentResponseModel
                            {
                                RespMessage = respData.error,
                                RespStatus = 1,
                                status = respData.status,
                                transaction_id = respData.transaction_id,
                                reference_number = respData.reference_number,
                                respdata = jsonDataReceive
                            };
                        }

                    }
                }
                catch (WebException wex)
                {
                    Log.Error(logFile, "Bl.CogeGateWay.PostTxnToCBSAsync()-Error : ", "reference_number-" + req.reference_number + " " + wex);
                    if (wex.Response == null)
                    {
                        resp.RespMessage = wex.Message;
                        resp.reference_number = req.reference_number;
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
                                    resp.reference_number = req.reference_number;
                                }
                                else
                                {
                                    resp.RespMessage = wex.Message;
                                    resp.RespStatus = 2;
                                    resp.reference_number = req.reference_number;
                                }
                            }
                        }
                    }
                }



            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Bl.CogeGateWay.PostTxnToCBSAsync()-Error : ", "reference_number-" + req.reference_number);
                resp = new Coge_PaymentResponseModel
                {
                    RespStatus = 1,
                    reference_number = req.reference_number,
                    RespMessage = ex.Message,
                    respdata = ex.Message
                };
            }
            return resp;
        }


        public async Task<Coge_CallBackResponseModel> CallbackRequestAsync(Coge_CallBackRequestModel req)
        {
            return await Task.Run(() =>
            {
                //CogeGateWay.CallbackRequestAsync()
                var resp = new Coge_CallBackResponseModel();
                try
                {
                    if (req == null)
                        throw new Exception("Posting Null Request Body");
                    if (string.IsNullOrEmpty(req.PostUrl))
                        throw new Exception("Posting URL is Null");
                    if (string.IsNullOrEmpty(req.PostData))
                        throw new Exception("Posting Request is Null");
                    if (string.IsNullOrEmpty(req.CALLBACK_USER))
                        throw new Exception("Null CALLBACK_USER ");
                    if (string.IsNullOrEmpty(req.CALLBACK_PWD))
                        throw new Exception("Null CALLBACK_PWD ");
                    if (string.IsNullOrEmpty(req.CALLBACK_BANKID))
                        throw new Exception("Null CALLBACK_BANKID ");
                    if (string.IsNullOrEmpty(req.CALLBACK_BRANCHID))
                        throw new Exception("Null CALLBACK_BRANCHID ");
                    Log.Infor(logFile, "Bl.CogeGateWay.CallbackRequestAsync", req.PostUrl + "|" + req.PostData + "|" + req.CALLBACK_USER + "|" + req.CALLBACK_PWD + "|" + req.CALLBACK_BANKID + "|" + req.CALLBACK_BRANCHID);
                    string xmlDataReceive = "";
                    req.LoginData = req.CALLBACK_USER + ":" + req.CALLBACK_PWD;//  "MTN-9:P@ssw0rd";
                    string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(req.LoginData));
                    byte[] byteArray = Encoding.UTF8.GetBytes(req.PostData);
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(new Uri(req.PostUrl.Trim()));
                    request.Method = "POST";
                    request.ContentType = "application/json";
                    request.ContentLength = byteArray.Length;
                    request.Headers.Add("bankid", req.CALLBACK_BANKID);
                    request.Headers.Add("branchid", req.CALLBACK_BRANCHID);
                    request.Headers.Add("Authorization", "Basic " + encoded.Trim());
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
                        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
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
                            Log.Infor(logFile, "Bl.CogeGateWay.CallbackRequestAsync()-Response ", xmlDataReceive);
                            //DeSerialization 
                            resp = JsonConvert.DeserializeObject<Coge_CallBackResponseModel>(xmlDataReceive);
                            resp.respdata = xmlDataReceive;
                            if (resp.content.Trim().ToUpper() != "OK")
                                resp.RespStatus = 2;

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
                                        resp = JsonConvert.DeserializeObject<Coge_CallBackResponseModel>(respContent);
                                        //resp.RespMessage = respContent;
                                        resp.RespStatus = 2;
                                        resp.respdata = respContent;
                                        resp.RespMessage = respContent;
                                        Log.Error(logFile, "Bl.CogeGateWay.CallbackRequestAsync()-Error :1 ", respContent);
                                        return resp;
                                    }
                                    else
                                    {
                                        //xmlDataReceive = wex.Message;
                                        resp.RespMessage = wex.Message;
                                        resp.respdata = wex.Message;
                                        resp.RespStatus = 2;
                                        Log.Error(logFile, "Bl.CogeGateWay.CallbackRequestAsync()-Error :2 ", wex.Message);
                                        return resp;
                                    }
                                }
                            }
                        }
                        resp.respdata = wex.Message;
                        resp.RespStatus = 2;
                        resp.RespMessage = wex.Message;
                        return resp;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Bl.CogeGateWay.CallbackRequestAsync()-Error : 4", ex);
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
        public class Coge_PaymentRequestModel
        {
            public string reference_number { get; set; }
            public string LoginUrl { get; set; }
            public string LoginData { get; set; }
            public string PostUrl { get; set; }
            public string PostData { get; set; }
            public string AccUrl { get; set; }
            public string AccData { get; set; }

        }

        public class COGE_LoginResponseModel
        {
            [JsonProperty("message")]
            public string message { get; set; }

            [JsonProperty("token")]
            public string token { get; set; }

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }
        }

        public class Coge_PaymentResponseModel
        {
            [JsonProperty("status")]
            public string status { get; set; }

            [JsonProperty("message")]
            public string message { get; set; }

            [JsonProperty("transaction_id")]
            public string transaction_id { get; set; }

            [JsonProperty("reference_number")]
            public string reference_number { get; set; }

            [JsonProperty("error")]
            public string error { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }
        }


        public class Coge_CallBackRequestModel
        {
            public string LoginData { get; set; }
            public string PostUrl { get; set; }
            public string PostData { get; set; }
            public string CALLBACK_USER { get; set; }
            public string CALLBACK_PWD { get; set; }
            public string CALLBACK_BANKID { get; set; }
            public string CALLBACK_BRANCHID { get; set; }
            public int CALLBACK_CODE { get; set; }
        }

        public class Coge_CallBackResponseModel
        {
            [JsonProperty("requestDateTime")]
            public string requestDateTime { get; set; }

            [JsonProperty("logId")]
            public string logId { get; set; }

            [JsonProperty("code")]
            public string code { get; set; }

            [JsonProperty("severity")]
            public string severity { get; set; }

            [JsonProperty("content")]
            public string content { get; set; }

            [JsonProperty("error")]
            public string error { get; set; }

            [JsonProperty("respdata")]
            public string respdata { get; set; }

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }
        }
        public class Coge_AccountstatusresponseModel
        {

            [JsonProperty("dob")]
            public string dob { get; set; }

            [JsonProperty("client_id")]
            public string client_id { get; set; }

            [JsonProperty("account_number")]
            public string account_number { get; set; }

            [JsonProperty("account_holder")]
            public string account_holder { get; set; }

            [JsonProperty("available_balance")]
            public decimal available_balance { get; set; }

            [JsonProperty("phone_number")]
            public string phone_number { get; set; }

            [JsonProperty("email")]
            public string email { get; set; }

            [JsonProperty("status")]
            public string status { get; set; }
            [JsonProperty("branch_number")]
            public string branch_number { get; set; }
            [JsonProperty("current_balance")]
            public decimal current_balance { get; set; }

            [JsonProperty("national_id")]
            public string national_id { get; set; }

            [JsonProperty("first_name")]
            public string first_name { get; set; }
            [JsonProperty("product_id")]
            public string product_id { get; set; }
            [JsonProperty("currency")]
            public string currency { get; set; }
            [JsonProperty("last_name")]
            public string last_name { get; set; }

            [JsonProperty("error")]
            public string error { get; set; }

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
