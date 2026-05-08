using Bmat.Tools;
using Microsoft.Extensions.Configuration;
using OrionGate.DBL.Models;
using System;
using System.IO;
using static OrionGate.DBL.Util;

namespace OrionGateService
{
    public class Util
    {
        public static AppConfig GetAppConfig(IConfiguration config)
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

            }
            catch (Exception ex)
            {
                Log.Error(appConfig.LogFile, "Util.GetAppConfig", ex);
            }
            return appConfig;
        }
        //public static string LogFile()
        //{
        //    string LogFileName = "OrionGateService_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
        //            var logFile = Path.Combine(hostContext.HostingEnvironment.ContentRootPath, "logs", LogFileName);
        //    return logFile;
        //}
        public static string GetLogFile(string folder)
        {
            try
            {
                string LogFileName = "OrionGateService_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
                string fullfilepath = folder + "\\" + LogFileName;
                if (File.Exists(fullfilepath))
                {
                    FileInfo file_ = new FileInfo(fullfilepath);
                    if (file_.CreationTime < DateTime.Now.AddDays(-1))
                    {
                        LogFileName = "OrionGateService_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
                        fullfilepath = folder + "\\" + LogFileName;
                    }
                }
                string[] files = Directory.GetFiles(folder);
                foreach (string file in files)
                {
                    FileInfo file_ = new FileInfo(file);
                    if (file_.CreationTime < DateTime.Now.AddDays(-1))
                        file_.Delete();
                }

                return fullfilepath;
            }
            catch (Exception)
            {
                string logDir = Path.Combine(Directory.GetCurrentDirectory(), "logs");
                string LogFileName = "OrionGateService_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
                return logDir + "\\" + LogFileName;

            }
        }

    }

}
