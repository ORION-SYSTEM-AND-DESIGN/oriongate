using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrionGate.DBL;
using System;
using System.Threading;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateService.Workers
{
    class FileWorker : BackgroundService
    {

        private readonly ILogger<FileWorker> _logger;
        private string _logFile;
        private string _logfolder;
        private int _runInterval;
        private string _dbConnString;

        private Bl bl;
        private Timer timer;

        public FileWorker(ILogger<FileWorker> logger, string logfolder, int runInterval, string dbConnString)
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
            Log.Infor(Util.GetLogFile(_logfolder), "FileWorker.StartAsync", "QueryWorker started....");
            await base.StartAsync(cancellationToken);
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            Log.Infor(Util.GetLogFile(_logfolder), "FileWorker.StopAsync", "QueryWorker stopped....");
            await base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Log.Infor(Util.GetLogFile(_logfolder), "FileWorker.ExecuteAsync", "Executed....");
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
                _logger.LogInformation("File worker running at: {time}", DateTimeOffset.Now);

                //--- Stop timer
                timer.Dispose();

                //---- Trigger action
                //await GetOutCreatedFiles();

            }, null, TimeSpan.FromSeconds(_runInterval), TimeSpan.FromSeconds(_runInterval));
        }


    }

}
