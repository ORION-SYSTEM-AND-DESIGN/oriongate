using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrionGateService.Models;
using OrionGateService.Workers;

namespace OrionGateService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                .ConfigureServices((hostContext, services) =>
                {
                    //--- Get sesstings
                    var appConfig = Util.GetAppConfig(hostContext.Configuration);
                    var appSett = hostContext.Configuration.GetSection("AppSetts").Get<AppSett>();
                    //string LogFileName = "OrionGateService_" + DateTime.Now.ToString("yyyyMMdd") + ".log";
                    //var logFile = Path.Combine(hostContext.HostingEnvironment.ContentRootPath, "logs", LogFileName);
                    var logFile = appSett.logfolder;// Util.GetLogFile(appSett.logfolder); 

                    //---======== Add hosted services (workers) ====

                    //---- Query Worker (Query new transactions from channels)
                    services.AddHostedService(provider => new QueryWorker(
                        logger: provider.GetService<ILogger<QueryWorker>>(),
                        logfolder: logFile,
                        runInterval: appSett.QueryIterval,
                        dbConnString: appConfig.ConnectionString
                     ));

                    //----Post Worker(Post to ECW)
                    services.AddHostedService(provider => new PostWorker(
                        logger: provider.GetService<ILogger<PostWorker>>(),
                        logfolder: logFile,
                        runInterval: appSett.PostInterval,
                        dbConnString: appConfig.ConnectionString
                     ));
                    //----EOD Worker(Run end of Day)
                    services.AddHostedService(provider => new EODWorker(
                        logger: provider.GetService<ILogger<EODWorker>>(),
                        logfolder: logFile,
                        runInterval: appSett.EODInterval,
                        dbConnString: appConfig.ConnectionString

                     ));
                    //string logfolder, int runInterval, string dbConnString, string outfilefolder
                    //---- File Worker (Clearing outgoing  messages)
                    services.AddHostedService(provider => new FileWorker(
                        logger: provider.GetService<ILogger<FileWorker>>(),
                        logfolder: logFile,
                        //Outfolder:
                        runInterval: appSett.GenInterval,
                        dbConnString: appConfig.ConnectionString
                     ));

                    //---- Receiver Worker (Receive and process incoming swift messages)
                    //services.AddHostedService(provider => new ReceiverWorker(
                    //    logger: provider.GetService<ILogger<ReceiverWorker>>(),
                    //    logFile: logFile,
                    //    runInterval: appSett.RecInterval,
                    //    dbConnString: appConfig.ConnectionString
                    // ));
                });
    }
}
