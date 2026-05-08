using Bmat.Tools;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using static OrionGate.DBL.Util;

namespace OrionGateBO
{
    public class Util
    {
        public static AppConfig GetAppConfig(IConfiguration config, IWebHostEnvironment env)
        {
            var appConfig = new AppConfig();
            try
            {
                string connId = config.GetSection("DbConnData:Id").Value;
                string connKey = config.GetSection("DbConnData:Key").Value;
                string connData = config.GetSection("DbConnData:Data").Value;

                ConnectionManager conMan = new ConnectionManager();
                var cData = conMan.GetConnectionString(connData, connId, connKey);
                appConfig.ConnectionString = cData.ConnectionString;
                appConfig.DatabaseType = cData.DatabaseType;

                appConfig.LogFile = GetLogFile(env);
            }
            catch (Exception ex)
            {
                appConfig.LogFile = GetLogFile(env);
                Log.Error(appConfig.LogFile, "Util.GetAppConfig", ex);
            }
            return appConfig;
        }

        public static string GetLogFile(IWebHostEnvironment env)
        {
            try
            {
                string logDir = Path.Combine(env.ContentRootPath, "logs");

                //---- Create Directory if it does not exist              
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }
                string LogFileName = "OrionGateBO_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
                return Path.Combine(logDir, LogFileName);
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static string GetReportPath(IWebHostEnvironment env)
        {
            try
            {
                string logDir = Path.Combine(env.ContentRootPath, "rpt");
                //---- Create Directory if it does not exist              
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }
                return logDir;
            }
            catch (Exception)
            {
                return "";
            }
        }
        //public static string GetReportLogoPath(IWebHostEnvironment env)
        //{
        //    try
        //    {
        //        string logDir = Path.Combine(env.ContentRootPath, "images");
        //        //~/images/logo.png
        //        //---- Create Directory if it does not exist              
        //        if (!Directory.Exists(logDir))
        //        {
        //            Directory.CreateDirectory(logDir);
        //        }
        //        string LogFileName = "OrionGateBO_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
        //        return Path.Combine(logDir, LogFileName);
        //    }
        //    catch (Exception)
        //    {
        //        return "";
        //    }
        //}

        public static UserModel GetCurrentUserData(IEnumerable<ClaimsIdentity> claims)
        {
            string userData = claims.First(u => u.IsAuthenticated && u.HasClaim(c => c.Type == "userData")).FindFirst("userData").Value;
            if (string.IsNullOrEmpty(userData))
                return null;
            var userObject = JsonConvert.DeserializeObject<UserModel>(userData);
            return userObject ?? new UserModel(); ;
        }



    }

    public class AlertAdmin
    {
        public const string TempDataKey = "TempDataAlertsAdmin";
        public string AlertStyle { get; set; }
        public string Message { get; set; }
        public bool Dismissable { get; set; }
        public string IconClass { get; set; }
    }

    public static class AlertStyles
    {
        public const string Success = "success";
        public const string Information = "info";
        public const string Warning = "warning";
        public const string Danger = "danger";
    }
}
