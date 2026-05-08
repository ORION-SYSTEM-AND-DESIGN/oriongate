using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrionGate.DBL;
using System;
using System.Threading;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateService.Workers
{
    class PostWorker : BackgroundService
    {

        private readonly ILogger<PostWorker> _logger;
        private string _logFile;
        private string _logfolder;
        private int _runInterval;
        private string _dbConnString;

        private Bl bl;
        private Timer timer;

        public PostWorker(ILogger<PostWorker> logger, string logfolder, int runInterval, string dbConnString)
        {
            _logger = logger;
            _logFile = Util.GetLogFile(logfolder);
            _runInterval = runInterval;
            _dbConnString = dbConnString;
            _logfolder = logfolder;
            bl = new Bl(_dbConnString, _logFile);
            bl.LogFile = _logFile;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            Log.Infor(Util.GetLogFile(_logfolder), "PostWorker.StartAsync", "QueryWorker started....");
            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            Log.Infor(Util.GetLogFile(_logfolder), "PostWorker.StopAsync", "QueryWorker stopped....");
            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Log.Infor(Util.GetLogFile(_logfolder), "PostWorker.ExecuteAsync", "Executed....");
            //--- Run scheduler
            CreateTimer();

            await Task.Delay(100);
        }

        public override void Dispose()
        {
            // DO YOUR STUFF HERE
        }

        private void CreateTimer()
        {
            timer = new Timer(async x =>
            {
                _logger.LogInformation("PostWorker running at: {time}", DateTimeOffset.Now);

                //--- Stop timer
                timer.Dispose();

                //---- Trigger action
                await PostTransferRetry();

            }, null, TimeSpan.FromSeconds(_runInterval), TimeSpan.FromSeconds(_runInterval));
        }

        private async Task PostTransferRetry()
        {
            _logger.LogInformation("PostWorker.PostTransferRetry. Time:{time}" + DateTimeOffset.Now);
            try
            {
                await bl.PostTransfersRetryTxnsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PostWorker.PostTransferRetry");

                Log.Error(Util.GetLogFile(_logfolder), "PostWorker.PostTransferRetry", ex);
            }
        }
    }

}
