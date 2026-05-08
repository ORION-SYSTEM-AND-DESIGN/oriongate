using Newtonsoft.Json;
using OrionGate.ISO20022.AccountClosingRequest;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;
using static System.Collections.Specialized.BitVector32;

namespace OrionGate.DBL.Gateways
{

    public class UngukaGateway
    {
        public string logFile { get; set; }
        public UngukaGateway(string logfile)
        {
            logFile = logfile;
        }

        #region public methods

        public async Task<UngukaCBSResponse> CBSAPIRequestAsync(UngukaALLRequestModel ReqData)
        {
            var resp = UngukaCreateDefaultResponse();
            string MsgTitle = "";
            try
            {
               
                UngukaValidateRequest(ReqData);
                if (ReqData.Action == 1)
                    MsgTitle = "Account";
                else if (ReqData.Action == 2)
                    MsgTitle = "Incoming Transfer";
                else
                    MsgTitle = "CBS Posting";

                Log.Infor(logFile, "Bl.UngukaGateway.CBSAPIRequestAsync", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}");
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestAsync(ReqData.PostData);
                    //---- Process result
                    if (result.Success)
                    {  
                        Log.Infor(logFile, "Bl.UngukaGateway.CBSAPIRequestAsync.Success."+ MsgTitle, result.Data);
                        resp = UngukaProcessCBSApiResponse(result.Data, ReqData.Action);
                    }
                    else
                    {
                        Log.Error(logFile, "Bl.UngukaGateway.CBSAPIRequestAsync.Failed." + MsgTitle, result.Data);
                        resp = UngukaCreateErrorResponse(result.Data, ReqData.Action);
                    }
                }
            }
            catch (Exception ex)
            {
                resp = UngukaGatewayException(ex, ReqData.Action);
            }
            return resp;
        } 
         
        public async Task<UngukaPaymentCallBackResponseModel> PaymentConfirmationResponseAsync(UngukaPaymentCallBackRequestModel ReqData)
        {
            var resp = new UngukaPaymentCallBackResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Payment Confirmation Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Payment Confirmation Body");

                Log.Infor(logFile, "Bl.UngukaGateway.PaymentConfirmationResponseAsync.Request", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}");
                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "Bl.UngukaGateway.PaymentConfirmationResponseAsync.Success ", result.Data);
                        //--- Get data 
                        resp = JsonConvert.DeserializeObject<UngukaPaymentCallBackResponseModel>(result.Data);
                        resp.RespStatus = resp.stat;
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.UngukaGateway.PaymentConfirmationResponseAsync.Failed", result.Data);
                        return new UngukaPaymentCallBackResponseModel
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
                Log.Error(logFile, "Bl.UngukaGateway.PaymentConfirmationResponseAsync.Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;
        }

