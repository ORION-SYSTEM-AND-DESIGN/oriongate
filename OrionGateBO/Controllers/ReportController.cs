using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Enums;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;
namespace OrionGateBO.Controllers
{
    public class ReportController : BaseController
    {
        private Bl bl;
        private string logFile;

        public ReportController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }
        [HttpGet]
        public async Task<IActionResult> MonitoringSummaryrpt()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Monitoring Summary Report ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }

        [HttpGet]
        public IActionResult Rptfilters()
        {
            return PartialView("_RptFilters", new OutTxnFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }
        [HttpPost]
        public async Task<IActionResult> MonitoringSummaryList(OutTxnFilterModel txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;

                txn.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetMonitoringSummaryAsync(txn);
                return PartialView("_MonitoringSummaryrpt", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_MonitoringSummaryrpt", new List<MonitorsummaryListModel>());
        }

        [HttpGet]
        public async Task<IActionResult> KPISummaryrpt()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " KPI Summary Report ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> KPISummaryList(OutTxnFilterModel txn)
        {
            try
            {
                if (txn.DateFrom == DateTime.MinValue)
                    txn.DateFrom = DateTime.Now;
                if (txn.DateTo == DateTime.MinValue)
                    txn.DateTo = DateTime.Now;

                txn.CreatedBy = SessionUserData.UserCode;
                return PartialView("_KPISummary", await bl.GetKPISummaryDataAsync(txn));
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_KPISummary", new GenericModel());
        }

        [HttpGet]
        public async Task<IActionResult> ReportList(int code = 0)
        {
            try
            {
                var model = new RptFilterModel
                {
                    DateFrom = DateTime.Now,
                    DateTo = DateTime.Now,
                    Code = code,
                    CreatedBy = SessionUserData.UserCode,
                };
                await LoadAddReportList(code);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Report List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            await LoadAddReportList(code);
            return View(new RptFilterModel());
        }

        [HttpPost]
        public async Task<IActionResult> ReportList(RptFilterModel model)
        {
            try
            {
                if (model == null)
                    model = new RptFilterModel();
                model.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetReportDataAsync(model);
                if (data == null)
                    data = new List<GenericVModel>();
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Report List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return PartialView("_ReportList", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_ReportList", new List<GenericVModel>());
        }
        private async Task LoadAddReportList(int Code = 0)
        {
            var list = (await bl.GetReportListAsync(ListReports.AdminReports)).Select(x => new SelectListItem
            {
                Text = x.Text,
                Value = x.Value,
                Selected = x.Value == Code.ToString()
            }).ToList();

            ViewData["ReportCode"] = list;

        }


    }
}