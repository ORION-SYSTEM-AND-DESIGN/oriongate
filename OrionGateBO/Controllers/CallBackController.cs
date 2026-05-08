using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateBO.Controllers
{
    [Authorize]
    public class CallBackController : BaseController
    {
        private Bl bl;
        private string logFile;
        public CallBackController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        #region API Open calls
        [HttpGet]
        public IActionResult boaccountOpen()
        {
            return View();
        }
        [HttpGet]
        public IActionResult accountOpenFilter()
        {
            return PartialView("_accountOpenFilter", new AccountOpenFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }
        [HttpGet, HttpPost]
        public async Task<IActionResult> boaccountOpenList(AccountOpenFilterModel txn)
        {

            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;
                return PartialView("_boaccountOpen", await bl.GetBOAccountOpeningRequests(txn));
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boaccountOpen", new List<BOAccountOpeningRequest>());
        }
        #endregion
    }
}