        public async Task<UngukaAccountMngtResponseModel> AccountMngtConfirmationResponseAsync(UngukaAccountMngtCallBackRequestModel ReqData)
        {
            var resp = new UngukaAccountMngtResponseModel { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "Bl.UsaccoGateway.AccountMngtConfirmationResponseAsync()", "***********START***************************");
            try
            {
                if (ReqData == null)
                    throw new Exception("Null Request");
                if (string.IsNullOrEmpty(ReqData.PostUrl))
                    throw new Exception("Null Payment Confirmation Posting URL");
                if (string.IsNullOrEmpty(ReqData.PostData))
                    throw new Exception("Null Payment Confirmation Body");

                Log.Infor(logFile, "Bl.UngukaGateway.AccountMngtConfirmationResponseAsync.Request", $"URL: {ReqData.PostUrl},PayLoad: {ReqData.PostData}");

                using (var restApi = new RestApiClient(ReqData.PostUrl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = ReqData.PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "Bl.UngukaGateway.AccountMngtConfirmationResponseAsync.Success ", result.Data);
                        //--- Get data 
                        resp = JsonConvert.DeserializeObject<UngukaAccountMngtResponseModel>(result.Data);
                        resp.RespStatus = resp.stat;
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.UngukaGateway.AccountMngtConfirmationResponseAsync.Failed", result.Data);
                        return new UngukaAccountMngtResponseModel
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
                Log.Error(logFile, "Bl.UngukaGateway.PaymentConfirmationResponseAsync.Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            return resp;
        }


        #endregion
      
        #region Private Methods
        private UngukaCBSResponse UngukaCreateDefaultResponse()
        {
            return new UngukaCBSResponse
            {
                RespStatus = 1,
                RespMessage = "Request was not executed!"
            };
        }
       
        private void UngukaValidateRequest(UngukaALLRequestModel reqData)
        {
            if (reqData == null)
                throw new ArgumentException("Null Request");

            if (string.IsNullOrEmpty(reqData.PostUrl))
                throw new ArgumentException("Null Account Validation URL");
        }
       
        private UngukaCBSResponse UngukaProcessCBSApiResponse(string data, int action)
        {
            var response = JsonConvert.DeserializeObject<UngukaCBSResponse>(data);
            if (response == null)
            {
                switch (action)
                {
                    case 1: // Account
                        Log.Error(logFile, "Bl.UngukaGateway.Account.UngukaProcessCBSApiResponse", "Failed to process Account Status Response");
                        return UngukaCreateErrorResponse("Failed to Process Account Status Response", action, data);

                    case 2: // Incoming Upload
                        Log.Error(logFile, "Bl.UngukaGateway.CBSPost.UngukaProcessCBSApiResponse", "Failed to process CBS Posting Response");
                        return UngukaCreateErrorResponse("Failed to Process CBS Posting Response", action, data);

                    default:
                        return UngukaCreateErrorResponse("Failed to Process CBS Posting Response", action, data);
                }

            }
            if (response.responseCode.Trim() == "00") // OK
            {
                return UngukaValidateCBSResponse(response, action);
            }
            else
            {
                switch (action)
                {
                    case 1: // Account
                        return UngukaCreateErrorResponse(response.responseCode + " " + (response.responseMessage ?? "Invalid Account Status"), action, data);

                    case 2: // Incoming Upload
                        return UngukaCreateErrorResponse(response.responseCode + " " + (response.responseMessage ?? "Error Posting to CBS"), action, data);

                    default:
                        return UngukaCreateErrorResponse("Failed to Process CBS Posting Response", action, data);
                } 
            }
        }

        private UngukaCBSResponse UngukaValidateCBSResponse(UngukaCBSResponse response, int action)
        {
            if (action==1)
            {
                var rwfAccount = response?.account?.accounts?.FirstOrDefault(a => a.accountCurrency.Trim() == "RWF");

                if (rwfAccount == null)
                {
                    return UngukaCreateErrorResponse("No Account for RWF", action);
                }
                return rwfAccount.accountStatus.Trim().ToUpper() switch
                {
                    "ACTIVE" when rwfAccount.cashDepositAllowed.Trim().ToUpper() == "YES" => new UngukaCBSResponse
                    {
                        RespStatus = 0,
                        RespMessage = $"{rwfAccount.accountStatus} | {rwfAccount.accountName} | {rwfAccount.productDesc}"
                    },
                    "ACTIVE" => UngukaCreateErrorResponse("Cash Deposit Not Allowed", action),
                    _ => UngukaCreateErrorResponse(rwfAccount.accountStatus, action)
                };
            }
            else if (action==2)
            {
                return response;
            }
            else
                return new UngukaCBSResponse { RespStatus = 1, RespMessage = "Not Implemented" };
        }
        
        private UngukaCBSResponse UngukaCreateErrorResponse(string message,int action, string data = null)
        {
            //var response = JsonConvert.DeserializeObject<UngukaCBSResponse>(data);
            if (action == 1)
                Log.Error(logFile, "UngukaGateway.Account.Error", message +" "+ data ?? " ");
            else if (action == 2)
                Log.Error(logFile, "UngukaGateway.PostToCBS.Error", message + " " + data ?? " ");
            else
                Log.Error(logFile, "UngukaGateway.Error", message + " " + data ?? " ");
            return new UngukaCBSResponse
            {
                RespStatus = 2,
                RespMessage = message,
                respdata = data
            };
        }
        private UngukaCBSResponse UngukaGatewayException(Exception ex, int action)
        {
            if (action == 1)
                Log.Error(logFile, "UngukaGateway.Account.Error", ex);
            else if (action == 2)
                Log.Error(logFile, "UngukaGateway.PostToCBS.Error", ex);
            else
                Log.Error(logFile, "UngukaGateway.Error", ex);
            return UngukaCreateErrorResponse("Request failed due to an error!", action, ex.Message);
        }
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
        public class UngukaALLRequestModel
        {
            public int Action { get; set; }
            public string PostUrl { get; set; }
            public string PostData { get; set; }
        }

        public class UngukaCBSResponse : BaseResponse
        {
            [JsonProperty("responseCode")]
            public string responseCode;

            [JsonProperty("responseMessage")]
            public string responseMessage;

            [JsonProperty("cbsReference")]
            public string cbsReference;

            [JsonProperty("customerData")]
            public object customerData;

            [JsonProperty("custNo")]
            public string custNo;

            [JsonProperty("custName")]
            public string custName;

            [JsonProperty("account")]
            public Account account;

            [JsonProperty("mobileNumber")]
            public string mobileNumber;

            [JsonProperty("ledgerBal")]
            public decimal ledgerBal;
            
            [JsonProperty("availableBal")]
            public decimal availableBal; 

        }
        public class Account
        {
            [JsonProperty("accounts")]
            public List<AccountBody> accounts;
        }

        public class AccountBody
        {
            [JsonProperty("accountNumber")]
            public string accountNumber;

            [JsonProperty("accountType")]
            public string accountType;

            [JsonProperty("accountStatus")]
            public string accountStatus;

            [JsonProperty("accountCurrency")]
            public string accountCurrency;

            [JsonProperty("productCode")]
            public string productCode;

            [JsonProperty("productDesc")]
            public string productDesc;

            [JsonProperty("accountName")]
            public string accountName;

            [JsonProperty("cashWithdrawAllowed")]
            public string cashWithdrawAllowed;

            [JsonProperty("cashDepositAllowed")]
            public string cashDepositAllowed;

            [JsonProperty("cashTransferAllowed")]
            public string cashTransferAllowed;

            [JsonProperty("blocks")]
            public Blocks blocks;

            [JsonProperty("balance")]
            public decimal balance;
        }

        public class Blocks
        {
            [JsonProperty("blockTypeCode")]
            public string blockTypeCode;

            [JsonProperty("accountId")]
            public string accountId;

            [JsonProperty("cashWithdrawAllowed")]
            public string cashWithdrawAllowed;

            [JsonProperty("cashDepositAllowed")]
            public string cashDepositAllowed;

            [JsonProperty("cashTransferAllowed")]
            public string cashTransferAllowed;
        }
         
         
        public class UngukaPaymentCallBackRequestModel
        {
            public string PostUrl { get; set; }

            public string PostData { get; set; }
        }
       
        public class UngukaPaymentCallBackResponseModel : BaseResponse
        {
            [JsonProperty("stat")]
            public int stat { get; set; }
            [JsonProperty("msg")]
            public string msg { get; set; }
            [JsonProperty("data")]
            public dynamic data { get; set; }
        }

        public class UngukaAccountMngtCallBackRequestModel
        {
            public string PostUrl { get; set; }

            public string PostData { get; set; }
        }
        public class UngukaAccountMngtResponseModel : BaseResponse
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
