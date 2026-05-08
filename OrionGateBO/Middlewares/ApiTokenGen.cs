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

namespace OrionGateBO.Middlewares
{
    public class ApiTokenGen
    {
        private readonly RequestDelegate _next;
        private Bl bl;
        private string logFile;

        public ApiTokenGen(RequestDelegate next, IOptions<AppConfig> appConfig)
        {
            _next = next;
            bl = new Bl(appConfig.Value.ConnectionString, appConfig.Value.LogFile);
            logFile = appConfig.Value.LogFile;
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
                if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Basic", StringComparison.OrdinalIgnoreCase))
                {
                    Encoding encoding = Encoding.GetEncoding("iso-8859-1");
                    //---- Get header details
                    string authHeaderText = authHeader.Substring("Basic ".Length).Trim();
                    Log.Error(logFile, "ApiTokenGen", authHeaderText);
                    //---- Authorize app header
                    var authResult = await bl.GenerateApiTokenRequestAsync(authHeaderText, httpContext.Request.Host.Value);
                    if (authResult.Successful)
                    {
                        //---- Successful
                        authData = JsonConvert.SerializeObject(new { auth_token = authResult.AuthToken, expiry = authResult.Expiry, err_code = "0", err_msg = "Successful" });
                    }
                    else
                    {
                        //---- Failed
                        statusCode = 401;
                        errorCode = authResult.ErrorCode;
                        authMessage = authResult.Message;
                    }
                }
                else
                {
                    statusCode = 400;
                    errorCode = "11";
                    authMessage = "Request header missing!";
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "ApiTokenGen", ex);
                authMessage = "Failed to authorize request due to an error!";
                statusCode = 500;
            }

            //---- Fail
            if (statusCode != 200)
                authData = JsonConvert.SerializeObject(new { err_msg = authMessage, err_code = errorCode });

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsync(authData);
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
