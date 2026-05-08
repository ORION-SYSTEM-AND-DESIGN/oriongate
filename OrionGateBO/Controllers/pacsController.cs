using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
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
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class pacsController : BaseController
    {
        private Bl bl;
        private string logFile;

        public pacsController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        #region Outward payments

        [HttpGet]
        public async Task<IActionResult> OutwardPayments()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + "Outward Payment List  ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        [HttpGet]
        public IActionResult OutTxnfilters()
        {
            return PartialView("_OutTxnFilters", new OutTxnFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> OutTxnsList(OutTxnFilterModel txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;

                txn.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetOutwardPayments(txn);
                return PartialView("_OutTxnsList", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_OutTxnsList", new List<OutwardPaymentModel>());
        }

        [HttpGet]
        public async Task<IActionResult> OutTxnView(string txnno)
        {
            try
            {
                var model = await bl.GetOutwardPaymentView(txnno, SessionUserData.UserCode);
                return PartialView("_OutTxnView", model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_OutTxnView", new OutwardPaymentModel());
        }

        [HttpGet]
        public async Task<FileResult> OutDownload(string txnno, int type = 1)
        {
            try
            {
                var model = await bl.GetOutwardPaymentView(txnno, SessionUserData.UserCode);
                if (model == null) return null;

                byte[] fileBytes;
                string filename = "No_Name";
                if (type == 1)
                {
                    if (model.ReqData == "" || model.ReqData == null) return null;
                    fileBytes = System.Text.Encoding.ASCII.GetBytes(model.ReqData);
                    filename = txnno + "_Req_Rswitch.XML";
                }
                else if (type == 2)
                {
                    if (model.RespData == "" || model.RespData == null) return null;
                    fileBytes = System.Text.Encoding.ASCII.GetBytes(model.RespData);
                    filename = txnno + "_Resp_Rswitch_Async.XML";
                }
                else if (type == 3)
                {
                    if (model.CBContentMsg == "" || model.CBContentMsg == null) return null;
                    fileBytes = System.Text.Encoding.ASCII.GetBytes(model.CBContentMsg);
                    filename = txnno + "_Resp_Rswitch.XML";
                }
                else if (type == 4)
                {
                    if (model.CBReqMsg == "" || model.CBReqMsg == null) return null;
                    fileBytes = System.Text.Encoding.ASCII.GetBytes(model.CBReqMsg);
                    filename = txnno + "_Req_CBS.JSON";
                }
                else if (type == 5)
                {
                    if (model.CBRespMsg == "" || model.CBRespMsg == null) return null;
                    fileBytes = System.Text.Encoding.ASCII.GetBytes(model.CBRespMsg);
                    filename = txnno + "_Resp_CBS.JSON";
                }
                else
                {
                    return null;
                };
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return null;
        }

        #endregion

        #region Inward Payments

        [HttpGet]
        public async Task<IActionResult> InTxnView(string data1 = "")
        {
            var model = new TransferView();
            try
            {
                if (string.IsNullOrEmpty(data1))
                    return RedirectToAction("InwardPayments", new { data1 = data1 });
                var req = JsonConvert.DeserializeObject<InwardPaymentModel>(data1);
                if (string.IsNullOrEmpty(req.TxnNo))
                    return RedirectToAction("InwardPayments", new { data1 = data1 });
                model = await bl.GetInwardPaymentView(req.TxnNo, SessionUserData.UserCode);

                //return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            model.Data1 = data1;
            return View(model);

        }

        [HttpGet]
        public async Task<FileResult> TransferDownload(string txnno, int type = 1)
        {
            try
            {
                //type 1=>To Rswitch 2=>From Rswitch
                var model = await bl.GetInwardPaymentView(txnno, SessionUserData.UserCode);
                if (model == null) return null;

                byte[] fileBytes;
                string filename = "No_Name";
                if (type == 1)
                {
                    if (model.JsonData == "" || model.JsonData == null) return null;
                    fileBytes = System.Text.Encoding.ASCII.GetBytes(model.JsonData);
                    filename = txnno + "_Req.json";
                }
                else
                {
                    if (model.CBSRespData == "" || model.CBSRespData == null) return null;
                    fileBytes = System.Text.Encoding.ASCII.GetBytes(model.CBSRespData);
                    filename = txnno + "_Resp.json";
                };
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return null;
        }

        #endregion
    }
}
