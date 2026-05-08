using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    public class SecurityController : BaseController
    {
        private Bl bl;
        private string logFile;

        public SecurityController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        #region Groups
        [HttpGet]
        public async Task<IActionResult> Groups(string query = "")
        {
            var data = new List<Profile>();
            try
            {
                data = (List<Profile>)await bl.GetProfilesAsync(query);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " User Groups/Profile List: ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
                data.Add(new Profile { RespStatus = 3, RespMessage = ex.Message });
            }
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetGroups()
        {
            var data = new ViewUserGroupsModel { };
            try
            {
                var txns = await bl.GetProfilesAsync("");
                data = new ViewUserGroupsModel
                {
                    Txns = txns.ToList()
                };
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Security.Groups", ex);
                Danger("Request failed due to an error!");
            }
            return Json(data);
        }

        [HttpGet]
        public IActionResult Group()
        {
            return PartialView("_Group", new Profile());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Group(Profile model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    model.CreatedBy = SessionUserData.UserCode;
                    var result = await bl.CreateProfilesAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " Profile " + model.ProfileName + " " + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Profile " + model.ProfileName + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                        throw new Exception(result.RespMessage);
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    respMessage.Message = "Request failed due to an error!";
                    respMessage.Successfull = false;
                    respMessage.Data1 = model.ProfileCode.ToString();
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
        public async Task<IActionResult> groupamend(int code = 0)
        {
            var model = new Profile();
            try
            {
                model = await bl.GetProfileAsync(code);
                if (model == null)
                    throw new Exception("No Record Found");
                if (model.RespStatus > 0)
                    throw new Exception(model.RespMessage);
                return PartialView("_groupamend", model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("ManageGroup", new { code = code.ToGuid() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> groupamend(Profile model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    model.CreatedBy = SessionUserData.UserCode;
                    var result = await bl.ModifyProfileAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Profile Amend " + model.ProfileCode.ToString() + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1)
                    {

                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Profile Amend " + model.ProfileCode.ToString() + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                        throw new Exception(result.RespMessage);
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    respMessage.Message = "Request failed due to an error!";
                    respMessage.Successfull = false;
                    respMessage.Data1 = model.ProfileCode.ToString();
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
        public async Task<IActionResult> ManageGroup(string code) //int code
        {
            try
            {
                var model = await bl.GetProfileAsync(code.GuidToInt());
                if (model == null)
                {
                    Danger("No Record Found");
                    return RedirectToAction("Groups");
                }
                if (model.RespStatus > 0)
                    throw new Exception(model.RespMessage);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Profile  " + model.ProfileCode.ToString() + "" + model.ProfileName, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Security.ManageGroup", ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("Groups");
        }
        [HttpGet]
        public async Task<IActionResult> GetProfileAccessList(int code)
        {
            try
            {
                var data = await bl.GetProfileAccessListAsync(code);
                return PartialView("_ProfileAccess", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Security.GetProfileAccessList", ex);
            }
            return PartialView("_ProfileAccess", new List<ProfileAccess>());
        }

        [HttpGet]
        public async Task<IActionResult> accessauth(int pcode, int pacode)
        {
            var model = new ProfileAccess();
            try
            {
                model = await bl.GetProfileAccessViewAsync(pacode);
                if (model == null)
                    throw new Exception("No Record Found");
                if (model.RespStatus > 0)
                    throw new Exception(model.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_accessauth", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> accessauth(ProfileAccess model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            if (ModelState.IsValid)
            {
                try
                {
                    model.CreatedBy = SessionUserData.UserCode;
                    var result = await bl.ProfileCreateAccessAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " Profile Access  " + model.ProfileCode.ToString() + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Profile Access  " + model.ProfileCode.ToString() + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                        throw new Exception(result.RespMessage);
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    respMessage.Message = "Request failed due to an error!";
                    respMessage.Data1 = model.ProfileCode.ToString();
                    respMessage.Successfull = false;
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
        public async Task<IActionResult> ProfileAction(int code, int actn)
        {
            try
            {
                var dbRequest = await bl.MakeProfileActionAsync(code, actn, SessionUserData.UserCode);
                if (dbRequest.RespStatus == 0)
                {
                    Success(dbRequest.RespMessage);
                }
                else
                {
                    if (dbRequest.RespStatus == 1)
                    {
                        Danger(dbRequest.RespMessage);
                    }
                    else
                    {
                        Danger("Request failed due to a database error!");
                        Log.Error(logFile, "Security.ProfileAction", dbRequest.RespMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                Danger("Request failed due to an error!");
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
            }

            return Json("ok");
        }
        #endregion

        #region Users
        [HttpGet]
        public async Task<IActionResult> AllUsers()
        {
            var model = new List<SysUserModel>();
            try
            {
                var users = await bl.GetUsersAllAsync();
                model = users.ToList();
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Users  ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Security.AllUsers", ex);
                Danger("Request failed due to an error!");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Users(int code, string query = "")
        {
            //var data = new List<SysUserModel>();
            try
            {
                var data = await bl.GetUsersAsync(code, query);
                return PartialView("_Users", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Security.Users", ex);
            }
            return PartialView("_Users", new List<SysUserModel>());
        }

        [HttpGet]
        public IActionResult AddUser(int code, string pName)
        {
            var model = new User { ProfileCode = code, ProfileName = pName, UserName = "", UserCode = 0 };
            return PartialView("_AddUser", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser(User model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.CreateUserAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Created + " User   " + model.UserName + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " User   " + model.UserName + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                        throw new Exception(result.RespMessage);
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    respMessage.Message = "Request failed due to an error!";
                    respMessage.Data1 = model.ProfileCode.ToString();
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
        public async Task<IActionResult> amendUser(int code, int pcode)
        {
            var model = new User();
            try
            {
                model = await bl.GetUser(code);
                if (model == null)
                    throw new Exception("User Not Found");
                else if (model.RespStatus == 0)
                {
                    await LoadProfiles(pcode);
                    model.Pwd = "00000000";
                    return PartialView("_amendUser", model);
                }
                else
                    throw new Exception(model.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("ManageUser", new { code = code.ToGuid(), pcode = pcode.ToGuid() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> amendUser(User model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "" };
            model.CreatedBy = SessionUserData.UserCode;
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.ModifyUserAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Modified + " Amend  User   " + model.UserName + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        respMessage.Data1 = model.ProfileCode.ToString();
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ERROR + " Amend User   " + model.UserName + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else
                    {
                        await LoadProfiles(model.ProfileCode);
                        throw new Exception(result.RespMessage);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    respMessage.Message = "Request failed due to an error!";
                    respMessage.Data1 = model.ProfileCode.ToString();
                }
            }
            else
            {

                var message = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                respMessage.Message = message;
                respMessage.Successfull = false;
                respMessage.Data1 = model.ProfileCode.ToString();
            }
            return Json(respMessage);
        }

        [HttpGet]
        public async Task<IActionResult> ManageUser(string code, string pcode)
        {
            try
            {
                var dbRequest = await bl.GetUserAsync(code.GuidToInt());
                if (dbRequest == null)
                {
                    Danger("User does not exists!");
                    return RedirectToAction("ManageGroup", new { code = pcode.ToGuid() });

                }
                else
                {
                    if (dbRequest.RespStatus == 0)
                    {
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Manage User   " + dbRequest.UserName, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        return View(dbRequest);
                    }
                    throw new Exception(dbRequest.RespMessage);
                }
            }
            catch (Exception ex)
            {
                Danger("Request failed due to an error!");
                Log.Error(logFile, "Security.ManageUser", ex);
            }
            return RedirectToAction("ManageGroup", new { code = pcode.ToGuid() });
        }

        [HttpGet]
        public async Task<IActionResult> pwdresetadmin(int code, int pcode)
        {
            var model = new ModifyUserPassModel();
            try
            {
                var result = await bl.GetUserAsync(code);
                if (result == null)
                    throw new Exception("User Details Not Found");
                else if (result.RespStatus == 0)
                {
                    return PartialView("_pwdresetadmin", new ModifyUserPassModel { UserCode = result.UserCode, ProfileCode = result.ProfileCode, FullName = result.FullNames, });
                }
                else
                    throw new Exception(result.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            return RedirectToAction("ManageUser", new { code = code.ToGuid(), pcode = pcode.ToGuid() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> pwdresetadmin(ModifyUserPassModel model)
        {
            var respMessage = new ResultModel { Successfull = false, Message = "", Data1 = model.UserCode.ToString() };
            model.CreatedBy = SessionUserData.UserCode;
            model.RawPwd = model.ConfirmPassword;
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await bl.ModifyAdminUserPasswordAsync(model);
                    if (result == null)
                        throw new Exception("Request Not Processed");
                    if (result.RespStatus == 0)
                    {
                        Success(result.RespMessage);
                        respMessage.Successfull = true;
                        respMessage.Message = result.RespMessage;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ResetPassword + " User   " + model.FullName + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    }
                    else if (result.RespStatus == 1)
                    {
                        Danger(result.RespMessage);
                        respMessage.Successfull = false;
                        respMessage.Message = result.RespMessage;
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ResetPassword + " ERROR User   " + model.FullName + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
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
                respMessage.Successfull = false;
            }
            return Json(respMessage);
        }
        [HttpGet]
        public IActionResult pwdreset()//int code)
        {
            try
            {
                var req = new ChangeUserPassModel { UserCode = SessionUserData.UserCode };
                return View(req);
            }
            catch (Exception ex)
            {
                Danger("Request failed due to an error!");
                Log.Error(logFile, "Security.pwdreset", ex);
            }
            return RedirectToAction("index", "home");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> pwdreset(ChangeUserPassModel model)
        {
            try
            {
                model.RawPwd = model.ConfirmPassword;
                if (ModelState.IsValid)
                {
                    var resp = await bl.ChangeUserPasswordAsync(model);
                    if (resp.RespStatus == 0)
                    {
                        Success(resp.RespMessage);
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ResetPassword + " User Code  " + model.UserCode.ToString() + "" + resp.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        //return RedirectToAction("index", "home");
                        return RedirectToAction("Logout", "Account");
                    }
                    else if (resp.RespStatus == 1)
                    {
                        Danger(resp.RespMessage);
                        await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.ResetPassword + " User Code  " + model.UserCode.ToString() + "" + resp.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                        return View(model);
                    }
                    else
                        throw new Exception(resp.RespMessage);
                }
                else
                    return View(model);
            }
            catch (Exception ex)
            {
                Danger("Request failed due to an error!");
                Log.Error(logFile, "Security.pwdreset", ex);
            }
            return View(model);
            //return RedirectToAction("index", "home");
        }

        #endregion

        #region Security Maker Checker
        [HttpGet]
        public async Task<IActionResult> SecMain()
        {
            var data = new List<SupervisorQueueModel>();
            try
            {
                data = (List<SupervisorQueueModel>)await bl.GetMySupervisorQueueAsync(SessionUserData.UserCode, 1);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Security Approval List ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
            }
            return View(data);
        }
        [HttpGet]
        public async Task<IActionResult> SecManage(string code)
        {
            try
            {
                var data = await bl.GetMCActionDataAsync(code.GuidToInt(), SessionUserData.UserCode);
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Security Unapprove data-Code " + code.GuidToInt() + " " + data.Header.ActionType + "" + data.Header.GroupName, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());

                return View(data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
            }
            return RedirectToAction("SecMain");
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> SecTakeAction(int code, int actn, string reason)
        {
            ReqResult reqResult = new ReqResult { Success = false };
            try
            {
                var result = await bl.MakeMCActionAsync(code, SessionUserData.UserCode, actn, reason);
                if (result.RespStatus == 0)
                {
                    Success(result.RespMessage);
                    await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Approved + " Security Approval -Code " + code, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    reqResult.Success = true;
                }
                else if (result.RespStatus == 1)
                {
                    await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Approved + " ERROR Security Approval -Code " + code + "" + result.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                    Danger(result.RespMessage);
                    reqResult.Success = false;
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

        [HttpPost]
        public async Task<IActionResult> SecRevokeAction(int GroupCode, int ItemCode)
        {
            try
            {
                //ItemCode, GroupCode
                RevokeAction req = new RevokeAction
                {
                    group = GroupCode,
                    ItemCode = ItemCode,
                    Maker = SessionUserData.UserCode
                };
                var resp = await bl.RevokeActionAsync(req);
                if (resp.RespStatus == 0)
                {
                    Success(resp.RespMessage);
                    await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Rejected + " Security Revoke Code " + ItemCode, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                }
                else if (resp.RespStatus == 1)
                {
                    Danger(resp.RespMessage);
                    await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Rejected + " ERROR Security Revoke Code " + ItemCode + " " + resp.RespMessage, 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                }
                else
                    throw new Exception(resp.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Request failed due to an error!");
            }
            string redirectAction = "";
            switch (GroupCode)
            {
                case 10:
                    redirectAction = Url.Action("Groups");
                    break;
                case 11:
                    redirectAction = Url.Action("Groups");
                    break;
                case 12:
                    redirectAction = Url.Action("Groups");
                    break;
            }
            return Json(redirectAction);
        }

        #endregion


        #region Audit
        [HttpGet]
        public async Task<IActionResult> AuditAdmin()
        {
            await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Security Audit List ", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> AuditFilter()
        {
            try
            {
                await LoadUsers();
                var model = new AuditFilterModel
                {
                    DateFrom = DateTime.Now,
                    DateTo = DateTime.Now
                };
                return PartialView("_AuditFilter", model);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Security.AuditAdmin", ex);
                Danger("Request failed due to an error!");
            }
            await LoadUsers();
            return PartialView("_AuditFilter", new AuditFilterModel { DateFrom = DateTime.Now, DateTo = DateTime.Now });
        }
        [HttpGet, HttpPost]
        public async Task<IActionResult> AuditAdmins(AuditFilterModel model)
        {
            try
            {
                if (model == null)
                    model = new AuditFilterModel();
                if (model.DateFrom == DateTime.MinValue)
                    model.DateFrom = DateTime.Now;
                if (model.DateTo == DateTime.MinValue)
                    model.DateTo = DateTime.Now;
                model.ModuleId = 1;
                model.CreatedBy = SessionUserData.UserCode;
                var data = await bl.GetAuditTrailsAsync(model);
                if (data == null)
                    data = new List<ViewAuditTrail>();
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.Viewed + " Admin Module Audit Trail", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                return PartialView("_AuditAdmins", data);
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Security.AuditAdmins", ex);
                Danger("Request failed due to an error!");
            }
            return PartialView("_AuditAdmins", new List<ViewAuditTrail>());
        }

        #endregion


        #region Common
        private async Task LoadAuditReportList(int clntcode = 0, int UCode = 0)
        {
            var list = (await bl.GetReportListAsync(ListReports.ClientList)).Select(x => new SelectListItem
            {
                Text = x.Text,
                Value = x.Value,
                Selected = x.Value == clntcode.ToString()
            }).ToList();

            ViewData["Clients"] = list;
            list = (await bl.GetReportListAsync(ListReports.UserList)).Select(x => new SelectListItem
            {
                Text = x.Text,
                Value = x.Value,
                Selected = x.Value == UCode.ToString()
            }).ToList();
            ViewData["User"] = list;
        }
        [HttpGet]
        public async Task<IActionResult> GetOperators(int code)
        {
            var list3 = new List<SelectListItem>();
            var myBenefAccs = await bl.GetReportListAsync(ListReports.Operators, code);
            list3 = myBenefAccs.Select(x => new SelectListItem
            {
                Text = x.Text,
                Value = x.Value
            }).ToList();

            return Json(list3);
        }

        private async Task LoadProfiles(int group = 0)
        {
            var list = (await bl.GetItemListAsync(ListItemType.Profiles, 0)).Select(x => new SelectListItem
            {
                Text = x.Text,
                Value = x.Value,
                Selected = x.Value == group.ToString()
            }).ToList();
            ViewData["UserGroups"] = list;
        }
        private async Task LoadUsers(int code = 0)
        {
            var list = (await bl.GetItemListAsync(ListItemType.Users, 0)).Select(x => new SelectListItem
            {
                Text = x.Text,
                Value = x.Value,
                Selected = x.Value == code.ToString()
            }).ToList();
            ViewData["Users"] = list;
        }
        #endregion


    }
}