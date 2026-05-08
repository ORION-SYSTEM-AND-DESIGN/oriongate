using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateBO.Controllers
{
    [Authorize]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public class SettingController : BaseController
    {
        private Bl bl;
        private string logFile;

        public SettingController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }
        #region API Settings
        [HttpGet]
        public async Task<IActionResult> apisettings()
        {
            var data = new List<APISettingData>();
            try
            {
                data = (List<APISettingData>)await bl.GetAPISettings();
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> apisettingmodify(int id = 0)
        {
            var model = new APISetting();
            try
            {
                model = await bl.GetAPISetting(id);
                if (model == null)
                {
                    Warning("Record Not Found");
                }
                else if (model.RespStatus == 0)
                {
                    return View(model);
                }
                else
                    throw new Exception(model.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("apisettings");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> apisettingmodify(APISetting model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    model.CreatedBy = SessionUserData.UserCode;
                    var resp = await bl.APISettingModifyAsync(model);
                    if (resp.RespStatus == 0)
                    {
                        Success(resp.RespMessage);
                        return RedirectToAction("apisettings");
                    }
                    else
                        throw new Exception(resp.RespMessage);
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    Danger("Request failed due to an error!");
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> apisettingmanage(int id = 0)
        {
            var model = new APISettingData();
            try
            {
                model = await bl.GetAPISettingdata(id);
                if (model == null)
                {
                    Warning("Record Not Found");
                    return RedirectToAction("apisettings");
                }
                else if (model.Id > 0)
                {
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("apisettings");
        }

        #endregion
    }
}
