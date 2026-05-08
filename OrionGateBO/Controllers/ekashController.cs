using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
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
    public class ekashController : BaseController
    {
        private Bl bl;
        private string logFile;
        public ekashController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        #region BackOffice Transfer

        [HttpGet]
        public async Task<IActionResult> ekashouttxns()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " ekask Out Transaction List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }
        [HttpGet]
        public IActionResult ekashFilter()
        {
            return PartialView("_ekashFilter", new RptFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> ekashouttxn(BODeposit txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetBODeposits(txn);
                return PartialView("_ekashouttxn", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_ekashouttxn", new List<BODeposit>());
        }

        [HttpGet]
        public async Task<IActionResult> Pay(string txnno)
        {
            await LoadCurrency();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                {

                    //var txnid = Guid.NewGuid().ToString();
                    var refdata = await bl.GetTxnNoAsync();
                    return View(new BODeposit { Id = 0, TxnId = refdata.Data1, TxnNo = refdata.Data1 });
                }

                var model = await bl.GetBODepositByTxnNo(txnno, SessionUserData.UserCode);
                if (model == null)
                    throw new Exception("No Request Process");
                if (model.RespStatus > 0)
                    throw new Exception(model.RespMessage);
                if (model.CheckerStat > 0)
                    return RedirectToAction("ekashouttxns");
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " eKash Out Transaction " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());

                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("ekashouttxns");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> payDbtr(BODeposit model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (!ModelState.IsValid)
            {
                var message = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                respMessage.Message = message;
            }
            else
            {
                try
                {
                    if (string.IsNullOrEmpty(model.DbtrAcct))
                        throw new Exception("Null Debit Account");

                    var result = await bl.GetBODepositDbtrAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed. Null Response");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " eKash Debitor " + result.RespMessage + " " + model.DbtrAcct + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1 || result.RespStatus == 2)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " eKash Debitor " + result.RespMessage + " " + model.DbtrAcct + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        respMessage.Successfull = false;
                        respMessage.Data1 = result.TxnNo;
                        throw new Exception(result.RespMessage);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    respMessage.Message = "Request failed due to an error!";
                }

            }
            return Json(respMessage);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> payCdtr(BODeposit model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (ModelState.IsValid)
            {
                try
                {
                    if (string.IsNullOrEmpty(model.CdtrAcct))
                        throw new Exception("Null Beneficiary Account");

                    var result = await bl.GetBODepositCdtrAdd(model);
                    if (result == null)
                        throw new Exception("Request Not Processed. Null Response");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " eKash Creditor " + result.RespMessage + " " + model.CdtrAcct + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1 || result.RespStatus == 2)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " eKash Creditor " + result.RespMessage + " " + model.CdtrAcct + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        respMessage.Successfull = false;
                        respMessage.Data1 = result.TxnNo;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> payOtherdet(BODeposit model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.GetBODepositCdtrOther(model);
                    if (result == null)
                        throw new Exception("Request Not Processed. Null Response");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " eKash Other Details " + result.RespMessage + " " + model.Amnt.ToString() + " " + model.Descr + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1 || result.RespStatus == 2)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " eKash Other Details " + result.RespMessage + " " + model.Amnt.ToString() + " " + model.Descr + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        respMessage.Successfull = false;
                        respMessage.Data1 = result.TxnNo;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> paycbs(BODeposit model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (ModelState.IsValid)
            {
                try
                {
                    //req.TxnNo);
                    //parameters.Add("@TxnId", req.TxnId);
                    //parameters.Add("@CbsRef", req.CbsRef);
                    //parameters.Add("@CbsMsg", req.CbsMsg);
                    var result = await bl.GetBODepositCBS(model);
                    if (result == null)
                        throw new Exception("Request Not Processed. Null Response");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " eKash Post to CBS " + result.RespMessage + " " + model.DbtrAcct + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1 || result.RespStatus == 2)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = result.TxnNo;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " eKash Post to CBS " + result.RespMessage + " " + model.DbtrAcct + "" + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        respMessage.Successfull = false;
                        respMessage.Data1 = result.TxnNo;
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

        [HttpPost]
        public async Task<IActionResult> MakerTakeAction(string code, int actn, string reason)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            try
            {
                var result = new BODeposit { };
                if (string.IsNullOrEmpty(code))
                    throw new Exception("Transaction Not Found");
                if (actn == 1)
                {
                    result = await bl.GetBODepositmakerout(code, SessionUserData.UserCode);
                    if (result == null)
                        throw new Exception("Request Not Processed. Null Response");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = code;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " eKash Take Action " + result.RespMessage + " " + code, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        respMessage.Successfull = false;
                        respMessage.Data1 = code;
                        throw new Exception(result.RespMessage);
                    }
                }
                else if (actn == 2)
                {
                    result = await bl.GetBODepositPurge(code, reason, SessionUserData.UserCode);
                    if (result == null)
                        throw new Exception("Request Not Processed. Null Response");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = code;
                    }
                    else
                    {
                        //Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        //respMessage.Message = result.RespMessage;
                        respMessage.Data1 = code;
                        throw new Exception(result.RespMessage);
                    }
                }
                else
                {
                    respMessage.Successfull = false;
                    result.RespMessage = "No Action Selected";
                    respMessage.Message = result.RespMessage;
                    //Danger(respMessage.Message);
                    respMessage.Data1 = code;
                    throw new Exception(result.RespMessage);
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                respMessage.Message = "Request failed due to an error!";
                Danger("Request failed due to an error!");
            }
            return Json(respMessage);

        }

        [HttpGet]
        public async Task<IActionResult> ekashoutAuthtxns()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " eKash Out Authorization List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> ekashoutAuthtxnList(BODeposit txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetBODepositApprovals(txn);
                return PartialView("_ekashoutAuthtxns", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_ekashoutAuthtxns", new List<BODeposit>());
        }

        [HttpGet]
        public async Task<IActionResult> PayAuth(string txnno)
        {
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    throw new Exception("No Transaction Number Provided");
                var model = await bl.GetBODepositByTxnNo(txnno, SessionUserData.UserCode);
                if (model == null)
                    throw new Exception("Request Not Processed");
                if (model.RespStatus > 0)
                    throw new Exception(model.RespMessage);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " eKash Out PayAuth " + model.TxnNo, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("ekashoutAuthtxns");
        }



        [HttpGet]
        public async Task<IActionResult> ekashtxnauthlst(BODeposit txn, string data1 = "")
        {
            var model = new List<BODeposit>();
            try
            {
                if (string.IsNullOrEmpty(data1))
                {
                    if (txn.DateFrom == DateTime.MinValue)
                        txn.DateFrom = DateTime.Now;

                    if (txn.DateTo == DateTime.MinValue)
                        txn.DateTo = DateTime.Now;
                }
                else
                {
                    txn = JsonConvert.DeserializeObject<BODeposit>(data1);
                }
                txn.CreatedBy = SessionUserData.UserCode;
                var trans = await bl.GetBODepositApprovals(txn);
                model = trans.ToList();
                ViewData["bodepositappr"] = model;
                return PartialView("_txnauthlst", txn);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
                ViewData["bodepositappr"] = model;
            }
            return PartialView("_txnauthlst", txn);
        }

        [HttpGet]
        public async Task<IActionResult> ekashouttxnhist()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " ekashouttxnhist List ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> ekashouttxnhistList(BODeposit txn, string data1 = "")
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;
                txn.CreatedBy = SessionUserData.UserCode;
                return PartialView("_ekashouttxnhist", await bl.GetBODepositHistory(txn));
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_ekashouttxnhist", new List<BODeposit>());
        }

        [HttpGet]
        public async Task<IActionResult> PayHist(string txnno = "")
        {
            var model = new BODeposit();
            try
            {
                if (string.IsNullOrEmpty(txnno))
                    throw new Exception("No Transaction Number Provided");
                model = await bl.GetBODepositByTxnNo(txnno, SessionUserData.UserCode);
                if (model == null)
                    throw new Exception("Request Not Processed");
                if (model.RespStatus > 0)
                    throw new Exception(model.RespMessage);
                return PartialView("_PayHist", model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_PayHist", model);
        }
        [HttpPost]
        public async Task<IActionResult> PayTakeAction(string code, int actn, string reason)
        {
            ReqResult reqResult = new ReqResult { Success = false };
            try
            {
                var result = await bl.MakeBODepositActionAsync(code, actn, reason, SessionUserData.UserCode);
                if (result.RespStatus == 0)
                {
                    Success(result.RespMessage);
                    await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Approved + " Payment Approval -Txn No " + code + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    reqResult.Success = true;
                }
                else if (result.RespStatus == 1)
                {
                    Danger(result.RespMessage);
                    await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Payment Approval -Txn No " + code + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    reqResult.Success = false;
                }
                else
                    throw new Exception(result.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return Json(reqResult);
        }


        #endregion

        #region Common

        private async Task LoadCurrency()
        {
            var list = (await bl.GetItemListAsync(ListItemType.Ccy)).Select(x => new SelectListItem
            {
                Text = x.Text,
                Value = x.Value,
            }).ToList();
            ViewData["ccys"] = list;
        }
        #endregion
    }
}
