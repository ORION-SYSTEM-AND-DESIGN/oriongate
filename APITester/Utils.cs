using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
namespace APITester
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
        public static class Log
        {
            public static void Infor(string functioName, string message)
            {
                WriteLog(functioName, new Exception(message), false);
            }

            public static void Error(string functioName, Exception ex)
            {
                WriteLog(functioName, ex);
            }

            public static void Error(string functioName, string message)
            {
                WriteLog(functioName, new Exception(message));
            }

            private static void WriteLog(string functioName, Exception ex, bool isError = true)
            {
                Task.Run(async () =>
                {
                    try
                    {
                        string logDir = Path.Combine(Directory.GetCurrentDirectory(), "logs");
                        //---- Create Directory if it does not exist              
                        if (!Directory.Exists(logDir))
                        {
                            Directory.CreateDirectory(logDir);
                        }

                        string logFile = Path.Combine(logDir, "OrionGate_ErrorLog.log");
                        //--- Delete log if it more than 500Kb
                        if (File.Exists(logFile))
                        {
                            FileInfo fi = new FileInfo(logFile);
                            if ((fi.Length / 1000) > 10000)
                            {
                                ArchiveFile(logFile);
                                //fi.Delete();
                            }
                        }
                        //--- Create stream writter
                        StreamWriter stream = new StreamWriter(logFile, true);
                        await stream.WriteLineAsync(string.Format("{0}|{1:dd-MMM-yyyy HH:mm:ss}|{2}|{3}",
                            isError ? "ERROR" : "INFOR",
                            DateTime.Now,
                            functioName,
                            isError ? ex.ToString() : ex.Message));
                        stream.Close();
                    }
                    catch (Exception) { }
                });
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
                    Error("ArchiveFile", ex);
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
            catch (Exception ex) { }
            return 0;
        }
    }

}
