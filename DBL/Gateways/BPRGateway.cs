using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Gateways
{

    public class BPRGateway
    {
        public string logFile { get; set; }
        public BPRGateway(string logfile)
        {
            logFile = logfile;
        }
        #region public methods

        public async Task<BPR_ValidateAccountResponse> CustomerAccountStatusRequestAsync(string PostData, string CBSUser, string CBSPwd, string EndPointurl)
        {
            var resp = new BPR_ValidateAccountResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********START***************************");
            try
            {
                PostData = PostData.Trim();
                CBSUser = CBSUser.Trim();
                CBSPwd = CBSPwd.Trim();
                EndPointurl = EndPointurl.Trim();

                if (string.IsNullOrEmpty(EndPointurl))
                    throw new Exception("Null Acount Validation EndPoint URL");
                if (string.IsNullOrEmpty(PostData))
                    throw new Exception("Null Account Request Post Data");
                if (string.IsNullOrEmpty(CBSUser))
                    throw new Exception("Null CBS User");
                if (string.IsNullOrEmpty(CBSPwd))
                    throw new Exception("Null CBS Password");
                //Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", EndPointurl+"|"+PostData+"|"+ CBSUser + "|"+ CBSPwd);

                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(CBSUser + ":" + CBSPwd));
                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(EndPointurl, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data                   
                    var postJson = PostData;
                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        // BPR_ValidateAccountResponse respData = null;
                        //--- Get data
                        Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()-Success", result.Data);
                        resp = JsonConvert.DeserializeObject<BPR_ValidateAccountResponse>(result.Data);
                        if (resp == null)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "Failed to Process ValidateAccountResponse Response";
                            Log.Error(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                            resp.respdata = result.Data;
                            return resp;
                        }
                        else
                        {
                            //statusCode
                            if (resp.header == null)
                            {
                                resp.RespStatus = 2;
                                resp.RespMessage = "Null Header: Failed to Process ValidateAccountResponse Response";
                                Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                                resp.respdata = result.Data;
                                return resp;
                            }
                            else
                            {
                                if (resp.responsePayload == null && resp.header.statusCode.Trim() == "0")
                                {
                                    resp.RespStatus = 2;
                                    resp.RespMessage = "Null responsePayload : Failed to Process ValidateAccountResult Response";
                                }
                                else
                                {
                                    if (resp.header.statusCode.Trim() == "0")
                                    {
                                        if (resp.responsePayload.accountInfo.accountStatus.Trim().ToUpper() == "OPEN" || resp.responsePayload.accountInfo.accountStatus.Trim().ToUpper() == "ACTIVE")
                                        {
                                            //Check Restriction Now
                                            //CREDIT or ALL then Reject
                                            if (resp.responsePayload.accountInfo.postingRestrictType.Trim().ToUpper() == "CREDIT" || resp.responsePayload.accountInfo.postingRestrictType.Trim().ToUpper() == "ALL")
                                            {
                                                resp.RespStatus = 1;
                                                resp.RespMessage = "postingRestrictType:" + resp.responsePayload.accountInfo.postingRestrictType.Trim().ToUpper();
                                                Log.Error(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", resp.RespMessage);
                                            }
                                            else
                                            {
                                                resp.RespStatus = 0;
                                                resp.RespMessage = "messageCode: " + resp.header.messageCode + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                                Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", resp.RespMessage);
                                            }
                                        }
                                        else
                                        {
                                            resp.RespStatus = 1;
                                            resp.RespMessage = "messageCode: " + resp.header.messageCode + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                            Log.Error(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", resp.RespMessage);
                                        }
                                        resp.respdata = result.Data;
                                        Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                                        return resp;
                                    }
                                    else
                                    {
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "messageCode: " + resp.header.messageCode + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                        resp.respdata = result.Data;
                                        Log.Error(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", resp.RespMessage);
                                        Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                                        return resp;
                                    }

                                }

                            }
                        }
                        Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                        resp.respdata = result.Data;
                        return resp;
                    }
                    else
                    {
                        //--- Error response 
                        Log.Error(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", result.Data);
                        Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
                        resp = new BPR_ValidateAccountResponse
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
                Log.Error(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()-Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            Log.Infor(logFile, "Bl.BPRGateway.CustomerAccountStatusRequestAsync()", "***********END***************************");
            return resp;

        }

        public async Task<BPR_PostIncomingTransferResponse> PostTxnToCBSAsync(string PostData, string CBSUser, string CBSPwd, string EndPointurl)
        {
            var resp = new BPR_PostIncomingTransferResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********START***************************");
            try
            {
                PostData = PostData.Trim();
                CBSUser = CBSUser.Trim();
                CBSPwd = CBSPwd.Trim();
                EndPointurl = EndPointurl.Trim();

                if (string.IsNullOrEmpty(EndPointurl))
                    throw new Exception("Null Inward Payment EndPoint URL");
                if (string.IsNullOrEmpty(PostData))
                    throw new Exception("Null Inward Payment  Request Post Data");
                if (string.IsNullOrEmpty(CBSUser))
                    throw new Exception("Null CBS User");
                if (string.IsNullOrEmpty(CBSPwd))
                    throw new Exception("Null CBS Password");
                //Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", EndPointurl+"|"+ PostData+"|"+CBSUser + "|" + CBSPwd);
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(CBSUser + ":" + CBSPwd));
                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(EndPointurl, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()-Success ", result.Data);
                        //--- Get data
                        resp = JsonConvert.DeserializeObject<BPR_PostIncomingTransferResponse>(result.Data);
                        if (resp == null)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "Failed to Process PostIncomingTransferResponse Response";
                            Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********END***************************");
                            resp.respdata = result.Data;
                            return resp;
                        }
                        else
                        {
                            //statusCode
                            if (resp.header == null)
                            {
                                resp.RespStatus = 2;
                                resp.RespMessage = "Null Header: Failed to Process PostIncomingTransferResponse Response";
                                Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********END***************************");
                                resp.respdata = result.Data;
                                return resp;
                            }
                            else
                            {
                                if (resp.responsePayload == null && resp.header.statusCode.Trim() == "0")
                                {
                                    resp.RespStatus = 2;
                                    resp.RespMessage = "Null responsePayload.transactionInfo : Failed to Process PostIncomingTransfer Response";
                                    Log.Error(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********END***************************");
                                    resp.respdata = result.Data;
                                    return resp;
                                }
                                else
                                {
                                    if (resp.header.statusCode.Trim() == "0")
                                    {
                                        if (!string.IsNullOrEmpty(resp.responsePayload.transactionInfo.transactionID.Trim()))
                                        {
                                            resp.RespStatus = 0;
                                            resp.RespMessage = "messageCode: " + resp.header.messageCode + "||transactionID: " + resp.responsePayload.transactionInfo.transactionID.Trim() + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                            resp.Data1 = resp.responsePayload.transactionInfo.transactionID.Trim();
                                        }
                                        else
                                        {
                                            resp.RespStatus = 1;
                                            resp.RespMessage = "messageCode: " + resp.header.messageCode + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                            resp.Data1 = resp.header.messageID;
                                        }
                                        Log.Error(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********END***************************");
                                        resp.respdata = result.Data;
                                        return resp;
                                    }
                                    else
                                    {
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "messageCode: " + resp.header.messageCode + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                        Log.Error(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********END***************************");
                                        resp.respdata = result.Data;
                                        resp.Data1 = resp.header.messageID;
                                        return resp;
                                    }

                                }
                            }
                        }
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", result.Data);
                        Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********END***************************");
                        resp = new BPR_PostIncomingTransferResponse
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
                Log.Error(logFile, "BPRGateway.PostTxnToCBSAsync()-Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            Log.Infor(logFile, "Bl.BPRGateway.PostTxnToCBSAsync()", "***********END***************************");
            return resp;

        }

        public async Task<BPR_PostReversalTransferResponse> PostTxnReversalToCBSAsync(string PostData, string CBSUser, string CBSPwd, string EndPointurl)
        {
            var resp = new BPR_PostReversalTransferResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********START***************************");
            try
            {
                PostData = PostData.Trim();
                CBSUser = CBSUser.Trim();
                CBSPwd = CBSPwd.Trim();
                EndPointurl = EndPointurl.Trim();

                if (string.IsNullOrEmpty(EndPointurl))
                    throw new Exception("Null Inward Payment EndPoint URL");
                if (string.IsNullOrEmpty(PostData))
                    throw new Exception("Null Inward Payment  Request Post Data");
                if (string.IsNullOrEmpty(CBSUser))
                    throw new Exception("Null CBS User");
                if (string.IsNullOrEmpty(CBSPwd))
                    throw new Exception("Null CBS Password");
                //Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", EndPointurl + "|" + PostData + "|" + CBSUser + "|" + CBSPwd);
                string encoded = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(CBSUser + ":" + CBSPwd));
                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + encoded);

                using (var restApi = new RestApiClient(EndPointurl, RestApiClient.RequestType.Post, headers, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()-Success ", result.Data);
                        //--- Get data
                        resp = JsonConvert.DeserializeObject<BPR_PostReversalTransferResponse>(result.Data);

                        if (resp == null)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "Failed to Process PostTxnReversalToCBSAsync Response";
                            Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                            resp.respdata = result.Data;
                            return resp;
                        }
                        else
                        {
                            //statusCode
                            if (resp.header == null)
                            {
                                resp.RespStatus = 2;
                                resp.RespMessage = "Null Header: Failed to Process PostTxnReversalToCBSAsync Response";
                                Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                                resp.respdata = result.Data;
                                return resp;
                            }
                            else
                            {
                                if (resp.header.statusCode == "0")
                                {
                                    if (resp.responsePayload == null)
                                    {
                                        resp.RespStatus = 2;
                                        resp.RespMessage = "Null responsePayload.transactionInfo : Failed to Process PostTxnReversalToCBSAsync Response";
                                        Log.Error(logFile, "BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                                        resp.respdata = result.Data;
                                        return resp;
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(resp.responsePayload.additionalData.transactionId.Trim()))
                                        {
                                            resp.RespStatus = 0;
                                            resp.RespMessage = "messageCode: " + resp.header.messageCode + "||transactionID: " + resp.responsePayload.additionalData.transactionId.Trim() + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                            Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                                            resp.respdata = result.Data;
                                            resp.Data1 = resp.responsePayload.additionalData.transactionId.Trim();
                                            return resp;
                                        }
                                        else
                                        {
                                            resp.RespStatus = 1;
                                            resp.RespMessage = "messageCode: " + resp.header.messageCode + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                            Log.Error(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                                            resp.respdata = result.Data;
                                            resp.Data1 = resp.header.messageID;
                                            return resp;
                                        }
                                    }
                                }
                                else
                                {

                                    if (resp.header.statusCode.Trim() != "0")
                                    {
                                        if (!string.IsNullOrEmpty(resp.header.messageID.Trim()))
                                        {
                                            resp.RespStatus = 2;
                                            resp.RespMessage = "messageCode: " + resp.header.messageCode + "||MessageId: " + resp.header.messageID.Trim() + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                            Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                                            resp.respdata = result.Data;
                                            resp.Data1 = resp.header.messageID.Trim();
                                            return resp;
                                        }
                                        else
                                        {
                                            resp.RespStatus = 2;
                                            resp.RespMessage = "messageCode: " + resp.header.messageCode + " ||statusDescription: " + resp.header.statusDescription + " ||statusMessage:" + resp.header.statusMessage;
                                            Log.Error(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                                            resp.respdata = result.Data;
                                            resp.Data1 = "";
                                            return resp;
                                        }
                                    }
                                    else
                                    {
                                        resp.RespStatus = 2;
                                        resp.RespMessage = "Error";
                                        Log.Error(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                                        resp.respdata = result.Data;
                                        resp.Data1 = "";
                                        return resp;
                                    }


                                }
                            }
                        }
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", result.Data);
                        Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
                        return new BPR_PostReversalTransferResponse
                        {
                            RespStatus = 1,
                            RespMessage = result.Data,
                            respdata = result.Data,
                            Data1 = "",
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "BPRGateway.PostTxnReversalToCBSAsync()-Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
                resp.Data1 = "";
            }
            Log.Infor(logFile, "Bl.BPRGateway.PostTxnReversalToCBSAsync()", "***********END***************************");
            return resp;

        }

        public async Task<BaseResponse> OutPaymentConfirmationResponseAsync(string PostData, string EndPointurl)
        {
            var resp = new BaseResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
            //Log.Infor(logFile, "Bl.BPRGateway.OutPaymentConfirmationResponseAsync()", "***********START***************************");
            try
            {
                PostData = PostData.Trim();
                EndPointurl = EndPointurl.Trim();

                if (string.IsNullOrEmpty(EndPointurl))
                    throw new Exception("Null Out Payment CallBack EndPoint URL");
                if (string.IsNullOrEmpty(PostData))
                    throw new Exception("Null Out Payment CallBack Request Post Data");

                Log.Infor(logFile, "Bl.BPRGateway.OutPaymentConfirmationResponseAsync()", EndPointurl + "|" + PostData); ;

                using (var restApi = new RestApiClient(EndPointurl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data 
                        var respData = new BaseResponse
                        {
                            RespStatus = result.Data.Trim().ToUpper() == "OK" ? 0 : 1,
                            RespMessage = result.Data,
                            respdata = result.Data,
                        };
                        Log.Infor(logFile, "Bl.BPRGateway.OutPaymentConfirmationResponseAsync()-Success ", result.Data);
                        Log.Infor(logFile, "Bl.BPRGateway.OutPaymentConfirmationResponseAsync()", "***********END***************************");
                        return respData;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.BPRGateway.PaymentConfirmationResponseAsync()", result.Data);
                        Log.Infor(logFile, "Bl.BPRGateway.OutPaymentConfirmationResponseAsync()", "***********END***************************");
                        return new BaseResponse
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
                Log.Error(logFile, "Bl.BPRGateway.OutPaymentConfirmationResponseAsync()-Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            Log.Infor(logFile, "Bl.BPRGateway.OutPaymentConfirmationResponseAsync()", "***********END***************************");
            return resp;

        }

        public async Task<BaseResponse> AccountMngtConfirmationResponseAsync(string PostData, string EndPointurl)
        {
            var resp = new BaseResponse { RespStatus = 1, RespMessage = "Request was not executed!" };
            Log.Infor(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()", "***********START***************************");
            try
            {
                PostData = PostData.Trim();
                EndPointurl = EndPointurl.Trim();

                if (string.IsNullOrEmpty(EndPointurl))
                    throw new Exception("Null Account Management EndPoint URL");
                if (string.IsNullOrEmpty(PostData))
                    throw new Exception("Null Account Management Request Post Data");

                Log.Infor(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()", EndPointurl + "|" + PostData); ;

                using (var restApi = new RestApiClient(EndPointurl, RestApiClient.RequestType.Post, logFile: logFile))
                {
                    //--- Process data 
                    var postJson = PostData;

                    //--- Make request
                    var result = await restApi.SendRequestAsync(postJson);

                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data 
                        var respData = new BaseResponse
                        {
                            RespStatus = result.Data.Trim().ToUpper() == "OK" ? 0 : 1,
                            RespMessage = result.Data,
                            respdata = result.Data,
                        };
                        Log.Infor(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()-Success ", result.Data);
                        Log.Infor(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()", "***********END***************************");
                        return respData;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()", result.Data);
                        Log.Infor(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()", "***********END***************************");
                        return new BaseResponse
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
                Log.Error(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()-Error", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
                resp.respdata = ex.Message;
            }
            Log.Infor(logFile, "Bl.BPRGateway.AccountMngtConfirmationResponseAsync()", "***********END***************************");
            return resp;

        }


        #endregion


        #region  Shared Models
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
            public string Data1 { get; set; }
            public string Data2 { get; set; }
            public string Data3 { get; set; }
            public string Data4 { get; set; }
            public string Data5 { get; set; }

        }

        public class EhfInfo
        {
            [JsonProperty("ehfRef")]
            public string ehfRef { get; set; }

            [JsonProperty("ehfDesc")]
            public string ehfDesc { get; set; }
        }
        public class Header
        {
            [JsonProperty("messageID")]
            public string messageID { get; set; }

            [JsonProperty("conversationID")]
            public string conversationID { get; set; }

            [JsonProperty("statusCode")]
            public string statusCode { get; set; }

            [JsonProperty("targetSystemID")]
            public string targetSystemID { get; set; }

            [JsonProperty("routeCode")]
            public string routeCode { get; set; }

            [JsonProperty("statusDescription")]
            public string statusDescription { get; set; }

            [JsonProperty("statusMessage")]
            public string statusMessage { get; set; }

            [JsonProperty("messageCode")]
            public string messageCode { get; set; }

            [JsonProperty("ehfInfo")]
            public EhfInfo ehfInfo { get; set; }

        }

        #endregion

        #region Account Info Model

        public class BPR_ValidateAccountResponse : BaseResponse
        {
            [JsonProperty("header")]
            public Header header { get; set; }

            [JsonProperty("responsePayload")]
            public BPR_ValidateResponsePayload responsePayload { get; set; }
        }

        public class BPR_ValidateAccountInfo
        {
            [JsonProperty("localCurrency")]
            public string localCurrency { get; set; }

            [JsonProperty("category")]
            public string category { get; set; }

            [JsonProperty("companyID")]
            public string companyID { get; set; }

            [JsonProperty("unclearedBalance")]
            public string unclearedBalance { get; set; }

            [JsonProperty("limitAmount")]
            public string limitAmount { get; set; }

            [JsonProperty("workingBalance")]
            public string workingBalance { get; set; }

            [JsonProperty("customerID")]
            public string customerID { get; set; }

            [JsonProperty("timestamp")]
            public DateTime timestamp { get; set; }

            [JsonProperty("accountStatus")]
            public string accountStatus { get; set; }

            [JsonProperty("localCountryCode")]
            public string localCountryCode { get; set; }

            [JsonProperty("currency")]
            public string currency { get; set; }

            [JsonProperty("groupCondition")]
            public string groupCondition { get; set; }

            [JsonProperty("accountCompanyCode")]
            public string accountCompanyCode { get; set; }

            [JsonProperty("onlineActualBalance")]
            public string onlineActualBalance { get; set; }

            [JsonProperty("branchCode")]
            public string branchCode { get; set; }

            [JsonProperty("accountName")]
            public string accountName { get; set; }

            [JsonProperty("minimumBalance")]
            public string minimumBalance { get; set; }

            [JsonProperty("postingRestrictCode")]
            public string postingRestrictCode { get; set; }

            [JsonProperty("postingRestrictType")]
            public string postingRestrictType { get; set; }

            [JsonProperty("postingRestrictDesc")]
            public string postingRestrictDesc { get; set; }

            [JsonProperty("subSegment")]
            public string subSegment { get; set; }
        }



        public class BPR_ValidatePrimaryData
        {
            [JsonProperty("businessKey")]
            public string businessKey { get; set; }

            [JsonProperty("businessKeyType")]
            public string businessKeyType { get; set; }
        }

        public class BPR_ValidateResponsePayload
        {
            [JsonProperty("primaryData")]
            public BPR_ValidatePrimaryData primaryData { get; set; }

            [JsonProperty("accountInfo")]
            public BPR_ValidateAccountInfo accountInfo { get; set; }
        }
        #endregion

        #region  Post Incoming Transfer Model

        public class BPR_PostIncomingTransferResponse : BaseResponse
        {
            [JsonProperty("header")]
            public Header header { get; set; }

            [JsonProperty("responsePayload")]
            public BPR_PostIncomingResponsePayload responsePayload { get; set; }
        }
        public class BPR_PostIncomingResponsePayload
        {
            [JsonProperty("transactionInfo")]
            public TransactionInfo transactionInfo { get; set; }
        }

        public class TransactionInfo
        {
            [JsonProperty("transactionID")]
            public string transactionID { get; set; }

            [JsonProperty("falconBalance")]
            public string falconBalance { get; set; }

            [JsonProperty("totalTaxAmount")]
            public string totalTaxAmount { get; set; }

            [JsonProperty("currentBalance")]
            public string currentBalance { get; set; }

            [JsonProperty("totalChrgAmount")]
            public string totalChrgAmount { get; set; }

            [JsonProperty("commissionAmount")]
            public string commissionAmount { get; set; }

            [JsonProperty("availableBalance")]
            public string availableBalance { get; set; }

            [JsonProperty("beneficiaryName")]
            public string beneficiaryName { get; set; }
        }


        public class BPR_PostReversalTransferResponse : BaseResponse
        {
            [JsonProperty("header")]
            public HeaderRvs header { get; set; }

            [JsonProperty("responsePayload")]
            public ResponsePayloadRvs responsePayload { get; set; }
        }

        public class HeaderRvs
        {

            [JsonProperty("messageID")]
            public string messageID { get; set; }

            [JsonProperty("conversationID")]
            public string conversationID { get; set; }

            [JsonProperty("routeCode")]
            public string routeCode { get; set; }

            [JsonProperty("targetSystemID")]
            public string targetSystemID { get; set; }

            [JsonProperty("statusCode")]
            public string statusCode { get; set; }

            [JsonProperty("statusDescription")]
            public string statusDescription { get; set; }

            [JsonProperty("statusMessage")]
            public string statusMessage { get; set; }

            [JsonProperty("messageCode")]
            public string messageCode { get; set; }

            [JsonProperty("ehfInfo")]
            public EhfInforvs ehfInfo { get; set; }
        }


        public class ResponsePayloadRvs
        {
            [JsonProperty("primaryData")]
            public PrimaryDatarvs primaryData { get; set; }

            [JsonProperty("additionalData")]
            public AdditionalDatarvs additionalData { get; set; }

        }
        public class PrimaryDatarvs
        {
            [JsonProperty("businessKey")]
            public string businessKey { get; set; }

            [JsonProperty("businessKeyType")]
            public string businessKeyType { get; set; }
        }
        public class AdditionalDatarvs
        {
            [JsonProperty("debitCurrency")]
            public string debitCurrency { get; set; }

            [JsonProperty("debitAccountNo")]
            public string debitAccountNo { get; set; }

            [JsonProperty("creditAccountNo")]
            public string creditAccountNo { get; set; }

            [JsonProperty("creditCurrency")]
            public string creditCurrency { get; set; }

            [JsonProperty("commissionCode")]
            public string commissionCode { get; set; }

            [JsonProperty("chargeCode")]
            public string chargeCode { get; set; }

            [JsonProperty("amountDebited")]
            public string amountDebited { get; set; }

            [JsonProperty("authDate")]
            public string authDate { get; set; }

            [JsonProperty("chargedCustomer")]
            public string chargedCustomer { get; set; }

            [JsonProperty("transactionId")]
            public string transactionId { get; set; }

            [JsonProperty("transactionType")]
            public string transactionType { get; set; }
        }

        public class EhfInforvs
        {
            [JsonProperty("ehfRef")]
            public string ehfRef { get; set; }

            [JsonProperty("ehfDesc")]
            public string ehfDesc { get; set; }
        }
        #endregion


    }

}
