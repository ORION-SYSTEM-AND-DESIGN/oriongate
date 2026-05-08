using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using UAParser;

namespace OrionGateBO.Controllers
{
    public class BaseController : Controller
    {
        public UserDataModel SessionUserData
        {
            get
            {
                {
                    UserDataModel userDataSerializeModel = null;
                    if (base.User is ClaimsPrincipal)
                    {
                        string claim = BaseController.GetClaim((base.User as ClaimsPrincipal).Claims.ToList<Claim>(), "userData");
                        if (!string.IsNullOrEmpty(claim))
                        {
                            userDataSerializeModel = JsonConvert.DeserializeObject<UserDataModel>(claim);
                        }
                    }

                    base.ViewData["UserData"] = (userDataSerializeModel ?? new UserDataModel());
                    if (userDataSerializeModel == null)
                    {
                        //string url = base.Url.Action("Login", "Account");
                        //requestContext.HttpContext.Response.Redirect(url);
                    }

                    return userDataSerializeModel;
                }
            }
        }

        public static string GetClaim(List<Claim> claims, string key)
        {
            Claim claim = claims.FirstOrDefault((Claim c) => c.Type == key);
            if (claim == null)
            {
                return null;
            }
            return claim.Value;
        }

        public void Success(string message, bool dismissable = true)
        {
            AddAlert(AlertStyles.Success, message, dismissable, "mdi mdi-check");
        }

        public void Information(string message, bool dismissable = true)
        {
            AddAlert(AlertStyles.Information, message, dismissable, "mdi mdi-information-outline");
        }

        public void Warning(string message, bool dismissable = true)
        {
            AddAlert(AlertStyles.Warning, message, dismissable, "mdi mdi-exclamation");
        }

        public void Danger(string message, bool dismissable = true)
        {
            AddAlert(AlertStyles.Danger, message, dismissable, "mdi mdi-close-circle-outline");
        }

        private void AddAlert(string alertStyle, string message, bool dismissable, string iconClass)
        {

            var alerts = new List<AlertAdmin>();

            string jsonData = TempData.ContainsKey(AlertAdmin.TempDataKey) ? (string)TempData[AlertAdmin.TempDataKey] : "";
            if (!string.IsNullOrEmpty(jsonData))
                alerts = JsonConvert.DeserializeObject<List<AlertAdmin>>(jsonData);

            alerts.Add(new AlertAdmin
            {
                AlertStyle = alertStyle,
                Message = message,
                Dismissable = dismissable,
                IconClass = iconClass
            });
            //Util.LogError("ALERT " + alertStyle.ToUpper(), new Exception(JsonConvert.SerializeObject(alerts)));

            TempData[AlertAdmin.TempDataKey] = JsonConvert.SerializeObject(alerts);
        }
        #region Audit Trail
        public string GetUserBrowser()
        {
            try
            {
                var userAgent = Request.Headers["User-Agent"];
                //UserAgent.UserAgent ua = new UserAgent.UserAgent(userAgent);
                string uaString = Convert.ToString(userAgent[0]);
                var uaParser = Parser.GetDefault();
                ClientInfo c = uaParser.Parse(uaString);
                string browserdata = c.ToString();
                return browserdata;
            }
            catch
            {

            }
            return "";
        }

        public string GetIPAddress()
        {
            string IP4Address = string.Empty;
            try
            {
                var remoteIpAddress = HttpContext.Connection.RemoteIpAddress;
                IP4Address = remoteIpAddress.ToString();
            }
            catch
            {
                IP4Address = "172.168.0.0";
            }
            return IP4Address;
        }

        public string GetIPLocation()
        {
            string _location = String.Empty;

            return _location;
        }
        #endregion

        public string[] GetModelErrors()
        {
            List<string> errors = new List<string>();
            foreach (var modelState in ViewData.ModelState.Values)
            {
                foreach (ModelError error in modelState.Errors)
                    errors.Add(error.ErrorMessage);
            }

            return errors.ToArray();
        }
    }
}