using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Models;

namespace OrionGateBO.Controllers
{
    [Authorize]
    public class MeController : BaseController
    {
        private Bl bl;
        private string logFile;

        public MeController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        [HttpGet]
        public IActionResult ChangePass()
        {
            return View();
        }


    }
}