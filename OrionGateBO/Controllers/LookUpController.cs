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
    public class LookUpController : BaseController
    {
        private Bl bl;
        private string logFile;
        public LookUpController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        #region Account Lookup
        [HttpGet]
        public async Task<IActionResult> accountlookups()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account Lookup List ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        [HttpGet]
        public IActionResult LookUpFilter()
        {
            return PartialView("_LookUpFilter", new LookUpFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> accountlookupsList(LookUpFilterModel txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;

                var data = await bl.GetBOAccountLookUpRequests(txn);
                return PartialView("_accountlookups", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_accountlookups", new List<BOAccountLookUpInfo>());
        }

        [HttpGet]
        public async Task<IActionResult> accountlookupview(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return PartialView("_accountlookupview", new BOAccountLookUpInfo());
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                if (model == null)
                    return PartialView("_accountlookupview", new BOAccountLookUpInfo());

                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account LookUp View " + model.AcctId + " " + model.accname + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return PartialView("_accountlookupview", model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_accountlookupview", model);
        }

        [HttpGet]
        public async Task<IActionResult> accountlookupCheck(string txnno)
        {
            var model = new BOAccountLookUpInfo();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("accountlookups");
                model = await bl.GetBOAccountLookUpRequestDataByTxnNo(txnno, 0, SessionUserData.UserCode);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account LookUp Check " + model.AcctId + " " + model.accname + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                if (model == null)
                    return RedirectToAction("accountlookups");
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult accountlookup()
        {
            return PartialView("_accountlookup", new BOAccountLookUpReq { });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> accountlookup(BOAccountLookUpReq model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    //ClientCBSSettEdit
                    model.CreatedBy = SessionUserData.UserCode;
                    var result = await bl.BOAccountLookUpRequestAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.msgid;
                        Success(result.RespMessage);
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " Account LookUp  " + model.AcctId + " " + model.TxnId + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1 || result.RespStatus == 2)
                    {
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.msgid;
                        Danger(result.RespMessage);
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Account LookUp  " + model.AcctId + " " + model.TxnId + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        respMessage.Successfull = false;
                        respMessage.Data1 = result.msgid;
                        throw new Exception(result.RespMessage);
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

        #region API LookUp calls
        [HttpGet]
        public async Task<IActionResult> accountlookupList()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " Account LookUp API List ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> accountlookupData(LookUpFilterModel txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetAccountLookUpRequests(txn);
                return PartialView("_accountlookupData", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_accountlookupData", new List<AccountLookUpRequest>());
        }
        //GetAccountLookUpByTxnNo

        [HttpGet]
        public async Task<IActionResult> accountlookupinfo(string txnno)
        {
            var model = new AccountLookUpRequest();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    return RedirectToAction("accountlookupList");
                model = await bl.GetAccountLookUpByTxnNo(txnno, SessionUserData.UserCode);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Account LookUp  Info " + model.AcctId + " " + model.ReqTpId + " " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());

                if (model == null)
                    model = new AccountLookUpRequest();
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_accountlookupinfo", model);
        }
        #endregion
    }
}
