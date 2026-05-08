using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;
namespace OrionGate.DBL.Gateways
{

    public class UsaccoGateway
    {
        public string logFile { get; set; }
        public UsaccoGateway(string logfile)
        {
            logFile = logfile;
        }

        #region public methods


        public async Task<UsaccoAccountStatusResponseModel> CustomerAccountStatusRequestAsync(UsaccoALLRequestModel ReqData)
        {
            var resp = new UsaccoAccountStatusResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Acount Validation URL");
                //if (string.IsNullOrEmpty(ReqData.PostData))
                //    throw new Exception("Null Post Data");
                if (string.IsNullOrEmpty(ReqData.CBSUser))
                    throw new Exception("Null CBS User");
                if (string.IsNullOrEmpty(ReqData.CBSPwd))
                    throw new Exception("Null CBS Password");

                //Log.Infor(logFile, "Bl.UsaccoGateway.CustomerAccountStatusRequestAsync().Request", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}");//, USR: {ReqData.CBSUser}:{ReqData.CBSPwd}");
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(ReqData.CBSUser + ":" + ReqData.CBSPwd));
                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Get, headers, logFile: logFile))
                {
                    //--- Process data

                    //var postJson = ReqData.PostData;
                    //--- Make request
                    var result = await restApi.SendRequestAsync("");
                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        //Log.Infor(logFile, "Bl.UsaccoGateway.CustomerAccountStatusRequestAsync().Success", result.Data);
                        resp = JsonConvert.DeserializeObject<UsaccoAccountStatusResponseModel>(result.Data);
                        if (resp == null)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "Failed to Process Account Status Response";
                            resp.respdata = result.Data;
                            Log.Error(logFile, "Bl.UsaccoGateway.CustomerAccountStatusRequestAsync()", "Failed to Process Account Status Response: "+result.Data);
                            return resp;
                        }
                        else
                        {
                            if (resp.isActive == 1)
                            {
                                resp.RespStatus = 0;
                                resp.RespMessage = result.Data;
                            }
                            else if (resp.isActive == 0)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = result.Data;
                            }
                            else
                            {
                                resp.RespStatus = 2;
                                resp.RespMessage = resp.description == null ? "Invalid Account Status" : resp.description;
                            }
                        }
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response 
                        Log.Error(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync().Failed", result.Data);
                        resp = new UsaccoAccountStatusResponseModel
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
                Log.Error(logFile, "NCBAGateway.CustomerAccountStatusRequestAsync().Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;
        }

        public async Task<UsaccoAccountBalanceResponseModel> CustomerAccountBalanceRequestAsync(UsaccoALLRequestModel ReqData)
        {
            var resp = new UsaccoAccountBalanceResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Acount Validation URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Post Data");
                if (string.IsNullOrEmpty(ReqData.CBSUser))
                    throw new Exception("Null CBS User");
                if (string.IsNullOrEmpty(ReqData.CBSPwd))
                    throw new Exception("Null CBS Password");

                //Log.Infor(logFile, "Bl.UsaccoGateway.CustomerAccountBalanceRequestAsync().Request", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}, USR: {ReqData.CBSUser}:{ReqData.CBSPwd}");
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(ReqData.CBSUser + ":" + ReqData.CBSPwd));
                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data

                    var postJson = ReqData.PostData;
                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);
                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        //Log.Infor(logFile, "Bl.UsaccoGateway.CustomerAccountBalanceRequestAsync().Success", result.Data);
                        resp = JsonConvert.DeserializeObject<UsaccoAccountBalanceResponseModel>(result.Data);
                        if (resp == null)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "Failed to Process Account Balance Response";
                            resp.respdata = result.Data;
                            Log.Error(logFile, "Bl.UsaccoGateway.CustomerAccountBalanceRequestAsync()", "Failed to Process Account Balance Response");
                            return resp;
                        }
                        else
                        {
                            if (resp.clientId == 0)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = resp.lastName;
                            }
                            else if (resp.clientId > 0)
                            {
                                resp.RespStatus = 0;
                                resp.RespMessage = result.Data;
                            }
                            else
                            {
                                resp.RespStatus = 2;
                                resp.RespMessage = "Invalid Balance Response";
                            }
                        }
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response 
                        Log.Error(logFile, "Bl.UsaccoGateway.CustomerAccountStatusRequestAsync().Failed", result.Data);
                        resp = new UsaccoAccountBalanceResponseModel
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
                Log.Error(logFile, "UsaccoGateway.CustomerAccountStatusRequestAsync().Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;
        }

        public async Task<UsaccoPostTxnResponse> PostTxnToCBSAsync(UsaccoALLRequestModel ReqData)
        {
            var resp = new UsaccoPostTxnResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null CBS Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Post Data");
                if (string.IsNullOrEmpty(ReqData.CBSUser))
                    throw new Exception("Null CBS User");
                if (string.IsNullOrEmpty(ReqData.CBSPwd))
                    throw new Exception("Null CBS Password");

                //Log.Infor(logFile, "Bl.UsaccoGateway.PostTxnToCBSAsync().Request", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}, USR: {ReqData.CBSUser}:{ReqData.CBSPwd}");
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(ReqData.CBSUser + ":" + ReqData.CBSPwd));
                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        resp = JsonConvert.DeserializeObject<UsaccoPostTxnResponse>(result.Data);
                        //respData.RespStatus = 0;
                        Log.Infor(logFile, "Bl.UsaccoGateway.PostTxnToCBSAsync().Success ", result.Data);

                        if (resp == null)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "Failed to Process PostTxnToCBS Response";
                            resp.respdata = result.Data;
                            return resp;
                        }
                        else
                        {
                            if (resp.status == 1)
                            {
                                resp.RespStatus = 0;
                                resp.RespMessage = result.Data;
                            }
                            else if (resp.status == 0)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = result.Data;
                            }
                            else
                            {
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Data;
                            }
                        }
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.UsaccoGateway.PostTxnToCBSAsync().Failed", result.Data);
                        return new UsaccoPostTxnResponse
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
                Log.Error(logFile, "Bl.UsaccoGateway.PostTxnToCBSAsync().Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;

        }

        public async Task<UsaccoPaymentCallBackResponseModel> PaymentConfirmationResponseAsync(UsaccoPaymentCallBackRequestModel ReqData)
        {
            var resp = new UsaccoPaymentCallBackResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Payment Confirmation Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Payment Confirmation Body");

                //Log.Infor(logFile, "Bl.UsaccoGateway.PaymentConfirmationResponseAsync().Request", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}");
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "Bl.UsaccoGateway.PaymentConfirmationResponseAsync().Success ", result.Data);
                        //--- Get data 
                        resp = JsonConvert.DeserializeObject<UsaccoPaymentCallBackResponseModel>(result.Data);
                        resp.RespStatus = resp.stat;
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.UsaccoGateway.PaymentConfirmationResponseAsync().Failed", result.Data);
                        return new UsaccoPaymentCallBackResponseModel
                        {
                            RespStatus = 1,
                            RespMessage = result.Data + "" + result.Exception.ToString(),
                            respdata = result.Data
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Bl.UsaccoGateway.PaymentConfirmationResponseAsync().Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;
        }

        public async Task<UsaccoAccountMngtResponseModel> AccountMngtConfirmationResponseAsync(UsaccoAccountMngtCallBackRequestModel ReqData)
        {
            var resp = new UsaccoAccountMngtResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "Bl.UsaccoGateway.AccountMngtConfirmationResponseAsync()", "***********START***************************");
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Payment Confirmation Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Payment Confirmation Body");
                //Log.Infor(logFile, "Bl.UsaccoGateway.AccountMngtConfirmationResponseAsync().Request", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}");
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "Bl.UsaccoGateway.AccountMngtConfirmationResponseAsync().Success ", result.Data);
                        //--- Get data 
                        resp = JsonConvert.DeserializeObject<UsaccoAccountMngtResponseModel>(result.Data);
                        resp.RespStatus = resp.stat;
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.UsaccoGateway.AccountMngtConfirmationResponseAsync().Failed", result.Data);
                        return new UsaccoAccountMngtResponseModel
                        {
                            RespStatus = 1,
                            RespMessage = result.Data + "" + result.Exception.ToString(),
                            respdata = result.Data
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Bl.UsaccoGateway.PaymentConfirmationResponseAsync().Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;
        }


        #endregion

        #region Back Office Request

        #endregion

        #region Models

        public class HttpResult
        {
            public bool Success { get; set; }
            public string Data { get; set; }
            public Exception Exception { get; set; }
            public int StatusCode { get; set; }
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
        public class UsaccoALLRequestModel
        {
            public string CBSUser { get; set; }

            public string CBSPwd { get; set; }

            public string PostUrl { get; set; }

            public string PostData { get; set; }

        }

        public class UsaccoAccountStatusResponseModel : BaseResponse
        {
            [JsonProperty("description")]
            public string description { get; set; }

            [JsonProperty("isActive")]
            public int isActive { get; set; }
        }

        public class UsaccoAccountBalanceResponseModel : BaseResponse
        {
            [JsonProperty("clientId")]
            public int clientId { get; set; }

            [JsonProperty("balance")]
            public double balance { get; set; }

            [JsonProperty("product")]
            public string product { get; set; }

            [JsonProperty("currency")]
            public string currency { get; set; }

            [JsonProperty("firstName")]
            public string firstName { get; set; }

            [JsonProperty("lastName")]
            public string lastName { get; set; }
        }

        public class UsaccoPostTxnResponse : BaseResponse
        {
            [JsonProperty("status")]
            public int status { get; set; }

            [JsonProperty("message")]
            public string message { get; set; }

            [JsonProperty("transferId")]
            public int transferId { get; set; }
        }

        public class UsaccoPaymentCallBackRequestModel
        {
            public string PostUrl { get; set; }

            public string PostData { get; set; }
        }
        public class UsaccoPaymentCallBackResponseModel : BaseResponse
        {
            [JsonProperty("stat")]
            public int stat { get; set; }
            [JsonProperty("msg")]
            public string msg { get; set; }
            [JsonProperty("data")]
            public dynamic data { get; set; }
        }

        public class UsaccoAccountMngtCallBackRequestModel
        {
            public string PostUrl { get; set; }

            public string PostData { get; set; }
        }
        public class UsaccoAccountMngtResponseModel : BaseResponse
        {
            [JsonProperty("stat")]
            public int stat { get; set; }
            [JsonProperty("msg")]
            public string msg { get; set; }
            [JsonProperty("data")]
            public dynamic data { get; set; }

        }



        #endregion
    }

}
