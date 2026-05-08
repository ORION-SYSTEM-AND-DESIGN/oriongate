using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrionGate.DBL;
using System;
using System.Threading;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateService.Workers
{
    //class EODWorker
    //{
    //}
    public class EODWorker : BackgroundService
    {
        private readonly ILogger<EODWorker> _logger;
        private string _logFile;
        private string _logfolder;
        private int _runInterval;
        private string _dbConnString;
        //protected IConfiguration Configuration;
        //protected MySettings MySettings { get; set; }

        private Bl bl;
        private Timer timer;

        public EODWorker(ILogger<EODWorker> logger, string logfolder, int runInterval, string dbConnString)
        {
            _logger = logger;
            _logFile = Util.GetLogFile(logfolder);
            _logfolder = logfolder;
            _runInterval = runInterval;
            _dbConnString = dbConnString;
            bl = new Bl(_dbConnString, _logFile);
            bl.LogFile = _logFile;
        }

        public override async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("EODWorker started....");
            Log.Infor(Util.GetLogFile(_logfolder), "EODWorker.StartAsync", "EODWorker started....");

            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("EODWorker stopped....");
            Log.Infor(Util.GetLogFile(_logfolder), "EODWorker.StopAsync", "EODWorker stopped....");

            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(100);

            Log.Infor(Util.GetLogFile(_logfolder), "EODWorker.ExecuteAsync", "Executed....");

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
                //--Trigger EOD Process
                await EndofDayProcess();
                await RequestCBSTokenAsync();


                CreateTimer();

            }, null, TimeSpan.FromSeconds(_runInterval), TimeSpan.FromSeconds(_runInterval));
        }

        private async Task RequestCBSTokenAsync()
        {
            _logger.LogInformation("RequestCBSTokenAsync.TokenRequest. Time:{time}" + DateTimeOffset.Now);
            try
            {
                await bl.GetRequestCBSTokenAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "RequestCBSTokenAsync.TokenRequest");

                Log.Error(Util.GetLogFile(_logfolder), "RequestCBSTokenAsync.TokenRequest", ex);
            }
        }
        private async Task EndofDayProcess()
        {
            _logger.LogInformation("EODWorker.QueryData. Time:{time}" + DateTimeOffset.Now);
            try
            {

                await bl.EndOfDayProcessingAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EODWorker.EndofDayProcess");

                Log.Error(Util.GetLogFile(_logfolder), "EODWorker.EndofDayProcess", ex);
            }
        }

    }

}
