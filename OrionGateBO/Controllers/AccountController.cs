using Microsoft.AspNetCore.Authentication;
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
using System.Security.Claims;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGateBO.Controllers
{
    [Authorize]
    public class AccountController : BaseController
    {
        private Bl bl;
        private string logFile;
        public AccountController(IOptions<AppConfig> dbConn)
        {
            bl = new Bl(dbConn);
            logFile = dbConn.Value.LogFile;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl = null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                try
                {

                    var userModel = await bl.UserLoginAsync(model.Username, model.Password);
                    if (userModel.RespStatus == 0)
                    {
                        if (userModel.ChangePass)
                        {
                            Warning("You need to change your password!");
                            return RedirectToAction("ChangePass", new { userCode = userModel.UserCode, returnUrl = returnUrl });
                        }
                        else
                        {
                            SetUserLoggedIn(userModel, false);
                            return RedirectToLocal(returnUrl);
                        }
                    }
                    else
                    {
                        if (userModel.RespStatus == 1)
                        {
                            Danger(userModel.RespMessage);
                        }
                        else
                        {
                            Log.Error(logFile, "Account.Login", userModel.RespMessage);
                            Danger("Login failed due to a database error!");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                    Danger("Login failed due to an error!");
                }
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ChangePass(int userCode, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ChangeUserPassModel passModel = new ChangeUserPassModel { UserCode = userCode };
            return View(passModel);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePass(ChangeUserPassModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            try
            {
                model.RawPwd = model.ConfirmPassword;
                if (ModelState.IsValid)
                {
                    var userModel = await bl.ChangeUserPasswordAsync(model);
                    if (userModel.RespStatus == 0)
                    {
                        Success("Password changed successfully.");
                        return RedirectToAction("Login", new { returnUrl = returnUrl });
                    }
                    else if (userModel.RespStatus == 1)
                    {
                        Danger(userModel.RespMessage);
                        return View(model);
                    }
                    else
                        throw new Exception(userModel.RespMessage);
                }
                else
                {
                    Danger("Data model is NOT valid!");
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, this.ControllerContext.RouteData.Values["controller"].ToString() + "." + this.ControllerContext.RouteData.Values["action"].ToString(), ex);
                Danger("Login failed due to an error!");
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPass(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPass(ForgotPassModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                try
                {
                    //var result = await bl.ForgotUserPasswordAsync(model);
                    //if (result.RespStatus == 0)
                    //{
                    //    Success(result.RespMessage);
                    //    await bl.CreateAuditActionAsync(GetUserBrowser(), "Forgotten " + AuditStat.ResetPassword + " Successfully", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), result.Code, GetIPAddress(), GetIPLocation());
                    //    return RedirectToAction("Login", new { returnUrl = returnUrl });
                    //}
                    //else
                    //{
                    //    if (result.RespStatus == 1)
                    //    {
                    //        Danger(result.RespMessage);
                    //    }
                    //    else
                    //        throw new Exception(result.RespMessage);
                    //}
                }
                catch (Exception ex)
                {
                    Log.Error(logFile, "Account.ForgotPass", ex);
                    Danger("Request failed due to an error!");
                }
            }
            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await bl.CreateAuditActionAsync(GetUserBrowser(), AuditStat.LoggedOut + " Successfully", 1, this.ControllerContext.RouteData.Values["controller"].ToString(), SessionUserData.UserCode, GetIPAddress(), GetIPLocation());
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction(nameof(AccountController.Login), "Account");
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Account.Logout", ex);
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction(nameof(AccountController.Login), "Account");
            }
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private async void SetUserLoggedIn(UserModel user, bool rememberMe = false)
        {
            try
            {
                user.LoginTime = DateTime.Now.ToString("HH:mm:ss");
                string userData = JsonConvert.SerializeObject(user);
                List<Claim> claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserCode.ToString(),"NameIdentifier"),
                    new Claim(ClaimTypes.Name, user.FullNames,"Name"),
                    new Claim(ClaimTypes.Role, "User"),
                    new Claim("userData", userData),
                };

                ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "ApplicationCookie");

                ClaimsPrincipal principal = new ClaimsPrincipal(new ClaimsIdentity[] { claimsIdentity });
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
                new AuthenticationProperties
                {
                    IsPersistent = rememberMe,
                    ExpiresUtc = new DateTimeOffset?(DateTime.UtcNow.AddMinutes(30))
                });
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "Account.SetUserLoggedIn", ex);
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "" });
            }
        }
    }
}