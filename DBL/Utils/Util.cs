using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;

namespace OrionGate.DBL
{
    public class Util
    {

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
                result = xml;
            }

            mStream.Close();
            writer.Close();

            return result;
        }

        public static string FormatJson(string json)
        {
            try
            {
                dynamic parsedJson = JsonConvert.DeserializeObject(json);
                return JsonConvert.SerializeObject(parsedJson, Newtonsoft.Json.Formatting.Indented);
            }
            catch (Exception ex)
            {
                // Handle the exception

            }
            return json;
        }

        public static class Log
        {
            private static Queue<LogJob> _jobs = new Queue<LogJob>();
            private static bool _delegateQueuedOrRunning = false;

            static Log()
            {

            }
            public static void Infor(string logFile, string functioName, string message)
            {
                WriteLog(logFile, functioName, new Exception(message), false);
            }

            public static void Error(string logFile, string functioName, Exception ex)
            {
                WriteLog(logFile, functioName, ex);
            }

            public static void Error(string logFile, string functioName, string message)
            {
                WriteLog(logFile, functioName, new Exception(message));
            }

            private static void WriteLog(string logFile, string functioName, Exception ex, bool isError = true)
            {
                lock (_jobs)
                {
                    _jobs.Enqueue(new LogJob(logFile, functioName, ex, isError));
                    if (!_delegateQueuedOrRunning)
                    {
                        _delegateQueuedOrRunning = true;
                        ThreadPool.UnsafeQueueUserWorkItem(ProcessQueuedItems, null);
                    }
                }
            }
            private static void ProcessQueuedItems(object ignored)
            {
                while (true)
                {
                    LogJob item;
                    lock (_jobs)
                    {
                        if (_jobs.Count == 0)
                        {
                            _delegateQueuedOrRunning = false;
                            break;
                        }

                        item = _jobs.Dequeue();
                    }

                    try
                    {
                        //do job
                        ProcessLogJob(item);
                    }
                    catch
                    {
                        ThreadPool.UnsafeQueueUserWorkItem(ProcessQueuedItems, null);
                        throw;
                    }
                }
            }

            private static void ProcessLogJob(LogJob job)
            {
                try
                {

                    //--- Create folder if it does not exists
                    var fi = new FileInfo(job.LogFile);
                    if (!fi.Directory.Exists)
                        fi.Directory.Create();

                    string[] files = Directory.GetFiles(fi.Directory.FullName);
                    foreach (string file in files)
                    {
                        FileInfo file_ = new FileInfo(file);
                        if (file_.CreationTime < DateTime.Now.AddDays(-7))
                            file_.Delete();
                    }

                    //--- Create stream writter
                    StreamWriter stream = new StreamWriter(job.LogFile, true);
                    stream.WriteLine(string.Format("{0}|{1:dd-MMM-yyyy HH:mm:ss:ffff}|{2}|{3}",
                        job.IsError ? "ERROR" : "INFOR",
                        DateTime.Now,
                        job.ModuleName,
                        job.IsError ? job.Exception.ToString() : job.Exception.Message));
                    stream.Close();
                }
                catch (Exception) { }
            }

            public class LogJob
            {
                public string LogFile { get; set; }
                public string ModuleName { get; set; }
                public Exception Exception { get; set; }
                public bool IsError { get; set; }

                public LogJob(string logFile, string moduleName, Exception exception, bool isError)
                {
                    LogFile = logFile;
                    ModuleName = moduleName;
                    Exception = exception;
                    IsError = isError;
                }
            }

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
                    //Log.Error(log ,"ArchiveFile", ex);
                }
            }

        }


        public static double ParseNumber(string value)
        {
            try
            {
                NumberFormatInfo info = new NumberFormatInfo();
                info.NumberDecimalSeparator = ".";

                return Double.Parse(value, NumberStyles.Float, info);
            }
            catch { }
            return 0;
        }
    }

}
