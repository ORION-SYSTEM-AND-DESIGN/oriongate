using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.RestApiClient;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Gateways
{
    public class OrionGateGateway
    {
        private string _baseUrl;
        private string _appId;
        private string _appKey;
        private string _logFile;

        public OrionGateGateway(string baseUrl, string appId, string appKey, string logFile = null)
        {
            _baseUrl = baseUrl;
            _appId = appId;
            _appKey = appKey;
            _logFile = logFile;
        }
        public async Task<eKashAPIAccountLookUpResponseFinal> EKashAccounLookUpRequestAsync(dynamic data, string endpoint = "AccountLookUpByAccountRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountLookUpResponseFinal { respStatus = 1, respMessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountLookUpByAccountRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            Log.Infor(_logFile, "Bl.BOAccountLookUpRequestAdd.Payload : ", postData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccounLookUpRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountLookUpResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccounLookUpRequestAsync()", result.Data);
                    return new eKashAPIAccountLookUpResponseFinal
                    {
                        respStatus = 1,
                        respMessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPIAccountOpenResponseFinal> EKashAccountRegisterRequestAsync(dynamic data, string endpoint = "AccountOpeningRequest")
        {

            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountOpenResponseFinal { respstatus = 1, respmessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountOpeningRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccountRegisterRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountOpenResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccountRegisterRequestAsync()", result.Data);
                    return new eKashAPIAccountOpenResponseFinal
                    {
                        respstatus = 1,
                        respmessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPIAccountModifyResponseFinal> EKashAccountModifyRequestAsync(dynamic data, string endpoint = "AccountModifyRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountModifyResponseFinal { respstatus = 1, respmessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountModifyRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccountModifyRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountModifyResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccountModifyRequestAsync()", result.Data);
                    return new eKashAPIAccountModifyResponseFinal
                    {
                        respstatus = 1,
                        respmessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPIAccountModifyResponseFinal> EKashAccountProxyAddRequestAsync(dynamic data, string endpoint = "AccountModifyAddProxyIdRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountModifyResponseFinal { respstatus = 1, respmessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountModifyAddProxyIdRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccountProxyAddRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountModifyResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccountProxyAddRequestAsync()", result.Data);
                    return new eKashAPIAccountModifyResponseFinal
                    {
                        respstatus = 1,
                        respmessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPIAccountModifyResponseFinal> EKashAccountProxyAmendRequestAsync(dynamic data, string endpoint = "AccountModifyUpdateProxyIdRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountModifyResponseFinal { respstatus = 1, respmessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountModifyUpdateProxyIdRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccountProxyAmendRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountModifyResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccountProxyAmendRequestAsync()", result.Data);
                    return new eKashAPIAccountModifyResponseFinal
                    {
                        respstatus = 1,
                        respmessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPIAccountModifyResponseFinal> EKashAccountClosingRequestAsync(dynamic data, string endpoint = "AccountClosingRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountModifyResponseFinal { respstatus = 1, respmessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountClosingRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccountClosingRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountModifyResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccountClosingRequestAsync()", result.Data);
                    return new eKashAPIAccountModifyResponseFinal
                    {
                        respstatus = 1,
                        respmessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPIAccountModifyResponseFinal> EKashAccountModifySuspendRequestAsync(dynamic data, string endpoint = "AccountModifySuspendRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountModifyResponseFinal { respstatus = 1, respmessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountModifySuspendRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccountModifySuspendRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountModifyResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccountModifySuspendRequestAsync()", result.Data);
                    return new eKashAPIAccountModifyResponseFinal
                    {
                        respstatus = 1,
                        respmessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPIAccountModifyResponseFinal> EKashAccountModifyReactivateRequestAsync(dynamic data, string endpoint = "AccountModifyReactivateRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPIAccountModifyResponseFinal { respstatus = 1, respmessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountModifyReactivateRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashAccountModifyReactivateRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPIAccountModifyResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashAccountModifyReactivateRequestAsync()", result.Data);
                    return new eKashAPIAccountModifyResponseFinal
                    {
                        respstatus = 1,
                        respmessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }


        public async Task<eKashAPITransferResponseFinal> EKashTransferRequestAsync(dynamic data, string endpoint = "AccountTransferRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPITransferResponseFinal { RespStatus = 1, RespMessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountTransferRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.EKashTransferRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPITransferResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.EKashTransferRequestAsync()", result.Data);
                    return new eKashAPITransferResponseFinal
                    {
                        RespStatus = 1,
                        RespMessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }

        public async Task<eKashAPICreditResponseFinal> EKashTransferCheckStatRequestAsync(dynamic data, string endpoint = "AccountTransferCheckStatusRequest")
        {
            //--- Create global timestamp
            string timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss");
            //Get token
            var authToken = await GetAuthTokenAsync(timestamp);
            if (authToken == null || string.IsNullOrEmpty(authToken.auth_token))
            {
                return new eKashAPICreditResponseFinal { RespStatus = 1, RespMessage = "Auth token generation failed!" };
            }
            //Append header
            Dictionary<string, string> headers = new Dictionary<string, string>();
            headers.Add("Authorization", "Basic " + authToken.auth_token);
            //Request 
            var requestData = new eKashApiRequest
            {
                Timestamp = timestamp,
                Action = 0,
                Content = data,
                HeaderData = new eKashApiRequestHeaderData
                {
                    ReferenceNo = timestamp,
                    SourceID = "AccountTransferCheckStatusRequest",
                    UserID = "Usacco"
                },
            };
            //
            var postData = JsonConvert.SerializeObject(requestData);
            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + endpoint;
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var result = await restClient.SendRequestAsync(postData);
                if (result.Success)
                {
                    Log.Infor(_logFile, "Bl.OrionGateGateway.eKashTransferCheckStatRequestAsync():Data", result.Data);
                    return JsonConvert.DeserializeObject<eKashAPICreditResponseFinal>(result.Data);
                }
                else
                {
                    Log.Error(_logFile, "Bl.OrionGateGateway.eKashTransferCheckStatRequestAsync()", result.Data);
                    return new eKashAPICreditResponseFinal
                    {
                        RespStatus = 1,
                        RespMessage = result.Data + " - " + result.Exception.ToString(),
                    };
                }
            }
        }


        #region Other Methods

        private async Task<eKashAPITokenModel> GetAuthTokenAsync(string timestamp, string auth_endpoint = "auth")
        {

            var url = _baseUrl + (_baseUrl.EndsWith("/") ? "" : "/") + auth_endpoint;

            if (string.IsNullOrEmpty(_appId))
            {
                return new eKashAPITokenModel
                {
                    respStatus = 1,
                    respMessage = "Null or Empty App Id!",
                    err_code = "98",
                    err_msg = "Null or Empty App Id!"
                };
            }
            if (string.IsNullOrEmpty(_appKey))
            {
                return new eKashAPITokenModel
                {
                    respStatus = 1,
                    respMessage = "Null or Empty App Key!",
                    err_code = "99",
                    err_msg = "Null or Empty App Key!"
                };
            }
            var headers = new Dictionary<string, string>();
            var authHeader = GenerateApiAuthHeader(timestamp);
            headers.Add("Authorization", authHeader);

            var resp = new eKashAPITokenModel { };
            using (RestApiClient restClient = new RestApiClient(url, RequestType.Post, headers))
            {
                var postData = new { };

                string jsonData = JsonConvert.SerializeObject(postData);
                var result = await restClient.SendRequestAsync(jsonData);

                if (result.Success)
                {
                    resp = JsonConvert.DeserializeObject<eKashAPITokenModel>(result.Data);
                    Log.Infor(_logFile, "Bl.OrionGateGateway.GetAuthTokenAsync.Token", result.Data);
                    return resp;
                }
                else
                {
                    resp.respMessage = result.Data;
                    resp.respStatus = 2;
                    resp.err_code = "10";
                    resp.err_msg = result.Exception.ToString();
                    Log.Error(_logFile, "Bl.OrionGateGateway.GetAuthTokenAsync", result.Data + " " + result.Exception);
                }
                return resp;
            }
        }

        private string GenerateApiAuthHeader(string timestamp)
        {
            //--- Generate signature
            Encoding encoding = Encoding.GetEncoding("iso-8859-1");
            string signature = timestamp + _appKey;
            signature = Convert.ToBase64String(encoding.GetBytes(signature));

            //    //--- Creare auth header
            var authHeader = string.Format("{0}{1}{2}", _appId.Length.ToString().PadLeft(3, '0'), _appId, signature);

            var authHeaderData = Convert.ToBase64String(encoding.GetBytes(authHeader));

            return "Basic " + authHeaderData;
        }
        #endregion

        #region Model
        [Serializable]
        public class eKashAPITokenModel
        {
            [JsonProperty("auth_token")]
            public string auth_token { get; set; }

            [JsonProperty("expiry")]
            public string expiry { get; set; }

            [JsonProperty("err_msg")]
            public string err_msg { get; set; }

            [JsonProperty("err_code")]
            public string err_code { get; set; }
            [JsonProperty("respStatus")]
            public int respStatus { get; set; }

            [JsonProperty("respMessage")]
            public string respMessage { get; set; }
        }

        [Serializable]
        public class eKashApiRequest
        {
            [JsonProperty("tsp")]
            public string Timestamp { get; set; }

            [JsonProperty("action")]
            public int Action { get; set; }

            [JsonProperty("content")]
            public dynamic Content { get; set; }

            [JsonProperty("hdata")]
            public eKashApiRequestHeaderData HeaderData { get; set; }

            [JsonProperty("tkn")]
            public string SecurityToken { get; set; }

            [JsonProperty("acode")]
            public int AppCode { get; set; }

        }

        [Serializable]
        public class eKashResponseData
        {
            [JsonProperty("stat")]
            public int RespStatus { get; set; }

            [JsonProperty("msg")]
            public string Message { get; set; }

            [JsonProperty("data")]
            public dynamic Data { get; set; }
        }
        public class eKashApiRequestHeaderData
        {
            [JsonProperty("ref_no")]
            public string ReferenceNo { get; set; }

            [JsonProperty("user_id")]
            public string UserID { get; set; }

            [JsonProperty("src_id")]
            public string SourceID { get; set; }
        }

        [Serializable]
        public class eKashAPIAccountOpenResponseFinal
        {
            [JsonProperty("msgid")]
            public string msgid { get; set; }

            [JsonProperty("txnno")]
            public string txnno { get; set; }

            [JsonProperty("txnid")]
            public string txnid { get; set; }

            [JsonProperty("acctid")]
            public string acctid { get; set; }

            [JsonProperty("bkid")]
            public string bkid { get; set; }


            [JsonProperty("respstatus")]
            public int respstatus { get; set; }

            [JsonProperty("respmessage")]
            public string respmessage { get; set; }

        }

        [Serializable]
        public class eKashAPIAccountModifyResponseFinal
        {
            [JsonProperty("msgid")]
            public string msgid { get; set; }

            [JsonProperty("txnno")]
            public string txnno { get; set; }

            [JsonProperty("txnid")]
            public string txnid { get; set; }

            [JsonProperty("status")]
            public string status { get; set; }

            [JsonProperty("rsn")]
            public string rsn { get; set; }

            [JsonProperty("addtlrsninf")]
            public string addtlrsninf { get; set; }

            [JsonProperty("respstatus")]
            public int respstatus { get; set; }

            [JsonProperty("respmessage")]
            public string respmessage { get; set; }
        }

        [Serializable]
        public class eKashAPIAccountLookUpResponseFinal
        {
            [JsonProperty("msgid")]
            public string msgid { get; set; }

            [JsonProperty("orgMsgId")]
            public string orgMsgId { get; set; }

            [JsonProperty("txnNo")]
            public string txnNo { get; set; }
            [JsonProperty("accno")]
            public string accno { get; set; }

            [JsonProperty("ccy")]
            public string ccy { get; set; }
            [JsonProperty("bankid")]
            public string bankid { get; set; }

            [JsonProperty("accname")]
            public string accname { get; set; }

            [JsonProperty("mobnb")]
            public string mobnb { get; set; }

            [JsonProperty("emailadr")]
            public string emailadr { get; set; }

            [JsonProperty("proxyid")]
            public string proxyid { get; set; }

            [JsonProperty("respStatus")]
            public int respStatus { get; set; }

            [JsonProperty("respMessage")]
            public string respMessage { get; set; }

        }

        [Serializable]
        public class eKashAPITransferResponseFinal
        {
            [JsonProperty("msgId")]
            public string MsgId { get; set; }

            [JsonProperty("txnNo")]
            public string TxnNo { get; set; }

            [JsonProperty("txSts")]
            public string TxSts { get; set; }

            [JsonProperty("orgMsgId")]
            public string OrgMsgId { get; set; }

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }
        }

        [Serializable]
        public class eKashAPICreditResponseFinal
        {
            [JsonProperty("msgId")]
            public string MsgId { get; set; }

            [JsonProperty("txnNo")]
            public string TxnNo { get; set; }

            [JsonProperty("txSts")]
            public string TxSts { get; set; }

            [JsonProperty("orgMsgId")]
            public string OrgMsgId { get; set; }

            [JsonProperty("respStatus")]
            public int RespStatus { get; set; }

            [JsonProperty("respMessage")]
            public string RespMessage { get; set; }
        }

        [Serializable]
        public class eKashCallBackRequest
        {
            [JsonProperty("txnno")]
            public string txnno { get; set; }

            [JsonProperty("txnid")]
            public string txnid { get; set; }

            [JsonProperty("orgtxnid")]
            public string orgtxnid { get; set; }

            [JsonProperty("respStatus")]
            public int respStatus { get; set; }

            [JsonProperty("respMessage")]
            public string respMessage { get; set; }

            [JsonProperty("messagetype")]
            public string MessageType { get; set; }
            //[JsonProperty("appcode")]
            //public int AppCode { get; set; }

        }
        #endregion

    }
}
