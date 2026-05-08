using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OrionGate.DBL;
using OrionGate.DBL.Models;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateSTPA.Middlewares
{
    public class ApiAppAuth
    {
        private readonly RequestDelegate _next;
        private Bl bl;
        //private string logFile;
        private string callLogFile;
        string errorCode = "20";

        public ApiAppAuth(RequestDelegate next, IOptions<AppConfig> dbConn)
        {
            _next = next;
            bl = new Bl(dbConn);
            callLogFile = dbConn.Value.LogFile;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            string errorCode = "2";
            string authMessage = "Authorization failed!";
            bool isFile = false;
            string jsonData = "";
            string authHeader = "";
            //var stopwatch = Stopwatch.StartNew();
            //string response = "";
            try
            {
                //Log.Infor(callLogFile, "API.Request", $"Incoming Request Method: {httpContext.Request.Method}  {httpContext.Request.Path}");
                //Log.Infor(callLogFile, "API.Request", $"Incoming Request: {request}");

                var url = httpContext.Request.Path.Value;
                //var request = await FormatRequest(httpContext.Request);
                //Log.Infor(callLogFile, "API.Request", $"Incoming Request: {request}");
                //Log.Infor(callLogFile, "API.Request", $"Incoming Request URL: {url}");

                Encoding encoding = Encoding.GetEncoding("iso-8859-1");

                //---- Get auth header
                authHeader = httpContext.Request.Headers["Authorization"];

                //try
                //{
                //    string jsonDatalog = await new StreamReader(httpContext.Request.Body).ReadToEndAsync();
                //    ThirdPartyRequest req = new ThirdPartyRequest { Header= "ApiAppAuth-"+ authHeader,Body= jsonDatalog };
                //    await bl.CreateTPRequestLogging(req);
                //}
                //catch  { }
                // Util.Log.Error("ApiAppAuth-httpContext-", httpContext.ToString());
                //Util.Log.Error("ApiAppAuth-httpContext-", httpContext.Request.Headers.ToString());
                //if (string.IsNullOrEmpty(authHeader))
                //    Util.Log.Error("ApiAppAuth-Null Authorization-", new Exception(authMessage));
                //else 
                //    Util.Log.Error("ApiAppAuth-Authorization-", new Exception(authHeader));

                //Util.Log.Error("ApiAppAuth-URL-", new Exception(httpContext.Request.Path.Value));
                //httpContext.Request.EnableBuffering();
                //jsonData = await new StreamReader(httpContext.Request.Body).ReadToEndAsync();
                //Util.Log.Error("ApiAppAuth-Body-", new Exception(jsonData));

                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic", StringComparison.OrdinalIgnoreCase))
                {
                    //---- Get header details
                    string authHeaderText = authHeader.Substring("Basic ".Length).Trim();
                    //Log.Infor(callLogFile, "ApiAuth_Header", authHeaderText);
                    //---- Read request data
                    httpContext.Request.EnableBuffering();
                    jsonData = await new StreamReader(httpContext.Request.Body).ReadToEndAsync();
                    //Log.Infor(callLogFile,"API.Request.PayLoad", jsonData);
                    //Log.Infor(callLogFile, "API.Request", $"Incoming Request: {jsonData}");
                    ////Log End
                    if (string.IsNullOrEmpty(jsonData))
                    {
                        var respData = JsonConvert.SerializeObject(new { msg = "Request stream empty!", stat = "22" });
                        httpContext.Response.StatusCode = 400; //Bad request
                        await httpContext.Response.WriteAsync(respData);
                        //stopwatch.Stop();
                        //Log.Infor(callLogFile, "API.Request", $"Outgoing Response: {respData}");
                        //Log.Infor(callLogFile, "API.Request", $"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
                        return;
                    }
                    var reqData = JsonConvert.DeserializeObject<ApiRequest>(jsonData);
                    if (reqData == null)
                    {
                        var respData = JsonConvert.SerializeObject(new { msg = "Invalid request data!", stat = "23" });
                        httpContext.Response.StatusCode = 400; //Bad request
                        await httpContext.Response.WriteAsync(respData);
                        //stopwatch.Stop();
                        //Log.Infor(callLogFile, "API.Request", $"Outgoing Response: {respData}");
                        //Log.Infor(callLogFile, "API.Request", $"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
                        return;
                    }
                    //---- Validate request data
                    if (!isFile)
                    {
                        if (!ValidateData(reqData, out authMessage))
                        {
                            //Log.Infor(callLogFile,"ApiAuth", authMessage);                           
                            httpContext.Response.StatusCode = 400; //Bad request
                            await httpContext.Response.WriteAsync(authMessage);
                            //stopwatch.Stop();
                            //Log.Infor(callLogFile, "API.Request", $"Outgoing Response: {authMessage}");
                            //Log.Infor(callLogFile, "API.Request", $"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
                            return;
                        }
                    }

                    string serviceId = url.Substring(url.LastIndexOf("/") + 1);
                    //---- Authorize app header
                    var authResult = await bl.AuthorizeApiAsync(authHeaderText, serviceId);
                    if (authResult.Successful)
                    {
                        //if (authResult.CallLog)
                        //   Log.Infor(callLogFile,"serviceId", jsonData);

                        //---- Add extra data
                        ApiRequestInternalData reservedData = new ApiRequestInternalData
                        {
                            AppCode = authResult.AppCode,
                            ServiceCode = authResult.ServiceCode,
                            TokenCode = authResult.TokenCode
                        };

                        reqData.ReservedData = reservedData;
                        //Apend App Code
                        reqData.AppCode = authResult.AppCode;
                        jsonData = JsonConvert.SerializeObject(reqData);

                        //--- Write data
                        jsonData = Util.RemoveDiacritics(jsonData);
                        var myData = encoding.GetBytes(jsonData);
                        var stream = new MemoryStream(myData);
                        httpContext.Request.Body = stream;

                        await _next(httpContext);

                        //stopwatch.Stop();
                        //Log.Infor(callLogFile, "API.Request", $"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
                        //response = await FormatResponse(httpContext.Response);
                        //Log.Infor(callLogFile, "API.Request", $"Outgoing Response: {response}");
                        return;
                    }
                    else
                    {
                        errorCode = authResult.ErrorCode;
                        authMessage = authResult.Message;
                        //Log.Error(callLogFile, "ApiAppAuth", authMessage);
                        //stopwatch.Stop();
                        //Log.Error(callLogFile, "API.Request", $"Outgoing Response: {errorCode}:{authMessage}");
                        //Log.Infor(callLogFile, "API.Request", $"Execution Time: {stopwatch.ElapsedMilliseconds} ms"); 
                    }
                }
                else
                {

                    //Log
                    authMessage = "Authorization details not found!";
                    errorCode = "21";
                    //stopwatch.Stop();
                    //Log.Error(callLogFile,"ApiAppAuth", new Exception(authMessage));
                    //Log.Error(callLogFile, "API.Request", $"Outgoing Response: {errorCode}:{authMessage}");
                    //Log.Infor(callLogFile, "API.Request", $"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
                }
            }
            catch (Exception ex)
            {
                Log.Error(callLogFile, "ApiAppAuth", ex);
                //Log.Error(callLogFile, "API.Request", $"Outgoing Response: {ex}");
                authMessage = "Failed to authorize request due to an error!";
            }

            var authData = JsonConvert.SerializeObject(new { msg = authMessage, stat = errorCode });
            httpContext.Response.StatusCode = 401; //Unauthorized            
            await httpContext.Response.WriteAsync(authData);
            //response = await FormatResponse(httpContext.Response);
            //stopwatch.Stop();
            //Log.Infor(callLogFile, "API.Request", $"Execution Time: {stopwatch.ElapsedMilliseconds} ms");
            //Log.Infor(callLogFile, "API.Request", $"Outgoing Response: {response}");
        }
        private bool ValidateData(ApiRequest data, out string message)
        {
            message = "";
            if (data == null)
            {
                message = "Invalid request data!";
                return false;
            }
            if (string.IsNullOrEmpty(data.Timestamp))
            {
                message = "Invalid request data Timestamp!";
                return false;
            }
            if (data.Content == null)
            {
                message = "Invalid request data Content!";
                return false;
            }
            if (data.HeaderData == null)
            {
                message = "Invalid request data header!";
                return false;
            }
            return true;
        }

    }

    public static class ApiAppAuthExtensions
    {
        public static IApplicationBuilder UseApiAppAuth(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiAppAuth>();
        }
    }
}
