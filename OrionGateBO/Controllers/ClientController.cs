using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OrionGate.DBL;
using OrionGate.DBL.Entities;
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
    public class ClientController : BaseController
    {
        private Bl bl;
        private string logFile;
        public ClientController(IOptions<AppConfig> appSett)
        {
            bl = new Bl(appSett);
            logFile = appSett.Value.LogFile;
        }

        [HttpGet]
        public async Task<IActionResult> Main()
        {
            try
            {
                var clients = await bl.GetClientAppsAsync();
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Client Application List ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return View(clients);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return View(new List<ClientApps>());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return PartialView("_createclient", new Client());
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Create(Client model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.ClientCreateAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " Client Create: " + model.ClientName + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        Success(result.RespMessage);
                    }
                    else if (result.RespStatus == 1)
                    {
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Client Create: " + model.ClientName + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), result.RespMessage);
                        Danger(result.RespMessage);
                    }
                    else
                        throw new Exception(result.RespMessage);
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
        public async Task<IActionResult> clientamend(int code)
        {
            try
            {
                var data = await bl.GetClientAsync(code);
                if (data == null)
                    throw new Exception("Null Response");
                if (data.RespStatus > 0)
                    throw new Exception(data.RespMessage);
                return PartialView("_clientamend", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
            }
            return RedirectToAction("Manage", new { code = code.ToGuid(), appcode = 0 });
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> clientamend(Client model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    model.CreatedBy = SessionUserData.UserCode;
                    var result = await bl.ClientEditAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Client Amend: " + model.ClientName + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        Success(result.RespMessage);
                    }
                    else if (result.RespStatus == 1)
                    {
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Client Amend: " + model.ClientName + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        Danger(result.RespMessage);
                    }
                    else
                        throw new Exception(result.RespMessage);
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
        public IActionResult clientcbsadd(int code, int appcode)
        {
            try
            {
                return PartialView("_clientcbsadd", new ClientCBSSett { ClientCode = code, AppCode = appcode, CBSSettCode = 0 });
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("Manage", new { code = code.ToGuid(), appcode = appcode.ToGuid() });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> clientcbsadd(ClientCBSSett model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (ModelState.IsValid)
            {
                try
                {
                    var result = model.CBSSettCode == 0 ? await bl.ClientCBSSettCreate(model) : await bl.ClientCBSSettEdit(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " Client CBS Add: " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        Success(result.RespMessage);
                    }
                    else if (result.RespStatus == 1)
                    {
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Client CBS Add: " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        Danger(result.RespMessage);
                    }
                    else
                        throw new Exception(result.RespMessage);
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
        public async Task<IActionResult> Manage(string code, string appcode)
        {
            try
            {
                var client = await bl.GetClientAppAsync(code.GuidToInt(), appcode.GuidToInt());
                if (client.RespStatus > 0)
                    throw new Exception(client.RespMessage);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Client App: " + client.ClientCode.ToString() + " " + client.ClientName, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return View(client);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("main");
        }

        [HttpGet]
        public async Task<IActionResult> ChangeStat(string code, int stat)
        {
            try
            {
                var result = await bl.ChangeClientStatAsync(code.GuidToInt(), stat, SessionUserData.UserCode);
                if (result.RespStatus == 0)
                {
                    Success(result.RespMessage);
                }
                else
                    throw new Exception(result.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return Json("ok");
        }

        [HttpGet]
        public async Task<IActionResult> Apps(int code, int appcode)
        {
            try
            {
                var apps = await bl.GetAppsAsync(code, appcode);
                if (apps == null)
                    throw new Exception("Null Response from the database");

                return PartialView("_Apps", apps);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_Apps", new ClientApp());
        }

        [HttpGet]
        public async Task<IActionResult> ManageApp(int code)
        {
            try
            {
                var app = await bl.GetClientAppAsync(code);
                if (app == null)
                    throw new Exception("Null Response from the Database");
                if (app.RespStatus > 0)
                    throw new Exception(app.RespMessage);
                return View(app);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("Main");
        }

        [HttpGet]
        public async Task<IActionResult> ChangeAppStat(int code, int stat)
        {
            try
            {
                var result = await bl.ChangeAppStatAsync(code, stat);
                if (result.RespStatus == 0)
                {
                    Success("App status changed successfully.");
                }
                else
                    throw new Exception(result.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }

            return Json("ok");
        }

        [HttpGet]
        public async Task<IActionResult> ResetApp(int code)
        {
            var reqResult = new ReqResult { Success = false, Message = "Request failed!" };
            try
            {
                var result = await bl.ResetClientAppAsync(code);
                if (result.RespStatus == 0)
                {
                    reqResult.Success = true;
                    reqResult.Message = "App key has been reset.";
                    reqResult.Data = result.Data1;
                }
                else
                    throw new Exception(result.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
                reqResult.Message = "Request failed due to an error!";
            }

            return PartialView("_KeyResult", reqResult);
        }
        [HttpGet]
        public async Task<IActionResult> CbsSetts(int appcode)
        {
            try
            {
                //var data = await bl.GetClientCBSSetts(appcode, SessionUserData.UserCode);
                //if (data == null)
                //    throw new Exception("Null Response from the database");

                return PartialView("_cbssett", new List<ClientCBSSett>());
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_cbssett", new List<ClientCBSSett>());
        }



        [HttpGet]
        public async Task<IActionResult> managecbssett(int code, int appcode, int settcode)
        {
            try
            {
                if (settcode == 0)
                    throw new Exception("CBS Setting Code not provided");
                var data = await bl.GetClientCBSSett(code, appcode, settcode);
                if (data == null)
                    throw new Exception("Null Response from the database");
                if (data.RespStatus > 0)
                    throw new Exception(data.RespMessage);
                return View(data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("Manage", new { code = code, appcode = appcode });
        }

        [HttpGet]
        public async Task<IActionResult> clientcbsamend(int settcode)
        {
            try
            {
                if (settcode == 0)
                    throw new Exception("CBS Setting Code not provided");
                var data = await bl.GetClientCBSSettByCode(settcode);
                if (data == null)
                    throw new Exception("Null Response from the database");
                if (data.RespStatus > 0)
                    throw new Exception(data.RespMessage);

                return PartialView("_clientcbsamend", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_clientcbsadd", new ClientCBSSett { ClientCode = 0, AppCode = 0, CBSSettCode = settcode });
        }


    }
}
