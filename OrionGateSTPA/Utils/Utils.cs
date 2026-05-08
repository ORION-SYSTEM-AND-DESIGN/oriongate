using Bmat.Tools;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using OrionGate.DBL.Models;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using static OrionGate.DBL.Util;

namespace OrionGateSTPA
{
    public class Util
    {
        public static string _logFile;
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
            _logFile = appConfig.LogFile;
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
                string LogFileName = "OrionGateSTPA_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
                return Path.Combine(logDir, LogFileName);
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static string GenerateSimplePassword()
        {
            var rdm = new Random();
            string myPass = rdm.Next(100000, 999999).ToString();
            string alpha = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            int idx = rdm.Next(1, 26);
            string char1 = alpha.Substring(idx, 1);
            idx = rdm.Next(1, 26);
            string char2 = alpha.Substring(idx, 1);

            myPass = myPass.Insert(4, char1);
            myPass = myPass.Insert(2, char2);

            return myPass;
        }

        public static string GenerateAuthHeader(string appId, string appKey)
        {
            //--- Generate signature
            Encoding encoding = Encoding.GetEncoding("iso-8859-1");
            string signature = DateTime.UtcNow.ToString("yyMMddHHmmss") + appKey;
            signature = Convert.ToBase64String(encoding.GetBytes(signature));

            //--- Creare auth header
            var authHeader = string.Format("{0}{1}{2}", appId.Length.ToString().PadLeft(3, '0'), appId, signature);

            return Convert.ToBase64String(encoding.GetBytes(authHeader));
        }

        public static string GenerateAuthToken(string tokenCode, string authToken)
        {
            //--- Generate auth token
            Encoding encoding = Encoding.GetEncoding("iso-8859-1");
            string token = string.Format("{0}{1}{2}", tokenCode.Length.ToString().PadLeft(2, '0'), tokenCode, authToken);
            return Convert.ToBase64String(encoding.GetBytes(token));
        }
        public static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder(capacity: normalizedString.Length);

            for (int i = 0; i < normalizedString.Length; i++)
            {
                char c = normalizedString[i];
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder
                .ToString()
                .Normalize(NormalizationForm.FormC);
        }
        public static string XMLFormatter(string xml)
        {
            string result = "";

            MemoryStream mStream = new MemoryStream();
            XmlTextWriter writer = new XmlTextWriter(mStream, Encoding.Unicode);
            XmlDocument document = new XmlDocument();

            try
            {
                // Load the XmlDocument with the XML.
                document.LoadXml(xml);

                writer.Formatting = System.Xml.Formatting.Indented;

                // Write the XML into a formatting XmlTextWriter
                document.WriteContentTo(writer);
                writer.Flush();
                mStream.Flush();

                // Have to rewind the MemoryStream in order to read
                // its contents.
                mStream.Position = 0;

                // Read MemoryStream contents into a StreamReader.
                StreamReader sReader = new StreamReader(mStream);

                // Extract the text from the StreamReader.
                string formattedXml = sReader.ReadToEnd();

                result = formattedXml;
            }
            catch (XmlException)
            {
                // Handle the exception
            }

            mStream.Close();
            writer.Close();

            return result;
        }

        //public static class Log
        //{
        //    private static Queue<LogJob> _jobs = new Queue<LogJob>();
        //    private static bool _delegateQueuedOrRunning = false;

        //    static Log()
        //    {

        //    }
        //    public static void Infor(string logFile, string functioName, string message)
        //    {
        //        WriteLog(logFile, functioName, new Exception(message), false);
        //    }

        //    public static void Error(string logFile, string functioName, Exception ex)
        //    {
        //        WriteLog(logFile, functioName, ex);
        //    }

        //    public static void Error(string logFile, string functioName, string message)
        //    {
        //        WriteLog(logFile, functioName, new Exception(message));
        //    }

        //    private static void WriteLog(string logFile, string functioName, Exception ex, bool isError = true)
        //    {
        //        lock (_jobs)
        //        {
        //            _jobs.Enqueue(new LogJob(logFile, functioName, ex, isError));
        //            if (!_delegateQueuedOrRunning)
        //            {
        //                _delegateQueuedOrRunning = true;
        //                ThreadPool.UnsafeQueueUserWorkItem(ProcessQueuedItems, null);
        //            }
        //        }
        //    }
        //    private static void ProcessQueuedItems(object ignored)
        //    {
        //        while (true)
        //        {
        //            LogJob item;
        //            lock (_jobs)
        //            {
        //                if (_jobs.Count == 0)
        //                {
        //                    _delegateQueuedOrRunning = false;
        //                    break;
        //                }

        //                item = _jobs.Dequeue();
        //            }

        //            try
        //            {
        //                //do job
        //                ProcessLogJob(item);
        //            }
        //            catch
        //            {
        //                ThreadPool.UnsafeQueueUserWorkItem(ProcessQueuedItems, null);
        //                throw;
        //            }
        //        }
        //    }

        //    private static void ProcessLogJob(LogJob job)
        //    {
        //        try
        //        {

        //            //--- Create folder if it does not exists
        //            var fi = new FileInfo(job.LogFile);
        //            if (!fi.Directory.Exists)
        //                fi.Directory.Create();

