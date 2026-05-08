using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Enums;
using OrionGate.DBL.Models;
using OrionGateBO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;


namespace OrionGateBO.Controllers
{
    [Authorize]
    public class acmtOpenController : BaseController
    {
        private Bl bl;
        private string logFile;
        public acmtOpenController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        #region API Open calls
        [HttpGet]
        public async Task<IActionResult> boaccountOpen()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Opening List ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        //boaccountOpenList
        [HttpGet]
        public IActionResult accountOpenFilter()
        {
            return PartialView("_accountOpenFilter", new AccountOpenFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> boaccountOpenList(AccountOpenFilterModel txn)
        {
            //boaccountOpenList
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

        [HttpGet]
        public IActionResult eKashReg()
        {
            try
            {
                return PartialView("_eKashReg", new APIAccountOpenRequest());
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_eKashReg", new APIAccountOpenRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> eKashReg(APIAccountOpenRequest model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.BOAccountOpeningRequestAdd(model, SessionUserData.UserCode);
                    if (result == null)
                        throw new Exception("Request Not Processed. Null Response");
                    if (result.respstatus == 0)
                    {
                        Success(result.respmessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Registration " + result.respmessage + " " + model.acctid + " " + model.acctnm + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.respstatus == 1)
                    {
                        Danger(result.respmessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Account Registration " + result.respmessage + " " + model.acctid + " " + model.acctnm + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        respMessage.Successfull = false;
                        respMessage.Data1 = result.txnno;
                        throw new Exception(result.respmessage);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    respMessage.Message = "Request failed due to an error!";
                }
            }
            else
            {
                var message = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                respMessage.Message = message;
            }
            return Json(respMessage);
        }

        [HttpGet]
        public async Task<IActionResult> boaccountOpeninfo(string txnno)
        {
            var model = new BOAccountOpeningRequest();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountOpen");
                model = await bl.GetBOAccountOpeningRequestByTxnNo(txnno, SessionUserData.UserCode);
                if (model == null)
                    return RedirectToAction("boaccountOpen");
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Registration Info " + model.AcctId + " " + model.acctnm + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boaccountOpeninfo", model);
        }

        [HttpGet]
        public async Task<IActionResult> boaccountOpenCheck(string txnno)
        {
            var model = new BOAccountOpeningRequest();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountOpen");
                model = await bl.GetBOAccountOpeningRequestByTxnNo(txnno, SessionUserData.UserCode);
                if (model == null)
                    return RedirectToAction("boaccountOpen");
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Registration " + model.AcctId + " " + model.acctnm + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return View(model);
        }
        #endregion

    }
}
