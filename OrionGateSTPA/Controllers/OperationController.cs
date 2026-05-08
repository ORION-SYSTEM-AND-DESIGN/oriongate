using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OrionGate.DBL;
using OrionGate.DBL.Models;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateSTPA.Controllers
{
    [Route("[controller]/[Action]")]

    [ApiController]
    public class OperationController : ControllerBase
    {
        private Bl bl;
        private string logFile;

        public OperationController(IOptions<AppConfig> dbConn)
        {
            //bl = new Bl(dbConn.Value.ConnectionString, dbConn.Value.LogFile);
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }
        #region Account Management

        [HttpPost]
        public async Task<APIAccountOpenResponseFinal> AccountOpeningRequest([FromBody] ApiRequest requestData)
        {
            //var stopwatch = Stopwatch.StartNew();
            try
            {
                //Log.Infor(logFile, "START", "Processing AccountOpeningRequest.");
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountOpeningRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountOpeningRequestAsync(requestData);
               // stopwatch.Stop();
                //Log.Infor(logFile, "EXECUTION TIME", $"{stopwatch.ElapsedMilliseconds} ms");
                //Log.Infor(logFile, "RESPONSE", $"{JsonConvert.SerializeObject(response)}");
                //Log.Infor(logFile, "END", "Finished processing AccountOpeningRequest.");
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile,"Api.Operation.Customer.AccountOpeningRequest", ex);
                //stopwatch.Stop();
                //Log.Error(logFile, "AccountOpeningRequest", ex);
                //Log.Infor(logFile, "END", "Finished processing AccountOpeningRequest.");
                return new APIAccountOpenResponseFinal
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APIAccountModifyResponseFinal> AccountModifyRequest([FromBody] ApiRequest requestData)
        { 
            try
            { 
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountModifyRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountModifyRequestAsync(requestData);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile,"Api.Operation.Customer.AccountModifyRequest", ex);                 
                return new APIAccountModifyResponseFinal
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APIAccountModifyResponseFinal> AccountModifySuspendRequest([FromBody] ApiRequest requestData)
        {
            try
            {
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountModifySuspendRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountModifySuspendRequestAsync(requestData);
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Api.Operation.AccountModifySuspendRequest", ex);                
                return new APIAccountModifyResponseFinal
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APIAccountModifyResponseFinal> AccountModifyReactivateRequest([FromBody] ApiRequest requestData)
        { 
            try
            {               
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountModifyReactivateRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountModifyReactivateRequestAsync(requestData);                 
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Api.Operation.AccountModifyReactivateRequest", ex); 
                return new APIAccountModifyResponseFinal
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APIAccountModifyResponseFinal> AccountModifyAddProxyIdRequest([FromBody] ApiRequest requestData)
        {
             
            try
            { 

                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountModifyAddProxyIdRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountModifyAddProxyIdRequestAsync(requestData);               
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Api.Operation.AccountModifyAddProxyIdRequest", ex); 
                return new APIAccountModifyResponseFinal
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }

        [HttpPost]
        public async Task<APIAccountModifyResponseFinal> AccountModifyUpdateProxyIdRequest([FromBody] ApiRequest requestData)
        {           
            try
            {
                
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountModifyUpdateProxyIdRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountModifyUpdateProxyIdRequestAsync(requestData); 
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Api.Operation.AccountModifyUpdateProxyIdRequest", ex);                 
                return new APIAccountModifyResponseFinal
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APIAccountModifyResponseFinal> AccountClosingRequest([FromBody] ApiRequest requestData)
        { 
            try
            {
                
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountClosingRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountClosingRequestAsync(requestData); 
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Api.Operation.AccountClosingRequest", ex); 
                return new APIAccountModifyResponseFinal
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APIAccountLookUpResponseFinal> AccountLookUpByAccountRequest([FromBody] ApiRequest requestData)
        { 
            try
            { 
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountLookUpByAccountRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountLookUpByAccountNoRequestAsync(requestData);                
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile,"Api.Operation.Customer.AccountLookUpByAccountRequest", ex);                
                return new APIAccountLookUpResponseFinal
                {
                    respStatus = 3,
                    respMessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APIAccountLookUpResponseFinal> AccountLookUpMSISDNRequest([FromBody] ApiRequest requestData)
        {
            try
            {
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                return await bl.ProcessAccountLookUpByMSISDNRequestAsync(requestData);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Api.Operation.Customer.AccountLookUpMSISDNRequest", ex);
                return new APIAccountLookUpResponseFinal
                {
                    respStatus = 3,
                    respMessage = "Failed to execute request due to an error!"
                };
            }
        }

        [HttpPost]
        public async Task<APIAccountOpenStatResp> AccountOpeningStatCheck([FromBody] ApiRequest requestData)
        {
            try
            {
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                return await bl.ProcessAccountOpenStatusCheckAsync(requestData);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Api.Operation.Customer.AccountOpeningStatCheck", ex);
                return new APIAccountOpenStatResp
                {
                    respstatus = 3,
                    respmessage = "Failed to execute request due to an error!"
                };
            }
        }

        #endregion

        #region Transaction
        [HttpPost]
        public async Task<APICreditResponseFinal> AccountTransferRequest([FromBody] ApiRequest requestData)
        {
             
            try
            { 
                if (requestData == null)
                    throw new Exception("Null Request Received");

                Log.Infor(logFile, "AccountTransferRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessAccountTransferRequestAddAsync(requestData); 
                return response; 
            }
            catch (Exception ex)
            {
                Log.Error(logFile,"Api.Operation.Transaction.AccountTransferRequest", ex); 
                return new APICreditResponseFinal
                {
                    RespStatus = 3,
                    RespMessage = "Failed to execute request due to an error!"
                };
            }
        }
        [HttpPost]
        public async Task<APICreditStatusResponseFinal> AccountTransferCheckStatusRequest([FromBody] ApiRequest requestData)
        {            
            try
            {
                
                if (requestData == null)
                    throw new Exception("Null Request Recieved");
                Log.Infor(logFile, "AccountTransferCheckStatusRequest", $"{JsonConvert.SerializeObject(requestData)}");
                var response = await bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync(requestData); 
                return response;
            }
            catch (Exception ex)
            {
                Log.Error(logFile,"Api.Operation.AccountTransferCheckStatusRequest", ex); 
                return new APICreditStatusResponseFinal
                {
                    RespStatus = 3,
                    RespMessage = "Failed to execute request due to an error!"
                };
            }
        }


        #endregion

    }
}
