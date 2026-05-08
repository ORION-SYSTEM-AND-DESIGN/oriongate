using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrionGate.DBL;
using System;
using System.Threading;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateService.Workers
{
    public class QueryWorker : BackgroundService
    {
        private readonly ILogger<QueryWorker> _logger;
        private string _logFile;
        private string _logfolder;
        private int _runInterval;
        private string _dbConnString;

        private Bl bl;
        private Timer timer;

        public QueryWorker(ILogger<QueryWorker> logger, string logfolder, int runInterval, string dbConnString)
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
            _logger.LogInformation("QueryWorker started....");
            Log.Infor(Util.GetLogFile(_logfolder), "QueryWorker.StartAsync", "QueryWorker started....");

            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("QueryWorker stopped....");
            Log.Infor(Util.GetLogFile(_logfolder), "QueryWorker.StopAsync", "QueryWorker stopped....");

            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(100);

            Log.Infor(Util.GetLogFile(_logfolder), "QueryWorker.ExecuteAsync", "Executed....");

            CreateTimer();
        }

        public override void Dispose()
        {
            // DO YOUR STUFF HERE
        }

        private void CreateTimer()
        {
            timer = new Timer(async x =>
            {
                timer.Dispose();

                await QueryData();

                await QueryPac002UpdateFailures();
                CreateTimer();

            }, null, TimeSpan.FromSeconds(_runInterval), TimeSpan.FromSeconds(_runInterval));
        }

        private async Task QueryData()
        {
            _logger.LogInformation("QueryWorker.QueryData. Time:{time}" + DateTimeOffset.Now);
            try
            {
                //await bl.QueryChannelTxnsAsync();
                await bl.QueryTransfersRetryTxnsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QueryWorker.QueryData");

                Log.Error(Util.GetLogFile(_logfolder), "QueryWorker.QueryData", ex);
            }
        }

        private async Task QueryPac002UpdateFailures()
        {
            _logger.LogInformation("QueryWorker.QueryPac002UpdateFailures. Time:{time}" + DateTimeOffset.Now);
            try
            {
                await bl.OutTransferRequestFailed_Update();
                await bl.OutTransferRequestCheckStat_Update();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "QueryWorker.QueryPac002UpdateFailures");

                Log.Error(Util.GetLogFile(_logfolder), "QueryWorker.QueryPac002UpdateFailures", ex);
            }
        }
    }

}
