using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Models;
using System;
using System.IO;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateSTPA.Controllers
{
    [Route("[controller]/RNDPSCall")]
    //[Route("[controller]")]
    [ApiController]
    public class RNDPSConnectorController : ControllerBase
    {
        private string logFile;
        private string connString;
        private Bl bl;
        public RNDPSConnectorController(IOptions<AppConfig> dbConn)
        {

            bl = new Bl(dbConn);
            connString = dbConn.Value.ConnectionString;
            logFile = dbConn.Value.LogFile;
        }

        private static readonly string[] Summaries = new[]
        {
            "jean", "eliud"
        };
        
        [HttpPost("send")]
        public async Task<IActionResult> Send()
        {
            try
            {
                // Reading the request body content asynchronously
                string content = await new StreamReader(Request.Body).ReadToEndAsync();
                // Return 200 OK immediately
                Task.Run(async () =>
                {
                    try
                    {
                        await bl.CreateIncomingCallBack(content);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(logFile, "OrionGateSTPA_Send", ex);
                    }
                });
                // Acknowledge with 200 OK immediately
                return Ok("200 OK");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during the request handling
                Log.Error(logFile, "OrionGateSTPA_Send_Main", ex);

                // Return a 500 Internal Server Error if something went wrong
                return StatusCode(500, "An error occurred while processing the request.");
            }
        }

        [HttpGet("test")]
        public IActionResult test()
        {
            string dtc = connString;
            string message = string.Format("Welcome to OrionGateSTPA Api!\n" +
            "======================================\n" +
            "Api Version: 1.1\n" +
            "Request Time: {0:dd/MM/yyyy HH:mm:ss}\n" +
            "Service Id: {1}\n" +
            "Connection: {2}\n" +
            "-------------------------------------\n" +
            "Orion/Bmat Solutions Ltd. © {3}\n", DateTime.Now, 1, connString, DateTime.Now.Year);

            return Ok(message);

        }



    }
}