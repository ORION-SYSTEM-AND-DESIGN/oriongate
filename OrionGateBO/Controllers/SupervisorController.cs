using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Enums;
using OrionGate.DBL.Models;
using OrionGateBO.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateBO.Controllers
{
    [Authorize]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class SupervisorController : BaseController
    {
        private Bl bl;
        private string logFile;

        public SupervisorController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        [HttpGet]
        [AuthorizeByMenu(501)]
        public async Task<IActionResult> Main()
        {
            var data = new List<SupervisorQueueModel>();
            try
            {
                data = (List<SupervisorQueueModel>)await bl.GetMySupervisorQueueAsync(SessionUserData.UserCode, 0);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Supervisor Approval List", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return View(data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Manage(string code)
        {
            var data = new MCActionDataModel();
            try
            {
                data = await bl.GetMCActionDataAsync(code.GuidToInt(), SessionUserData.UserCode);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Supervisor Manage Code " + code.GuidToInt() + " " + data.Header.ActionType + "" + data.Header.GroupName, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());

            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> TakeAction(int code, int actn, string reason)
        {
            ReqResult reqResult = new ReqResult { Success = false };
            try
            {
                var result = await bl.MakeMCActionAsync(code, SessionUserData.UserCode, actn, reason);
                if (result.RespStatus == 0)
                {
                    Success(result.RespMessage);
                    await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Supervisor Approve Code " + code + " Action " + actn, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());

                    reqResult.Success = true;
                }
                else
                    throw new Exception(result.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);

                Danger("Action failed due to an error!");
            }
            return Json(reqResult);
        }

    }
}