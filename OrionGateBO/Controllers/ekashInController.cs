using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Enums;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateBO.Controllers
{
    [Authorize]
    public class ekashInController : BaseController
    {
        private Bl bl;
        private string logFile;
        public ekashInController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }
        [HttpGet]
        public IActionResult InTxnfilters()
        {
            return PartialView("_InTxnfilters", new RptFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }
        [HttpGet]
        public async Task<IActionResult> ekashinpayments()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " eKash In Payment List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> ekashinpaymentlist(RptFilterModel txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;
                return PartialView("_ekashinpaymentlist", await bl.GetInwardPayments(txn));
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_ekashinpaymentlist", new List<InwardPaymentModel>());
        }

        [HttpGet]
        public async Task<IActionResult> ekashinView(string TxnNo)
        {
            ErrorModel errorModel = new ErrorModel();
            try
            {
                if (string.IsNullOrEmpty(TxnNo))
                    return RedirectToAction("ekashinpayments");
                var result = await bl.GetInwardPaymentView(TxnNo, SessionUserData.UserCode);
                if (result.RespStatus == 0)
                    return PartialView("_ekashview", result);
                else
                {
                    if (result.RespStatus == 1)
                        errorModel.ErrorMessage = result.RespMessage;
                    else
                        errorModel.ErrorMessage = "Operation failed due to a database error!";
                    throw new Exception(result.RespMessage);
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_QueryError", errorModel);
        }

    }
}
