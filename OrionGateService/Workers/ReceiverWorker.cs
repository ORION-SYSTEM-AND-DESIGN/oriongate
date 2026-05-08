using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrionGate.DBL;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;
namespace OrionGateService.Workers
{
    public class ReceiverWorker : BackgroundService
    {
        private readonly ILogger<ReceiverWorker> _logger;
        private string _logFile;
        private string _logfolder;
        private int _runInterval;
        private string _dbConnString;

        private Bl bl;
        private string inFileDir = "";
        private string ackNackFileDir = "";
        private string tokenDir = "";
        private Timer timer;

        public ReceiverWorker(ILogger<ReceiverWorker> logger, string logfolder, int runInterval, string dbConnString)
        {
            _logger = logger;
            _logFile = Util.GetLogFile(logfolder);
            _runInterval = runInterval;
            _dbConnString = dbConnString;
            _logfolder = logfolder;
            bl = new Bl(_dbConnString, _logFile);
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("ReceiverWorker started....");
            Log.Infor(Util.GetLogFile(_logfolder), "ReceiverWorker.StartAsync", "QueryWorker started....");

            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            Log.Infor(Util.GetLogFile(_logfolder), "ReceiverWorker.StopAsync", "QueryWorker stopped....");

            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Log.Infor(_logFile, "ReceiverWorker.ExecuteAsync", "Executed....");

            try
            {
                //---- Get folder settings
                //var ackNack = await bl.GetSettingItemAsync("ACK_NACK_DIR");
                //if (ackNack != null)
                //    ackNackFileDir = ackNack.ItemValue;

                //var token = await bl.GetSettingItemAsync("TOKEN_DIR");
                //if (token != null)
                //    tokenDir = token.ItemValue;

                //var settItem = await bl.GetSettingItemAsync("IN_SWIFT_DIR");
                //if (settItem != null)
                //{
                //    inFileDir = settItem.ItemValue;

                //    CreateTimer();
                //}
            }
            catch (Exception ex)
            {
                Log.Error(Util.GetLogFile(_logfolder), "ReceiverWorker.ExecuteAsync", ex);
            }
        }

        public override void Dispose()
        {
            // DO YOUR STUFF HERE
        }

        private void CreateTimer()
        {
            timer = new Timer(async x =>
            {
                _logger.LogInformation("Receiver worker running at: {time}", DateTimeOffset.Now);

                timer.Dispose();

                await ReceiveFiles();

                CreateTimer();

            }, null, TimeSpan.FromSeconds(_runInterval), TimeSpan.FromSeconds(_runInterval));
        }

        private async Task ReceiveFiles()
        {
            try
            {
                //---- Check directory
                if (!Directory.Exists(inFileDir))
                {
                    Log.Error(Util.GetLogFile(_logfolder), "ReceiverWorker.ReceiveFiles", "Incoming files directory does not exists!");
                    return;
                }

                if (!Directory.Exists(ackNackFileDir))
                {
                    Log.Error(Util.GetLogFile(_logfolder), "ReceiverWorker.ReceiveFiles", "Ack/Nack directory does not exists!");
                    return;
                }

                if (!Directory.Exists(tokenDir))
                {
                    Log.Error(Util.GetLogFile(_logfolder), "ReceiverWorker.ReceiveFiles", "Token directory does not exists!");
                    return;
                }


                //await bl.ReadIncomingFiles(inFileDir, ackNackFileDir, tokenDir);
            }
            catch (Exception ex)
            {
                Log.Error(Util.GetLogFile(_logfolder), "ReceiverWorker.ReceiveFiles", ex);
            }
        }
    }

}
