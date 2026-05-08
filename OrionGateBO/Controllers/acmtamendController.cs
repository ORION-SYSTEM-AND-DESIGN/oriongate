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
    public class acmtamendController : BaseController
    {
        private Bl bl;
        private string logFile;
        public acmtamendController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        [HttpGet]
        public async Task<IActionResult> boaccountamend()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Amend List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }
        [HttpGet]
        public IActionResult accountamendFilter()
        {
            return PartialView("_accountamendFilter", new AccountOpenFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> boaccountamendList(AccountOpenFilterModel txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetBOAccountModifyRequests(txn, txn.CreatedBy);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Ammended List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return PartialView("_boaccountamend", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boaccountamend", new List<BOAccountModifyRequestData>());
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> boaccountamendCheck(string txnno = "")
        {
            var model = new BOAccountLookUpInfo { Id = 0 };
            try
            {

                if (string.IsNullOrEmpty(txnno))
                {
                    return View(model);
                }
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Ammended Check List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> boaccountamendinfo(string txnno = "")
        {
            var model = new BOAccountLookUpInfo { Id = 0 };
            try
            {

                if (string.IsNullOrEmpty(txnno))
                    throw new Exception("Request Not Processed. Txn No is Null");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                return PartialView("_boaccountamendinfo", model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("boaccountamend");
        }

        [HttpGet]
        public async Task<IActionResult> accountlookupview(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("accountlookups");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                if (model == null)
                    return PartialView("_accountlookupview", new BOAccountLookUpInfo());
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Look Up " + model.AcctId + " " + txnno, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());

                return PartialView("_accountlookupview", model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_accountlookupview", model);
        }

        #region Account boacctamend
        [HttpGet]
        public async Task<IActionResult> boacctamend(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountamend");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                model.reason = "Account Amendment";
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boacctamend", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> boacctamend(BOAccountLookUpInfo model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.BOAccountModifyRequestAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.respstatus == 0)
                    {
                        Success(result.respmessage);
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Ammend " + result.respmessage + " " + model.AcctId + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        respMessage.Successfull = true;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                    }
                    else if (result.respstatus == 1 || result.respstatus == 2)
                    {
                        Danger(result.respmessage);
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Ammend " + result.respmessage + " " + model.AcctId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        respMessage.Successfull = false;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                    }
                    else
                    {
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
        #endregion

        #region Account boacctClosure
        [HttpGet]
        public async Task<IActionResult> boacctclsed(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountamend");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boacctclsed", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> boacctclsed(BOAccountLookUpInfo model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.BOAccountClosureRequestAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.respstatus == 0)
                    {
                        Success(result.respmessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Closure " + result.respmessage + " " + model.AcctId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.respstatus == 1 || result.respstatus == 2)
                    {
                        Danger(result.respmessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Account Closure " + result.respmessage + " " + model.AcctId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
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
        #endregion

        #region Account boacctSuspend
        [HttpGet]
        public async Task<IActionResult> boacctsuspend(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountamend");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boacctsuspend", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> boacctsuspend(BOAccountLookUpInfo model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.BOAccountSuspendRequestAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.respstatus == 0)
                    {
                        Success(result.respmessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Suspension " + result.respmessage + " " + model.AcctId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.respstatus == 1)
                    {
                        Danger(result.respmessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Account Suspension " + result.respmessage + " " + model.AcctId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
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
        #endregion

        #region Account boacctReactivate
        [HttpGet]
        public async Task<IActionResult> boacctReactivate(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountamend");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boacctReactivate", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> boacctReactivate(BOAccountLookUpInfo model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.BOAccountReactivateRequestAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.respstatus == 0)
                    {
                        Success(result.respmessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Re-Activation " + result.respmessage + " " + model.AcctId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.respstatus == 1)
                    {
                        Danger(result.respmessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Account Re-Activation " + result.respmessage + " " + model.AcctId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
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

        #endregion

        #region Account boacctAddProxy
        [HttpGet]
        public async Task<IActionResult> boacctaddproxy(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountamend");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                model.reason = "Adding Proxy Id";
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boacctaddproxy", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> boacctaddproxy(BOAccountLookUpInfo model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.BOAccountAddProxyIdRequestAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.respstatus == 0)
                    {
                        Success(result.respmessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Add Proxy " + result.respmessage + " " + model.AcctId + " Proxy " + model.proxyid + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.respstatus == 1)
                    {
                        Danger(result.respmessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Account Add Proxy " + result.respmessage + " " + model.AcctId + " Proxy " + model.proxyid + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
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
        #endregion

        #region Account boacctamendProxy
        [HttpGet]
        public async Task<IActionResult> boacctamendproxy(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("boaccountamend");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                model.reason = "Amending Proxy Id";
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_boacctamendproxy", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> boacctamendproxy(BOAccountLookUpInfo model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.BOAccountAmendProxyIdRequestAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.respstatus == 0)
                    {
                        Success(result.respmessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Account Amend Proxy " + result.respmessage + " " + model.AcctId + " Proxy" + model.proxyid + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.respstatus == 1)
                    {
                        Danger(result.respmessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.respmessage;
                        respMessage.Data1 = result.txnno;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Account Amend Proxy " + result.respmessage + " " + model.AcctId + " Proxy" + model.proxyid + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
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
        #endregion

    }
}