        //            //--- Delete log if it more than 500Kb
        //            if (fi.Exists)
        //            {
        //                if ((fi.Length / 1000) > 10000)
        //                {
        //                    fi.Delete();
        //                    ArchiveFile(job.LogFile);
        //                }
        //            }

        //            //--- Create stream writter
        //            StreamWriter stream = new StreamWriter(job.LogFile, true);
        //            stream.WriteLine(string.Format("{0}|{1:dd-MMM-yyyy HH:mm:ss}|{2}|{3}",
        //                job.IsError ? "ERROR" : "INFOR",
        //                DateTime.Now,
        //                job.ModuleName,
        //                job.IsError ? job.Exception.ToString() : job.Exception.Message));
        //            stream.Close();
        //        }
        //        catch (Exception) { }
        //    }

        //    public class LogJob
        //    {
        //        public string LogFile { get; set; }
        //        public string ModuleName { get; set; }
        //        public Exception Exception { get; set; }
        //        public bool IsError { get; set; }

        //        public LogJob(string logFile, string moduleName, Exception exception, bool isError)
        //        {
        //            LogFile = logFile;
        //            ModuleName = moduleName;
        //            Exception = exception;
        //            IsError = isError;
        //        }
        //    }

        //    public static void ArchiveFile(string file)
        //    {
        //        var ArchDate = DateTime.Now;
        //        string FileNametoArchive = "";
        //        try
        //        {
        //            if (!string.IsNullOrEmpty(file))
        //                FileNametoArchive = Path.GetFileName(file);

        //            string archive = Path.GetDirectoryName(file);
        //            archive = Path.Combine(archive, "ARCHIVE", ArchDate.ToString("yyyyMMdd"));
        //            if (!Directory.Exists(archive))
        //                Directory.CreateDirectory(archive);
        //            string dir = archive;
        //            string NewFileName = Path.Combine(dir, Path.GetFileName(file));
        //            //Delete F
        //            if (File.Exists(NewFileName))
        //                File.Delete(NewFileName);
        //            File.Move(file, Path.Combine(dir, Path.GetFileName(file)));
        //        }
        //        catch (Exception ex)
        //        {
        //            Error("ArchiveFile", ex);
        //        }
        //    }

        //}


        //public static class Log
        //{
        //    public static void Infor( string functioName, string message)
        //    {
        //        WriteLog(functioName, new Exception(message), false);
        //    }

        //    public static void Error( string functioName, Exception ex)
        //    {
        //        WriteLog(functioName, ex);
        //    }

        //    public static void Error(string functioName, string message)
        //    {
        //        WriteLog(functioName, new Exception(message));
        //    }

        //    private static void WriteLog(string functioName, Exception ex, bool isError = true)
        //    {
        //        Task.Run(async () =>
        //        {
        //            try
        //            {
        //                string logDir = Path.Combine(Directory.GetCurrentDirectory(), "logs");
        //                //---- Create Directory if it does not exist              
        //                if (!Directory.Exists(logDir))
        //                {
        //                    Directory.CreateDirectory(logDir);
        //                }

        //                string logFile = Path.Combine(logDir, "OrionGateSTPA_ErrorLog.log");
        //                //--- Delete log if it more than 500Kb
        //                if (File.Exists(logFile))
        //                {
        //                    FileInfo fi = new FileInfo(logFile);
        //                    if ((fi.Length / 1000) > 10000)
        //                    {
        //                        ArchiveFile(logFile);
        //                        //fi.Delete();
        //                    }
        //                }
        //                //--- Create stream writter
        //                StreamWriter stream = new StreamWriter(logFile, true);
        //                await stream.WriteLineAsync(string.Format("{0}|{1:dd-MMM-yyyy HH:mm:ss}|{2}|{3}",
        //                    isError ? "ERROR" : "INFOR",
        //                    DateTime.Now,
        //                    functioName,
        //                    isError ? ex.ToString() : ex.Message));
        //                stream.Close();
        //            }
        //            catch (Exception) { }
        //        });
        //    }
        //}

        public static void ArchiveFile(string file)
        {
            var ArchDate = DateTime.Now;
            string FileNametoArchive = "";
            try
            {
                if (!string.IsNullOrEmpty(file))
                    FileNametoArchive = Path.GetFileName(file);

                string archive = Path.GetDirectoryName(file);
                archive = Path.Combine(archive, "ARCHIVE", ArchDate.ToString("yyyyMMdd"));
                if (!Directory.Exists(archive))
                    Directory.CreateDirectory(archive);
                string dir = archive;
                string NewFileName = Path.Combine(dir, Path.GetFileName(file));
                //Delete F
                if (File.Exists(NewFileName))
                    File.Delete(NewFileName);
                File.Move(file, Path.Combine(dir, Path.GetFileName(file)));
            }
            catch (Exception ex)
            {
                // LogError("ArchiveFile", ex);
            }
        }


        public static class AlertStyles
        {
            public const string Success = "success";
            public const string Information = "info";
            public const string Warning = "warning";
            public const string Danger = "danger";
        }
        public static ResponseData CreateApiErrorResponse(string module, Exception ex)
        {
            Log.Error(_logFile, module, ex);
            return new ResponseData
            {
                RespStatus = 1,
                Message = "Failed to execute request due to an error!"
            };
        }
    }
}
