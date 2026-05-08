using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OrionGate.DBL;
using OrionGate.DBL.Models;
using System;
using System.Text;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateSTPA.Middlewares
{
    public class ApiTokenGen
    {
        private readonly RequestDelegate _next;
        private Bl bl;
        private string logFile;

        public ApiTokenGen(RequestDelegate next, IOptions<AppConfig> dbConn)
        {
            _next = next;
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }
        public async Task Invoke(HttpContext httpContext)
        {
            string authMessage = "Authorization failed!";
            int statusCode = 200;
            var authData = "";
            string errorCode = "10";
            try
            {

                //---- Get auth header
                string authHeader = httpContext.Request.Headers["Authorization"];
                //if (string.IsNullOrEmpty(authHeader))
                //    Util.Log.Error("2-ApiTokenGen-Null Authorization Header-", new Exception(authMessage));
                //else
                //    Util.Log.Error("2-ApiTokenGen-Authorization-", new Exception(authHeader));

                //Util.Log.Error("3-ApiTokenGen-URL-", new Exception(httpContext.Request.Path.Value));
                //httpContext.Request.EnableBuffering();
                //string jsonData = await new StreamReader(httpContext.Request.Body).ReadToEndAsync();
                //Util.Log.Error("4-ApiTokenGen-Body-", new Exception(jsonData));

                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic", StringComparison.OrdinalIgnoreCase))
                {
                    Encoding encoding = Encoding.GetEncoding("iso-8859-1");
                    //---- Get header details
                    string authHeaderText = authHeader.Substring("Basic ".Length).Trim();
                    //Log.Infor(logFile,"ApiTokenGen", authHeaderText); 

                    //---- Authorize app header
                    var authResult = await bl.GenerateApiTokenRequestAsync(authHeaderText, httpContext.Request.Host.Value);
                    if (authResult.Successful)
                    {
                        //---- Successful
                        authData = JsonConvert.SerializeObject(new { auth_token = authResult.AuthToken, expiry = authResult.Expiry, stat = "0", msg = "Successful" });
                        //Log.Infor(logFile, "GenerateApiTokenRequestAsync->Successful->", authData);
                    }
                    else
                    {
                        //---- Failed
                        statusCode = 401;
                        errorCode = authResult.ErrorCode;
                        authMessage = authResult.Message;
                        Log.Error(logFile, "GenerateApiTokenRequestAsync->Failed->", authResult.ErrorCode + " " + authResult.Message);
                    }
                }
                else
                {
                    // string jsonData = await new StreamReader(httpContext.Request.Body).ReadToEndAsync();
                    statusCode = 400;
                    errorCode = "11";
                    authMessage = "Request header missing!";
                    Log.Error(logFile, "ApiTokenGen", "NO Authorization Header");
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ApiTokenGen-Error ", ex);
                authMessage = "Failed to authorize request due to an error!";
                statusCode = 500;
            }
            //---- Fail
            if (statusCode != 200)
                authData = JsonConvert.SerializeObject(new { err_msg = authMessage, err_code = errorCode });

            //try
            //{
            //byte[] byteArray = Encoding.UTF8.GetBytes(authData);                 
            //httpContext.Response.StatusCode = statusCode;
            //httpContext.Response.ContentType = "application/json";
            //httpContext.Response.Headers.ContentLength = byteArray.Length;

            //Log.Infor(logFile, "ApiTokenGen-> Response:ContentType ->", httpContext.Response.ContentType);
            //Log.Infor(logFile, "ApiTokenGen-> Response:Encoding ->", "Encoding.UTF8");
            //Log.Infor(logFile, "ApiTokenGen-> Response:StatusCode->", httpContext.Response.StatusCode.ToString());
            //Log.Infor(logFile, "ApiTokenGen-> Response:ContentLength->", httpContext.Response.Headers.ContentLength.ToString());
            //Log.Infor(logFile, "ApiTokenGen-> Response:Body->", authData);
            await httpContext.Response.WriteAsync(authData, Encoding.UTF8);
            //}
            //catch (Exception ex)
            //{
            //    Log.Error(logFile, "ApiTokenGen-Response.WriteAsync_Error", ex);
            //}
        }

    }

    public static class ApiTokenGenExtensions
    {
        public static IApplicationBuilder UseApiTokenGen(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiTokenGen>();
        }
    }
}
