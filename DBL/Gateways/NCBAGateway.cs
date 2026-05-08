using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Gateways
{

    public class NCBAGateway
    {
        public string logFile { get; set; }
        public NCBAGateway(string logfile)
        {
            logFile = logfile;
        }
        #region public methods

        public async Task<NCBA_SessionResponseModel> GetSessionIdAsync(NCBA_SessionRequestModel ReqData)
        {
            var resp = new NCBA_SessionResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync()", "***********START***************************");
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Login URL");
                if (string.IsNullOrEmpty(ReqData.Username))
                    throw new Exception("Null username");
                if (string.IsNullOrEmpty(ReqData.Password))
                    throw new Exception("Null password");
                //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync() ", "URL :" + ReqData.PostUrl + " ->Username :" + ReqData.Username + " ->Password" + ReqData.Password);
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync()-URL", ReqData.PostUrl);
                    //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync() ", ReqData.PostUrl + " ->" + ReqData.Username + " ->" + ReqData.Password + " ->" + signature);
                    //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync() ", ReqData.PostUrl + " ->" + ReqData.Username + " ->" + ReqData.Password);
                    //--- Process data
                    var postData = new
                    {
                        CreateSessionRequest = new
                        {
                            Username = ReqData.Username,
                            Password = ReqData.Password,//signature,
                        }
                    };
                    var postJson = JsonConvert.SerializeObject(postData);
                    Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync.Payload", ReqData.PostUrl +"|"+ postJson);
                    //--- Make request

                    var result = await restApi.SendRequestNCBAAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync.Success", result.Data);
                        //--- Get data 
                        var respData = JsonConvert.DeserializeObject<NCBA_SessionResponseModel>(result.Data);

                        if (respData == null)
                        {
                            respData.RespStatus = 1;
                            respData.RespMessage = "Failed to Process CreateSessionRespone Response";
                        }
                        else
                        {
                            if (respData.CreateSessionRespone == null)
                            {
                                respData.RespStatus = 2;
                                respData.RespMessage = "Failed to Process CreateSessionRespone Response";
                            }
                            else
                            {
                                respData.RespStatus = respData.CreateSessionRespone.Status.ToUpper() == "FAILED" ? 1 : 0;
                                respData.RespMessage = respData.CreateSessionRespone.Status.ToUpper() == "FAILED" ? respData.CreateSessionRespone.sessionId : respData.CreateSessionRespone.Status.ToUpper();
                            }
                        }
                        //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync()", result.Data);
                        //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync()", "***********END***************************");
                        return respData;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "NCBAGateway.GetSessionIdAsync.Failure", result.Data);
                        //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync()", "***********END***************************");
                        return new NCBA_SessionResponseModel
                        {
                            RespStatus = 1,
                            RespMessage = result.Data,
                            respdata = result.Data
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "NCBAGateway.GetSessionIdAsync.Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.ToString();
                resp.respdata = ex.Message;
            }
            //Log.Infor(logFile, "NCBAGateway.GetSessionIdAsync()", "***********END***************************");
            return resp;
        }

        public async Task<NCBA_ValidateAccountResponseModel> CustomerAccountStatusRequestAsync(NCBA_ValidateAccountReqModel ReqData)
        {
            var resp = new NCBA_ValidateAccountResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync()", "***********START***************************");
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Acount Validation URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Post Data");
                if (string.IsNullOrEmpty(ReqData.SessionId))
                    throw new Exception("Null Session Id");
                //Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync()-URL", ReqData.PostUrl);
                Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync.PayLoad", ReqData.PostUrl+"|"+ ReqData.PostData);
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data

                    var postJson = ReqData.PostData;
                    //--- Make request
                    var result = await restApi.SendRequestNCBAAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        var respData = new NCBA_ValidateAccountResponseModel();
                        //--- Get data
                        Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync.Success", result.Data);

                        respData = JsonConvert.DeserializeObject<NCBA_ValidateAccountResponseModel>(result.Data);
                        if (respData == null)
                        {
                            respData.RespStatus = 1;
                            respData.RespMessage = result.Data;
                            //respData.RespMessage = "Failed to Process ValidateAccountResponse Response";
                        }
                        else
                        {
                            if (respData.ValidateAccountResponse == null)
                            {
                                respData.RespStatus = 2;
                                respData.RespMessage = "Failed to Process ValidateAccountResponse Response";
                            }
                            else
                            {
                                if (respData.ValidateAccountResponse.AuthInfo == null)
                                {
                                    respData.RespStatus = 2;
                                    respData.RespMessage = "Failed to Process ValidateAccountResult-AuthInfo Response";
                                }
                                else
                                {
                                    respData.RespStatus = respData.ValidateAccountResponse.AuthInfo.STATUS.ToUpper() == "SUCCESS" && respData.ValidateAccountResponse.ValidateAccountResult.Status.Trim().ToUpper() == "ACCOUNT_FOUND" ? 0 : 1;
                                    respData.RespMessage = respData.ValidateAccountResponse.AuthInfo.STATUS.ToUpper() == "SUCCESS" && respData.ValidateAccountResponse.ValidateAccountResult.Status.Trim().ToUpper() == "ACCOUNT_FOUND" ? respData.ValidateAccountResponse.ValidateAccountResult.Status.ToUpper() : "Failed " + respData.ValidateAccountResponse.AuthInfo.COMMENTS + " -> " + respData.ValidateAccountResponse.ValidateAccountResult.Status.Trim().ToUpper();
                                }
                            }
                        }
                        //Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                        respData.respdata = result.Data;
                        return respData;
                    }
                    else
                    {
                        //--- Error response
                        //Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync()", "***********START***************************");
                        Log.Error(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync.Failure", result.Data);
                        //Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                        return new NCBA_ValidateAccountResponseModel
                        {
                            RespStatus = 1,
                            RespMessage = result.Data,
                            respdata = result.Data
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync.Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            //Log.Infor(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
            return resp;

        }

        public async Task<NCBA_PostIncomingTransferResponseModel> PostTxnToCBSAsync(NCBA_PostIncomingTransferRequestModel ReqData)
        {
            var resp = new NCBA_PostIncomingTransferResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "NCBAGateway.PostTxnToCBSAsync()", "***********START***************************");
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Inward Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Request Body");
                if (string.IsNullOrEmpty(ReqData.SessionId))
                    throw new Exception("Null Session Id");
                //Log.Infor(logFile, "NCBAGateway.PostTxnToCBSAsync()-URL", ReqData.PostUrl);
                Log.Infor(logFile, "NCBAGateway.PostTxnToCBSAsync.PayLoad", ReqData.PostUrl+"|"+ReqData.PostData);
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;

                    //--- Make request
                    var result = await restApi.SendRequestNCBAAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "NCBAGateway.PostTxnToCBSAsync.Success ", result.Data);
                        //--- Get data
                        var respData = JsonConvert.DeserializeObject<NCBA_PostIncomingTransferResponseModel>(result.Data);
                        respData.RespStatus = 0;


                        if (respData == null)
                        {
                            respData.RespStatus = 1;
                            respData.RespMessage = result.Data;
                            //respData.RespMessage = "Failed to Process ValidateAccountResponse Response";
                        }
                        else
                        {
                            if (respData.PostIncomingTransferResponse == null)
                            {
                                respData.RespStatus = 2;
                                respData.RespMessage = "Failed to Process PostIncomingTransferResponse Response";
                            }
                            else
                            {
                                if (respData.PostIncomingTransferResponse.PostIncomingTransferResult == null)
                                {
                                    respData.RespStatus = 2;
                                    respData.RespMessage = "Failed to Process PostIncomingTransferResponse-PostIncomingTransferResult Response";
                                }
                                else
                                {
                                    respData.RespStatus = respData.PostIncomingTransferResponse.PostIncomingTransferResult.Result.ToUpper() == "PASSED" ? 0 : 1;
                                    respData.RespMessage = respData.PostIncomingTransferResponse.PostIncomingTransferResult.Result.ToUpper() == "PASSED" ? respData.PostIncomingTransferResponse.PostIncomingTransferResult.Reference : "Failed " +
                                        respData.PostIncomingTransferResponse.PostIncomingTransferResult.ErrorDetail != null ? respData.PostIncomingTransferResponse.PostIncomingTransferResult.ErrorDetail : respData.PostIncomingTransferResponse.AuthInfo.COMMENTS;
                                }
                            }
                        }
                        //Log.Infor(logFile, "NCBAGateway.PostTxnToCBSAsync()", "***********END***************************");
                        respData.respdata = result.Data;
                        return respData;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "NCBAGateway.PostTxnToCBSAsync.Failure", result.Data);
                        //Log.Infor(logFile, "NCBAGateway.PostTxnToCBSAsync()", "***********END***************************");
                        return new NCBA_PostIncomingTransferResponseModel
                        {
                            RespStatus = 1,
                            //RespMessage = "Request failed due to an error!",
                            RespMessage = result.Data,
                            respdata = result.Data
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "NCBAGateway.PostTxnToCBSAsync.Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            //Log.Infor(logFile, "NCBAGateway.PostTxnToCBSAsync()", "***********END***************************");
            return resp;

        }

        public async Task<NCBA_PaymentConfirmationResponse> PaymentConfirmationResponseAsync(NCBA_CallBackRequestModel ReqData)
        {
            var resp = new NCBA_PaymentConfirmationResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "NCBAGateway.PaymentConfirmationResponseAsync()", "***********START***************************");
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Payment Confirmation Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Payment Confirmation Body");
                //Log.Infor(logFile, "NCBAGateway.PaymentConfirmationResponseAsync()-URL", ReqData.PostUrl);
                Log.Infor(logFile, "NCBAGateway.PaymentConfirmationResponseAsync.Payload", ReqData.PostUrl+"|"+ReqData.PostData);

                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;

                    //--- Make request
                    var result = await restApi.SendRequestNCBAAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data 
                        var respData = new NCBA_PaymentConfirmationResponse
                        {
                            RespStatus = 0,
                            RespMessage = result.Data,
                            respdata = result.Data,
                        };
                        Log.Infor(logFile, "NCBAGateway.PaymentConfirmationResponseAsync.Success ", result.Data);
                        //Log.Infor(logFile, "NCBAGateway.PaymentConfirmationResponseAsync()", "***********END***************************");
                        return respData;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "NCBAGateway.PaymentConfirmationResponseAsync.Failure", result.Data);
                        //Log.Infor(logFile, "NCBAGateway.PaymentConfirmationResponseAsync()", "***********END***************************");
                        return new NCBA_PaymentConfirmationResponse
                        {
                            RespStatus = 1,
                            RespMessage = "Request failed due to an error!",
                            respdata = result.Data
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "NCBAGateway.PaymentConfirmationResponseAsync.Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            //Log.Infor(logFile, "NCBAGateway.PaymentConfirmationResponseAsync()", "***********END***************************");
            return resp;

        }

        public async Task<NCBA_CallBackResponseModel> CallbackRequestAsync(NCBA_CallBackRequestModel ReqData)
        {

            var resp = new NCBA_CallBackResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Inward Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Request Body");
                //if (string.IsNullOrEmpty(ReqData.CertPathpfx_))
                //    throw new Exception("Null Certificate Path");
                //if (string.IsNullOrEmpty(ReqData.CertPwdpfx_))
                //    throw new Exception("Null Certificate Password");
                ////--Load Certificate
                //X509Certificate2 cert = new X509Certificate2(ReqData.CertPathpfx_, ReqData.CertPwdpfx_);
                //if (cert.ToString().Length < 1)
                //    throw new Exception("Failed to Load Certificate");
                Log.Infor(logFile, "Bl.NCBAGateway.CallbackRequestAsync", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}");
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;
                    Log.Infor(logFile, "NCBAGateway.CallbackRequestAsync.Body", ReqData.PostData);
                    //--- Make request
                    var result = await restApi.SendRequestNCBAAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {

                        Log.Infor(logFile, "NCBAGateway.CallbackRequestAsync.Success ", result.Data);
                        //--- Get data
                        var respData = new NCBA_CallBackResponseModel
                        {
                            RespStatus = 0,
                            RespMessage = result.Data,
                            status_code = result.StatusCode,
                            respdata = result.Data
                        };
                        return respData;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "NCBAGateway.CallbackRequestAsync.Failure", result.Data);
                        return new NCBA_CallBackResponseModel
                        {
                            RespStatus = 1,
                            RespMessage = result.Data,
                            respdata = result.Data,
                            status_code = result.StatusCode
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "NCBAGateway.CallbackRequestAsync.Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;

        }


        #endregion

        #region Private methods

        private static string GetSHA256Base64(string inputString)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(inputString);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                string base64String = Convert.ToBase64String(hashBytes);

                return base64String;
            }
        }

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
            [NotMapped, JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [NotMapped, JsonProperty("respMessage")]
            public string RespMessage { get; set; }

            [NotMapped, JsonProperty("respdata")]
            public string respdata { get; set; }

            public int Code { get; set; }

        }

        public class NCBA_SessionRequestModel
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string PostUrl { get; set; }
            //public string CertPathpfx_ { get; set; }
            //public string CertPwdpfx_ { get; set; }
        }

        public class NCBA_SessionResponseModel : BaseResponse
        {
            [JsonProperty("CreateSessionRespone", NullValueHandling = NullValueHandling.Ignore)]
            public CreateSessionRespone CreateSessionRespone { get; set; }
        }
        public class CreateSessionRespone
        {
            [JsonProperty("Status", NullValueHandling = NullValueHandling.Ignore)]
            public string Status;

            [JsonProperty("sessionId", NullValueHandling = NullValueHandling.Ignore)]
            public string sessionId;

            [JsonProperty("sessionExpiry", NullValueHandling = NullValueHandling.Ignore)]
            public string sessionExpiry;
        }


        public class NCBA_ValidateAccountReqModel
        {
            public string SessionId { get; set; }

            public string PostUrl { get; set; }

            public string PostData { get; set; }

            //public string CertPathpfx_ { get; set; }

            //public string CertPwdpfx_ { get; set; }
        }
        public class NCBA_ValidateAccountResponseModel : BaseResponse
        {
            [JsonProperty("ValidateAccountResponse")]
            public ValidateAccountResponse ValidateAccountResponse { get; set; }
        }

        public class ValidateAccountResponse
        {
            [JsonProperty("ValidateAccountResult")]
            public ValidateAccountResult ValidateAccountResult { get; set; }

            [JsonProperty("AuthInfo")]
            public AuthInfo AuthInfo { get; set; }
        }

        public class ValidateAccountResult
        {

            [JsonProperty("Status")]
            public string Status { get; set; }

            [JsonProperty("AccountReference")]
            public string AccountReference { get; set; }

            [JsonProperty("AccountTitle")]
            public string AccountTitle { get; set; }
        }

        public class AuthInfo
        {
            [JsonProperty("STATUS")]
            public string STATUS { get; set; }

            [JsonProperty("COMMENTS")]
            public string COMMENTS { get; set; }
        }


        public class NCBA_PostIncomingTransferRequestModel
        {

            public string SessionId { get; set; }

            public string PostUrl { get; set; }

            public string PostData { get; set; }
            //    public string CertPathpfx_ { get; set; }
            //    public string CertPwdpfx_ { get; set; }
        }

        public class NCBA_PostIncomingTransferResponseModel : BaseResponse
        {
            [JsonProperty("PostIncomingTransferResponse", NullValueHandling = NullValueHandling.Ignore)]
            public PostIncomingTransferResponse PostIncomingTransferResponse { get; set; }
        }
        public class PostIncomingTransferResponse
        {
            [JsonProperty("PostIncomingTransferResult", NullValueHandling = NullValueHandling.Ignore)]
            public PostIncomingTransferResult PostIncomingTransferResult { get; set; }

            [JsonProperty("AuthInfo", NullValueHandling = NullValueHandling.Ignore)]
            public AuthInfo AuthInfo { get; set; }
        }

        public class PostIncomingTransferResult
        {
            [JsonProperty("Result", NullValueHandling = NullValueHandling.Ignore)]
            public string Result { get; set; }

            [JsonProperty("ISO_Result", NullValueHandling = NullValueHandling.Ignore)]
            public string ISO_Result { get; set; }

            [JsonProperty("Reference", NullValueHandling = NullValueHandling.Ignore)]
            public string Reference { get; set; }

            [JsonProperty("ErrorDetail", NullValueHandling = NullValueHandling.Ignore)]
            public string ErrorDetail { get; set; }
        }
        public class NCBA_CallBackRequestModel
        {
            //public string token { get; set; }
            public string PostUrl { get; set; }
            public string PostData { get; set; }
            //public string CertPathpfx_ { get; set; }
            //public string CertPwdpfx_ { get; set; }
        }
        public class NCBA_CallBackResponseModel : BaseResponse
        {

            //    [JsonProperty("error")]
            //    public bool error;

            //    [JsonProperty("message")]
            //    public string message;

            [JsonProperty("status_code")]
            public int status_code;
        }


        public class NCBA_PaymentConfirmationResponse : BaseResponse
        {
            [JsonProperty("PaymentConfirmationRespone")]
            public PaymentConfirmationRespone PaymentConfirmationRespone;
        }
        public class PaymentConfirmationRespone
        {
            [JsonProperty("StatusCode")]
            public string StatusCode;

            [JsonProperty("StatusDescription")]
            public string StatusDescription;

            [JsonProperty("UniqueReference")]
            public string UniqueReference;
        }

        #endregion
    }

}
