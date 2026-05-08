using Bmat.Tools;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Enums;
using OrionGate.DBL.Gateways;
using OrionGate.DBL.Models;
using OrionGate.DBL.Repositories;
using OrionGate.DBL.UOW;
using OrionGate.ISO20022.Messages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using static OrionGate.DBL.Gateways.NCBAGateway;
using static OrionGate.DBL.Gateways.OrionGateGateway;
using static OrionGate.DBL.Gateways.UsaccoGateway;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL
{
    public class Bl
    {
        public string LogFile { get; set; }
        public string WorkingDir { get; set; }
        private UnitOfWork db;
        private int _dbType;

        public Bl(string connString, string logfilename)
        {
            db = new UnitOfWork(connString, 0, logfilename);
            LogFile = logfilename;
            _dbType = 0;
        }

        public Bl(IOptions<AppConfig> appConfig)
        {
            db = new UnitOfWork(appConfig.Value.ConnectionString, appConfig.Value.DatabaseType, appConfig.Value.LogFile);
            LogFile = appConfig.Value.LogFile;
            _dbType = appConfig.Value.DatabaseType;
        }

        #region User  
        public async Task<IEnumerable<SysUserModel>> GetUsersAllAsync()
        {
            var user = await db.SecurityRepository.GetUsersAllAsync();
            return user;
        }

        public async Task<UserModel> UserLoginAsync(string userName, string password)
        {
            UserModel resp = new UserModel { };
            string sessionToken = Guid.NewGuid().ToString("N");
            //------ Get User
            var user = await db.SecurityRepository.VerifyAsync(userName);
            if (user == null)
            {
                resp.RespStatus = 1;
                resp.RespMessage = "Invalid Username and/or Password!";
                return resp;
            }
            //----- Check user status
            if (user.RespStatus == 0)
            {
                //----- Validate User Password
                BTSecurity sec = new BTSecurity();
                if (sec.ValidatePassword(password, user.Data2, user.Data3))
                {
                    var respData = await db.SecurityRepository.UserLoginAsync(Convert.ToInt32(user.Data1), 0);
                    db.Reset();
                    if (respData == null)
                    {
                        resp.RespStatus = 1;
                        resp.RespMessage = "Technical Error- Login Aborted";
                        return resp;
                    }
                    var CheckSuccessData = respData.Where(x => x.ItemType == 1).FirstOrDefault();
                    if (int.Parse(CheckSuccessData.Data2) == 0)
                    {
                        var CheckUserData = respData.Where(x => x.ItemType == 2).FirstOrDefault();
                        if (int.Parse(CheckUserData.Data2) < 1)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "Technical Error- Loading User Details";
                            return resp;
                        }
                        else
                        {
                            resp = new UserModel();
                            resp.FullNames = CheckUserData.Data3.Trim();
                            resp.ChangePass = CheckUserData.Data5.Trim() == "1" ? true : false;
                            resp.UserCode = int.Parse(CheckUserData.Data2.Trim());
                            resp.UserGroup = int.Parse(CheckUserData.Data6.Trim());
                            resp.GroupRole = int.Parse(CheckUserData.Data6.Trim());
                            resp.Extra1 = "";
                            resp.SessionID = sessionToken;
                            resp.ClientCode = CheckUserData.Data7;
                            resp.ClientName = CheckUserData.Data8;
                            resp.ProfileAccessData = respData.Where(x => x.ItemType == 3).Select(x => new Viewmenus
                            {
                                MenuCode = int.Parse(x.Data2),
                                MenuName = x.Data1,
                                ParentId = int.Parse(x.Data3),
                                MenuLevel = int.Parse(x.Data4),
                                GroupCode = int.Parse(x.Data9),
                                Controller = x.Data5,
                                ActionName = x.Data6,
                                IconName = x.Data7,
                                OrderBy = x.Data8
                            }).ToList();
                            return resp;
                        }
                    }
                    else
                    {
                        resp.RespStatus = 1;
                        resp.RespMessage = CheckSuccessData.Data3;
                    }
                }
                else
                {
                    var failResult = await db.SecurityRepository.UserLoginAsync(Convert.ToInt32(user.Data1), 1);
                    db.Reset();
                    resp.RespStatus = 1;
                    resp.RespMessage = "Incorrect Username and/or Password!";
                }
            }
            else
            {
                resp.RespStatus = 1;
                resp.RespMessage = user.RespMessage;
            }
            resp.SessionID = sessionToken;
            resp.ProfileAccessData = new List<Viewmenus>();
            return resp;
        }

        public async Task<IEnumerable<SysUserModel>> GetUsersAsync(int profile, string query = "")
        {
            var users = await db.SecurityRepository.GetUsersAsync(profile, query);
            return users;
        }

        public async Task<SysUserModel> GetUserAsync(int code)
        {
            var user = await db.SecurityRepository.GetUserAsync(code);
            return user;
        }
        public async Task<User> GetUser(int code)
        {
            var user = await db.SecurityRepository.GetUser(code);
            return user;
        }

        public async Task<BaseEntity> CreateUserAsync(User user)
        {
            if (string.IsNullOrEmpty(user.Pwd))
            {
                return new BaseEntity
                {
                    RespMessage = "Null Password",
                    RespStatus = 1
                };
            }
            BTSecurity security = new BTSecurity();
            string salt = security.GenerateSalt(25);
            //string rawPass = Util.GenerateSimplePassword();
            string rawPass = user.Pwd;
            string password = security.HashPassword(rawPass, salt);

            user.Salt = salt;
            user.Pwd = password;

            var result = await db.SecurityRepository.CreateUserAsync(user, rawPass);
            db.Reset();

            return new BaseEntity
            {
                RespMessage = result.RespMessage,
                RespStatus = result.RespStatus
            };
        }
        public async Task<BaseEntity> ModifyUserAsync(User user)
        {
            var result = await db.SecurityRepository.ModifyUserAsync(user);
            db.Reset();

            return new BaseEntity
            {
                RespMessage = result.RespMessage,
                RespStatus = result.RespStatus
            };
        }

        public async Task<BaseEntity> ChangeUserPasswordAsync(ChangeUserPassModel data)
        {
            if (string.Compare(data.ConfirmPassword, data.OldPassword) == 0)
            {
                return new BaseEntity
                {
                    RespStatus = 1,
                    RespMessage = "New password matches one of the old passwords. Please choose a different password."
                };
            }
            //---- Get user
            var passDets = await db.SecurityRepository.GetUserPasswordAsync(data.UserCode);
            if (passDets.RespStatus != 0)
            {
                return new BaseEntity
                {
                    RespStatus = passDets.RespStatus,
                    RespMessage = passDets.RespMessage
                };
            }

            //---- Validate old password
            BTSecurity sec = new BTSecurity();
            if (!sec.ValidatePassword(data.OldPassword, passDets.Data1, passDets.Data2))
            {
                return new BaseEntity
                {
                    RespStatus = 1,
                    RespMessage = "Invalid old password!"
                };
            }

            //----- Create and update password
            //string salt = sec.GenerateSalt(30);
            string salt = passDets.Data2;
            if (string.IsNullOrEmpty(salt))
                salt = sec.GenerateSalt(30);
            string password = sec.HashPassword(data.NewPassword, salt);

            var result = await db.SecurityRepository.ChangeUserPasswordAsync(data.UserCode, password, salt, data.RawPwd);
            db.Reset();

            return result;
        }

        public async Task<BaseEntity> ModifyAdminUserPasswordAsync(ModifyUserPassModel data)
        {
            //---- Get user             
            var passDets = await db.SecurityRepository.GetUserPasswordAsync(data.UserCode);
            if (passDets.RespStatus != 0)
            {
                return new BaseEntity
                {
                    RespStatus = passDets.RespStatus,
                    RespMessage = passDets.RespMessage
                };
            }
            //----- Create and update password
            BTSecurity sec = new BTSecurity();
            //string salt = sec.GenerateSalt(30);
            string salt = passDets.Data2;
            if (string.IsNullOrEmpty(salt))
                salt = sec.GenerateSalt(30);
            string password = sec.HashPassword(data.NewPassword, salt);

            var result = await db.SecurityRepository.ResetUserPasswordAsync(data.UserCode, salt, password, data.RawPwd, data.CreatedBy);
            db.Reset();

            return result;
        }

        //public async Task<BaseEntity> MakeUserActionAsync(int userCode, int action, int createdBy)
        //{
        //    if (action == 1)
        //    {
        //        string newPassword = Util.GenerateSimplePassword();
        //        BTSecurity security = new BTSecurity();
        //        string salt = security.GenerateSalt(25);
        //        string password = security.HashPassword(newPassword, salt);

        //        var result = await db.SecurityRepository.ResetUserPasswordAsync(userCode, salt, password, newPassword, createdBy);
        //        db.Reset();
        //        return result;
        //    }
        //    else
        //    {
        //        int status = action == 2 ? 3 : 1;
        //        var result = await db.SecurityRepository.ChangeUserStatusAsync(userCode, status, createdBy);
        //        db.Reset();
        //        return result;
        //    }
        //}

        #endregion

        #region Profiles 
        public async Task<GenericModel> CreateProfilesAsync(Profile group)
        {
            return await db.SecurityRepository.CreateProfileAsync(group);
        }
        public async Task<GenericModel> ModifyProfileAsync(Profile group)
        {
            return await db.SecurityRepository.ModifyProfileAsync(group);
        }
        public async Task<ProfileAccess> GetProfileAccessViewAsync(int ProfileAccessCode)
        {
            return await db.SecurityRepository.GetProfileAccessViewAsync(ProfileAccessCode);
        }
        public async Task<GenericModel> ProfileCreateAccessAsync(ProfileAccess paccess)
        {
            return await db.SecurityRepository.ProfileCreateAccess(paccess);
        }
        public async Task<Profile> GetProfileAsync(int code)
        {
            return await db.SecurityRepository.GetProfileAsync(code);
        }
        public async Task<IEnumerable<Profile>> GetProfilesAsync(string query)
        {
            return await db.SecurityRepository.GetProfileListAsync(query);
        }
        public async Task<IEnumerable<Viewmenus>> GetProfileMenus(int ProfileCode)
        {
            return await db.SecurityRepository.GetProfileAccess(ProfileCode);
        }
        public async Task<IEnumerable<ProfileAccess>> GetProfileAccessListAsync(int ProfileCode)
        {
            return await db.SecurityRepository.GetProfileAccessListAsync(ProfileCode);
        }
        public async Task<GenericModel> MakeProfileActionAsync(int ProfileCode, int action, int createdBy)
        {
            if (action == 1)
                return new GenericModel { RespStatus = 3, RespMessage = "Action Not Implemented" };
            else
            {
                int status = action == 2 ? 3 : 1;
                var result = await db.SecurityRepository.ChangeProfileStatusAsync(ProfileCode, status, createdBy);
                db.Reset();
                return result;
            }
        }
        #endregion

        #region Maker/Checker
        public async Task<IEnumerable<SupervisorQueueModel>> GetMySupervisorQueueAsync(int userCode, int type)
        {
            return await db.SupervisorRepository.GetMySupervisorQueueAsync(userCode, type);
        }

        public async Task<MCActionDataModel> GetMCActionDataAsync(int actionCode, int userCode)
        {
            var resultData = new MCActionDataModel();

            var rawData = await db.SupervisorRepository.GetMCActionRawDataAsync(actionCode, userCode);

            //---- Header
            resultData.Header.ActionCode = actionCode;
            var header = rawData.Where(x => x.ItemType == 0).ToList();
            if (header != null)
            {
                var hItem = header.Where(x => x.ItemCat == 1).FirstOrDefault();
                if (hItem != null)
                    resultData.Header.CreateTime = Convert.ToDateTime(hItem.Data1);

                hItem = header.Where(x => x.ItemCat == 2).FirstOrDefault();
                if (hItem != null)
                    resultData.Header.ActionType = hItem.Data1;

                hItem = header.Where(x => x.ItemCat == 3).FirstOrDefault();
                if (hItem != null)
                    resultData.Header.GroupName = hItem.Data1;

                hItem = header.Where(x => x.ItemCat == 4).FirstOrDefault();
                if (hItem != null)
                    resultData.Header.Maker = hItem.Data1;
            }

            //---- Group Data
            resultData.GroupData = rawData.Where(x => x.ItemType == 1).Select(x => new MCActionGroupData
            {
                ItemName = x.Data1,
                ItemValue = x.Data2
            }).ToList();

            //---- Action Data
            resultData.ActionData = rawData.Where(x => x.ItemType == 2).Select(x => new MCActionData
            {
                ItemName = x.Data1,
                OldValue = x.Data2,
                NewValue = x.Data3
            }).ToList();

            return resultData;
        }

        public async Task<BaseEntity> MakeMCActionAsync(int actionCode, int userCode, int action, string reason)
        {
            var result = await db.SupervisorRepository.TakeMCActionAsync(actionCode, userCode, action, reason);
            db.Reset();
            string message = result.RespMessage;
            if (result.RespStatus == 0)
            {
                if (string.IsNullOrEmpty(message))
                    message = "Operation completed successfully.";

                int resultAction = Convert.ToInt32(result.Data1);
                if (resultAction == 1)
                {
                    //--- Send E-Mail
                    int port = Convert.ToInt32(result.Data5);
                    //SendMail(result.Data4, port, result.Data6 == "1", result.Data7, result.Data8, result.Data3, result.Data9, result.Data2);
                }
                else if (resultAction == 2)
                {

                    //int port = Convert.ToInt32(result.Data5);
                    //SendMail(result.Data4, port, result.Data6 == "1", result.Data7, result.Data8, result.Data3, result.Data9, result.Data2);
                }
            }

            return new BaseEntity
            {
                RespStatus = result.RespStatus,
                RespMessage = message
            };
        }
        public async Task<BaseEntity> RevokeActionAsync(RevokeAction model)
        {
            return await db.SupervisorRepository.RevokeAction(model);
        }
        #endregion


        #region Audit Trail        
        public async Task<BaseEntity> CreateAuditActionAsync(string Browser, string ActionDescr, int moduleid, string MdlFunction, int UserCode, string ClntIP, string ClntLocation)
        {
            try
            {
                var data = new UserAudit
                {
                    Id = 0,
                    ActionDescr = ActionDescr,
                    AuditDate = DateTime.Now,
                    Browser = Browser,
                    ClntIP = ClntIP,
                    Location_ = ClntLocation,
                    MdlFunction = MdlFunction,
                    ModuleId = moduleid,
                    UserCode = UserCode
                };
                return await db.SecurityRepository.CreateAuditActionAsync(data);
            }
            catch (Exception ex)
            {
                return new BaseEntity { RespStatus = 3, RespMessage = ex.Message };
            }
        }

        public async Task<IEnumerable<ViewAuditTrail>> GetAuditTrailsAsync(AuditFilterModel data)
        {
            return await db.SecurityRepository.GetAuditTrailsAsync(data);
        }

        #endregion

        #region Menus


        #endregion

        #region General
        public async Task<IEnumerable<ListModel>> GetItemListAsync(ListItemType itemType, int code = 0)
        {
            return await db.GenericRepository.GetItemListAsync(itemType, code);
        }
        public async Task<IEnumerable<ListModel>> GetReportListAsync(ListReports itemType, int code = 0)
        {
            return await db.GenericRepository.GetReportListAsync(itemType, code);
        }

        public async Task<SysParam> GetParamAsyncAsync(string ParamName)
        {
            return await db.GenericRepository.GetParamAsync(ParamName);
        }
        public async Task<GenericModel> GetTxnNoAsync()
        {
            return await db.GenericRepository.GetTxnNoAsync();
        }
        //public async Task<CallBackModel> GetCOGE_CallBackSettingsAsync(int Requesttype, string MsgId, string TxnId)
        //{
        //    return await db.GenericRepository.GetCOGE_CallBackSettingsAsync(Requesttype, MsgId, TxnId);
        //}
        #endregion



        #region Client
        public async Task<IEnumerable<ClientApps>> GetClientAppsAsync()
        {
            return await db.ClientRepository.GetClientAppsListAsync();
        }

        public async Task<Client> GetClientAsync(int clientCode)
        {
            var client = await db.ClientRepository.GetClientAsync(clientCode);
            return client;
        }

        public async Task<ClientApps> GetClientAppAsync(int code, int appcode)
        {
            return await db.ClientRepository.GetClientAppAsync(code, appcode);
        }

        public async Task<BaseEntity> ClientCreateAsync(Client client)
        {
            //---- Create client
            BTSecurity security = new BTSecurity();
            string salt = security.GenerateSalt(25);
            string rawPass = security.GenerateSalt(75);
            string appKey = security.HashPassword(rawPass, salt);

            var app = new ClientApp
            {
                Salt = salt,
                AppKey = appKey,
                AppId = Guid.NewGuid().ToString("N")
            };
            return await db.ClientRepository.ClientCreateAsync(client, app);
            //db.Reset();

            //var message = result.RespMessage;
            //if (result.RespStatus == 0)
            //{
            //    message = "Client App created.<br/>AppKey:" + rawPass;
            //}

            //return new BaseEntity
            //{
            //    RespMessage = result.RespMessage,
            //    RespStatus = result.RespStatus
            //};
        }
        public async Task<BaseEntity> ClientEditAsync(Client client)
        {
            return await db.ClientRepository.ClientEditAsync(client);
        }
        public async Task<IEnumerable<ClientApps>> GetAppsAsync(int code, int appcode)
        {
            return await db.ClientRepository.GetAppsAsync(code, appcode);
        }

        public async Task<BaseEntity> ChangeClientStatAsync(int clientCode, int stat, int createdby)
        {
            return await db.ClientRepository.ChangeStatAsync(clientCode, stat, createdby);
        }

        public async Task<ClientApp> GetClientAppAsync(int appCode)
        {
            return await db.ClientRepository.GetAppAsync(appCode);
        }

        public async Task<GenericModel> ResetClientAppAsync(int appCode)
        {
            BTSecurity security = new BTSecurity();
            string salt = security.GenerateSalt(25);
            string rawPass = security.GenerateSalt(75);
            string appKey = security.HashPassword(rawPass, salt);

            var result = await db.ClientRepository.ResetAppAsync(appCode, appKey, salt);

            var newKey = "";
            if (result.RespStatus == 0)
            {
                newKey = rawPass;
            }

            return new GenericModel
            {
                RespMessage = result.RespMessage,
                RespStatus = result.RespStatus,
                Data1 = newKey
            };
        }

        public async Task<BaseEntity> ChangeAppStatAsync(int appCode, int stat)
        {
            return await db.ClientRepository.ChangeAppStatAsync(appCode, stat);
        }


        #endregion

        #region Client CBS Setting
        public async Task<IEnumerable<ClientCBSSett>> GetClientCBSSetts(int appcode, int CreatedBy)
        {
            return await db.ClientRepository.GetClientCBSSetts(appcode, CreatedBy);
        }

        public async Task<BaseEntity> ClientCBSSettCreate(ClientCBSSett req)
        {
            return await db.ClientRepository.ClientCBSSettCreate(req);

        }
        public async Task<BaseEntity> ClientCBSSettEdit(ClientCBSSett req)
        {
            return await db.ClientRepository.ClientCBSSettEdit(req);
        }
        public async Task<ClientCBSSett> GetClientCBSSett(int clientcode, int appcode, int cbssettcode)
        {
            return await db.ClientRepository.GetClientCBSSett(clientcode, appcode, cbssettcode);
        }
        public async Task<ClientCBSSett> GetClientCBSSettByCode(int cbssettcode)
        {
            return await db.ClientRepository.GetClientCBSSettByCode(cbssettcode);
        }
        #endregion

        #region API Setting

        public async Task<APISetting> GetAPISetting(int id)
        {
            return await db.RefRepository.GetAPISetting(id);
        }
        public async Task<APISettingData> GetAPISettingdata(int id)
        {
            return await db.RefRepository.GetAPISettingdata(id);
        }
        public async Task<IEnumerable<APISettingData>> GetAPISettings()
        {
            return await db.RefRepository.GetAPISettings();
        }
        public async Task<GenericModel> APISettingModifyAsync(APISetting model)
        {
            return await db.RefRepository.ModifyAPISettingAsync(model);
        }
        #endregion

        #region outward payments

        #region Backoffice 
        public async Task<BODeposit> GetBODepositDbtrAdd(BODeposit model)
        {
            var resp = new BODeposit { };
            try
            {
                if (model == null || string.IsNullOrEmpty(model.DbtrAcct))
                {
                    model.RespStatus = 1;
                    model.RespMessage = "Null Customer Account";
                }

                var lookupReq = new BOAccountLookUpReq
                {
                    AcctId = model.DbtrAcct,
                    CreatedBy = model.CreatedBy,
                    TxnId = model.TxnId,
                    Code = 90
                };
                //Log.Infor(LogFile, "GetBODepositDbtrAdd:BOAccountLookUpRequestAdd ", JsonConvert.SerializeObject(lookupReq));
                var DbtrLkup = await BOAccountLookUpRequestAdd(lookupReq);

                Log.Infor(LogFile, "Bl.GetBODepositDbtrAdd:BOAccountLookUpRequestAdd-Response ", JsonConvert.SerializeObject(DbtrLkup));
                if (DbtrLkup != null)
                {
                    Log.Infor(LogFile, "GetBODepositDbtrAdd:BOAccountLookUpRequestAdd-Success ", JsonConvert.SerializeObject(DbtrLkup));
                    model.TxnNo = model.TxnNo == null || model.TxnNo == "" ? DbtrLkup.txnNo : model.TxnNo;
                    model.TxnId = model.TxnId == null || model.TxnId == "" ? DbtrLkup.orgMsgId : model.TxnId;
                    model.DbtrAcct = DbtrLkup.AcctId;
                    model.DbtrNm = DbtrLkup.accname;
                    model.DbtrAgt = DbtrLkup.bankid;
                    model.DbtrStat = DbtrLkup.RespStatus;
                    model.DbtrMsg = DbtrLkup.RespMessage;
                    model.RespStatus = DbtrLkup.RespStatus;
                    model.RespMessage = DbtrLkup.RespMessage;
                    if (DbtrLkup.RespStatus == 0)
                    {
                        Log.Infor(LogFile, "GetBODepositDbtrAdd:BODeposit-Save-Request ", JsonConvert.SerializeObject(model));
                        var dbSave = await db.PaymentRepository.GetBODepositDbtrAdd(model);
                        if (dbSave == null)
                            Log.Infor(LogFile, "GetBODepositDbtrAdd:BODeposit-Save-Response ", "Error Saving");
                        if (dbSave.RespStatus == 0)
                        {
                            Log.Infor(LogFile, "GetBODepositDbtrAdd:BODeposit-Save-Response ", JsonConvert.SerializeObject(dbSave));
                        }
                        else
                            Log.Error(LogFile, "GetBODepositDbtrAdd:BODeposit-Save-Response ", JsonConvert.SerializeObject(dbSave));
                    }
                }
                else
                {
                    Log.Error(LogFile, "GetBODepositDbtrAdd:BOAccountLookUpRequestAdd-Error ", "Null");
                    model.DbtrAcct = model.DbtrAcct;
                    model.DbtrNm = "";
                    model.DbtrAgt = "";
                    model.DbtrStat = 2;
                    model.DbtrMsg = "Null Response from OrionGateSTPA";
                    model.RespStatus = 2;
                    model.RespMessage = "Null Response from OrionGateSTPA";
                }

                resp.TxnNo = model.TxnNo;
                resp.TxnId = model.TxnId;
                resp.DbtrAcct = model.DbtrAcct;
                //model.DbtrAcct = DbtrLkup.AcctId;
                resp.DbtrNm = DbtrLkup.accname;
                resp.DbtrAgt = DbtrLkup.bankid;
                resp.RespStatus = model.RespStatus;
                resp.RespMessage = model.RespMessage;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetBODepositDbtrAdd-Error", ex);
                resp.TxnNo = model.TxnNo == null ? "" : model.TxnNo;
                resp.DbtrAcct = model.DbtrAcct;
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositCdtrAdd(BODeposit model)
        {
            //return await db.PaymentRepository.GetBODepositCdtrAdd(model);
            var resp = new BODeposit { };
            try
            {
                var CdtrLkup = await BOAccountLookUpRequestAdd(new BOAccountLookUpReq { AcctId = model.CdtrAcct, CreatedBy = model.CreatedBy, TxnId = model.TxnNo, Code = 0 });
                if (CdtrLkup != null)
                {
                    model.TxnNo = model.TxnNo;
                    model.TxnId = model.TxnId;
                    model.CdtrAcct = CdtrLkup.AcctId;
                    model.CdtrNm = CdtrLkup.accname;
                    model.CdtrAgt = CdtrLkup.bankid;
                    model.CdtrStat = CdtrLkup.RespStatus;
                    model.CdtrMsg = CdtrLkup.RespMessage;
                    model.RespStatus = CdtrLkup.RespStatus;
                    model.RespMessage = CdtrLkup.RespMessage;
                    if (CdtrLkup.RespStatus == 0)//Log 
                        await db.PaymentRepository.GetBODepositCdtrAdd(model);
                }
                else
                {
                    model.TxnNo = model.TxnNo;
                    model.TxnId = model.TxnId;
                    model.CdtrAcct = model.DbtrAcct;
                    model.CdtrNm = "";
                    model.CdtrAgt = "";
                    model.CdtrStat = 2;
                    model.CdtrMsg = "Null Response from OrionGateSTPA";
                    model.RespStatus = 2;
                    model.RespMessage = "Null Response from OrionGateSTPA";
                }
                resp.TxnNo = model.TxnNo;
                resp.TxnId = model.TxnId;
                resp.CdtrAcct = model.CdtrAcct;
                resp.RespStatus = model.RespStatus;
                resp.RespMessage = model.RespMessage;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetBODepositCdtrAdd", ex);
                resp.TxnNo = model.TxnNo == null ? "" : model.TxnNo;
                resp.CdtrAcct = model.CdtrAcct;
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositCdtrOther(BODeposit model)
        {
            var resp = new BODeposit();
            try
            {
                //Check Balance 
                if (model == null || string.IsNullOrEmpty(model.DbtrAcct))
                    throw new Exception("Null Customer Account");

                switch (int.Parse(model.DbtrAgt))
                {
                    case 90://USACCO:

                        var CbsSettParam = await db.RndpsRepository.GetUsaccoPostCBSSett();
                        //@Data1 =a.CBS_USER,  @Data2 = a.CBS_PWD, @Data3 = a.CBS_BASE_URL, @Data4 = a.PYMT_CUSTINFO_CALLBACK, @Data5 = a.PYMT_CUSTINFO_BAL
                        if (CbsSettParam == null)
                            throw new Exception("Null CBS Setting Data");
                        if (CbsSettParam.RespStatus > 0)
                            throw new Exception(CbsSettParam.RespMessage);
                        //
                        var UGateway = new UsaccoGateway(LogFile);
                        //Check Customer Status
                        string checkStatPostUrl = CbsSettParam.Data4 + (CbsSettParam.Data4.EndsWith("/") ? "" : "/") + model.DbtrAcct;
                        var CustStatReq = new UsaccoALLRequestModel
                        {
                            CBSUser = CbsSettParam.Data1,
                            CBSPwd = CbsSettParam.Data2,
                            PostUrl = checkStatPostUrl,
                            PostData = ""
                        };
                        var CustStatPost = await UGateway.CustomerAccountStatusRequestAsync(CustStatReq);
                        if (CustStatPost.RespStatus > 0)//Failed or Validation
                        {
                            resp.RespStatus = CustStatPost.RespStatus;
                            resp.RespMessage = CustStatPost.RespMessage;
                            return resp;
                        };
                        //Check Customer Details
                        var customerBalBody = new
                        {
                            clientId = model.DbtrAcct,
                            extension = 0
                        };
                        //Convert Json
                        var customerBalBodyJson = JsonConvert.SerializeObject(customerBalBody);
                        //Prepare request Final Msg
                        var CustBalReq = new UsaccoALLRequestModel
                        {
                            CBSUser = CbsSettParam.Data1,
                            CBSPwd = CbsSettParam.Data2,
                            PostUrl = CbsSettParam.Data5,
                            PostData = customerBalBodyJson
                        };
                        //Send to CBS
                        var CustBalPost = await UGateway.CustomerAccountBalanceRequestAsync(CustBalReq);
                        if (CustBalPost.RespStatus > 0)//Failed or Validation
                        {
                            resp.RespStatus = CustBalPost.RespStatus;
                            resp.RespMessage = CustBalPost.RespMessage;
                        }
                        else
                        {
                            resp.RespStatus = CustBalPost.RespStatus;
                            resp.RespMessage = CustBalPost.RespMessage;
                            resp.CreatedBy = model.CreatedBy;
                            double customerBalance = CustBalPost.balance;
                            double enteredAmount = 0;
                            double.TryParse(model.Amnt.ToString(), out enteredAmount);
                            if (customerBalance < enteredAmount)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = "Insufficient Balance. Entered: " + enteredAmount.ToString() + " " + CustBalPost.currency + " Available: " + CustBalPost.balance.ToString() + " " + CustBalPost.currency + " ";
                                //Insufficient Balance. Entered: 1000 RWF, Available: 200 RWF.
                            }
                            else
                            {
                                resp = await db.PaymentRepository.GetBODepositCdtrOther(model);
                            }
                        };
                        break;
                    default://Others
                        resp = await db.PaymentRepository.GetBODepositCdtrOther(model);
                        break;
                };
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetBODepositCdtrAdd", ex);
                resp.TxnNo = model.TxnNo == null ? "" : model.TxnNo;
                resp.CdtrAcct = model.CdtrAcct;
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BODeposit> GetBODepositCBS(BODeposit model)
        {
            return await db.PaymentRepository.GetBODepositCBS(model);
        }

        public async Task<BODeposit> GetBODepositmakerout(string txnno, int CreatedBy = 0)
        {
            return await db.PaymentRepository.GetBODepositMakerOut(txnno, CreatedBy);
        }

        public async Task<IEnumerable<BODeposit>> GetBODeposits(BODeposit model)
        {
            return await db.PaymentRepository.GetBODeposits(model);
        }

        public async Task<BODeposit> GetBODepositByTxnNo(string txnno, int CreatedBy = 0)
        {
            return await db.PaymentRepository.GetBODepositByTxnNo(txnno, CreatedBy);
        }

        public async Task<BODeposit> GetBODepositPurge(string txnno, string reasons, int CreatedBy = 0)
        {
            return await db.PaymentRepository.GetBODepositPurge(txnno, reasons, CreatedBy);
        }

        //public async Task<BODeposit> GetBODepositRswitchUpdate(string txnid, int RStatId, string RStatDesc)
        //{ 
        //    return await db.PaymentRepository.GetBODepositRswitchUpdate(txnid, RStatId, RStatDesc);
        //}

        public async Task<IEnumerable<BODeposit>> GetBODepositApprovals(BODeposit model)
        {
            return await db.PaymentRepository.GetBODepositApprovals(model);
        }

        public async Task<IEnumerable<BODeposit>> GetBODepositHistory(BODeposit model)
        {
            return await db.PaymentRepository.GetBODepositHistory(model);
        }

        public async Task<BaseEntity> MakeBODepositActionAsync(string txnno, int action, string reason, int MakerId)
        {
            var result = await db.PaymentRepository.MakeBODepositActionAsync(txnno, action, reason, MakerId);
            db.Reset();

            string message = result.RespMessage;
            if (result.RespStatus == 0)
            {
                if (string.IsNullOrEmpty(message))
                    message = "Operation completed successfully.";

                int resultAction = Convert.ToInt32(result.Data1);
                if (resultAction == 1) //Send to Rswitch
                {

                    Log.Infor(LogFile, "MakeBODepositActionAsync", "Sending to RSwitch-" + txnno);
                    var ApprovalCall = await BOEkashTransferRequestAdd(txnno, MakerId);
                    if (ApprovalCall == null)
                        Log.Error(LogFile, "MakeBODepositActionAsync", "RSwitch Response-Null Response" + txnno);
                    else
                    {
                        if (ApprovalCall.RespStatus == 0)
                            Log.Infor(LogFile, "MakeBODepositActionAsync", "RSwitch Response-" + txnno + " " + ApprovalCall.TxSts + "- " + ApprovalCall.RespMessage);
                        else
                            Log.Error(LogFile, "MakeBODepositActionAsync", "RSwitch Response-" + txnno + " " + ApprovalCall.TxSts + "- " + ApprovalCall.RespMessage);
                        await db.PaymentRepository.GetBODepositRswitchUpdate(txnno, ApprovalCall.RespStatus, ApprovalCall.TxSts);
                    }
                }
                else if (resultAction == 2)
                {

                    //int port = Convert.ToInt32(result.Data5);
                    //SendMail(result.Data4, port, result.Data6 == "1", result.Data7, result.Data8, result.Data3, result.Data9, result.Data2);
                }
            }

            return new BaseEntity
            {
                RespStatus = result.RespStatus,
                RespMessage = message
            };
        }
        #endregion

        public async Task<IEnumerable<OutwardPaymentModel>> GetOutwardPayments(OutTxnFilterModel model)
        {
            return await db.PaymentRepository.GetOutwardPayments(model);
        }
        public async Task<OutwardPaymentModel> GetOutwardPaymentView(string txnno, int CreatedBy = 0)
        {
            return await db.PaymentRepository.GetOutwardPaymentView(txnno, CreatedBy);
        }
        #endregion

        #region inward payments
        public async Task<IEnumerable<InwardPaymentModel>> GetInwardPayments(RptFilterModel model)
        {
            return await db.PaymentRepository.GetInwardPayments(model);
        }
        public async Task<TransferView> GetInwardPaymentView(string txnno, int CreatedBy = 0)
        {
            return await db.PaymentRepository.GetInwardPaymentView(txnno, CreatedBy);
        }

        //TransferView
        #endregion

        #region DashBoard

        public async Task<DBoardDataModel> GetDBoardDataAsync()
        {
            var dbData = new DBoardDataModel();
            try
            {
                var rawData = await db.PaymentRepository.GetDBoardDataAsync();

                var dData = rawData.Where(x => x.DataType == 1).FirstOrDefault();
                if (dData != null)
                {
                    dbData.LookupTxns = dData.DI1;
                    dbData.TotalTxns = dData.DI2.ToString();
                    dbData.OutgoingTxns = dData.DI3.ToString();
                    dbData.IncomingTxns = dData.DI4.ToString();
                }

                dbData.LatestTxns = rawData.Where(x => x.DataType == 2).Select(x => new DBoardLatestTxn
                {
                    Amount = x.DT1,
                    RefNo = x.DT2,
                    TxnCode = x.DI1,
                    TxnDate = x.DT3,
                    TxnType = x.DT4
                }).ToList();

                dData = rawData.Where(x => x.DataType == 3).FirstOrDefault();
                if (dData != null)
                {
                    dbData.LookupTxnsSuccess = dData.DT1;
                    dbData.LookupTxnsFailed = dData.DT2;
                    dbData.OutTxnsSuccess = dData.DT3;
                    dbData.OutTxnsFailed = dData.DI4.ToString();
                    dbData.InTxnsSuccess = dData.DT5;
                    dbData.InTxnsFailed = dData.DT6;
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetDBoardDataAsync", ex);
            }
            return dbData;
        }

        public async Task<IEnumerable<MonitorsummaryListModel>> GetMonitoringSummaryAsync(OutTxnFilterModel req)
        {
            var dbData = new List<MonitorsummaryListModel>();
            try
            {
                dbData = (List<MonitorsummaryListModel>)await db.ReportRepository.GetMonitoringSummaryDataAsync(req);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetMonitoring_SummaryAsync", ex);
            }
            return dbData;
        }

        public async Task<GenericModel> GetKPISummaryDataAsync(OutTxnFilterModel req)
        {
            var resp = new GenericModel();
            try
            {
                resp = await db.ReportRepository.GetKPISummaryDataAsync(req);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetMonitoring_SummaryAsync", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion

        #region Reports

        public async Task<IEnumerable<GenericVModel>> GetReportDataAsync(RptFilterModel req)
        {
            var dbData = new List<GenericVModel>();
            try
            {
                dbData = (List<GenericVModel>)await db.ReportRepository.GetReportDataAsync(req);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetReportDataAsync", ex);
            }
            return dbData;
        }

        #endregion

        #region Third Party Log
        //Task<BaseEntity> CreateTPRequestAsync(ThirdPartyRequest req);

        public async Task<BaseEntity> CreateTPRequestLogging(ThirdPartyRequest req)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            try
            {
                resp = await db.SecurityRepository.CreateTPRequestAsync(req);
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3;
                resp.RespMessage = "CreateTPRequestLogging Error-" + ex.Message;
                Log.Error(LogFile, "CreateTPRequestLogging", ex);
            }
            return resp;
        }
        #endregion


        #region Private Methods

        #region Service call

        public async Task<GenericModel> GetRequestCBSTokenAsync()
        {
            var resp = new GenericModel();
            try
            {
                var dbGetBk = await db.GenericRepository.GetParamAsync("BANK_CODE");
                if (dbGetBk == null)
                    throw new Exception("Bank Data Return null");
                if (dbGetBk.RespStatus > 0)
                    throw new Exception(dbGetBk.RespMessage);
                if (string.IsNullOrEmpty(dbGetBk.ParamValue))
                    throw new Exception("BANK_CODE Parameter Value is Blank");
                int bank = int.Parse(dbGetBk.ParamValue);
                switch (bank)
                {
                    case 35://NCBA                            
                        var SessionData = await db.RndpsRepository.GetNCBAPostCBSSett();
                        if (SessionData == null)
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "CBS Configuration is Null";
                            Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBAPostCBSSett ", resp.RespMessage);
                            //Log.Infor(LogFile, "==================END=================================================== ", "");
                            return resp;
                        }
                        else
                        {
                            if (SessionData.RespStatus > 0)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = "CBS Configuration " + SessionData.RespMessage;
                                Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBAPostCBSSett ", resp.RespMessage);
                                //Log.Infor(LogFile, "==================END=================================================== ", "");
                                return resp;
                            }
                            else if (string.IsNullOrEmpty(SessionData.Data1))
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = "CBS Configuration CBS_USER is Null-Not Posted";
                                Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBAPostCBSSett ", resp.RespMessage);
                                //Log.Infor(LogFile, "==================END=================================================== ", "");
                                return resp;
                            }
                            else if (string.IsNullOrEmpty(SessionData.Data2))
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = "CBS Configuration CBS_PWD is Null-Not Posted";
                                Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBAPostCBSSett ", resp.RespMessage);
                                //Log.Infor(LogFile, "==================END=================================================== ", "");
                                return resp;
                            }
                        }
                        var NCBA_Gateway = new NCBAGateway(LogFile);
                        var NCBASessionReq = new NCBA_SessionResponseModel();
                        if (string.IsNullOrEmpty(SessionData.Data6))
                        {
                            Log.Infor(LogFile, "Bl.GetRequestCBSTokenAsync.No Token  Found ", "New Token Request Initiated");
                            //Query a fresh
                            NCBASessionReq = await NCBA_Gateway.GetSessionIdAsync(new NCBA_SessionRequestModel
                            {
                                Username = SessionData.Data1,
                                Password = SessionData.Data2,
                                PostUrl = SessionData.Data3,
                            });
                            //update
                            if(NCBASessionReq==null)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = "Null Response";
                                Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.NCBA_Gateway.GetSessionIdAsync ", resp.RespMessage);
                                //Log.Infor(LogFile, "==================END=================================================== ", "");
                                return resp;
                            }
                            else if (NCBASessionReq.RespStatus == 0)
                            {
                                if (NCBASessionReq.CreateSessionRespone == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null CreateSessionRespone ";
                                    Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetSessionIdAsync ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else if (string.IsNullOrEmpty(NCBASessionReq.CreateSessionRespone.sessionId))
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null Token Session Id ";
                                    Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetSessionIdAsync ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                var TokenRequest = await db.RndpsRepository.GetNCBATokenProcess(NCBASessionReq.CreateSessionRespone.sessionId,DateTime.Now.ToString());// NCBASessionReq.CreateSessionRespone.sessionExpiry);
                                if (TokenRequest.RespStatus == 0)
                                {
                                    resp.RespStatus = 0;
                                    resp.RespMessage = TokenRequest.RespMessage + " New Token Session Id " + NCBASessionReq.CreateSessionRespone.sessionId ;
                                    Log.Infor(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBATokenProcess-Success ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = TokenRequest.RespMessage;
                                    Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBATokenProcess.Failed ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                            }
                            else
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = NCBASessionReq.RespMessage;
                                Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.NCBA_Gateway.GetSessionIdAsync ", NCBASessionReq.RespMessage);
                                //Log.Infor(LogFile, "==================END=================================================== ", "");
                                return resp;
                            }
                        }
                        else if (SessionData.Data8=="1") //check if expired 
                        {
                            Log.Infor(LogFile, "Bl.GetRequestCBSTokenAsync.Token  Expired ", "New Token Request Initiated");
                            //Query a fresh
                            NCBASessionReq = await NCBA_Gateway.GetSessionIdAsync(new NCBA_SessionRequestModel
                            {
                                Username = SessionData.Data1,
                                Password = SessionData.Data2,
                                PostUrl = SessionData.Data3,
                            });
                            //update
                            if(NCBASessionReq==null)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = "Null Response";
                                Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.NCBA_Gateway.GetSessionIdAsync ", resp.RespMessage);
                                //Log.Infor(LogFile, "==================END=================================================== ", "");
                                return resp;
                            }
                            else if (NCBASessionReq.RespStatus == 0)
                            {
                                if (NCBASessionReq.CreateSessionRespone == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null CreateSessionRespone ";
                                    Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetSessionIdAsync ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else if (string.IsNullOrEmpty(NCBASessionReq.CreateSessionRespone.sessionId))
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null Token Session Id ";
                                    Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetSessionIdAsync ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                var TokenRequest = await db.RndpsRepository.GetNCBATokenProcess(NCBASessionReq.CreateSessionRespone.sessionId, DateTime.Now.ToString());// NCBASessionReq.CreateSessionRespone.sessionExpiry);
                                if (TokenRequest.RespStatus == 0)
                                {
                                    resp.RespStatus = 0;
                                    resp.RespMessage = TokenRequest.RespMessage+ " New Token Session Id " + NCBASessionReq.CreateSessionRespone.sessionId + " " + NCBASessionReq.CreateSessionRespone.sessionExpiry;
                                    Log.Infor(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBATokenProcess-Success ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = TokenRequest.RespMessage;
                                    Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.GetNCBATokenProcess.Failed ", resp.RespMessage);
                                    //Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                            }
                            else
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = NCBASessionReq.RespMessage;
                                Log.Error(LogFile, "Bl.GetRequestCBSTokenAsync.NCBA_Gateway.GetSessionIdAsync ", NCBASessionReq.RespMessage);
                                //Log.Infor(LogFile, "==================END=================================================== ", "");
                                return resp;
                            }
                        }
                        else
                        {
                            NCBASessionReq = new NCBA_SessionResponseModel
                            {
                                CreateSessionRespone=new CreateSessionRespone
                                {
                                    sessionId = SessionData.Data6,
                                    sessionExpiry= SessionData.Data7,
                                    Status=""
                                },
                                RespStatus=0,
                                RespMessage="OK"
                            };
                            resp.RespStatus = 0;
                            resp.RespMessage = "OK";
                            //NCBASessionReq.CreateSessionRespone.sessionId = SessionData.Data6;
                            //NCBASessionReq.CreateSessionRespone.sessionExpiry = SessionData.Data7;
                            //NCBASessionReq.RespStatus = 0;
                            //NCBASessionReq.RespMessage = "Ok";
                        }
                        break;
                    default://Others
                        Log.Infor(LogFile, "Bl.GetRequestCBSTokenAsync", "========================== NOT Implemented ============================= ");
                        break;
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "GetRequestCBSTokenAsync-ERROR", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            //Log.Infor(LogFile, "Bl.GetRequestCBSTokenAsync", "========================== END ============================= ");
            return resp;
        }

        public async Task QueryTransfersRetryTxnsAsync()
        {
            try
            {
                //---- Get Retry
                var data = await db.ServiceRepository.CreateTransfersRetryAsync();
                if (data == null)
                    throw new Exception("Query Transfer Failed-Null Response");
                if (data.RespStatus > 0)
                    throw new Exception("Query Transfer Failed-" + data.RespMessage);
                if (int.Parse(data.Data1) > 0)
                {
                    Log.Infor(LogFile, "Bl.QueryTransfersRetryTxnsAsync", "========================== START ============================= ");
                    Log.Infor(LogFile, "Bl.QueryTransfersRetryTxnsAsync", "TRANSFER RETRY");
                    Log.Infor(LogFile, "Bl.QueryTransfersRetryTxnsAsync", "Record Count: " + data.Data1);
                    Log.Infor(LogFile, "Bl.QueryTransfersRetryTxnsAsync", "========================== END ============================= ");
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "QueryTransfersRetryTxnsAsync", ex);
            }
        }
       
        public async Task PostTransfersRetryTxnsAsync()
        {
            ////---- RePost 
            try
            {
                var dbGetBk = await db.GenericRepository.GetParamAsync("BANK_CODE");
                if (dbGetBk == null)
                    throw new Exception("Bank Data Return null");
                if (dbGetBk.RespStatus > 0)
                    throw new Exception(dbGetBk.RespMessage);
                if (string.IsNullOrEmpty(dbGetBk.ParamValue))
                    throw new Exception("BANK_CODE Parameter Value is Blank");
                int bank = int.Parse(dbGetBk.ParamValue);
                switch (bank)
                {
                    case 175://Zigama
                        Log.Infor(LogFile, "Bl.PostTransfersRetryTxnsAsync", "========================== NOT Implemented ============================= ");
                        break;

                    case 130://Coge                            
                        Log.Infor(LogFile, "Bl.PostTransfersRetryTxnsAsync", "========================== NOT Implemented ============================= ");
                        break;
                    case 78://MTN code 078
                        var dbreq = await db.RndpsRepository.GetMTNRePostData();
                        Log.Infor(LogFile, "Bl.PostTransfersRetryTxnsAsync", "========================== START ============================= ");
                        if (dbreq == null)
                        {
                            Log.Error(LogFile, "Bl.PostTransfersRetryTxnsAsync", "Null Response ");
                        }
                        if (dbreq.Count() == 0) return;
                        Log.Infor(LogFile, "Bl.PostTransfersRetryTxnsAsync", "Total Records " + dbreq.Count() + " ");
                        foreach (var PostDataMTN in dbreq)
                        {
                            //Post Txns
                            var MTN_Gateway = new MTNGateway(LogFile);
                            Log.Infor(LogFile, "PostTransfersRetryTxnsAsync-SEND_TO_ECW " + PostDataMTN.Data7, PostDataMTN.Data1 + Environment.NewLine + PostDataMTN.Data6);
                            var MTNResult = await MTN_Gateway.Receiving_Money_from_Providers_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                            {
                                MTN_Url = PostDataMTN.Data1,
                                MTN_Username = PostDataMTN.Data2,
                                MTN_Password = PostDataMTN.Data3,
                                CertPathpfx_ = PostDataMTN.Data4,
                                CertPwdpfx_ = PostDataMTN.Data5,
                                MTN_jsonData = PostDataMTN.Data6,
                            });
                            if (MTNResult == null)
                                throw new Exception("Null Response from MTN");
                            if (MTNResult.RespStatus == 0)
                            {
                                db.RndpsRepository.UpdateRePostingStatus(PostDataMTN.Data7, 1, (MTNResult.MsgId == null || MTNResult.MsgId == "") ? MTNResult.TxnNo : MTNResult.MsgId, MTNResult.RespMessage == null ? "" : MTNResult.RespMessage, MTNResult.respdata == null ? "" : MTNResult.respdata);
                                Log.Infor(LogFile, "PostTransfersRetryTxnsAsync-RESPONSE_FROM_ECW_SUCCESS " + PostDataMTN.Code, MTNResult.RespMessage + Environment.NewLine + MTNResult.respdata);
                            }
                            else if (MTNResult.RespStatus == 2)//Request Rejected
                            {
                                db.RndpsRepository.UpdateRePostingStatus(PostDataMTN.Data7, 3, PostDataMTN.Data7, MTNResult.RespMessage == null ? "" : MTNResult.RespMessage, MTNResult.respdata == null ? "" : MTNResult.respdata);
                                Log.Infor(LogFile, "PostTransfersRetryTxnsAsync-RESPONSE_FROM_ECW_ERROR " + PostDataMTN.Data7, MTNResult.RespMessage + Environment.NewLine + MTNResult.respdata);
                            }
                            else
                            {
                                db.RndpsRepository.UpdateRePostingStatus(PostDataMTN.Data7, 2, (MTNResult.MsgId == null || MTNResult.MsgId == "") ? MTNResult.TxnNo : MTNResult.MsgId, MTNResult.RespMessage == null ? "" : MTNResult.RespMessage, MTNResult.respdata == null ? "" : MTNResult.respdata);
                                Log.Infor(LogFile, "PostTransfersRetryTxnsAsync-RESPONSE_FROM_ECW_ERROR " + PostDataMTN.Data7, MTNResult.RespMessage + Environment.NewLine + MTNResult.respdata);
                            }
                        }
                        break;
                    default://Others
                        Log.Infor(LogFile, "Bl.PostTransfersRetryTxnsAsync", "========================== NOT Implemented ============================= ");
                        break;
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "PostTransfersRetryTxnsAsync-ERROR", ex);
            }
            Log.Infor(LogFile, "Bl.PostTransfersRetryTxnsAsync", "========================== END ============================= ");
        }
       
        public async Task OutTransferRequestFailed_Update()
        {
            try
            {
                var dbreq = await db.ServiceRepository.GetOutTransferRequestFailedUpdate();
                if (dbreq.Count > 0)
                {
                    //---- Get channels settings
                    Log.Infor(LogFile, "Bl.OutTransferRequestFailed_Update", "========================== START ============================= ");

                    Log.Infor(LogFile, "Bl.OutTransferRequestFailed_Update", "Record Count: " + dbreq.Count());
                    foreach (var uData in dbreq)
                    {
                        //Process Json request
                        if (uData.Data1 == "" || uData.Data1 == null || uData.Data2 == "" || uData.Data2 == null)
                            continue;

                        //OutTransferRequestFailedModel data = JsonConvert.DeserializeObject<OutTransferRequestFailedModel>(new JObject(uData.Data2).ToString());
                        Log.Infor(LogFile, uData.Data1, uData.Data2);
                        var data = JsonConvert.DeserializeObject<OutTransferRequestFailedModel>(uData.Data2);
                        if (data == null) continue;
                        if (data.txnno == "" || data.txnno == null) continue;
                        await db.ServiceRepository.GetOutTransferRequestFailedProcess(data.txnid, data.respMessage);
                    }
                    Log.Infor(LogFile, "Bl.OutTransferRequestFailed_Update", "Updated Failed Out Transfers Successfully");
                    Log.Infor(LogFile, "Bl.OutTransferRequestFailed_Update", "========================== END ============================= ");
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "OutTransferRequestFailed_Update", ex);
            }
        }
       
        public async Task OutTransferRequestCheckStat_Update()
        {
            try
            {
                var dbreq = await db.ServiceRepository.GetOutTransferRequestCheckStat_Update();
                if (dbreq.Count > 0)
                {
                    //----Send to OrionGate STPA  
                    Log.Infor(LogFile, "Bl.OutTransferRequestCheckStat_Update", "========================== START ============================= ");

                    Log.Infor(LogFile, "Bl.OutTransferRequestCheckStat_Update", "Record Count: " + dbreq.Count());
                    foreach (var uData in dbreq)
                    {

                        //Get Parameters
                        var paramreq = await GetBOAccountMngtParams(99);
                        if (paramreq.RespStatus > 0)
                            throw new Exception(paramreq.RespMessage);
                        if (string.IsNullOrEmpty(paramreq.Data8))
                            throw new Exception("BackOffice Open Account EndPoint [BO_TXN_CHECK_STAT_URL] Not Maintained");

                        var postData = new APIOutCreditPaymentCheckStatusRequest
                        {
                            orgnltxnid = uData.Data1,
                            TxnId = paramreq.Data1
                        };

                        OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                        eKashAPICreditResponseFinal APICall = await ogateway.EKashTransferCheckStatRequestAsync(JsonConvert.SerializeObject(postData));
                        if (APICall == null)
                            throw new Exception("Null Response from API");
                        Log.Infor(LogFile, "Bl.OutTransferRequestCheckStat_Update.Response", JsonConvert.SerializeObject(APICall));
                        //resp.respstatus = APICall.respstatus;
                        //resp.respmessage = APICall.respmessage;
                        //resp.rsn = APICall.respmessage;
                        //resp.txnno = APICall.txnno;
                        //return resp;
                    };
                    Log.Infor(LogFile, "Bl.OutTransferRequestCheckStat_Update", "Payment Check Status Completed Successfully");
                    Log.Infor(LogFile, "Bl.OutTransferRequestCheckStat_Update", "========================== END ============================= ");
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "OutTransferRequestCheckStat_Update", ex);
            }
        }
       
        public async Task EndOfDayProcessingAsync()
        {
            try
            {
                //---Check whether EOD is ready
                var checkEODReady = await db.ServiceRepository.CreateCheckEndOfDayFirstAsync();
                if (checkEODReady == null)
                    throw new Exception("Validation Check Failed-Null Response");
                if (checkEODReady.RespStatus > 0)
                    throw new Exception("Validation Check Failed-" + checkEODReady.RespMessage);
                //---- Process EOD
                if (int.Parse(checkEODReady.Data1) > 0)
                {
                    Log.Infor(LogFile, "Bl.EndOfDayProcessingAsync", "========================== START ============================= ");
                    Log.Infor(LogFile, "Bl.EndOfDayProcessingAsync", "Process  End of Day");

                    var data = await db.ServiceRepository.CreateEndOfDayAsync();
                    Log.Infor(LogFile, "Bl.EndOfDayProcessingAsync", "Stat: " + data.RespMessage);
                    Log.Infor(LogFile, "Bl.EndOfDayProcessingAsync", "========================== END ============================= ");
                     
                    await ClearOldOutGoingFilesAsync();
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "EndOfDayProcessingAsync", ex);
            }
        }
       
        public async Task<BaseEntity> ClearOldOutGoingFilesAsync()
        {

            var resp = new BaseEntity
            {
                RespStatus = 1,
                RespMessage = "Request received but was not processed!"
            };
            try
            {
                var dbGetFilePath = await db.GenericRepository.GetParamAsync("FILE_PATH");
                if (dbGetFilePath == null)
                    throw new Exception("File Path Data Return null");
                if (dbGetFilePath.RespStatus > 0)
                    throw new Exception(dbGetFilePath.RespMessage);
                if (string.IsNullOrEmpty(dbGetFilePath.ParamValue.Trim()))
                    throw new Exception("FILE_PATH Parameter Value is Blank");

                if (Directory.Exists(dbGetFilePath.ParamValue.Trim()))
                {
                    int fcount = 0;
                    string[] files = Directory.GetFiles(dbGetFilePath.ParamValue.Trim());
                    if (files.Count() > 0)
                    {
                        fcount = 0;
                        Log.Infor(LogFile, "Bl.ClearOldOutGoingFilesAsync", "========================== START ============================= ");
                        foreach (string file in files)
                        {
                            FileInfo file_ = new FileInfo(file);
                            if (file_.CreationTime < DateTime.Now.AddDays(-3))
                            {
                                fcount = fcount + 1;
                                file_.Delete();
                            }
                        }
                        Log.Infor(LogFile, "Bl.ClearOldOutGoingFilesAsync", "File (" + fcount + ") Cleared Successfully");
                        Log.Infor(LogFile, "Bl.ClearOldOutGoingFilesAsync", "========================== END ============================= ");
                        resp.RespStatus = 0;
                        resp.RespMessage = "File(s) Cleared Successfully";
                    }
                    else
                        Log.Infor(LogFile, "Bl.ClearOldOutGoingFilesAsync", " File (" + fcount + ") Cleared Successfully");
                }
                else
                    Log.Error(LogFile, "Bl.ClearOldOutGoingFilesAsync", "Out File Path directory does not exists!");
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ClearOldOutGoingFilesAsync", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        
        #endregion

        #region CallBacks 

        public async Task<BaseEntity> CreateIncomingCallBack(string rawdata)
        {
            var resp = new BaseEntity();// { RespStatus = 1, Message = "Request received but was not processed!" };
            var procImpdata = new BaseEntity();
            try
            {
                //Process Raw Data 
                var data = await db.RndpsRepository.CreateIncomingCallBack(rawdata);
                if (data == null)
                    throw new Exception("Incoming Data Not Processed");
                if (data.RespStatus > 0)
                    throw new Exception(data.RespMessage);

                //Process Imported Data
                var bank = data.Code;
                switch (bank)
                {
                    case 44://BPR
                        procImpdata = await ProcessIncomingCallBackFROMFile(data.TxnNo, data.MessageType.Trim(), rawdata);
                        if (procImpdata.RespStatus > 0)
                            Log.Error(LogFile, "Bl.CreateIncomingCallBack.ProcessIncomingCallBackFROMFile", data.TxnNo + " " + procImpdata.RespMessage);
                        break;
                    default://Others
                        procImpdata = await db.RndpsRepository.ProcessIncomingCallBack(data.TxnNo);
                        if (procImpdata.RespStatus > 0)
                            Log.Error(LogFile, "Bl.CreateIncomingCallBack.ProcessIncomingCallBack", data.TxnNo + " " + procImpdata.RespMessage);
                        break;
                };
                //Process Each Item
                switch (data.MessageType.Trim())
                {
                    case "pacs.008.001.08"://Incoming Transfer  
                        try
                        {
                            var pac008req = await APIComplete_CallBackIncomingTransfer_Pac008(rawdata, data.Code);
                            if (pac008req.RespStatus > 0)
                                throw new Exception(pac008req.RespMessage);
                            resp.RespStatus = 0;
                            resp.RespMessage = pac008req.RespMessage;
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008.pacs.008.001.08", ex);
                        }
                        break;
                    case "pacs.002.001.10"://Payment Status Report
                        try
                        {
                            var callbackreq = await APIComplete_CallbackPaymentConfirmationResponse(rawdata, data.Code);
                            if (callbackreq.RespStatus > 0)
                                throw new Exception(callbackreq.RespMessage);
                            resp.RespStatus = 0;
                            resp.RespMessage = "200OK";
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse", ex);
                        }
                        break;
                    case "acmt.006.001.06"://Account Modification
                        try
                        {
                            //1-Post Request to Third party
                            //Log.Infor(LogFile, "Bl.CreateIncomingCallBack", "Received -acmt.006.001.06");
                            var callbackreq = await APIComplete_CallbackAccountManagementStatus_Modification(rawdata, data.Code);
                            if (callbackreq.RespStatus > 0)
                                throw new Exception(callbackreq.RespMessage);
                            resp.RespStatus = 0;
                            resp.RespMessage = "200OK";
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modify", ex);
                        }
                        break;
                    case "acmt.014.001.02": //Account Opening acmt.014.001.02
                        try
                        {
                            var callbackreq = await APIComplete_CallbackAccountManagementStatus_Open(rawdata, data.Code);
                            if (callbackreq.RespStatus > 0)
                                throw new Exception(callbackreq.RespMessage);
                            resp.RespStatus = 0;
                            resp.RespMessage = "200OK";
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open", ex);
                        }
                        break;
                    case "acmt.011.001.02"://Account Opening acmt.011.001.02 Reject
                        try
                        {
                            var callbackreq = await APIComplete_CallbackAccountManagementStatus_Open(rawdata, data.Code);
                            if (callbackreq.RespStatus > 0)
                                throw new Exception(callbackreq.RespMessage);
                            resp.RespStatus = 0;
                            resp.RespMessage = "200OK";
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open", ex);
                        }
                        break;
                }
                return resp;
            }
            catch (Exception ex)
            {
                resp.RespMessage = ex.Message;
                resp.RespStatus = 3;
            }
            return resp;
        }

        public async Task<BaseEntity> ProcessIncomingCallBackFROMFile(string referenceno, string MessageType, string rawdata)
        {
            var resp = new BaseEntity();
            var readData = new InwardMessages(LogFile);
            try
            {
                switch (MessageType.Trim())
                {

                    case "pacs.008.001.08"://Incoming Transfer  
                        try
                        {
                            var resultData = await readData.Read_pacs_008_001_08Async(rawdata);
                            if (resultData.RespStatus > 0)
                                throw new Exception(resultData.RespMessage);

                            //Save Data
                            resultData.referenceno = referenceno;
                            resp = await db.RndpsRepository.ProcessReceived_Pac_008_CallBackAsync(resultData);
                            if (resp.RespStatus > 0)
                                throw new Exception(resp.RespMessage);
                            resp.RespStatus = resultData.RespStatus;
                            resp.RespMessage = resultData.RespMessage;

                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.ProcessIncomingCallBackFile_Read_pacs_008_001_08Async=>referenceno" + referenceno + "| Message=> " + MessageType, ex);
                        }
                        break;
                    case "pacs.002.001.10"://Payment Status Report
                        try
                        {
                            var resultData = await readData.Read_pacs_002_001_10Async(rawdata);
                            if (resultData.RespStatus > 0)
                                throw new Exception(resultData.RespMessage);
                            //Save Data
                            resultData.referenceno = referenceno;
                            resp = await db.RndpsRepository.ProcessReceived_Pac_002_CallBackAsync(resultData);
                            if (resp.RespStatus > 0)
                                throw new Exception(resp.RespMessage);
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.ProcessIncomingCallBackFile_Read_pacs_002_001_10Async=>referenceno" + referenceno + "| Message=> " + MessageType, ex);
                        }
                        break;
                    case "acmt.006.001.06"://Account Modification
                        try
                        {
                            var resultData = await readData.Read_acmt_006_001_06Async(rawdata);
                            if (resultData.RespStatus > 0)
                                throw new Exception(resultData.RespMessage);
                            //Save Data
                            resultData.referenceno = referenceno;
                            resp = await db.RndpsRepository.ProcessReceived_acmt_006_CallBackAsync(resultData);
                            if (resp.RespStatus > 0)
                                throw new Exception(resp.RespMessage);
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.ProcessIncomingCallBackFile_Read_acmt_006_001_06Async=>referenceno" + referenceno + "| Message=> " + MessageType, ex);
                        }
                        break;
                    case "acmt.014.001.02": //Account Opening acmt.014.001.02
                        try
                        {
                            var resultData = await readData.Read_acmt_014_001_02Async(rawdata);
                            if (resultData.RespStatus > 0)
                                throw new Exception(resultData.RespMessage);

                            //Save Data
                            resultData.referenceno = referenceno;
                            resp = await db.RndpsRepository.ProcessReceived_acmt_014_CallBackAsync(resultData);
                            if (resp.RespStatus > 0)
                                throw new Exception(resp.RespMessage);
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.ProcessIncomingCallBackFile_Read_acmt_014_001_02Async=>referenceno" + referenceno + "| Message=> " + MessageType, ex);
                        }
                        break;
                    case "acmt.010.001.02"://AcctReqAck
                        try
                        {
                            var resultData = await readData.Read_acmt_010_001_02Async(rawdata);
                            if (resultData.RespStatus > 0)
                                throw new Exception(resultData.RespMessage);

                            //Save Data
                            resultData.referenceno = referenceno;
                            resp = await db.RndpsRepository.ProcessReceived_acmt_010_CallBackAsync(resultData);
                            if (resp.RespStatus > 0)
                                throw new Exception(resp.RespMessage);
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.ProcessIncomingCallBackFile_Read_acmt_010_001_02Async=>referenceno" + referenceno + "| Message=> " + MessageType, ex);
                        }
                        break;
                    case "acmt.011.001.02"://Account Opening acmt.011.001.02 Reject
                        try
                        {
                            var resultData = await readData.Read_acmt_011_001_02Async(rawdata);
                            if (resultData.RespStatus > 0)
                                throw new Exception(resultData.RespMessage);

                            //Save Data
                            resultData.referenceno = referenceno;
                            resp = await db.RndpsRepository.ProcessReceived_acmt_011_CallBackAsync(resultData);
                            if (resp.RespStatus > 0)
                                throw new Exception(resp.RespMessage);
                        }
                        catch (Exception ex)
                        {
                            resp.RespStatus = 3;
                            resp.RespMessage = "Failed to execute request due to an error!";
                            Log.Error(LogFile, "Bl.ProcessIncomingCallBackFile_Read_acmt_011_001_02Async=>referenceno" + referenceno + "| Message=> " + MessageType, ex);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessIncomingCallBackFile-Error=>referenceno" + referenceno + "| Message=> " + MessageType, ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallBackIncomingTransfer_Pac008(string request, int bkCode)
        {
            var datapr = new APIInCreditPaymentFeedbackRequest { };
            var resp = new BaseEntity();
            try
            {
                // Log.Infor(LogFile, "==========================START========================================================= ", "");
                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Recieved from Rswitch ", request);
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                string MessageId = "";
                if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].InnerText;

                XmlNodeList InstrIdNode = xmlDoc.GetElementsByTagName("InstrId");
                string InstrId = "";
                if (InstrIdNode.Count == 1) InstrId = InstrIdNode[0].InnerText;

                XmlNodeList EndToEndIdNode = xmlDoc.GetElementsByTagName("EndToEndId");
                string EndToEndId = "";
                if (EndToEndIdNode.Count == 1) EndToEndId = EndToEndIdNode[0].InnerText;

                XmlNodeList TxIdNode = xmlDoc.GetElementsByTagName("TxId");
                string TxId = "";
                if (TxIdNode.Count == 1) TxId = TxIdNode[0].InnerText;

                XmlNodeList CdtrAcctNode = xmlDoc.GetElementsByTagName("CdtrAcct");
                string CdtrAcct = "";
                if (CdtrAcctNode.Count == 1) CdtrAcct = CdtrAcctNode[0].InnerText;
                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback to Rswitch ", MessageId);
                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                else
                {
                    var bank = bkCode;
                    switch (bank)
                    {
                        case 15://Access
                            try
                            {
                                var AccessReq = await db.RndpsRepository.GetAccessPostData(MessageId);
                                if (AccessReq == null)
                                    throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                if (AccessReq.RespStatus > 0)
                                    throw new Exception(AccessReq.RespMessage + " MsgId-" + MessageId);
                                var AccessBank_Gateway = new AccessBankGateway(LogFile);
                                //Check Whether Customer Exist First 
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Req-Data " + MessageId, AccessReq.Data2 + "." + AccessReq.Data3);
                                var Accesscustinforeq = await AccessBank_Gateway.CustomerAccountStatusRequestAsync(new AccessBankGateway.Access_AccountstatusrequestModel
                                {
                                    Post_Url = AccessReq.Data2,
                                    PostData = AccessReq.Data3,
                                });
                                if (Accesscustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(AccessReq.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, Accesscustinforeq.respdata);
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response-Info " + MessageId, Accesscustinforeq.RespMessage);
                                if (Accesscustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = Accesscustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(AccessReq.Code, 9, "", Accesscustinforeq.RespMessage, Accesscustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, Accesscustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchRespA = new APIInCreditPaymentFeedBackResponse();
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(AccessReq.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }
                                //Post Txns   
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_CBS " + MessageId, AccessReq.Data4 + Environment.NewLine + AccessReq.Data5);
                                var AccessResult = await AccessBank_Gateway.PostTxnToCBSAsync(new AccessBankGateway.Access_PaymentRequestModel
                                {
                                    Post_Url = AccessReq.Data4,
                                    PostData = AccessReq.Data5,
                                });
                                if (AccessResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = AccessResult.RespStatus;
                                resp.RespMessage = AccessResult.RespMessage;
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, AccessResult.RespMessage);
                                if (AccessResult.RespStatus == 0)
                                {
                                    //(int code, int Status, string CBSRef, string CBSMessage)
                                    var update = db.RndpsRepository.UpdatePostingStatus(AccessReq.Code, 1, AccessResult.MsgId, AccessResult.RespMessage, AccessResult.respdata);
                                    resp.RespStatus = 0; resp.RespMessage = AccessResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = AccessResult.RespMessage == null ? AccessResult.RespMessage : "ACSC",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(AccessReq.Code, 2, AccessResult.MsgId, AccessResult.RespMessage, AccessResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = AccessResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 20://AB Bank
                            try
                            {
                                var ABModel = await db.RndpsRepository.GetABBankPostData(MessageId);
                                if (ABModel == null)
                                    throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                if (ABModel.RespStatus > 0)
                                    throw new Exception(ABModel.RespMessage + " MsgId-" + MessageId);
                                var ABBank_Gateway = new ABBankGateway(LogFile);
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust_Info " + MessageId, ABModel.Data2+ " "+ABModel.Data3+ " "+ ABModel.Data4 + " " + ABModel.Data5); 
                                var ABcustinforeq = await ABBank_Gateway.CustomerAccountStatusRequestAsync(new ABBankGateway.AB_PaymentRequestModel
                                {
                                    TxnId = MessageId,
                                    token = ABModel.Data2,
                                    AccUrl = ABModel.Data4,
                                    AccData = ABModel.Data5,

                                });
                                if (ABcustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(ABModel.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, ABcustinforeq.respdata);
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response-Info " + MessageId, ABcustinforeq.RespMessage);
                                if (ABcustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = ABcustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(ABModel.Code, 9, "", ABcustinforeq.RespMessage, ABcustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, ABcustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchRespA = new APIInCreditPaymentFeedBackResponse();
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(ABModel.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }
                                //Post Txns    
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_CBS " + MessageId, ABModel.Data6+ Environment.NewLine +ABModel.Data7);
                                var ABPostResult = await ABBank_Gateway.PostTxnToCBSAsync(new ABBankGateway.AB_PaymentRequestModel
                                {
                                    TxnId = MessageId,
                                    token = ABModel.Data2,
                                    PostUrl = ABModel.Data6,
                                    PostData = ABModel.Data7
                                });
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "RECIEVED");
                                if (ABPostResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = ABPostResult.RespStatus;
                                resp.RespMessage = ABPostResult.RespMessage;
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, ABPostResult.RespMessage);
                                if (ABPostResult.RespStatus == 0)
                                {
                                    //(int code, int Status, string CBSRef, string CBSMessage)
                                    var update = db.RndpsRepository.UpdatePostingStatus(ABModel.Code, 1, ABPostResult.status_code.ToString(), ABPostResult.RespMessage, ABPostResult.respdata);
                                    resp.RespStatus = 0; resp.RespMessage = ABPostResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = ABPostResult.RespMessage == null ? ABPostResult.RespMessage : "ACSC",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(ABModel.Code, 2, ABPostResult.status_code.ToString(), ABPostResult.RespMessage, ABPostResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = ABPostResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 30://Coge                            
                            try
                            {
                                var CogeCreditReq = await db.RndpsRepository.GetCogeData(MessageId);
                                if (CogeCreditReq == null)
                                    throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                if (CogeCreditReq.RespStatus > 0)
                                    throw new Exception(CogeCreditReq.RespMessage + " MsgId-" + MessageId);
                                var Coge_GateWay = new CogeGateWay(LogFile);

                                var Cogecustinforeq = await Coge_GateWay.CustomerAccountStatusRequestAsync(new CogeGateWay.Coge_PaymentRequestModel
                                {
                                    reference_number = CogeCreditReq.Data1,
                                    LoginData = CogeCreditReq.Data7,
                                    LoginUrl = CogeCreditReq.Data6,
                                    //AccUrl = CogeCreditReq.Data8 + "/" + CogeCreditReq.Data9.Trim(),
                                    AccData = CogeCreditReq.Data3,

                                });
                                if (Cogecustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(CogeCreditReq.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, Cogecustinforeq.respdata+Environment.NewLine +Cogecustinforeq.RespMessage);

                                if (Cogecustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = Cogecustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(CogeCreditReq.Code, 9, "", Cogecustinforeq.RespMessage, Cogecustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, Cogecustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchRespA = new APIInCreditPaymentFeedBackResponse();
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(CogeCreditReq.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    }
                                }
                                //Post Txns     
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_CBS " + MessageId, CogeCreditReq.Data4+ " "+ CogeCreditReq.Data5);
                                var CogeResult = await Coge_GateWay.PostTxnToCBSAsync(new CogeGateWay.Coge_PaymentRequestModel
                                {
                                    reference_number = CogeCreditReq.Data1,
                                    PostUrl = CogeCreditReq.Data4,
                                    PostData = CogeCreditReq.Data5,
                                    LoginData = CogeCreditReq.Data7,
                                    LoginUrl = CogeCreditReq.Data6
                                });
                                if (CogeResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = CogeResult.RespStatus;
                                resp.RespMessage = CogeResult.RespMessage;
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, CogeResult.RespMessage);
                                if (CogeResult.RespStatus == 0)
                                {
                                    //(int code, int Status, string CBSRef, string CBSMessage)
                                    var update = db.RndpsRepository.UpdatePostingStatus(CogeCreditReq.Code, 1, CogeResult.transaction_id, CogeResult.RespMessage, CogeResult.respdata);
                                    resp.RespStatus = 0; resp.RespMessage = CogeCreditReq.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = CogeResult.RespMessage == null ? CogeResult.RespMessage : "ACSC",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(CogeCreditReq.Code, 2, CogeResult.transaction_id, CogeResult.RespMessage, CogeResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = CogeResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 35://NCBA
                            try
                            {
                                var NCBA_Gateway = new NCBAGateway(LogFile);
                                //Temp Upload Data
                                var ValidateData_NCBA = await db.RndpsRepository.GetNCBAPostData(MessageId, "9999999");
                                if (ValidateData_NCBA == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Transfer Data Loading Issue- MsgId-" + MessageId;
                                    await db.RndpsRepository.UpdatePostingStatus(35, 2, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Transfer Data Loading " + MessageId, resp.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    var SessionData = await db.RndpsRepository.GetNCBAPostCBSSett();
                                    if (SessionData == null)
                                    {
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "CBS Configuration is Null- MsgId-" + MessageId;
                                        await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 2, "", resp.RespMessage, resp.RespMessage);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetNCBAPostCBSSett " + MessageId, resp.RespMessage);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }
                                    else
                                    {
                                        if (SessionData.RespStatus > 0)
                                        {
                                            resp.RespStatus = 1;
                                            resp.RespMessage = "CBS Configuration " + SessionData.RespMessage + "-Not Posted for MsgId-" + MessageId;
                                            await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 2, "", resp.RespMessage, resp.RespMessage);
                                            datapr = new APIInCreditPaymentFeedbackRequest
                                            {
                                                OrgnlInstrId = InstrId,
                                                OrgnlEndToEndId = EndToEndId,
                                                OrgnlTxId = TxId,
                                                TxSts = "RJCT",
                                                StsId = "",
                                            };
                                            Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetNCBAPostCBSSett " + MessageId, resp.RespMessage);
                                            Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                            await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                            Log.Infor(LogFile, "==================END=================================================== ", "");
                                            return resp;
                                        }
                                        else if (string.IsNullOrEmpty(SessionData.Data1))
                                        {
                                            resp.RespStatus = 1;
                                            resp.RespMessage = "CBS Configuration CBS_USER is Null-Not Posted for MsgId-" + MessageId;
                                            await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 2, "", resp.RespMessage, resp.RespMessage);
                                            datapr = new APIInCreditPaymentFeedbackRequest
                                            {
                                                OrgnlInstrId = InstrId,
                                                OrgnlEndToEndId = EndToEndId,
                                                OrgnlTxId = TxId,
                                                TxSts = "RJCT",
                                                StsId = "",
                                            };
                                            Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetNCBAPostCBSSett " + MessageId, resp.RespMessage);
                                            Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                            await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                            Log.Infor(LogFile, "==================END=================================================== ", "");
                                            return resp;
                                        }
                                        else if (string.IsNullOrEmpty(SessionData.Data2))
                                        {
                                            resp.RespStatus = 1;
                                            resp.RespMessage = "CBS Configuration CBS_PWD is Null-Not Posted for MsgId-" + MessageId;
                                            await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                            datapr = new APIInCreditPaymentFeedbackRequest
                                            {
                                                OrgnlInstrId = InstrId,
                                                OrgnlEndToEndId = EndToEndId,
                                                OrgnlTxId = TxId,
                                                TxSts = "RJCT",
                                                StsId = "",
                                            };
                                            Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetNCBAPostCBSSett " + MessageId, resp.RespMessage);
                                            Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                            await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                            Log.Infor(LogFile, "==================END=================================================== ", "");
                                            return resp;
                                        }
                                    }

                                    var NCBASessionReq = new NCBA_SessionResponseModel();
                                    if (string.IsNullOrEmpty(SessionData.Data6))
                                    {
                                        //Query a fresh
                                        NCBASessionReq = await NCBA_Gateway.GetSessionIdAsync(new NCBA_SessionRequestModel
                                        {
                                            Username = SessionData.Data1,
                                            Password = SessionData.Data2,
                                            PostUrl = SessionData.Data3,
                                        });
                                    }
                                   else if(SessionData.Data8=="1") //check if expired 
                                    {
                                        //Query a fresh
                                        NCBASessionReq = await NCBA_Gateway.GetSessionIdAsync(new NCBA_SessionRequestModel
                                        {
                                            Username = SessionData.Data1,
                                            Password = SessionData.Data2,
                                            PostUrl = SessionData.Data3,
                                        });
                                    }
                                    else
                                    {
                                        NCBASessionReq = new NCBA_SessionResponseModel
                                        {
                                            CreateSessionRespone = new CreateSessionRespone
                                            {
                                                sessionId = SessionData.Data6,
                                                sessionExpiry= SessionData.Data7,
                                                Status= "SUCCESS"
                                            },
                                            RespStatus=0,
                                            RespMessage= "SUCCESS"
                                        }; 
                                    }

                                    if (NCBASessionReq == null) //Null
                                    {
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "Failed to get Session Detail from CBS->" + MessageId;
                                        await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-NCBASessionReq " + MessageId, resp.RespMessage);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }
                                    else if (NCBASessionReq.RespStatus > 0)
                                    {
                                        //throw new Exception(NCBASessionReq.RespMessage + " MsgId-" + MessageId);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = NCBASessionReq.RespMessage + "->" + MessageId;
                                        await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-NCBASessionReq " + MessageId, resp.RespMessage);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }
                                    else if (NCBASessionReq.CreateSessionRespone == null)
                                    {
                                        //throw new Exception(" Null Session Response MsgId-" + MessageId);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "Null CreateSessionRespone->" + MessageId;
                                        await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-NCBASessionReq " + MessageId, resp.RespMessage);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }

                                    //Get Acount Validation and Upload Data
                                    var NCBAModel = await db.RndpsRepository.GetNCBAPostData(MessageId, NCBASessionReq.CreateSessionRespone.sessionId);
                                    if (NCBAModel == null)
                                    {
                                        //throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "Null Post Data GetNCBAPostData->" + MessageId;
                                        await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetNCBAPostData " + MessageId, resp.RespMessage);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }
                                    if (NCBAModel.RespStatus > 0)
                                    {
                                        //throw new Exception(NCBAModel.RespMessage + " MsgId-" + MessageId);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = NCBAModel.RespMessage + " MsgId-" + MessageId;
                                        await db.RndpsRepository.UpdatePostingStatus(ValidateData_NCBA.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetNCBAPostData " + MessageId, resp.RespMessage);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }

                                    var NCBAcustinforeq = await NCBA_Gateway.CustomerAccountStatusRequestAsync(new NCBAGateway.NCBA_ValidateAccountReqModel
                                    {
                                        PostUrl = NCBAModel.Data2,
                                        PostData = NCBAModel.Data3,
                                        SessionId = NCBASessionReq.CreateSessionRespone.sessionId,
                                        //CertPathpfx_ = SessionData.Data4,
                                        //CertPwdpfx_ = SessionData.Data5,
                                    });
                                    if (NCBAcustinforeq == null)
                                    {
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "No Response from CBS";
                                        var update = db.RndpsRepository.UpdatePostingStatus(NCBAModel.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }
                                    //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, NCBAcustinforeq.respdata);
                                    //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response-Info " + MessageId, NCBAcustinforeq.RespMessage);
                                    if (NCBAcustinforeq.RespStatus > 0)
                                    {
                                        resp.RespStatus = 1;
                                        resp.RespMessage = NCBAcustinforeq.RespMessage;
                                        var update = db.RndpsRepository.UpdatePostingStatus(NCBAModel.Code, 9, "", NCBAcustinforeq.RespMessage, NCBAcustinforeq.respdata);
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, NCBAcustinforeq.RespMessage);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        return resp;
                                    }
                                    else
                                    {
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "ACSC",
                                            StsId = "",
                                        };
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                        var RswitchRespA = new APIInCreditPaymentFeedBackResponse();
                                        RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                        if (RswitchRespA.RespStatus > 0)
                                        {
                                            resp.RespStatus = RswitchRespA.RespStatus;
                                            resp.RespMessage = RswitchRespA.RespMessage;
                                            string respojsonData = JsonConvert.SerializeObject(datapr);
                                            Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                            Log.Infor(LogFile, "==================END=================================================== ", "");
                                            var update = db.RndpsRepository.UpdatePostingStatus(NCBAModel.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                            return resp;
                                        };
                                    }
                                    //Post Txns    
                                    //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_CBS " + MessageId, NCBAModel.Data6 + "->" + NCBAModel.Data7);
                                    var NCBAPostResult = await NCBA_Gateway.PostTxnToCBSAsync(new NCBAGateway.NCBA_PostIncomingTransferRequestModel
                                    {

                                        PostUrl = NCBAModel.Data4,
                                        PostData = NCBAModel.Data5,
                                        SessionId = NCBASessionReq.CreateSessionRespone.sessionId
                                    });
                                    //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "RECIEVED");
                                    if (NCBAPostResult == null)
                                    {
                                        Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "Null Response from CBS");
                                        var update = db.RndpsRepository.UpdatePostingStatus(NCBAModel.Code, 2, "Failed", "Null Response from CBS", NCBAPostResult.respdata);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = "Null Response from CBS";
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                    }
                                    else
                                    {
                                        resp.RespStatus = NCBAPostResult.RespStatus;
                                        resp.RespMessage = NCBAPostResult.RespMessage;
                                        //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, NCBAPostResult.RespMessage);
                                        if (NCBAPostResult.RespStatus == 0)
                                        {
                                            //(int code, int Status, string CBSRef, string CBSMessage)
                                            var update = db.RndpsRepository.UpdatePostingStatus(NCBAModel.Code, 1, NCBAPostResult.PostIncomingTransferResponse.PostIncomingTransferResult.Reference, NCBAPostResult.PostIncomingTransferResponse.AuthInfo.COMMENTS, NCBAPostResult.respdata);
                                            resp.RespStatus = 0; resp.RespMessage = NCBAPostResult.RespMessage;
                                            datapr = new APIInCreditPaymentFeedbackRequest
                                            {
                                                OrgnlInstrId = InstrId,
                                                OrgnlEndToEndId = EndToEndId,
                                                OrgnlTxId = TxId,
                                                TxSts = NCBAPostResult.RespMessage == null || NCBAPostResult.RespMessage == "" ? NCBAPostResult.RespMessage : "ACSC",
                                                StsId = "",
                                            };
                                        }
                                        else
                                        {
                                            var update = db.RndpsRepository.UpdatePostingStatus(NCBAModel.Code, 2, "Failed", NCBAPostResult.PostIncomingTransferResponse.AuthInfo.COMMENTS, NCBAPostResult.respdata);
                                            resp.RespStatus = 1;
                                            resp.RespMessage = NCBAPostResult.RespMessage;
                                            datapr = new APIInCreditPaymentFeedbackRequest
                                            {
                                                OrgnlInstrId = InstrId,
                                                OrgnlEndToEndId = EndToEndId,
                                                OrgnlTxId = TxId,
                                                TxSts = "RJCT",
                                                StsId = "",
                                            };
                                        };
                                    }
                                }
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 44://BPR
                            try
                            {
                                var BPR_Gateway = new BPRGateway(LogFile);
                                //Get  Upload Data
                                var PostData = await db.RndpsRepository.GetBPRPostData(MessageId);
                                //PYMT_CUSTINFO_CALLBACK as Data2, CustInfodata as Data3,PYMT_IN_CALLBACK as Data4,CBSPostJson as Data5,CBS_USER as Data6,CBS_PWD as Data7
                                if (PostData == null)
                                {
                                    //throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null Post Data GetBPRPostData->" + MessageId;
                                    await db.RndpsRepository.UpdatePostingStatus(44, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetNCBAPostData " + MessageId, resp.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else if (PostData.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = PostData.RespMessage + " MsgId-" + MessageId;
                                    await db.RndpsRepository.UpdatePostingStatus(PostData.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetBPRPostData " + MessageId, resp.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                //Validate Customer Account
                                //PYMT_CUSTINFO_CALLBACK as Data2||CustInfodata as Data3||CBS_USER as Data6||CBS_PWD as Data7
                                var BPRcustinforeq = await BPR_Gateway.CustomerAccountStatusRequestAsync(PostData.Data3, PostData.Data6, PostData.Data7, PostData.Data2);
                                if (BPRcustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, BPRcustinforeq.respdata);
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response-Info " + MessageId, BPRcustinforeq.RespMessage);
                                if (BPRcustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = BPRcustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 9, "", BPRcustinforeq.RespMessage, BPRcustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, BPRcustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    APIInCreditPaymentFeedBackResponse RswitchRespA = null;
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }
                                //Post Txns    
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_CBS " + MessageId, PostData.Data5);
                                //PYMT_IN_CALLBACK as Data4||CBSPostJson as Data5||CBS_USER as Data6||CBS_PWD as Data7
                                var SendToCBSResult = await BPR_Gateway.PostTxnToCBSAsync(PostData.Data5, PostData.Data6, PostData.Data7, PostData.Data4);
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "RECIEVED");
                                if (SendToCBSResult == null)
                                {
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "Null Response from CBS");
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 2, "Failed", "Null Response from CBS", SendToCBSResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null Response from CBS";
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    resp.RespStatus = SendToCBSResult.RespStatus;
                                    resp.RespMessage = SendToCBSResult.RespMessage;
                                    //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, SendToCBSResult.RespMessage);
                                    if (SendToCBSResult.RespStatus == 0) //Success
                                    {
                                        var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 1, SendToCBSResult.responsePayload.transactionInfo.transactionID, SendToCBSResult.RespMessage, SendToCBSResult.respdata);
                                        resp.RespStatus = 0;
                                        resp.RespMessage = SendToCBSResult.RespMessage;
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = SendToCBSResult.RespMessage == null || SendToCBSResult.RespMessage == "" ? SendToCBSResult.RespMessage : "ACSC",
                                            StsId = "",
                                        };
                                    }
                                    else
                                    {
                                        var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 2, "Failed", SendToCBSResult.RespMessage, SendToCBSResult.respdata);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = SendToCBSResult.RespMessage;
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 75://Zigama
                            try
                            {
                                var ZCSSModel = await db.RndpsRepository.GetZigamaData(MessageId);
                                if (ZCSSModel == null)
                                    throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                if (ZCSSModel.RespStatus > 0)
                                    throw new Exception(ZCSSModel.RespMessage + " MsgId-" + MessageId);
                                var Zigama_Gateway = new ZigamaGateway(LogFile);

                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Login-Info-Req-Data " + MessageId, ZCSSModel.Data2 + Environment.NewLine + ZCSSModel.Data3);
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Req-Data " + MessageId, ZCSSModel.Data4 + Environment.NewLine + ZCSSModel.Data5);
                                //Check Whether Customer Exist First 
                                var ZCSScustinforeq = await Zigama_Gateway.CustomerAccountStatusRequestAsync(new ZigamaGateway.ZCSS_PaymentRequestModel
                                {
                                    TxnId = MessageId,
                                    LoginData = ZCSSModel.Data3,
                                    AccUrl = ZCSSModel.Data4 + "=" + ZCSSModel.Data5.Trim(),
                                    AccData = ZCSSModel.Data5,
                                    CertPathpfx_ = ZCSSModel.Data8,
                                    CertPwdpfx_ = ZCSSModel.Data9,
                                });
                                if (ZCSScustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(ZCSSModel.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, ZCSScustinforeq.respdata);
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response-Info " + MessageId, ZCSScustinforeq.RespMessage);
                                if (ZCSScustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = ZCSScustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(ZCSSModel.Code, 9, "", ZCSScustinforeq.RespMessage, ZCSScustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, ZCSScustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchRespA = new APIInCreditPaymentFeedBackResponse();
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(ZCSSModel.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }
                                //Post Txns    
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_CBS " + MessageId, ZCSSModel.Data6 + Environment.NewLine + ZCSSModel.Data7);
                                var ZCSSPostResult = await Zigama_Gateway.PostTxnToCBSAsync(new ZigamaGateway.ZCSS_PaymentRequestModel
                                {
                                    TxnId = MessageId,
                                    LoginData = ZCSSModel.Data3,
                                    PostUrl = ZCSSModel.Data6,
                                    PostData = ZCSSModel.Data7,
                                    CertPathpfx_ = ZCSSModel.Data8,
                                    CertPwdpfx_ = ZCSSModel.Data9,
                                });
                                if (ZCSSPostResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = ZCSSPostResult.RespStatus;
                                resp.RespMessage = ZCSSPostResult.RespMessage;
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, ZCSSPostResult.RespMessage);
                                if (ZCSSPostResult.RespStatus == 0)
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(ZCSSModel.Code, 1, ZCSSPostResult.TransactionReference, ZCSSPostResult.RespMessage, ZCSSPostResult.respdata);
                                    resp.RespStatus = 0; resp.RespMessage = ZCSSPostResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = ZCSSPostResult.RespMessage == null ? ZCSSPostResult.RespMessage : "ACSC",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(ZCSSModel.Code, 2, ZCSSPostResult.TransactionReference, ZCSSPostResult.RespMessage, ZCSSPostResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = ZCSSPostResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 76://BOA
                            try
                            {
                                var BOAModel = await db.RndpsRepository.GetBOAPostingData(MessageId);
                                if (BOAModel == null)
                                    throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                if (BOAModel.RespStatus > 0)
                                    throw new Exception(BOAModel.RespMessage + " MsgId-" + MessageId);
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Req-Data " + MessageId, BOAModel.Data4 + Environment.NewLine + BOAModel.Data5);
                                var BOA_Gateway = new BOAGateway(LogFile);
                                //Check Whether Customer Exist First 
                                var Boacustinforeq = await BOA_Gateway.CustomerAccountStatusRequestAsync(new BOAGateway.BOAPaymentRequestModel
                                {
                                    TxnId = MessageId,
                                    AccUrl = BOAModel.Data4,
                                    AccData = BOAModel.Data5,
                                    PostUrl = BOAModel.Data6,
                                    PostData = BOAModel.Data7
                                });
                                if (Boacustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(BOAModel.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, Boacustinforeq.respdata);
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response-Info " + MessageId, Boacustinforeq.RespMessage);
                                if (Boacustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = Boacustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(BOAModel.Code, 9, "", Boacustinforeq.RespMessage, Boacustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, Boacustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchRespA = new APIInCreditPaymentFeedBackResponse();
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(BOAModel.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }
                                //Post Txns    
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback_CBS_Data " + MessageId, BOAModel.Data6 + Environment.NewLine + BOAModel.Data7);
                                var BOAPostResult = await BOA_Gateway.PostTxnToCBSAsync(new BOAGateway.BOAPaymentRequestModel
                                {
                                    TxnId = MessageId,
                                    AccUrl = BOAModel.Data4,
                                    AccData = BOAModel.Data5,
                                    PostUrl = BOAModel.Data6,
                                    PostData = BOAModel.Data7
                                });
                                if (BOAPostResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = BOAPostResult.RespStatus;
                                resp.RespMessage = BOAPostResult.RespMessage;
                                Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, BOAPostResult.RespMessage);
                                if (BOAPostResult.RespStatus == 0)
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(BOAModel.Code, 1, BOAPostResult.nooper_ref, BOAPostResult.RespMessage, BOAPostResult.respdata);
                                    resp.RespStatus = 0; resp.RespMessage = BOAPostResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(BOAModel.Code, 2, BOAPostResult.nooper_ref, BOAPostResult.RespMessage, BOAPostResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = BOAPostResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 78://MTN code 078
                            try
                            {
                                var PostDataMTN = await db.RndpsRepository.GetMTNPostData(MessageId);
                                if (PostDataMTN == null)
                                    throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                if (PostDataMTN.RespStatus > 0)
                                    throw new Exception(PostDataMTN.RespMessage + " MsgId-" + MessageId);
                                var MTN_Gateway = new MTNGateway(LogFile);
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Req-Data " + MessageId, PostDataMTN.Data7+Environment.NewLine+ PostDataMTN.Data8);
                                //Check Whether Customer Exist First 
                                var custinforeq = await MTN_Gateway.ProcessTransactionStatusRequest(new MTNGateway.MTN_gettransactionstatusrequestModel
                                {
                                    MTN_Url = PostDataMTN.Data7,
                                    MTN_Username = PostDataMTN.Data2,
                                    MTN_Password = PostDataMTN.Data3,
                                    CertPathpfx_ = PostDataMTN.Data4,
                                    CertPwdpfx_ = PostDataMTN.Data5,
                                    MTN_jsonData = PostDataMTN.Data8,
                                });
                                if (custinforeq == null)
                                {
                                    resp.RespStatus = 1; resp.RespMessage = "No Response from ECW";
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostDataMTN.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, custinforeq.respdata + Environment.NewLine + custinforeq.RespMessage);
                                if (custinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1; resp.RespMessage = custinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostDataMTN.Code, 9, "", custinforeq.RespMessage, custinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, custinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchResp = new APIInCreditPaymentFeedBackResponse();
                                    RswitchResp = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchResp.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchResp.RespStatus;
                                        resp.RespMessage = RswitchResp.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(RswitchResp);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchResp.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(PostDataMTN.Code, 3, "", "RSWITCH_" + RswitchResp.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }

                                //Post Txns  
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_ECW " + MessageId, PostDataMTN.Data1 + Environment.NewLine + PostDataMTN.Data6);
                                var MTNResult = await MTN_Gateway.Receiving_Money_from_Providers_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                                {
                                    MTN_Url = PostDataMTN.Data1,
                                    MTN_Username = PostDataMTN.Data2,
                                    MTN_Password = PostDataMTN.Data3,
                                    CertPathpfx_ = PostDataMTN.Data4,
                                    CertPwdpfx_ = PostDataMTN.Data5,
                                    MTN_jsonData = PostDataMTN.Data6,
                                });
                                if (MTNResult == null)
                                    throw new Exception("Null Response from MTN");
                                resp.RespStatus = MTNResult.RespStatus;
                                resp.RespMessage = MTNResult.RespMessage;
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_ECW_STAT " + MessageId, MTNResult.RespMessage);
                                if (MTNResult.RespStatus == 0)
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostDataMTN.Code, 1, MTNResult.MsgId, MTNResult.RespMessage, MTNResult.respdata);
                                    resp.RespStatus = 0; resp.RespMessage = MTNResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = MTNResult.TxSts == null ? MTNResult.TxSts : "ACSC",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostDataMTN.Code, 2, MTNResult.MsgId, MTNResult.RespMessage, MTNResult.respdata);
                                    resp.RespStatus = 1; resp.RespMessage = MTNResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 80://UNGUKA
                            try
                            {
                                var Unguka_Gateway = new UngukaGateway(LogFile);
                                //Get Acount Validation and Upload Data
                                var UngukaModel = await db.RndpsRepository.GetUngukaPostData(MessageId);
                                var Ungukacustinforeq = await Unguka_Gateway.CBSAPIRequestAsync(new UngukaGateway.UngukaALLRequestModel
                                {
                                    PostUrl = UngukaModel.Data2,
                                    PostData = UngukaModel.Data3,
                                    Action = 1
                                });
                                if (Ungukacustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(UngukaModel.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Callback.CustInfoResponse " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Callback.SENDSTATUSBACKRSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    return resp;
                                }
                                else if (Ungukacustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = Ungukacustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(UngukaModel.Code, 9, "", Ungukacustinforeq.RespMessage, Ungukacustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Callback.CustInfoResponse " + MessageId, Ungukacustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Callback.SENDSTATUSBACKRSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Callback.SENDSTATUSBACKRSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchRespA = new APIInCreditPaymentFeedBackResponse();
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Callback.SENDSTATUSBACKRSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        var update = db.RndpsRepository.UpdatePostingStatus(UngukaModel.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }
                                //Post Txns
                                var UngukaPostResult = await Unguka_Gateway.CBSAPIRequestAsync(new UngukaGateway.UngukaALLRequestModel
                                {

                                    PostUrl = UngukaModel.Data4,
                                    PostData = UngukaModel.Data5, 
                                    Action=2
                                });
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "RECIEVED");
                                if (UngukaPostResult == null)
                                {
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Callback.CBSRESPONSE " + MessageId, "Null Response from CBS");
                                    var update = db.RndpsRepository.UpdatePostingStatus(UngukaModel.Code, 2, "Failed", "Null Response from CBS", UngukaPostResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null Response from CBS";
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    resp.RespStatus = UngukaPostResult.RespStatus;
                                    resp.RespMessage = UngukaPostResult.RespMessage;
                                     if (UngukaPostResult.RespStatus == 0)
                                    {
                                        //(int code, int Status, string CBSRef, string CBSMessage)
                                        var update = db.RndpsRepository.UpdatePostingStatus(UngukaModel.Code, 1, UngukaPostResult.cbsReference, UngukaPostResult.responseMessage, UngukaPostResult.respdata);
                                        resp.RespStatus = 0; resp.RespMessage = UngukaPostResult.RespMessage;
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = UngukaPostResult.RespMessage == null || UngukaPostResult.RespMessage == "" ? UngukaPostResult.RespMessage : "ACSC",
                                            StsId = "",
                                        };
                                    }
                                    else
                                    {
                                        var update = db.RndpsRepository.UpdatePostingStatus(UngukaModel.Code, 2, "Failed-"+ UngukaPostResult.responseCode, UngukaPostResult.responseMessage, UngukaPostResult.respdata);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = UngukaPostResult.RespMessage;
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                    };
                                }
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer.Pac008.Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            finally
                            {
                                Log.Infor(LogFile, "==========================END==========================", "");
                            }
                            break;
                        case 90://USACCO
                            try
                            {
                                var UsaccoGateway = new UsaccoGateway(LogFile);
                                //Get  Upload Data
                                var PostData = await db.RndpsRepository.GetUsaccoPostData(MessageId);
                                if (PostData == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null Post Data GetUsaccoPostData->" + MessageId;
                                    await db.RndpsRepository.UpdatePostingStatus(90, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetUsaccoPostData " + MessageId, resp.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else if (PostData.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = PostData.RespMessage + " MsgId-" + MessageId;
                                    await db.RndpsRepository.UpdatePostingStatus(PostData.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-GetUsaccoPostData " + MessageId, resp.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                //Validate Customer Account
                                //PYMT_CUSTINFO_CALLBACK as Data2||CustInfodata as Data3||CBS_USER as Data8||CBS_PWD as Data9
                                var USaccocustinforeq = await UsaccoGateway.CustomerAccountStatusRequestAsync(
                                    new UsaccoGateway.UsaccoALLRequestModel
                                    {
                                        PostUrl = PostData.Data3,
                                        PostData = "",
                                        CBSUser = PostData.Data8,
                                        CBSPwd = PostData.Data9
                                    });

                                if (USaccocustinforeq == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, USaccocustinforeq.respdata);
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response-Info " + MessageId, USaccocustinforeq.RespMessage);
                                if (USaccocustinforeq.RespStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = USaccocustinforeq.RespMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 9, "", USaccocustinforeq.RespMessage, USaccocustinforeq.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, USaccocustinforeq.RespMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    APIInCreditPaymentFeedBackResponse RswitchRespA = null;
                                    RswitchRespA = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchRespA.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchRespA.RespStatus;
                                        resp.RespMessage = RswitchRespA.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchRespA.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 3, "", RswitchRespA.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }
                                //Post Txns    
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_TO_CBS " + MessageId, PostData.Data5);
                                //PYMT_IN_CALLBACK as Data4||CBSPostJson as Data5||CBS_USER as Data6||CBS_PWD as Data7
                                var SendToCBSResult = await UsaccoGateway.PostTxnToCBSAsync(
                                    new UsaccoGateway.UsaccoALLRequestModel
                                    {
                                        PostUrl = PostData.Data4,
                                        PostData = PostData.Data5,
                                        CBSUser = PostData.Data8,
                                        CBSPwd = PostData.Data9
                                    });
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "RECIEVED");
                                if (SendToCBSResult == null)
                                {
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "Null Response from CBS");
                                    var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 2, "Failed", "Null Response from CBS", SendToCBSResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "Null Response from CBS";
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    resp.RespStatus = SendToCBSResult.RespStatus;
                                    resp.RespMessage = SendToCBSResult.RespMessage;
                                    //string ResultjsonString = JsonConvert.SerializeObject(SendToCBSResult); 
                                    //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, ResultjsonString);
                                    if (SendToCBSResult.RespStatus == 0) //Success
                                    {
                                        var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 1, SendToCBSResult.transferId.ToString(), SendToCBSResult.RespMessage, SendToCBSResult.respdata);
                                        resp.RespStatus = 0;
                                        resp.RespMessage = SendToCBSResult.RespMessage;
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = SendToCBSResult.RespMessage == null || SendToCBSResult.RespMessage == "" ? SendToCBSResult.RespMessage : "ACSC",
                                            StsId = "",
                                        };
                                    }
                                    else
                                    {
                                        var update = db.RndpsRepository.UpdatePostingStatus(PostData.Code, 2, "Failed", SendToCBSResult.RespMessage, SendToCBSResult.respdata);
                                        resp.RespStatus = 1;
                                        resp.RespMessage = SendToCBSResult.RespMessage;
                                        datapr = new APIInCreditPaymentFeedbackRequest
                                        {
                                            OrgnlInstrId = InstrId,
                                            OrgnlEndToEndId = EndToEndId,
                                            OrgnlTxId = TxId,
                                            TxSts = "RJCT",
                                            StsId = "",
                                        };
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        case 602://COPEDU
                            try
                            {
                                var CopeduReq = await db.RndpsRepository.GetCopeduPostData(MessageId);
                                if (CopeduReq == null)
                                    throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                                if (CopeduReq.RespStatus > 0)
                                    throw new Exception(CopeduReq.RespMessage + " MsgId-" + MessageId);
                                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Req-Data " + MessageId, CopeduReq.Data2 + Environment.NewLine + CopeduReq.Data3);
                                //Check Whether Customer Exist First
                                var Copedu_Gateway = new CopeduGateway(LogFile);
                                var custinforeqCopedu = await Copedu_Gateway.CustomeraccountStatusRequestAsync(new CopeduGateway.Copedu_AccountstatusrequestModel
                                {
                                    Post_Url = CopeduReq.Data2,
                                    PostData = CopeduReq.Data3,
                                });
                                if (custinforeqCopedu == null)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = "No Response from CBS";
                                    var update = db.RndpsRepository.UpdatePostingStatus(CopeduReq.Code, 9, "", resp.RespMessage, resp.RespMessage);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, "Customer Data Not Found");
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Resp " + MessageId, custinforeqCopedu.respdata + Environment.NewLine + custinforeqCopedu.respMessage);
                                if (custinforeqCopedu.respStatus > 0)
                                {
                                    resp.RespStatus = 1;
                                    resp.RespMessage = custinforeqCopedu.respMessage;
                                    var update = db.RndpsRepository.UpdatePostingStatus(CopeduReq.Code, 9, "", custinforeqCopedu.respMessage, custinforeqCopedu.respdata);
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                    Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-Cust-Info-Response " + MessageId, custinforeqCopedu.respMessage);
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    Log.Infor(LogFile, "==================END=================================================== ", "");
                                    return resp;
                                }
                                else
                                {
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "ACSC",
                                        StsId = "",
                                    };
                                    Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, datapr.TxSts);
                                    var RswitchResp = new APIInCreditPaymentFeedBackResponse();
                                    RswitchResp = await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                                    if (RswitchResp.RespStatus > 0)
                                    {
                                        resp.RespStatus = RswitchResp.RespStatus;
                                        resp.RespMessage = RswitchResp.RespMessage;
                                        string respojsonData = JsonConvert.SerializeObject(datapr);
                                        Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-SEND_STATUS_BACK_RSWITCH " + MessageId, RswitchResp.RespMessage);
                                        Log.Infor(LogFile, "==================END=================================================== ", "");
                                        var update = db.RndpsRepository.UpdatePostingStatus(CopeduReq.Code, 3, "", RswitchResp.RespMessage, respojsonData);
                                        return resp;
                                    };
                                }

                                //Post Txns   
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback_CBS_Request " + MessageId, CopeduReq.Data4 + Environment.NewLine + CopeduReq.Data5);
                                var CopeduResult = await Copedu_Gateway.PostTxnToCBSAsync(new CopeduGateway.Copedu_PaymentRequestModel
                                {
                                    Post_Url = CopeduReq.Data4,
                                    PostData = CopeduReq.Data5,
                                });
                                Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM CBS " + MessageId, "RECIEVED");
                                if (CopeduResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = CopeduResult.RespStatus;
                                resp.RespMessage = CopeduResult.RespMessage;
                                //Log.Infor(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008_callback-RESPONSE_FROM_CBS_STAT " + MessageId, CopeduResult.RespMessage);
                                if (CopeduResult.RespStatus == 0)
                                {
                                    //(int code, int Status, string CBSRef, string CBSMessage)
                                    var update = db.RndpsRepository.UpdatePostingStatus(CopeduReq.Code, 1, MessageId, CopeduResult.RespMessage, CopeduResult.respdata);
                                    resp.RespStatus = 0; resp.RespMessage = CopeduResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = CopeduResult.RespMessage == null ? CopeduResult.RespMessage : "ACSC",
                                        StsId = "",
                                    };
                                }
                                else
                                {
                                    var update = db.RndpsRepository.UpdatePostingStatus(CopeduReq.Code, 2, MessageId, CopeduResult.RespMessage, CopeduResult.respdata);
                                    resp.RespStatus = 1;
                                    resp.RespMessage = CopeduResult.RespMessage;
                                    datapr = new APIInCreditPaymentFeedbackRequest
                                    {
                                        OrgnlInstrId = InstrId,
                                        OrgnlEndToEndId = EndToEndId,
                                        OrgnlTxId = TxId,
                                        TxSts = "RJCT",
                                        StsId = "",
                                    };
                                };
                                Log.Infor(LogFile, "==================END=================================================== ", "");
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                        
                        default://Others
                            try
                            {
                                datapr = new APIInCreditPaymentFeedbackRequest
                                {
                                    OrgnlInstrId = InstrId,
                                    OrgnlEndToEndId = EndToEndId,
                                    OrgnlTxId = TxId,
                                    TxSts = "ACSC",
                                    StsId = "",
                                };
                                await GetAPICreditPaymentFeedBackStatusAddAsync(datapr);
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(LogFile, "Bl.APIComplete_CallBackIncomingTransfer_Pac008-Error", ex3);
                                resp.RespStatus = 3;
                                resp.RespMessage = ex3.Message;
                            }
                            break;
                    }
                }
            }
            catch (Exception xmler)
            {
                resp.RespStatus = 3; resp.RespMessage = xmler.Message;
            }

            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_10(string request, int bkCode)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            var datapr = new APIInCreditPaymentFeedbackRequest { };
            string MsgIdData = "";
            string OrgnlMsgIdData = "";
            string CreDtTmData = "";
            string OrgnlCreDtTmData = "";
            string IntrBkSttlmDtData = "";
            string OrgTxnIdData = "";
            string OrgnlEndToEndIdData = "";
            string RvslIdData = "";
            string RvsdInstdAmtData = "";
            string RsnData = "";
            string PostJsonData = "";
            try
            {
                resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
                Log.Infor(LogFile, "==========================START========================== ", "");
                //Log.Infor(LogFile, "APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_10-Recieved from Rswitch ", request);
                //Read CallBack Request values
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].InnerText;

                XmlNodeList CreDtTmNode = xmlDoc.GetElementsByTagName("CreDtTm");
                if (CreDtTmNode.Count == 1) CreDtTmData = CreDtTmNode[0].InnerText;

                XmlNodeList IntrBkSttlmDtNode = xmlDoc.GetElementsByTagName("IntrBkSttlmDt");
                if (IntrBkSttlmDtNode.Count == 1) IntrBkSttlmDtData = IntrBkSttlmDtNode[0].InnerText;

                XmlNodeList OrgnlMsgIdNode = xmlDoc.GetElementsByTagName("OrgnlMsgId");
                if (OrgnlMsgIdNode.Count == 1)
                    OrgnlMsgIdData = OrgnlMsgIdNode[0].InnerText;
                else
                {
                    if (OrgnlMsgIdNode.Count == 2)
                        OrgnlMsgIdData = OrgnlMsgIdNode[1].InnerText;
                    else
                        OrgnlMsgIdData = OrgnlMsgIdNode[0].InnerText;
                }

                XmlNodeList OrgnlCreDtTmNode = xmlDoc.GetElementsByTagName("OrgnlCreDtTm");
                if (OrgnlCreDtTmNode.Count == 1)
                    OrgnlCreDtTmData = OrgnlCreDtTmNode[0].InnerText;
                else
                {
                    if (OrgnlMsgIdNode.Count == 2)
                        OrgnlCreDtTmData = OrgnlCreDtTmNode[1].InnerText;
                    else
                        OrgnlCreDtTmData = OrgnlCreDtTmNode[0].InnerText;
                }

                XmlNodeList RvslIdNode = xmlDoc.GetElementsByTagName("RvslId");
                if (RvslIdNode.Count == 1) RvslIdData = RvslIdNode[0].InnerText;

                XmlNodeList OrgnlEndToEndIdNode = xmlDoc.GetElementsByTagName("OrgnlEndToEndId");
                if (OrgnlEndToEndIdNode.Count == 1) OrgnlEndToEndIdData = OrgnlEndToEndIdNode[0].InnerText;

                XmlNodeList OrgnlTxIdNode = xmlDoc.GetElementsByTagName("OrgnlTxId");
                if (OrgnlTxIdNode.Count == 1) OrgTxnIdData = OrgnlTxIdNode[0].InnerText;

                XmlNodeList RvsdInstdAmtNode = xmlDoc.GetElementsByTagName("RvsdInstdAmt");
                if (RvsdInstdAmtNode.Count == 1) RvsdInstdAmtData = RvsdInstdAmtNode[0].InnerText;

                XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Rsn");
                if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;

                //Create CallBack Request
                var callbackFinal = new CallbackPaymentReversalResponse
                {
                    Txnid = MsgIdData,
                    Txnno = OrgTxnIdData,
                    //Direction= "Outbound",
                    Orgtxnid = OrgTxnIdData,
                    RespStatus = 4,
                    RespMessage = "Payment Reversal-" + RsnData
                };
                //get Callback Url               
                var ThirdPartyParams = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_RVS_CALLBACK");
                if (ThirdPartyParams == null)
                    throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_RVS_CALLBACK' URL Not Maintained");
                if (ThirdPartyParams.RespStatus > 0)
                    throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_RVS_CALLBACK' " + ThirdPartyParams.RespMessage);

                //---- Serialize data
                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                var bank = bkCode;
                switch (bank)
                {

                    case 30://Coge
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_10()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                    case 75://Zigama
                            //Post Request to Third Party Now 
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_10()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                    case 78://MTN code 078                      
                        try
                        {
                            resp.RespStatus = 0;
                            resp.RespMessage = "OK";
                            var PostDataMTNrvs = await db.RndpsRepository.GetMTNPostReversalData(MsgIdData, CreDtTmData, RvslIdData, OrgnlMsgIdData, OrgnlEndToEndIdData, OrgTxnIdData, RsnData);

                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_10 2: ", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        break;
                    default://Others
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_10()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3; resp.RespMessage = ex.Message;
            }
            //await APIComplete_CallBackResponseAddAsync(new CallBackAddResponse { MsgId = MsgIdData, RespStatus = resp.RespStatus, RespMessage = resp.RespMessage, RespMsgjSON = PostJsonData, MsgType = "pacs.007.001.09", Rswitchcallxml = request });

            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09(string request, int bkCode)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            var datapr = new APIInCreditPaymentFeedbackRequest { };
            string MsgIdData = "";
            string OrgnlMsgIdData = "";
            string CreDtTmData = "";
            string OrgnlCreDtTmData = "";
            string IntrBkSttlmDtData = "";
            string OrgTxnIdData = "";
            string OrgnlEndToEndIdData = "";
            string RvslIdData = "";
            string RvsdInstdAmtData = "";
            string RsnData = "";
            string PostJsonData = "";
            try
            {
                resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
                Log.Infor(LogFile, "==========================START========================== ", "");
                //Log.Infor(LogFile, "APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09-Recieved from Rswitch ", request);
                //Read CallBack Request values
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].InnerText;

                XmlNodeList CreDtTmNode = xmlDoc.GetElementsByTagName("CreDtTm");
                if (CreDtTmNode.Count == 1) CreDtTmData = CreDtTmNode[0].InnerText;

                XmlNodeList IntrBkSttlmDtNode = xmlDoc.GetElementsByTagName("IntrBkSttlmDt");
                if (IntrBkSttlmDtNode.Count == 1) IntrBkSttlmDtData = IntrBkSttlmDtNode[0].InnerText;

                XmlNodeList OrgnlMsgIdNode = xmlDoc.GetElementsByTagName("OrgnlMsgId");
                if (OrgnlMsgIdNode.Count == 1) OrgnlMsgIdData = OrgnlMsgIdNode[0].InnerText;

                XmlNodeList OrgnlCreDtTmNode = xmlDoc.GetElementsByTagName("OrgnlCreDtTm");
                if (OrgnlCreDtTmNode.Count == 1) OrgnlCreDtTmData = OrgnlCreDtTmNode[0].InnerText;

                XmlNodeList RvslIdNode = xmlDoc.GetElementsByTagName("RvslId");
                if (RvslIdNode.Count == 1) RvslIdData = RvslIdNode[0].InnerText;

                XmlNodeList OrgnlEndToEndIdNode = xmlDoc.GetElementsByTagName("OrgnlEndToEndId");
                if (OrgnlEndToEndIdNode.Count == 1) OrgnlEndToEndIdData = OrgnlEndToEndIdNode[0].InnerText;

                XmlNodeList OrgnlTxIdNode = xmlDoc.GetElementsByTagName("OrgnlTxId");
                if (OrgnlTxIdNode.Count == 1) OrgTxnIdData = OrgnlTxIdNode[0].InnerText;

                XmlNodeList RvsdInstdAmtNode = xmlDoc.GetElementsByTagName("RvsdInstdAmt");
                if (RvsdInstdAmtNode.Count == 1) RvsdInstdAmtData = RvsdInstdAmtNode[0].InnerText;

                XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Rsn");
                if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;

                //Create CallBack Request
                var callbackFinal = new CallbackPaymentReversalResponse
                {
                    Txnid = MsgIdData,
                    Txnno = OrgTxnIdData,
                    //Direction= "Outbound",
                    Orgtxnid = OrgTxnIdData,
                    RespStatus = 4,
                    RespMessage = "Payment Reversal-" + RsnData
                };
                //get Callback Url               
                var ThirdPartyParams = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_RVS_CALLBACK");
                if (ThirdPartyParams == null)
                    throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_RVS_CALLBACK' URL Not Maintained");
                if (ThirdPartyParams.RespStatus > 0)
                    throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_RVS_CALLBACK' " + ThirdPartyParams.RespMessage);

                //---- Serialize data
                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                var bank = bkCode;
                switch (bank)
                {

                    case 30://Coge
                            //Post Request to Third Party Now 
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                    case 75://Zigama
                            //Post Request to Third Party Now 
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                    case 78://MTN code 078                      
                        try
                        {

                            var PostDataMTNrvs = await db.RndpsRepository.GetMTNPostReversalData(MsgIdData, CreDtTmData, RvslIdData, OrgnlMsgIdData, OrgnlEndToEndIdData, OrgTxnIdData, RsnData);
                            var MTN_Gateway = new MTNGateway(LogFile);
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09-SEND_TO_ECW ", PostDataMTNrvs.Data1 + Environment.NewLine + PostDataMTNrvs.Data6);
                            var MTNResult = await MTN_Gateway.Payment_Reversal_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                            {
                                MTN_Url = PostDataMTNrvs.Data1,
                                MTN_Username = PostDataMTNrvs.Data2,
                                MTN_Password = PostDataMTNrvs.Data3,
                                CertPathpfx_ = PostDataMTNrvs.Data4,
                                CertPwdpfx_ = PostDataMTNrvs.Data5,
                                MTN_jsonData = PostDataMTNrvs.Data6,
                            });
                            if (MTNResult == null)
                                throw new Exception("Null Response from MTN");
                            resp.RespStatus = MTNResult.RespStatus;
                            resp.RespMessage = MTNResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09-RESPONSE_FROM_ECW_STAT ", MTNResult.RespMessage);
                            if (MTNResult.RespStatus == 0)
                            {
                                //(int code, int Status, string CBSRef, string CBSMessage)
                                var update = db.RndpsRepository.MTNUpdatePostingReversalStatus(PostDataMTNrvs.Code, 1, MTNResult.MsgId, MTNResult.RespMessage, MTNResult.respdata);
                                resp.RespStatus = 0; resp.RespMessage = MTNResult.RespMessage;
                            }
                            else
                            {
                                var update = db.RndpsRepository.MTNUpdatePostingReversalStatus(PostDataMTNrvs.Code, 2, MTNResult.MsgId, MTNResult.RespMessage, MTNResult.respdata);
                                resp.RespStatus = 1; resp.RespMessage = MTNResult.RespMessage;

                            };
                            Log.Infor(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09-SEND_STATUS_BACK_RSWITCH ", datapr.TxSts);

                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09 2: ", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        break;
                    default://Others
                            //Post Request to Third Party Now 
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentIncomingReversalResponse_pac007_001_09()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3; resp.RespMessage = ex.Message;
            }
            //await APIComplete_CallBackResponseAddAsync(new CallBackAddResponse { MsgId = MsgIdData, RespStatus = resp.RespStatus, RespMessage = resp.RespMessage, RespMsgjSON = PostJsonData, MsgType = "pacs.007.001.09", Rswitchcallxml = request });

            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallbackAccountManagementStatus_Modification(string request, int bkCode)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            string MsgIdData = "";
            string CreDtTmData = "";
            string OrgTxnIdData = "";
            string StatData = "";
            string RsnData = "";
            string AddtlRsnInfData = "";
            string PostJsonData = "";
            var callbackFinal = new CallbackAccountManagementStatusReportResponse();
            //var callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR();
            try
            {
                resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
                //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification-acmt.006.001.06 ", "Start Processing");
                //Read CallBack Request values
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                XmlNodeList CreDtTmDataNode = xmlDoc.GetElementsByTagName("CreDtTm");
                if (CreDtTmDataNode.Count == 1) CreDtTmData = CreDtTmDataNode[0].InnerText == null ? "" : CreDtTmDataNode[0].InnerText;
                if (string.IsNullOrEmpty(CreDtTmData)) CreDtTmData = DateTime.Now.ToString();


                XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("Ref");
                if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].InnerText.Trim();

                XmlNodeList StsNode = xmlDoc.GetElementsByTagName("Sts");
                if (StsNode.Count == 1) StatData = StsNode[0].InnerText.Trim();
                else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText.Trim();
                else StatData = "";
                XmlNodeList ErrMsgNode = xmlDoc.GetElementsByTagName("AddtlRsnInf");
                if (ErrMsgNode.Count == 1) AddtlRsnInfData = ErrMsgNode[0].InnerText.Trim();

                XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Rsn");
                if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText.Trim();
                if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(RsnData))) StatData = RsnData;
                if (string.IsNullOrEmpty(AddtlRsnInfData)) AddtlRsnInfData = StatData;
                Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification-acmt.006.001.06 ", MsgIdData);
                //Create CallBack Request
                callbackFinal = new CallbackAccountManagementStatusReportResponse
                {
                    Txnid = MsgIdData,
                    Txnno = OrgTxnIdData,
                    OrgTxnId = OrgTxnIdData,
                    RespStatus = StatData == "ACCP" ? 0 : 1,
                    RespMessage = StatData == null ? AddtlRsnInfData : StatData

                };

                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                var bank = bkCode;
                PostJsonData = "";
                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                switch (bank)
                {
                    case 15://Access
                        try
                        {
                            var ACCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (ACCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL 'THIRD_PARTY_ACC_CALLBACK' Not Maintained");
                            if (ACCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + ACCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_ReqData", PostJsonData);
                            var AccessBank_Gateway = new AccessBankGateway(LogFile);
                            var AccessResult = await AccessBank_Gateway.CallbackRequestAsync(new AccessBankGateway.Access_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = ACCallBackSett.ParamValue
                            });
                            if (AccessResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = AccessResult.RespStatus;
                            resp.RespMessage = AccessResult.RespMessage;
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", AccessResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 20://AB Bank                        
                        try
                        {
                            var ABCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (ABCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL 'THIRD_PARTY_ACC_CALLBACK' Not Maintained");
                            if (ABCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + ABCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_ReqData", PostJsonData);
                            var ABBank_Gateway = new ABBankGateway(LogFile);
                            var ABResult = await ABBank_Gateway.CallbackRequestAsync(new ABBankGateway.AB_CallBackRequestModel
                            {
                                token = ABCallBackSett.Data1,
                                PostData = PostJsonData,
                                PostUrl = ABCallBackSett.ParamValue
                            });
                            if (ABResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ABResult.RespStatus;
                            resp.RespMessage = ABResult.RespMessage;
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", ABResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3.InnerException);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.InnerException.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 30://Coge
                        try
                        {
                            var CogeCallBackSett = await db.GenericRepository.GetCOGE_CallBackSettingsAsync(RswitchTxnType.acmt_006_001_06, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' URL Not Maintained");
                            if (CogeCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' " + CogeCallBackSett.RespMessage);

                            callbackFinal.Txnno = CogeCallBackSett.TxnNo;
                            PostJsonData = JsonConvert.SerializeObject(callbackFinal);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_ReqData", PostJsonData);
                            var Coge_GateWay = new CogeGateWay(LogFile);
                            var CogeResult = await Coge_GateWay.CallbackRequestAsync(new CogeGateWay.Coge_CallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CogeCallBackSett.ACC_AMEND_CALLBACK,
                                CALLBACK_USER = CogeCallBackSett.CALLBACK_USER,
                                CALLBACK_PWD = CogeCallBackSett.CALLBACK_PWD,
                                CALLBACK_BANKID = CogeCallBackSett.CALLBACK_BANKID,
                                CALLBACK_BRANCHID = CogeCallBackSett.CALLBACK_BRANCHID,
                                CALLBACK_CODE = CogeCallBackSett.CALLBACK_CODE,
                            });
                            if (CogeResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CogeResult.RespStatus;
                            resp.RespMessage = CogeResult.RespMessage;
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", CogeResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 35://NCBA
                        try
                        {
                            var NCBACallBackSett = await db.GenericRepository.GetNCBA_CallBackSettingsAsync(RswitchTxnType.acmt_006_001_06, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' URL Not Maintained");
                            if (NCBACallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_AMEND_CALLBACK' ");
                            if (NCBACallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' " + NCBACallBackSett.RespMessage);
                            callbackFinal.Txnno = NCBACallBackSett.TxnNo == null ? OrgTxnIdData : NCBACallBackSett.TxnNo;
                            PostJsonData = JsonConvert.SerializeObject(callbackFinal);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var NCBA_GateWay = new NCBAGateway(LogFile);
                            var NCBAResult = await NCBA_GateWay.CallbackRequestAsync(new NCBAGateway.NCBA_CallBackRequestModel { PostData = PostJsonData, PostUrl = NCBACallBackSett.ACC_AMEND_CALLBACK });
                            if (NCBAResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = NCBAResult.RespStatus;
                            resp.RespMessage = NCBAResult.RespMessage;
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", NCBAResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 44://BPR
                        try
                        {

                            //Get Parameters
                            var BPRCallBackSett = await db.GenericRepository.GetBPR_CallBackSettingsAsync(RswitchTxnType.acmt_006_001_06, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' URL Not Maintained");
                            if (BPRCallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_AMEND_CALLBACK' ");
                            if (BPRCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' " + BPRCallBackSett.RespMessage);
                            //callbackFinalBPR.txnno = BPRCallBackSett.TxnNo == null ? OrgTxnIdData : BPRCallBackSett.TxnNo;
                            var callbackFinalBPR = new
                            {
                                txnid = MsgIdData,
                                txnno = BPRCallBackSett.TxnNo == null ? OrgTxnIdData : BPRCallBackSett.TxnNo,
                                orgtxnid = OrgTxnIdData,
                                respStatus = StatData == "ACCP" ? "0" : "1",
                                respMessage = StatData == null ? AddtlRsnInfData : StatData
                            };
                            //Post Data
                            PostJsonData = "";
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalBPR);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_Response_PayLoad", PostJsonData);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var BPR_GateWay = new BPRGateway(LogFile);
                            //Send Request
                            var BPRResult = await BPR_GateWay.AccountMngtConfirmationResponseAsync(PostJsonData, BPRCallBackSett.ACC_AMEND_CALLBACK);
                            if (BPRResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = BPRResult.RespStatus;
                            resp.RespMessage = BPRResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", resp.RespMessage);
                        }
                        catch (Exception ex)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Error", ex);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 75://Zigama
                        try
                        {
                            var CZZCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (CZZCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL 'THIRD_PARTY_ACC_CALLBACK' Not Maintained");
                            if (CZZCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + CZZCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data1))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_USER]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data2))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_PWD]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data3))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_CERTPATHPFX]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data4))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_CERTPWDPFX]'");
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification", PostJsonData);
                            var Zigama_Gateway = new ZigamaGateway(LogFile);
                            var ZCSSResult = await Zigama_Gateway.CallbackRequestAsync(new ZigamaGateway.ZCSS_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CZZCallBackSett.ParamValue,
                                LoginData = CZZCallBackSett.Data1 + ':' + CZZCallBackSett.Data2,
                                CertPathpfx_ = CZZCallBackSett.Data3,
                                CertPwdpfx_ = CZZCallBackSett.Data4,
                            });
                            if (ZCSSResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ZCSSResult.RespStatus;
                            resp.RespMessage = ZCSSResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", ZCSSResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 76://BOA
                        try
                        {
                            var BOACallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (BOACallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL 'THIRD_PARTY_ACC_CALLBACK' Not Maintained");
                            if (BOACallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + BOACallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification", PostJsonData);
                            var BOA_Gateway = new BOAGateway(LogFile);
                            var PostResult = await BOA_Gateway.CallbackRequestAsync(new BOAGateway.BOAPaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = BOACallBackSett.ParamValue,
                                CallBackData = PostJsonData,
                                CallBackUrl = BOACallBackSett.ParamValue,
                            });
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_from_CBS", ".......");
                            if (PostResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = PostResult.RespStatus;
                            resp.RespMessage = PostResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", PostResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 78://MTN code 078                      
                        try
                        {
                            var MTNCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (MTNCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL 'THIRD_PARTY_ACC_CALLBACK' Not Maintained");
                            if (MTNCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + MTNCallBackSett.RespMessage);

                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_SEND_TO_ECW", PostJsonData);
                            var MTN_Gateway = new MTNGateway(LogFile);
                            var MTNResult = await MTN_Gateway.Payment_Confirmation_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                            {
                                MTN_Url = MTNCallBackSett.ParamValue,
                                MTN_jsonData = PostJsonData,
                                MTN_Username = MTNCallBackSett.Data1,
                                MTN_Password = MTNCallBackSett.Data2,
                                CertPathpfx_ = MTNCallBackSett.Data3,
                                CertPwdpfx_ = MTNCallBackSett.Data4
                            });
                            if (MTNResult == null)
                                throw new Exception("Null Response from MTN");
                            resp.RespStatus = MTNResult.RespStatus;
                            resp.RespMessage = MTNResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_RESPONSE_FROM_ECW_STAT", MTNResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification-ERROR", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        break;

                    case 80://Unguka
                        try
                        {
                            // Prepare callback data
                            var callbackData = new
                            {
                                txnid = MsgIdData,
                                txnno = OrgTxnIdData,
                                orgtxnid = OrgTxnIdData,
                                respStatus = StatData == "ACCP" ? "0" : "1",
                                respMessage = StatData ?? AddtlRsnInfData
                            };

                            // Convert to JSON
                            var postJsonData = JsonConvert.SerializeObject(callbackData);

                            // Fetch callback settings
                            var ungukaCallbackSettings = await db.GenericRepository.GetUngukaCallBackSettingsAsync(RswitchTxnType.acmt_006_001_06, MsgIdData, OrgTxnIdData);

                            // Validate callback settings and response
                            if (ungukaCallbackSettings == null)
                                throw new Exception("Client App Callback Setting 'ACC_AMEND_CALLBACK' is null.");

                            if (ungukaCallbackSettings.RespStatus > 0)
                                throw new Exception($"Client App Callback Sett 'ACC_AMEND_CALLBACK' Error: {ungukaCallbackSettings.RespMessage}");

                            // Set txnno if available
                            callbackFinal.Txnno = ungukaCallbackSettings.TxnNo ?? OrgTxnIdData; 
                            // Validate post data
                            if (string.IsNullOrWhiteSpace(postJsonData))
                                throw new Exception("No request data submitted.");

                            // Post data to Unguka gateway
                            var ungukaGateway = new UngukaGateway(LogFile);
                            var ungukaResult = await ungukaGateway.AccountMngtConfirmationResponseAsync(new UngukaGateway.UngukaAccountMngtCallBackRequestModel
                            {
                                PostData = postJsonData,
                                PostUrl = ungukaCallbackSettings.ACC_AMEND_CALLBACK
                            });

                            // Validate Unguka response
                            if (ungukaResult == null)
                                throw new Exception("Null response from CBS.");

                            // Update response
                            resp.RespStatus = ungukaResult.RespStatus;
                            resp.RespMessage = ungukaResult.RespMessage;
                        }
                        catch (Exception ex)
                        {
                            // Log error and set failure response
                            Log.Error(LogFile, "APIComplete_CallbackAccountManagementStatus.Modification.Error", ex);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex.Message;
                        }
                        finally
                        {
                            Log.Infor(LogFile, "==========================END==========================", "");
                        }
                        break;
                    case 90://USACCO
                        try
                        {
                            PostJsonData = "";
                            var callbackFinalUsacco = new
                            {
                                txnid = MsgIdData,
                                txnno = OrgTxnIdData,
                                orgtxnid = OrgTxnIdData,
                                respStatus = StatData == "ACCP" ? "0" : "1",
                                respMessage = StatData == null ? AddtlRsnInfData : StatData,
                                messagetype = "200"
                            }; ;
                            //Convert to Json
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalUsacco);

                            var UsaccoCallBackSett = await db.GenericRepository.GetUsaccoCallBackSettingsAsync(RswitchTxnType.acmt_006_001_06, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' URL Not Maintained");
                            if (UsaccoCallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_AMEND_CALLBACK' ");
                            if (UsaccoCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' " + UsaccoCallBackSett.RespMessage);
                            callbackFinal.Txnno = UsaccoCallBackSett.TxnNo == null ? OrgTxnIdData : UsaccoCallBackSett.TxnNo;
                            //PostJsonData = JsonConvert.SerializeObject(callbackFinal);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var Usacco_GateWay = new UsaccoGateway(LogFile);
                            var usaccoResult = await Usacco_GateWay.AccountMngtConfirmationResponseAsync(new UsaccoGateway.UsaccoAccountMngtCallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = UsaccoCallBackSett.ACC_AMEND_CALLBACK
                            });
                            if (usaccoResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = usaccoResult.RespStatus;
                            resp.RespMessage = usaccoResult.RespMessage;
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", NCBAResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 602://Copedu                        
                        try
                        {
                            var CPCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (CPCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL 'THIRD_PARTY_ACC_CALLBACK' Not Maintained");
                            if (CPCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + CPCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_ReqData", PostJsonData);
                            var Copedu_Gateway = new CopeduGateway(LogFile);
                            var CopeduResult = await Copedu_Gateway.CallbackRequestAsync(new CopeduGateway.Copedu_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = CPCallBackSett.ParamValue
                            });
                            if (CopeduResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CopeduResult.RespStatus;
                            resp.RespMessage = CopeduResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat", CopeduResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    default://Others
                        var OtherCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                        if (OtherCallBackSett == null)
                            throw new Exception("Account Opening Third Party Callback URL 'THIRD_PARTY_ACC_CALLBACK' Not Maintained");
                        if (OtherCallBackSett.RespStatus > 0)
                            throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + OtherCallBackSett.RespMessage);
                        //Post Request to Third Party Now 
                        using (var restApi = new RestApiClient(OtherCallBackSett.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                //Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3; resp.RespMessage = ex.Message;
                Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification-acmt.006.001.06 ", ex);
            }
            //Log.Error(LogFile, "APIComplete_CallbackAccountManagementStatus_Modification-acmt.006.001.06 ", "Completed");
            await APIComplete_CallBackResponseAddAsync(
                new CallBackAddResponse { MsgId = OrgTxnIdData, RespStatus = resp.RespStatus, RespMessage = resp.RespMessage, RespMsgjSON = PostJsonData, MsgType = "acmt.006.001.06", Rswitchcallxml = request });
            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallbackAccountManagementStatus_Open(string request, int bkCode)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            string MsgIdData = "";
            string CreDtTmData = "";
            string OrgTxnIdData = "";
            string StatData = "";
            string RsnData = "";
            string AddtlRsnInfData = "";
            string PostJsonData = "";
            var callbackFinal = new CallbackAccountManagementStatusReportResponse { };
            var callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR { };
            int responseStat = 1;
            string MessageType = "acmt.014.001.02";
            RswitchTxnType rswitchTxnType= RswitchTxnType.acmt_011_001_02;
            try
            {
                resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
                //Read CallBack Request values
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                if (request.Contains("acmt.014.001.02"))
                {
                    XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                    if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                    if (!string.IsNullOrEmpty(MsgIdNode[0].LastChild.InnerText))
                        CreDtTmData = MsgIdNode[0].LastChild.InnerText;
                    else
                        CreDtTmData = DateTime.Now.ToString();
                    XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("PrcId");
                    if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].FirstChild.InnerText;
                    XmlNodeList StsNode = xmlDoc.GetElementsByTagName("Sts");
                    if (StsNode.Count == 1) StatData = StsNode[0].InnerText;
                    else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText;
                    else StatData = "";
                    XmlNodeList ErrMsgNode = xmlDoc.GetElementsByTagName("ReqTp");
                    if (ErrMsgNode.Count == 1) AddtlRsnInfData = ErrMsgNode[0].InnerText;
                    XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Tp");
                    if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;
                    if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(RsnData))) StatData = RsnData;
                    if (string.IsNullOrEmpty(AddtlRsnInfData)) AddtlRsnInfData = StatData;
                 
                    if(AddtlRsnInfData.Trim()== "OPEN" || AddtlRsnInfData.Trim() == "CLSG")
                    {
                        if (StatData.ToLower() == "accepted")
                            responseStat = 0;
                    } 
                    callbackFinal = new CallbackAccountManagementStatusReportResponse
                    {
                        Txnid = MsgIdData,
                        Txnno = OrgTxnIdData,
                        OrgTxnId = OrgTxnIdData,
                        RespStatus = responseStat,// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? 0 : 1,
                        RespMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR
                    {
                        txnid = MsgIdData,
                        txnno = OrgTxnIdData,
                        orgtxnid = OrgTxnIdData,
                        respStatus = responseStat.ToString(),// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? "0" : "1",
                        respMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    MessageType = "acmt.014.001.02";
                    rswitchTxnType = RswitchTxnType.acmt_014_001_02;
                }
                else if (request.Contains("acmt.011.001.02"))//Rejected
                {
                    MessageType = "acmt.011.001.02";
                    XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                    if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                    if (!string.IsNullOrEmpty(MsgIdNode[0].LastChild.InnerText))
                        CreDtTmData = MsgIdNode[0].LastChild.InnerText;
                    else
                        CreDtTmData = DateTime.Now.ToString();
                    XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("PrcId");
                    if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].FirstChild.InnerText;
                    XmlNodeList StsNode = xmlDoc.GetElementsByTagName("RjctnRsn");
                    if (StsNode.Count == 1) StatData = StsNode[0].InnerText;
                    else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText;
                    else StatData = "";
                    XmlNodeList ErrMsgNode = xmlDoc.GetElementsByTagName("RjctdReqTp");
                    if (ErrMsgNode.Count == 1) AddtlRsnInfData = ErrMsgNode[0].InnerText;
                    XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("RjctnRsn");
                    if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;
                    if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(RsnData))) StatData = RsnData;
                    if (string.IsNullOrEmpty(AddtlRsnInfData)) AddtlRsnInfData = StatData;
                    //Create CallBack Request
                    callbackFinal = new CallbackAccountManagementStatusReportResponse
                    {
                        Txnid = MsgIdData,
                        Txnno = OrgTxnIdData,
                        OrgTxnId = OrgTxnIdData,
                        RespStatus = 1,
                        RespMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR
                    {
                        txnid = MsgIdData,
                        txnno = OrgTxnIdData,
                        orgtxnid = OrgTxnIdData,
                        respStatus = "1",
                        respMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    rswitchTxnType = RswitchTxnType.acmt_011_001_02;
                }
                else
                {
                    MessageType = "acmt.014.001.02";
                    XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                    if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                    if (!string.IsNullOrEmpty(MsgIdNode[0].LastChild.InnerText))
                        CreDtTmData = MsgIdNode[0].LastChild.InnerText;
                    else
                        CreDtTmData = DateTime.Now.ToString();
                    XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("PrcId");
                    if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].FirstChild.InnerText;
                    XmlNodeList StsNode = xmlDoc.GetElementsByTagName("Sts");
                    if (StsNode.Count == 1) StatData = StsNode[0].InnerText;
                    else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText;
                    else StatData = "";
                    XmlNodeList ErrMsgNode = xmlDoc.GetElementsByTagName("ReqTp");
                    if (ErrMsgNode.Count == 1) AddtlRsnInfData = ErrMsgNode[0].InnerText;
                    XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Tp");
                    if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;
                    if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(RsnData))) StatData = RsnData;
                    if (string.IsNullOrEmpty(AddtlRsnInfData)) AddtlRsnInfData = StatData;
                    if (AddtlRsnInfData.Trim() == "OPEN" || AddtlRsnInfData.Trim() == "CLSG")
                    {
                        if (StatData.ToLower() == "accepted")
                            responseStat = 0;
                    }
                    callbackFinal = new CallbackAccountManagementStatusReportResponse
                    {
                        Txnid = MsgIdData,
                        Txnno = OrgTxnIdData,
                        OrgTxnId = OrgTxnIdData,
                        RespStatus = responseStat,// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? 0 : 1,
                        RespMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR
                    {
                        txnid = MsgIdData,
                        txnno = OrgTxnIdData,
                        orgtxnid = OrgTxnIdData,
                        respStatus = responseStat.ToString(),// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? "0" : "1",
                        respMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    rswitchTxnType = RswitchTxnType.acmt_014_001_02;
                }

                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                var bank = bkCode;
                PostJsonData = "";
                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                switch (bank)
                {
                    case 15://Access
                        try
                        {
                            var ACCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (ACCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (ACCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + ACCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var AccessBank_Gateway = new AccessBankGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var AccessResult = await AccessBank_Gateway.CallbackRequestAsync(new AccessBankGateway.Access_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = ACCallBackSett.ParamValue
                            });
                            if (AccessResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = AccessResult.RespStatus;
                            resp.RespMessage = AccessResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", AccessResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 20://AB Bank                        
                        try
                        {
                            var ABCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (ABCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (ABCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + ABCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var ABBank_Gateway = new ABBankGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var ABResult = await ABBank_Gateway.CallbackRequestAsync(new ABBankGateway.AB_CallBackRequestModel
                            {
                                token = ABCallBackSett.Data1,
                                PostData = PostJsonData,
                                PostUrl = ABCallBackSett.ParamValue
                            });
                            if (ABResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ABResult.RespStatus;
                            resp.RespMessage = ABResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", ABResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 30://Coge
                        try
                        {
                            var CogeCallBackSett = await db.GenericRepository.GetCOGE_CallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' URL Not Maintained");
                            if (CogeCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' " + CogeCallBackSett.RespMessage);

                            callbackFinal.Txnno = CogeCallBackSett.TxnNo;
                            PostJsonData = JsonConvert.SerializeObject(callbackFinal);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var Coge_GateWay = new CogeGateWay(LogFile);
                            var CogeResult = await Coge_GateWay.CallbackRequestAsync(new CogeGateWay.Coge_CallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CogeCallBackSett.ACC_OPEN_CALLBACK,
                                CALLBACK_USER = CogeCallBackSett.CALLBACK_USER,
                                CALLBACK_PWD = CogeCallBackSett.CALLBACK_PWD,
                                CALLBACK_BANKID = CogeCallBackSett.CALLBACK_BANKID,
                                CALLBACK_BRANCHID = CogeCallBackSett.CALLBACK_BRANCHID,
                                CALLBACK_CODE = CogeCallBackSett.CALLBACK_CODE,
                            });
                            if (CogeResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CogeResult.RespStatus;
                            resp.RespMessage = CogeResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", CogeResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 35://NCBA
                        try
                        {
                            //// OperationType  1=>Modify 2=>Suspend 3=>Reactivate  5=>Closing 7=>AddProxyId 8=>UpdateProxyId
                            //RswitchTxnType.acmt_011_001_02
                            if (rswitchTxnType == RswitchTxnType.acmt_011_001_02)
                            {
                                var NCBACallBackSett = await db.GenericRepository.GetNCBA_CallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                                if (OrgTxnIdData == null)
                                    throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' URL Not Maintained");
                                if (NCBACallBackSett == null)
                                    throw new Exception("Null Client App Callback Sett 'ACC_OPEN_CALLBACK' ");
                                if (NCBACallBackSett.RespStatus > 0)
                                    throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' " + NCBACallBackSett.RespMessage);

                                callbackFinal.Txnno = NCBACallBackSett.TxnNo == null ? OrgTxnIdData : NCBACallBackSett.TxnNo;
                                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                                if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                    throw new Exception("No Request Submitted");
                                var NCBA_GateWay = new NCBAGateway(LogFile);
                                // OperationType  1=>Modify 2=>Suspend 3=>Reactivate  5=>Closing 7=>AddProxyId 8=>UpdateProxyId
                                string PostEndPoint = "";
                                if (NCBACallBackSett.OperationType == 0)
                                    PostEndPoint = NCBACallBackSett.ACC_OPEN_CALLBACK;
                                else
                                    PostEndPoint = NCBACallBackSett.ACC_AMEND_CALLBACK;
                                var NCBAResult = await NCBA_GateWay.CallbackRequestAsync(new NCBAGateway.NCBA_CallBackRequestModel
                                {
                                    PostData = PostJsonData,
                                    PostUrl = PostEndPoint,// NCBACallBackSett.ACC_OPEN_CALLBACK,
                                    //CertPathpfx_=NCBACallBackSett.CERT_PATH,
                                    //CertPwdpfx_=NCBACallBackSett.CERT_PWD,
                                });
                                if (NCBAResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = NCBAResult.RespStatus;
                                resp.RespMessage = NCBAResult.RespMessage;
                            } 
                            else
                            {
                                //Amend
                                var NCBACallBackSett = await db.GenericRepository.GetNCBA_CallBackSettingsAsync(RswitchTxnType.acmt_014_001_02, MsgIdData, OrgTxnIdData);
                                if (OrgTxnIdData == null)
                                    throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' URL Not Maintained");
                                if (NCBACallBackSett == null)
                                    throw new Exception("Null Client App Callback Sett 'ACC_AMEND_CALLBACK' ");
                                if (NCBACallBackSett.RespStatus > 0)
                                    throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' " + NCBACallBackSett.RespMessage);

                                callbackFinal.Txnno = NCBACallBackSett.TxnNo == null ? OrgTxnIdData : NCBACallBackSett.TxnNo;
                                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                                if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                    throw new Exception("No Request Submitted");
                                var NCBA_GateWay = new NCBAGateway(LogFile);
                                // OperationType  1=>Modify 2=>Suspend 3=>Reactivate  5=>Closing 7=>AddProxyId 8=>UpdateProxyId
                                string PostEndPoint = "";
                                if (NCBACallBackSett.OperationType == 0)
                                    PostEndPoint = NCBACallBackSett.ACC_OPEN_CALLBACK;
                                else
                                    PostEndPoint = NCBACallBackSett.ACC_AMEND_CALLBACK;
                                var NCBAResult = await NCBA_GateWay.CallbackRequestAsync(new NCBAGateway.NCBA_CallBackRequestModel
                                {
                                    PostData = PostJsonData,
                                    PostUrl = PostEndPoint,
                                    //CertPathpfx_=NCBACallBackSett.CERT_PATH,
                                    //CertPwdpfx_=NCBACallBackSett.CERT_PWD,
                                });
                                if (NCBAResult == null)
                                    throw new Exception("Null Response from CBS");
                                resp.RespStatus = NCBAResult.RespStatus;
                                resp.RespMessage = NCBAResult.RespMessage;
                            }
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        finally
                        {
                            Log.Infor(LogFile, "==========================END========================== ", "");
                        }                       
                        break;
                    case 44://BPR
                        try
                        {
                            //Get Parameters
                            PostJsonData = "";
                            var BPRCallBackSett = await db.GenericRepository.GetBPR_CallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' URL Not Maintained");
                            if (BPRCallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_AMEND_CALLBACK' ");
                            if (BPRCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' " + BPRCallBackSett.RespMessage);

                            callbackFinalBPR.txnno = BPRCallBackSett.TxnNo == null ? OrgTxnIdData : BPRCallBackSett.TxnNo;
                            //Post Data
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalBPR);
                            //Log.Infor(LogFile, "APIComplete_AccountMngtConfirmationResponseAsync_PayLoad", PostJsonData);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var BPR_GateWay = new BPRGateway(LogFile);
                            //Send Request
                            var BPRResult = await BPR_GateWay.AccountMngtConfirmationResponseAsync(PostJsonData, BPRCallBackSett.ACC_OPEN_CALLBACK);
                            if (BPRResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = BPRResult.RespStatus;
                            resp.RespMessage = BPRResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", resp.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 75://Zigama
                        try
                        {
                            var CZZCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (CZZCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (CZZCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + CZZCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data1))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_USER]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data2))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_PWD]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data3))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_CERTPATHPFX]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data4))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_CERTPWDPFX]'");
                            var Zigama_Gateway = new ZigamaGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var ZCSSResult = await Zigama_Gateway.CallbackRequestAsync(new ZigamaGateway.ZCSS_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CZZCallBackSett.ParamValue,
                                LoginData = CZZCallBackSett.Data1 + ':' + CZZCallBackSett.Data2,
                                CertPathpfx_ = CZZCallBackSett.Data3,
                                CertPwdpfx_ = CZZCallBackSett.Data4,
                            });
                            if (ZCSSResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ZCSSResult.RespStatus;
                            resp.RespMessage = ZCSSResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", ZCSSResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 76://BOA
                        try
                        {
                            var BOACallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (BOACallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (BOACallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + BOACallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var BOA_Gateway = new BOAGateway(LogFile);
                            var PostResult = await BOA_Gateway.CallbackRequestAsync(new BOAGateway.BOAPaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = BOACallBackSett.ParamValue,
                                CallBackUrl = BOACallBackSett.ParamValue,
                                CallBackData = PostJsonData,
                            });
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_from_CBS", ".......");
                            if (PostResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = PostResult.RespStatus;
                            resp.RespMessage = PostResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", PostResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 78://MTN code 078                      
                        try
                        {
                            var MTNCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (MTNCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (MTNCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + MTNCallBackSett.RespMessage);
                            var MTN_Gateway = new MTNGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_jsonData", PostJsonData);
                            var MTNResult = await MTN_Gateway.Payment_Confirmation_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                            {
                                MTN_Url = MTNCallBackSett.ParamValue,
                                MTN_jsonData = PostJsonData,
                                MTN_Username = MTNCallBackSett.Data1,
                                MTN_Password = MTNCallBackSett.Data2,
                                CertPathpfx_ = MTNCallBackSett.Data3,
                                CertPwdpfx_ = MTNCallBackSett.Data4
                            });
                            if (MTNResult == null)
                                throw new Exception("Null Response from MTN");
                            resp.RespStatus = MTNResult.RespStatus;
                            resp.RespMessage = MTNResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_RESPONSE_FROM_ECW_STAT", MTNResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open-ERROR", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 80://Unguka
                        try
                        {
                            // Fetch callback settings
                            var ungukaCallbackSettings = await db.GenericRepository.GetUngukaCallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);

                            // Validate required data and settings
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Setting 'ACC_OPEN_CALLBACK' URL Not Maintained.");

                            if (ungukaCallbackSettings == null)
                                throw new Exception("Null Client App Callback Setting 'ACC_OPEN_CALLBACK'.");

                            if (ungukaCallbackSettings.RespStatus > 0)
                                throw new Exception($"Client App Callback Setting 'ACC_OPEN_CALLBACK' Error: {ungukaCallbackSettings.RespMessage}");

                            // Prepare callback data
                            var callbackData = new
                            {
                                txnid = MsgIdData,
                                txnno = OrgTxnIdData ?? ungukaCallbackSettings.TxnNo,
                                orgtxnid = OrgTxnIdData,
                                respStatus = AddtlRsnInfData == "OPEN" && StatData.ToLower() == "rejected" ? "1" : "0",
                                respMessage = StatData ?? AddtlRsnInfData
                            };

                            // Convert to JSON
                            var postJsonData = JsonConvert.SerializeObject(callbackData);

                            // Validate post data
                            if (string.IsNullOrWhiteSpace(postJsonData))
                                throw new Exception("No request data submitted.");

                            // Post data to Unguka gateway
                            var ungukaGateway = new UngukaGateway(LogFile);
                            var ungukaResult = await ungukaGateway.AccountMngtConfirmationResponseAsync(new UngukaGateway.UngukaAccountMngtCallBackRequestModel
                            {
                                PostData = postJsonData,
                                PostUrl = ungukaCallbackSettings.ACC_OPEN_CALLBACK
                            });

                            // Validate Unguka response
                            if (ungukaResult == null)
                                throw new Exception("Null response from CBS.");

                            // Update response
                            resp.RespStatus = ungukaResult.RespStatus;
                            resp.RespMessage = ungukaResult.RespMessage;
                        }
                        catch (Exception ex)
                        {
                            // Log error and set failure response
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex.Message;
                        }
                        finally
                        {
                            // Log the end of process
                            Log.Infor(LogFile, "==========================END==========================", "");
                        }

                        break;

                    case 90://Usacco
                        try
                        {
                            var usaccoCallBackSett = await db.GenericRepository.GetUsaccoCallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' URL Not Maintained");
                            if (usaccoCallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_OPEN_CALLBACK' ");
                            if (usaccoCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' " + usaccoCallBackSett.RespMessage);

                            PostJsonData = "";
                            var callbackFinalUsacco = new
                            {

                                txnid = MsgIdData,
                                txnno = OrgTxnIdData == null ? usaccoCallBackSett.TxnNo : OrgTxnIdData,// OrgTxnIdData,
                                orgtxnid = OrgTxnIdData,
                                respStatus = AddtlRsnInfData == "OPEN" & StatData.ToLower() == "rejected" ? "1" : "0",
                                respMessage = StatData == null ? AddtlRsnInfData : StatData,
                                messagetype = "100"
                            };


                            //Convert to Json
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalUsacco);
                            //PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var Usacco_GateWay = new UsaccoGateway(LogFile);
                            var usaccoResult = await Usacco_GateWay.AccountMngtConfirmationResponseAsync(new UsaccoGateway.UsaccoAccountMngtCallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = usaccoCallBackSett.ACC_OPEN_CALLBACK,
                            });
                            if (usaccoResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = usaccoResult.RespStatus;
                            resp.RespMessage = usaccoResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", NCBAResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    
                    case 602://Copedu                        
                        try
                        {
                            var CPCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (CPCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (CPCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + CPCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var Copedu_Gateway = new CopeduGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var CopeduResult = await Copedu_Gateway.CallbackRequestAsync(new CopeduGateway.Copedu_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = CPCallBackSett.ParamValue
                            });
                            if (CopeduResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CopeduResult.RespStatus;
                            resp.RespMessage = CopeduResult.RespMessage;
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", CopeduResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    default://Others
                        var OtherCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                        if (OtherCallBackSett == null)
                            throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                        if (OtherCallBackSett.RespStatus > 0)
                            throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + OtherCallBackSett.RespMessage);
                        using (var restApi = new RestApiClient(OtherCallBackSett.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3; resp.RespMessage = ex.Message;
            }
            await APIComplete_CallBackResponseAddAsync(new CallBackAddResponse { MsgId = OrgTxnIdData, RespStatus = resp.RespStatus, RespMessage = resp.RespMessage, RespMsgjSON = PostJsonData, MsgType = MessageType, Rswitchcallxml = request });
            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallbackAccountManagementStatus_Close(string request, int bkCode)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            string MsgIdData = "";
            string CreDtTmData = "";
            string OrgTxnIdData = "";
            string StatData = "";
            string RsnData = "";
            string AddtlRsnInfData = "";
            string PostJsonData = "";
            var callbackFinal = new CallbackAccountManagementStatusReportResponse { };
            var callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR { };
            int responseStat = 1;
            string MessageType = "acmt.014.001.02";
            try
            {
                resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
                //Read CallBack Request values
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                if (request.Contains("acmt.014.001.02"))
                {
                    XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                    if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                    if (!string.IsNullOrEmpty(MsgIdNode[0].LastChild.InnerText))
                        CreDtTmData = MsgIdNode[0].LastChild.InnerText;
                    else
                        CreDtTmData = DateTime.Now.ToString();
                    XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("PrcId");
                    if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].FirstChild.InnerText;
                    XmlNodeList StsNode = xmlDoc.GetElementsByTagName("Sts");
                    if (StsNode.Count == 1) StatData = StsNode[0].InnerText;
                    else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText;
                    else StatData = "";
                    XmlNodeList ErrMsgNode = xmlDoc.GetElementsByTagName("ReqTp");
                    if (ErrMsgNode.Count == 1) AddtlRsnInfData = ErrMsgNode[0].InnerText;
                    XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Tp");
                    if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;
                    if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(RsnData))) StatData = RsnData;
                    if (string.IsNullOrEmpty(AddtlRsnInfData)) AddtlRsnInfData = StatData;

                    if (AddtlRsnInfData.Trim() == "OPEN" || AddtlRsnInfData.Trim() == "CLSG")
                    {
                        if (StatData.ToLower() == "accepted")
                            responseStat = 0;
                    }
                    callbackFinal = new CallbackAccountManagementStatusReportResponse
                    {
                        Txnid = MsgIdData,
                        Txnno = OrgTxnIdData,
                        OrgTxnId = OrgTxnIdData,
                        RespStatus = responseStat,// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? 0 : 1,
                        RespMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR
                    {
                        txnid = MsgIdData,
                        txnno = OrgTxnIdData,
                        orgtxnid = OrgTxnIdData,
                        respStatus = responseStat.ToString(),// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? "0" : "1",
                        respMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    MessageType = "acmt.014.001.02";
                }
                else if (request.Contains("acmt.011.001.02"))//Rejected
                {
                    MessageType = "acmt.011.001.02";
                    XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                    if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                    if (!string.IsNullOrEmpty(MsgIdNode[0].LastChild.InnerText))
                        CreDtTmData = MsgIdNode[0].LastChild.InnerText;
                    else
                        CreDtTmData = DateTime.Now.ToString();
                    XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("PrcId");
                    if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].FirstChild.InnerText;
                    XmlNodeList StsNode = xmlDoc.GetElementsByTagName("RjctnRsn");
                    if (StsNode.Count == 1) StatData = StsNode[0].InnerText;
                    else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText;
                    else StatData = "";
                    XmlNodeList ErrMsgNode = xmlDoc.GetElementsByTagName("RjctdReqTp");
                    if (ErrMsgNode.Count == 1) AddtlRsnInfData = ErrMsgNode[0].InnerText;
                    XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("RjctnRsn");
                    if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;
                    if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(RsnData))) StatData = RsnData;
                    if (string.IsNullOrEmpty(AddtlRsnInfData)) AddtlRsnInfData = StatData;
                    //Create CallBack Request
                    callbackFinal = new CallbackAccountManagementStatusReportResponse
                    {
                        Txnid = MsgIdData,
                        Txnno = OrgTxnIdData,
                        OrgTxnId = OrgTxnIdData,
                        RespStatus = 1,
                        RespMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR
                    {
                        txnid = MsgIdData,
                        txnno = OrgTxnIdData,
                        orgtxnid = OrgTxnIdData,
                        respStatus = "1",
                        respMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                }
                else
                {
                    MessageType = "acmt.014.001.02";
                    XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                    if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                    if (!string.IsNullOrEmpty(MsgIdNode[0].LastChild.InnerText))
                        CreDtTmData = MsgIdNode[0].LastChild.InnerText;
                    else
                        CreDtTmData = DateTime.Now.ToString();
                    XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("PrcId");
                    if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].FirstChild.InnerText;
                    XmlNodeList StsNode = xmlDoc.GetElementsByTagName("Sts");
                    if (StsNode.Count == 1) StatData = StsNode[0].InnerText;
                    else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText;
                    else StatData = "";
                    XmlNodeList ErrMsgNode = xmlDoc.GetElementsByTagName("ReqTp");
                    if (ErrMsgNode.Count == 1) AddtlRsnInfData = ErrMsgNode[0].InnerText;
                    XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Tp");
                    if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;
                    if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(RsnData))) StatData = RsnData;
                    if (string.IsNullOrEmpty(AddtlRsnInfData)) AddtlRsnInfData = StatData;
                    if (AddtlRsnInfData.Trim() == "OPEN" || AddtlRsnInfData.Trim() == "CLSG")
                    {
                        if (StatData.ToLower() == "accepted")
                            responseStat = 0;
                    }
                    callbackFinal = new CallbackAccountManagementStatusReportResponse
                    {
                        Txnid = MsgIdData,
                        Txnno = OrgTxnIdData,
                        OrgTxnId = OrgTxnIdData,
                        RespStatus = responseStat,// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? 0 : 1,
                        RespMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                    callbackFinalBPR = new CallbackAccountManagementStatusReportResponseBPR
                    {
                        txnid = MsgIdData,
                        txnno = OrgTxnIdData,
                        orgtxnid = OrgTxnIdData,
                        respStatus = responseStat.ToString(),// AddtlRsnInfData == "OPEN" & StatData.ToLower() == "accepted" ? "0" : "1",
                        respMessage = StatData == null ? AddtlRsnInfData : StatData
                    };
                }

                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                var bank = bkCode;
                PostJsonData = "";
                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                switch (bank)
                {
                    case 15://Access
                        try
                        {
                            var ACCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (ACCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (ACCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + ACCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var AccessBank_Gateway = new AccessBankGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var AccessResult = await AccessBank_Gateway.CallbackRequestAsync(new AccessBankGateway.Access_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = ACCallBackSett.ParamValue
                            });
                            if (AccessResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = AccessResult.RespStatus;
                            resp.RespMessage = AccessResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", AccessResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 20://AB Bank                        
                        try
                        {
                            var ABCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (ABCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (ABCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + ABCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var ABBank_Gateway = new ABBankGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var ABResult = await ABBank_Gateway.CallbackRequestAsync(new ABBankGateway.AB_CallBackRequestModel
                            {
                                token = ABCallBackSett.Data1,
                                PostData = PostJsonData,
                                PostUrl = ABCallBackSett.ParamValue
                            });
                            if (ABResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ABResult.RespStatus;
                            resp.RespMessage = ABResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", ABResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 30://Coge
                        try
                        {
                            var CogeCallBackSett = await db.GenericRepository.GetCOGE_CallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' URL Not Maintained");
                            if (CogeCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' " + CogeCallBackSett.RespMessage);

                            callbackFinal.Txnno = CogeCallBackSett.TxnNo;
                            PostJsonData = JsonConvert.SerializeObject(callbackFinal);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var Coge_GateWay = new CogeGateWay(LogFile);
                            var CogeResult = await Coge_GateWay.CallbackRequestAsync(new CogeGateWay.Coge_CallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CogeCallBackSett.ACC_OPEN_CALLBACK,
                                CALLBACK_USER = CogeCallBackSett.CALLBACK_USER,
                                CALLBACK_PWD = CogeCallBackSett.CALLBACK_PWD,
                                CALLBACK_BANKID = CogeCallBackSett.CALLBACK_BANKID,
                                CALLBACK_BRANCHID = CogeCallBackSett.CALLBACK_BRANCHID,
                                CALLBACK_CODE = CogeCallBackSett.CALLBACK_CODE,
                            });
                            if (CogeResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CogeResult.RespStatus;
                            resp.RespMessage = CogeResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", CogeResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 35://NCBA
                        try
                        {
                            var NCBACallBackSett = await db.GenericRepository.GetNCBA_CallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' URL Not Maintained");
                            if (NCBACallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_OPEN_CALLBACK' ");
                            if (NCBACallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' " + NCBACallBackSett.RespMessage);

                            callbackFinal.Txnno = NCBACallBackSett.TxnNo == null ? OrgTxnIdData : NCBACallBackSett.TxnNo;
                            PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var NCBA_GateWay = new NCBAGateway(LogFile);
                            var NCBAResult = await NCBA_GateWay.CallbackRequestAsync(new NCBAGateway.NCBA_CallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = NCBACallBackSett.ACC_OPEN_CALLBACK,
                                //CertPathpfx_=NCBACallBackSett.CERT_PATH,
                                //CertPwdpfx_=NCBACallBackSett.CERT_PWD,
                            });
                            if (NCBAResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = NCBAResult.RespStatus;
                            resp.RespMessage = NCBAResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", NCBAResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 44://BPR
                        try
                        {
                            //Get Parameters
                            PostJsonData = "";
                            var BPRCallBackSett = await db.GenericRepository.GetBPR_CallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' URL Not Maintained");
                            if (BPRCallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_AMEND_CALLBACK' ");
                            if (BPRCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_AMEND_CALLBACK' " + BPRCallBackSett.RespMessage);

                            callbackFinalBPR.txnno = BPRCallBackSett.TxnNo == null ? OrgTxnIdData : BPRCallBackSett.TxnNo;
                            //Post Data
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalBPR);
                            //Log.Infor(LogFile, "APIComplete_AccountMngtConfirmationResponseAsync_PayLoad", PostJsonData);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var BPR_GateWay = new BPRGateway(LogFile);
                            //Send Request
                            var BPRResult = await BPR_GateWay.AccountMngtConfirmationResponseAsync(PostJsonData, BPRCallBackSett.ACC_OPEN_CALLBACK);
                            if (BPRResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = BPRResult.RespStatus;
                            resp.RespMessage = BPRResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", resp.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 75://Zigama
                        try
                        {
                            var CZZCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (CZZCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (CZZCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + CZZCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data1))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_USER]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data2))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_PWD]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data3))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_CERTPATHPFX]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data4))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_CERTPWDPFX]'");
                            var Zigama_Gateway = new ZigamaGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var ZCSSResult = await Zigama_Gateway.CallbackRequestAsync(new ZigamaGateway.ZCSS_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CZZCallBackSett.ParamValue,
                                LoginData = CZZCallBackSett.Data1 + ':' + CZZCallBackSett.Data2,
                                CertPathpfx_ = CZZCallBackSett.Data3,
                                CertPwdpfx_ = CZZCallBackSett.Data4,
                            });
                            if (ZCSSResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ZCSSResult.RespStatus;
                            resp.RespMessage = ZCSSResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", ZCSSResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 76://BOA
                        try
                        {
                            var BOACallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (BOACallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (BOACallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + BOACallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var BOA_Gateway = new BOAGateway(LogFile);
                            var PostResult = await BOA_Gateway.CallbackRequestAsync(new BOAGateway.BOAPaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = BOACallBackSett.ParamValue,
                                CallBackUrl = BOACallBackSett.ParamValue,
                                CallBackData = PostJsonData,
                            });
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_from_CBS", ".......");
                            if (PostResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = PostResult.RespStatus;
                            resp.RespMessage = PostResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", PostResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 78://MTN code 078                      
                        try
                        {
                            var MTNCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (MTNCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (MTNCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + MTNCallBackSett.RespMessage);
                            var MTN_Gateway = new MTNGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_jsonData", PostJsonData);
                            var MTNResult = await MTN_Gateway.Payment_Confirmation_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                            {
                                MTN_Url = MTNCallBackSett.ParamValue,
                                MTN_jsonData = PostJsonData,
                                MTN_Username = MTNCallBackSett.Data1,
                                MTN_Password = MTNCallBackSett.Data2,
                                CertPathpfx_ = MTNCallBackSett.Data3,
                                CertPwdpfx_ = MTNCallBackSett.Data4
                            });
                            if (MTNResult == null)
                                throw new Exception("Null Response from MTN");
                            resp.RespStatus = MTNResult.RespStatus;
                            resp.RespMessage = MTNResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_RESPONSE_FROM_ECW_STAT", MTNResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open-ERROR", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 80://Unguka
                        try
                        {
                            // Fetch callback settings
                            var ungukaCallbackSettings = await db.GenericRepository.GetUngukaCallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);

                            // Validate required data and settings
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Setting 'ACC_OPEN_CALLBACK' URL Not Maintained.");

                            if (ungukaCallbackSettings == null)
                                throw new Exception("Null Client App Callback Setting 'ACC_OPEN_CALLBACK'.");

                            if (ungukaCallbackSettings.RespStatus > 0)
                                throw new Exception($"Client App Callback Setting 'ACC_OPEN_CALLBACK' Error: {ungukaCallbackSettings.RespMessage}");

                            // Prepare callback data
                            var callbackData = new
                            {
                                txnid = MsgIdData,
                                txnno = OrgTxnIdData ?? ungukaCallbackSettings.TxnNo,
                                orgtxnid = OrgTxnIdData,
                                respStatus = AddtlRsnInfData == "OPEN" && StatData.ToLower() == "rejected" ? "1" : "0",
                                respMessage = StatData ?? AddtlRsnInfData
                            };

                            // Convert to JSON
                            var postJsonData = JsonConvert.SerializeObject(callbackData);

                            // Validate post data
                            if (string.IsNullOrWhiteSpace(postJsonData))
                                throw new Exception("No request data submitted.");

                            // Post data to Unguka gateway
                            var ungukaGateway = new UngukaGateway(LogFile);
                            var ungukaResult = await ungukaGateway.AccountMngtConfirmationResponseAsync(new UngukaGateway.UngukaAccountMngtCallBackRequestModel
                            {
                                PostData = postJsonData,
                                PostUrl = ungukaCallbackSettings.ACC_OPEN_CALLBACK
                            });

                            // Validate Unguka response
                            if (ungukaResult == null)
                                throw new Exception("Null response from CBS.");

                            // Update response
                            resp.RespStatus = ungukaResult.RespStatus;
                            resp.RespMessage = ungukaResult.RespMessage;
                        }
                        catch (Exception ex)
                        {
                            // Log error and set failure response
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex.Message;
                        }
                        finally
                        {
                            // Log the end of process
                            Log.Infor(LogFile, "==========================END==========================", "");
                        }

                        break;

                    case 90://Usacco
                        try
                        {
                            var usaccoCallBackSett = await db.GenericRepository.GetUsaccoCallBackSettingsAsync(RswitchTxnType.acmt_011_001_02, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' URL Not Maintained");
                            if (usaccoCallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'ACC_OPEN_CALLBACK' ");
                            if (usaccoCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'ACC_OPEN_CALLBACK' " + usaccoCallBackSett.RespMessage);

                            PostJsonData = "";
                            var callbackFinalUsacco = new
                            {

                                txnid = MsgIdData,
                                txnno = OrgTxnIdData == null ? usaccoCallBackSett.TxnNo : OrgTxnIdData,// OrgTxnIdData,
                                orgtxnid = OrgTxnIdData,
                                respStatus = AddtlRsnInfData == "OPEN" & StatData.ToLower() == "rejected" ? "1" : "0",
                                respMessage = StatData == null ? AddtlRsnInfData : StatData,
                                messagetype = "100"
                            };


                            //Convert to Json
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalUsacco);
                            //PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var Usacco_GateWay = new UsaccoGateway(LogFile);
                            var usaccoResult = await Usacco_GateWay.AccountMngtConfirmationResponseAsync(new UsaccoGateway.UsaccoAccountMngtCallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = usaccoCallBackSett.ACC_OPEN_CALLBACK,
                            });
                            if (usaccoResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = usaccoResult.RespStatus;
                            resp.RespMessage = usaccoResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", NCBAResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    case 602://Copedu                        
                        try
                        {
                            var CPCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                            if (CPCallBackSett == null)
                                throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                            if (CPCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + CPCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var Copedu_Gateway = new CopeduGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackAccountManagementStatus_Open_ReqData", PostJsonData);
                            var CopeduResult = await Copedu_Gateway.CallbackRequestAsync(new CopeduGateway.Copedu_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = CPCallBackSett.ParamValue
                            });
                            if (CopeduResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CopeduResult.RespStatus;
                            resp.RespMessage = CopeduResult.RespMessage;
                            //Log.Infor(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Response_From_CBS_Stat", CopeduResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Open_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;

                    default://Others
                        var OtherCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_ACC_CALLBACK");
                        if (OtherCallBackSett == null)
                            throw new Exception("Account Opening Third Party Callback URL THIRD_PARTY_ACC_CALLBACK Not Maintained");
                        if (OtherCallBackSett.RespStatus > 0)
                            throw new Exception("Client App Callback Sett 'THIRD_PARTY_ACC_CALLBACK' " + OtherCallBackSett.RespMessage);
                        using (var restApi = new RestApiClient(OtherCallBackSett.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackAccountManagementStatus_Modification_Response_From_CBS_Stat()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3; resp.RespMessage = ex.Message;
            }
            await APIComplete_CallBackResponseAddAsync(new CallBackAddResponse { MsgId = OrgTxnIdData, RespStatus = resp.RespStatus, RespMessage = resp.RespMessage, RespMsgjSON = PostJsonData, MsgType = MessageType, Rswitchcallxml = request });
            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallbackPaymentConfirmationResponse(string request, int bkCode)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            string MsgIdData = "";
            string StsIdData = "";
            string CreDtTmData = "";
            string OrgTxnIdData = "";
            string StatData = "";
            string OrgnlInstrIdData = "";
            string OrgnlEndToEndIdData = "";
            string PostJsonData = "";

            try
            {
                //Log.Infor(LogFile, "==========================START========================== ", "");
                //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse _callback-Recieved from Rswitch ", request);
                resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
                //Read CallBack Request values
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].FirstChild.InnerText == null ? "" : MsgIdNode[0].FirstChild.InnerText;

                //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse _callback-Recieved from Rswitch ", MsgIdData);
                XmlNodeList CreDtTmDataNode = xmlDoc.GetElementsByTagName("CreDtTm");
                if (CreDtTmDataNode.Count == 1) CreDtTmData = CreDtTmDataNode[0].InnerText == null ? "" : CreDtTmDataNode[0].InnerText;
                if (string.IsNullOrEmpty(CreDtTmData)) CreDtTmData = DateTime.Now.ToString();

                XmlNodeList OrgTxnIdNode = xmlDoc.GetElementsByTagName("OrgnlTxId");
                if (OrgTxnIdNode.Count == 1) OrgTxnIdData = OrgTxnIdNode[0].InnerText;

                XmlNodeList OrgnlInstrIdNode = xmlDoc.GetElementsByTagName("OrgnlInstrId");
                if (OrgnlInstrIdNode.Count == 1) OrgnlInstrIdData = OrgnlInstrIdNode[0].InnerText;

                XmlNodeList OrgnlEndToEndIdNode = xmlDoc.GetElementsByTagName("OrgnlEndToEndId");
                if (OrgnlEndToEndIdNode.Count == 1) OrgnlEndToEndIdData = OrgnlEndToEndIdNode[0].InnerText;

                XmlNodeList StsNode = xmlDoc.GetElementsByTagName("TxSts");
                if (StsNode.Count == 1) StatData = StsNode[0].InnerText;
                else if (StsNode.Count == 2) StatData = StsNode[0].FirstChild.InnerText;
                else StatData = "";

                XmlNodeList StsIdNode = xmlDoc.GetElementsByTagName("StsId");
                if (StsIdNode.Count == 1) StsIdData = StsIdNode[0].InnerText;
                if ((string.IsNullOrEmpty(StatData)) & (!string.IsNullOrEmpty(StsIdData))) StatData = StsIdData;
                //Create CallBack Request
                //Modify Status
                int finalstatus = 1;
                if (StatData == "ACSC")
                {
                    finalstatus = 0;

                }
                else if (StatData == "CANC" || StatData == "RJCT")
                {
                    finalstatus = 1;
                }
                else
                    finalstatus = 1;
                var callbackFinal = new CallbackPaymentConfirmationResponse
                {
                    Txnid = MsgIdData,
                    Txnno = OrgTxnIdData,
                    OrgTxnId = OrgnlInstrIdData,
                    RespStatus = finalstatus,//StatData == "ACSC" ? 0 : 2,  
                    RespMessage = StatData
                };


                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                var bank = bkCode;

                ////---- Serialize data
                PostJsonData = JsonConvert.SerializeObject(callbackFinal);

                switch (bank)
                {
                    case 15://Access
                        try
                        {
                            var ACCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_OUT_CALLBACK");
                            if (ACCallBackSett == null)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (ACCallBackSett.RespStatus > 0)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' " + ACCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse _Access_ReqData", PostJsonData);
                            var AccessBank_Gateway = new AccessBankGateway(LogFile);
                            var AccessResult = await AccessBank_Gateway.CallbackRequestAsync(new AccessBankGateway.Access_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = ACCallBackSett.ParamValue
                            });
                            if (AccessResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = AccessResult.RespStatus;
                            resp.RespMessage = AccessResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse _Access_Response_From_CBS_Stat", AccessResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse-Access_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 20://AB Bank                        
                        try
                        {
                            var ABCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_OUT_CALLBACK");
                            if (ABCallBackSett == null)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (ABCallBackSett.RespStatus > 0)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' " + ABCallBackSett.RespMessage);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            var ABBank_Gateway = new ABBankGateway(LogFile);
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_ABBank_ReqData", PostJsonData); 
                            var ABResult = await ABBank_Gateway.CallbackRequestAsync(new ABBankGateway.AB_CallBackRequestModel
                            {
                                token = ABCallBackSett.Data1,
                                PostData = PostJsonData,
                                PostUrl = ABCallBackSett.ParamValue,

                            });
                            if (ABResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ABResult.RespStatus;
                            resp.RespMessage = ABResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_ABBank_Response_From_CBS_Stat", ABResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse_ABBank_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 30://Coge
                        try
                        {
                            var CogeCallBackSett = await db.GenericRepository.GetCOGE_CallBackSettingsAsync(RswitchTxnType.pacs_002_001_10, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (CogeCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'PYMT_OUT_CALLBACK' " + CogeCallBackSett.RespMessage);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_Coge_ReqData", PostJsonData);
                            var Coge_GateWay = new CogeGateWay(LogFile);
                            var CogeResult = await Coge_GateWay.CallbackRequestAsync(new CogeGateWay.Coge_CallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CogeCallBackSett.PYMT_OUT_CALLBACK,
                                CALLBACK_USER = CogeCallBackSett.CALLBACK_USER,
                                CALLBACK_PWD = CogeCallBackSett.CALLBACK_PWD,
                                CALLBACK_BANKID = CogeCallBackSett.CALLBACK_BANKID,
                                CALLBACK_BRANCHID = CogeCallBackSett.CALLBACK_BRANCHID,
                                CALLBACK_CODE = CogeCallBackSett.CALLBACK_CODE,

                            });
                            if (CogeResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CogeResult.RespStatus;
                            resp.RespMessage = CogeResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_Coge_Response_From_CBS_Stat", CogeResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse_Coge_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 35://NCBA
                        try
                        {
                            var NCBACallBackSett = await db.GenericRepository.GetNCBA_CallBackSettingsAsync(RswitchTxnType.pacs_002_001_10, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (NCBACallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'PYMT_OUT_CALLBACK' ");
                            if (NCBACallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'PYMT_OUT_CALLBACK' " + NCBACallBackSett.RespMessage);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");

                            //if (string.IsNullOrEmpty(NCBACallBackSett.CERT_PATH))
                            //    throw new Exception("Client App Callback Sett CERT_PATH EndPoint Is Null - Not Posted for MsgId-" + OrgTxnIdData); 
                            //if (string.IsNullOrEmpty(NCBACallBackSett.CERT_PWD))
                            //    throw new Exception("Client App Callback Sett CERT_PWD EndPoint Is Null - Not Posted for MsgId-" + OrgTxnIdData);

                            var NCBA_GateWay = new NCBAGateway(LogFile);
                            var NCBAResult = await NCBA_GateWay.PaymentConfirmationResponseAsync(new NCBAGateway.NCBA_CallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = NCBACallBackSett.PYMT_OUT_CALLBACK,
                                //CertPathpfx_= NCBACallBackSett.CERT_PATH,
                                //CertPwdpfx_= NCBACallBackSett.CERT_PWD
                            });
                            if (NCBAResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = NCBAResult.RespStatus;
                            resp.RespMessage = NCBAResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_Response_From_CBS_Stat", NCBAResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 44://BPR
                        try
                        {
                            PostJsonData = "";
                            var callbackFinalPBR = new
                            {
                                orgtxnid = OrgnlInstrIdData,
                                txnid = MsgIdData,
                                respStatus = finalstatus.ToString(),
                                respMessage = StatData,
                                txnno = OrgTxnIdData
                            };
                            //Convert to Json
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalPBR);
                            var BPR_GateWay = new BPRGateway(LogFile);
                            var BPRCallBackSett = await db.GenericRepository.GetBPR_CallBackSettingsAsync(RswitchTxnType.pacs_002_001_10, MsgIdData, OrgTxnIdData);
                            if (BPRCallBackSett == null)
                            {
                                throw new Exception("Null Client App Callback Sett 'PYMT_OUT_CALLBACK'");
                            }
                            else if (BPRCallBackSett.RespStatus > 0)
                            {
                                throw new Exception("Client App Callback Sett 'PYMT_OUT_CALLBACK' " + BPRCallBackSett.RespMessage);
                            }
                            else
                            {

                                if (!string.IsNullOrEmpty(PostJsonData))
                                {
                                    //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_PayLoad", PostJsonData);                                   
                                    var BPRResult = await BPR_GateWay.OutPaymentConfirmationResponseAsync(PostJsonData, BPRCallBackSett.PYMT_OUT_CALLBACK);
                                    if (BPRResult == null)
                                    {
                                        resp.RespStatus = 3;
                                        resp.RespMessage = "Null OutPaymentConfirmationResponseAsync Response from CBS";
                                        Log.Error(LogFile, "Bl.OutPaymentConfirmationResponseAsync", resp.RespMessage);
                                    }
                                    else
                                    {
                                        resp.RespStatus = BPRResult.RespStatus;
                                        resp.RespMessage = BPRResult.RespMessage;
                                    }
                                }
                                else
                                {
                                    resp.RespStatus = 3;
                                    resp.RespMessage = "Null OutPaymentConfirmationResponseAsync -CallBack Request is Nul";
                                    Log.Error(LogFile, "Bl.OutPaymentConfirmationResponseAsync", resp.RespMessage);
                                }
                            }
                            //Incase of RJCT/CANC or Any other reason not Equal to ACSC
                            if (StatData == "CANC" || StatData == "RJCT")
                            {
                                //Reversal Area and Validation
                                if (!string.IsNullOrEmpty(BPRCallBackSett.PYMT_RVS_CALLBACK))
                                {
                                    if (string.IsNullOrEmpty(BPRCallBackSett.Data1))
                                    {
                                        Log.Error(LogFile, "OutPaymentConfirmationResponseAsync-PYMT_RVS_CALLBACK", "Reversal Request Body is Null");
                                    }
                                    else
                                    {
                                        //Perform Reversal
                                        var SendRvs = await BPR_GateWay.PostTxnReversalToCBSAsync(BPRCallBackSett.Data1, BPRCallBackSett.Data2, BPRCallBackSett.Data3, BPRCallBackSett.PYMT_RVS_CALLBACK);

                                        //Update Reversal
                                        if (SendRvs == null)
                                        {
                                            Log.Error(LogFile, "Bl.OutPaymentConfirmationResponseAsync.PostTxnReversalToCBSAsync-CBS Out " + MsgIdData, "RVS Null Response from CBS");
                                            await db.RndpsRepository.UpdatePostOutwardReversalStatus(MsgIdData, 2, "Failed", "Null Response from CBS", SendRvs.respdata, BPRCallBackSett.Data1);
                                        }
                                        else
                                        {

                                            Log.Infor(LogFile, "Bl.OutPaymentConfirmationResponseAsync.PostTxnReversalToCBSAsync.Stat" + MsgIdData, SendRvs.RespMessage);
                                            if (SendRvs.RespStatus == 0) //Success 
                                                await db.RndpsRepository.UpdatePostOutwardReversalStatus(MsgIdData, 1, SendRvs.Data1, SendRvs.RespMessage, SendRvs.respdata, BPRCallBackSett.Data1);
                                            else
                                                await db.RndpsRepository.UpdatePostOutwardReversalStatus(MsgIdData, 2, "Failed", SendRvs.RespMessage, SendRvs.respdata, BPRCallBackSett.Data1);
                                        };

                                    }
                                }
                                else
                                {
                                    Log.Error(LogFile, "Bl.OutPaymentConfirmationResponseAsync.PYMT_RVS_CALLBACK", "Client App Callback Sett");
                                }
                            }
                            Log.Infor(LogFile, "Bl.OutPaymentConfirmationResponseAsync.e_Response_From_CBS_Stat", resp.RespMessage);

                        }
                        catch (Exception ex)
                        {
                            Log.Error(LogFile, "Bl.OutPaymentConfirmationResponseAsync.Error", ex.Message);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 75://Zigama
                        try
                        {
                            var CZZCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_OUT_CALLBACK");
                            if (CZZCallBackSett == null)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (CZZCallBackSett.RespStatus > 0)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' " + CZZCallBackSett.RespMessage);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data1))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_USER]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data2))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_PWD]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data3))
                                throw new Exception("Third Party API UserName Not Maintained '[THIRD_PARTY_CERTPATHPFX]'");
                            if (string.IsNullOrEmpty(CZZCallBackSett.Data4))
                                throw new Exception("Third Party API Password Not Maintained '[THIRD_PARTY_CERTPWDPFX]'");
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_ZCSS_ReqData", PostJsonData);
                            var Zigama_Gateway = new ZigamaGateway(LogFile);
                            var ZCSSResult = await Zigama_Gateway.CallbackRequestAsync(new ZigamaGateway.ZCSS_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = CZZCallBackSett.ParamValue,
                                LoginData = CZZCallBackSett.Data1 + ':' + CZZCallBackSett.Data2,
                                CertPathpfx_ = CZZCallBackSett.Data3,
                                CertPwdpfx_ = CZZCallBackSett.Data4,
                            });
                            if (ZCSSResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = ZCSSResult.RespStatus;
                            resp.RespMessage = ZCSSResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_ZCSS_Response_From_CBS_Stat", ZCSSResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse_ZCSS_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 76://BOA
                        try
                        {
                            var BOACallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_OUT_CALLBACK");
                            if (BOACallBackSett == null)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (BOACallBackSett.RespStatus > 0)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' " + BOACallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_ReqData", PostJsonData);
                            var BOA_Gateway = new BOAGateway(LogFile);
                            var PostResult = await BOA_Gateway.CallbackRequestAsync(new BOAGateway.BOAPaymentRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = BOACallBackSett.ParamValue,
                                CallBackData = PostJsonData,
                                CallBackUrl = BOACallBackSett.ParamValue,
                            });
                            if (PostResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = PostResult.RespStatus;
                            resp.RespMessage = PostResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_Response_From_CBS_Stat", PostResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 78://MTN code 078                      
                        try
                        {
                            var MTNCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_OUT_CALLBACK");
                            if (MTNCallBackSett == null)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (MTNCallBackSett.RespStatus > 0)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' " + MTNCallBackSett.RespMessage);
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse _MTN_jsonData", PostJsonData);
                            var MTN_Gateway = new MTNGateway(LogFile);
                            var MTNResult = await MTN_Gateway.Payment_Confirmation_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                            {
                                MTN_Url = MTNCallBackSett.ParamValue,
                                MTN_jsonData = PostJsonData,
                                MTN_Username = MTNCallBackSett.Data1,
                                MTN_Password = MTNCallBackSett.Data2,
                                CertPathpfx_ = MTNCallBackSett.Data3,
                                CertPwdpfx_ = MTNCallBackSett.Data4
                            });
                            if (MTNResult == null)
                                throw new Exception("Null Response from MTN");
                            resp.RespStatus = MTNResult.RespStatus;
                            resp.RespMessage = MTNResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse _MTN_RESPONSE_FROM_ECW_STAT", MTNResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse-ERROR", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 80://Unguka
                        try
                        {
                            // Prepare callback data
                            var callbackData = new
                            {
                                orgtxnid = OrgnlInstrIdData,
                                txnid = MsgIdData,
                                respStatus = finalstatus.ToString(),
                                respMessage = StatData,
                                txnno = OrgTxnIdData
                            };

                            // Convert to JSON
                            var postJsonData = JsonConvert.SerializeObject(callbackData);

                            // Fetch callback settings
                            var ungukaCallbackSettings = await db.GenericRepository.GetUngukaCallBackSettingsAsync(RswitchTxnType.pacs_002_001_10, MsgIdData, OrgTxnIdData);

                            // Validate required data and settings
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Setting 'PYMT_OUT_CALLBACK' URL Not Maintained.");

                            if (ungukaCallbackSettings == null)
                                throw new Exception("Null Client App Callback Setting 'PYMT_OUT_CALLBACK'.");

                            if (ungukaCallbackSettings.RespStatus > 0)
                                throw new Exception($"Client App Callback Setting 'PYMT_OUT_CALLBACK' Error: {ungukaCallbackSettings.RespMessage}");

                            // Validate post data
                            if (string.IsNullOrWhiteSpace(postJsonData))
                                throw new Exception("No request data submitted.");

                            // Post data to Unguka gateway
                            var ungukaGateway = new UngukaGateway(LogFile);
                            var ungukaResult = await ungukaGateway.PaymentConfirmationResponseAsync(new UngukaGateway.UngukaPaymentCallBackRequestModel
                            {
                                PostData = postJsonData,
                                PostUrl = ungukaCallbackSettings.PYMT_OUT_CALLBACK
                            });

                            // Validate Unguka response
                            if (ungukaResult == null)
                                throw new Exception("Null response from CBS.");

                            // Update response
                            resp.RespStatus = ungukaResult.RespStatus;
                            resp.RespMessage = ungukaResult.RespMessage;
                        }
                        catch (Exception ex)
                        {
                            // Log error and set failure response
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse.Error", ex);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex.Message;
                        }
                        finally
                        {
                            Log.Infor(LogFile, "==========================END==========================", "");
                        }
                        break;
                    case 90://USACCO
                        try
                        {
                            PostJsonData = "";
                            var callbackFinalUsacco = new
                            {
                                orgtxnid = OrgnlInstrIdData,
                                txnid = MsgIdData,
                                respStatus = finalstatus.ToString(),
                                respMessage = StatData,
                                txnno = OrgTxnIdData,
                                messagetype = "300"
                            }; ;
                            //Convert to Json
                            PostJsonData = JsonConvert.SerializeObject(callbackFinalUsacco);
                            var UsaccoCallBackSett = await db.GenericRepository.GetUsaccoCallBackSettingsAsync(RswitchTxnType.pacs_002_001_10, MsgIdData, OrgTxnIdData);
                            if (OrgTxnIdData == null)
                                throw new Exception("Client App Callback Sett 'PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (UsaccoCallBackSett == null)
                                throw new Exception("Null Client App Callback Sett 'PYMT_OUT_CALLBACK' ");
                            if (UsaccoCallBackSett.RespStatus > 0)
                                throw new Exception("Client App Callback Sett 'PYMT_OUT_CALLBACK' " + UsaccoCallBackSett.RespMessage);
                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");


                            var Usacco_GateWay = new UsaccoGateway(LogFile);
                            var usaccoResult = await Usacco_GateWay.PaymentConfirmationResponseAsync(new UsaccoGateway.UsaccoPaymentCallBackRequestModel
                            {
                                PostData = PostJsonData,
                                PostUrl = UsaccoCallBackSett.PYMT_OUT_CALLBACK,
                            });
                            if (usaccoResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = usaccoResult.RespStatus;
                            resp.RespMessage = usaccoResult.RespMessage;
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    case 602://Copedu                        
                        try
                        {
                            var CPCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_OUT_CALLBACK");
                            if (CPCallBackSett == null)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' URL Not Maintained");
                            if (CPCallBackSett.RespStatus > 0)
                                throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' " + CPCallBackSett.RespMessage);

                            if (PostJsonData == null || string.IsNullOrEmpty(PostJsonData))
                                throw new Exception("No Request Submitted");
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse _Copedu_ReqData", PostJsonData);
                            var Copedu_Gateway = new CopeduGateway(LogFile);
                            var CopeduResult = await Copedu_Gateway.CallbackRequestAsync(new CopeduGateway.Copedu_PaymentRequestModel
                            {
                                PostData = PostJsonData,
                                Post_Url = CPCallBackSett.ParamValue
                            });
                            if (CopeduResult == null)
                                throw new Exception("Null Response from CBS");
                            resp.RespStatus = CopeduResult.RespStatus;
                            resp.RespMessage = CopeduResult.RespMessage;
                            //Log.Infor(LogFile, "APIComplete_CallbackPaymentConfirmationResponse_Copedu_Response_From_CBS_Stat", CopeduResult.RespMessage);
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse_Copedu_Error", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        //Log.Infor(LogFile, "==========================END========================== ", "");
                        break;
                    default://Others
                        var OthersCallBackSett = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_OUT_CALLBACK");
                        if (OthersCallBackSett == null)
                            throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' URL Not Maintained");
                        if (OthersCallBackSett.RespStatus > 0)
                            throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_OUT_CALLBACK' " + OthersCallBackSett.RespMessage);

                        using (var restApi = new RestApiClient(OthersCallBackSett.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {

                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentConfirmationResponse()", ex);
            }
            await APIComplete_CallBackResponseAddAsync(new CallBackAddResponse { MsgId = MsgIdData, RespStatus = resp.RespStatus, RespMessage = resp.RespMessage, RespMsgjSON = PostJsonData, MsgType = "pacs.002.001.10", Rswitchcallxml = request });
            return resp;
        }

        public async Task<BaseEntity> APIComplete_CallbackPaymentReversalResponse(string request, int bkCode)
        {
            var resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
            string MsgIdData = "";
            string OrgnlMsgIdData = "";
            string CreDtTmData = "";
            string OrgnlCreDtTmData = "";
            string IntrBkSttlmDtData = "";
            string OrgTxnIdData = "";
            string OrgnlEndToEndIdData = "";
            string RvslIdData = "";
            string RvsdInstdAmtData = "";
            string RsnData = "";
            string PostJsonData = "";
            try
            {
                resp = new BaseEntity { RespStatus = 1, RespMessage = "Request received but was not processed!" };
                //Read CallBack Request values
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(request);
                XmlNodeList MsgIdNode = xmlDoc.GetElementsByTagName("MsgId");
                if (MsgIdNode.Count == 1) MsgIdData = MsgIdNode[0].InnerText;

                XmlNodeList CreDtTmNode = xmlDoc.GetElementsByTagName("CreDtTm");
                if (CreDtTmNode.Count == 1) CreDtTmData = CreDtTmNode[0].InnerText;

                XmlNodeList IntrBkSttlmDtNode = xmlDoc.GetElementsByTagName("IntrBkSttlmDt");
                if (IntrBkSttlmDtNode.Count == 1) IntrBkSttlmDtData = IntrBkSttlmDtNode[0].InnerText;

                XmlNodeList OrgnlMsgIdNode = xmlDoc.GetElementsByTagName("OrgnlMsgId");
                if (OrgnlMsgIdNode.Count == 1) OrgnlMsgIdData = OrgnlMsgIdNode[0].InnerText;

                XmlNodeList OrgnlCreDtTmNode = xmlDoc.GetElementsByTagName("OrgnlCreDtTm");
                if (OrgnlCreDtTmNode.Count == 1) OrgnlCreDtTmData = OrgnlCreDtTmNode[0].InnerText;

                XmlNodeList RvslIdNode = xmlDoc.GetElementsByTagName("RvslId");
                if (RvslIdNode.Count == 1) RvslIdData = RvslIdNode[0].InnerText;

                XmlNodeList OrgnlEndToEndIdNode = xmlDoc.GetElementsByTagName("OrgnlEndToEndId");
                if (OrgnlEndToEndIdNode.Count == 1) OrgnlEndToEndIdData = OrgnlEndToEndIdNode[0].InnerText;

                XmlNodeList OrgnlTxIdNode = xmlDoc.GetElementsByTagName("OrgnlTxId");
                if (OrgnlTxIdNode.Count == 1) OrgTxnIdData = OrgnlTxIdNode[0].InnerText;

                XmlNodeList RvsdInstdAmtNode = xmlDoc.GetElementsByTagName("RvsdInstdAmt");
                if (RvsdInstdAmtNode.Count == 1) RvsdInstdAmtData = RvsdInstdAmtNode[0].InnerText;

                XmlNodeList RsnNode = xmlDoc.GetElementsByTagName("Rsn");
                if (RsnNode.Count == 1) RsnData = RsnNode[0].InnerText;

                //Create CallBack Request
                var callbackFinal = new CallbackPaymentReversalResponse
                {
                    Txnid = MsgIdData,
                    Txnno = OrgTxnIdData,
                    //Direction= "Outbound",
                    Orgtxnid = OrgTxnIdData,
                    RespStatus = 4,
                    RespMessage = "Payment Reversal-" + RsnData
                };
                //get Callback Url               
                var ThirdPartyParams = await db.GenericRepository.GetParamDataAsync("THIRD_PARTY_PYMT_RVS_CALLBACK");
                if (ThirdPartyParams == null)
                    throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_RVS_CALLBACK' URL Not Maintained");
                if (ThirdPartyParams.RespStatus > 0)
                    throw new Exception("Payment Status Third Party Callback 'THIRD_PARTY_PYMT_RVS_CALLBACK' " + ThirdPartyParams.RespMessage);

                //---- Serialize data
                PostJsonData = JsonConvert.SerializeObject(callbackFinal);
                if (bkCode == 0)
                {
                    resp = new BaseEntity { RespStatus = 2, RespMessage = "Bank details have not been maintained. Please contact the database administrator." };
                    return resp;
                }
                var bank = bkCode;
                switch (bank)
                {
                    case 78://MTN code 078                      
                        try
                        {
                            var MTN_Gateway = new MTNGateway(LogFile);
                            var MTNResult = await MTN_Gateway.Payment_Reversal_Inbound_CallAsync(new MTNGateway.MTN_PaymentRequestModel
                            {
                                MTN_Url = ThirdPartyParams.ParamValue,
                                MTN_jsonData = PostJsonData,
                                MTN_Username = ThirdPartyParams.Data1,
                                MTN_Password = ThirdPartyParams.Data2,
                                CertPathpfx_ = ThirdPartyParams.Data3,
                                CertPwdpfx_ = ThirdPartyParams.Data4
                            });
                            if (MTNResult == null)
                                throw new Exception("Null Response from MTN");
                            resp.RespStatus = MTNResult.RespStatus;
                            resp.RespMessage = MTNResult.RespMessage;
                        }
                        catch (Exception ex3)
                        {
                            Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentReversalResponse 2: ", ex3);
                            resp.RespStatus = 3;
                            resp.RespMessage = ex3.Message;
                        }
                        break;
                    case 30://Coge                         
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentReversalResponse()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                    case 175://Zigama
                             //Post Request to Third Party Now
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentReversalResponse()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;

                    default://Others
                        using (var restApi = new RestApiClient(ThirdPartyParams.ParamValue, RestApiClient.RequestType.Post, logFile: LogFile))
                        {
                            //--- Make request
                            var result = await restApi.SendRequestAsync(PostJsonData, RestApiClient.ContentType.JSON);
                            //---- Process result
                            if (result.Success)
                            {
                                //--- Get data
                                resp.RespStatus = 0;
                                resp.RespMessage = "Successful";
                            }
                            else
                            {
                                //--- Error response
                                Log.Error(LogFile, "Bl.APIComplete_CallbackPaymentReversalResponse()", result.Data);
                                resp.RespStatus = 2;
                                resp.RespMessage = result.Exception.ToString();
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                resp.RespStatus = 3; resp.RespMessage = ex.Message;
            }
            await APIComplete_CallBackResponseAddAsync(new CallBackAddResponse { MsgId = MsgIdData, RespStatus = resp.RespStatus, RespMessage = resp.RespMessage, RespMsgjSON = PostJsonData, MsgType = "pacs.007.001.09", Rswitchcallxml = request });

            return resp;
        }

        public async Task<BaseEntity> BPRPostOutwardtoCBS(string TxnNo)
        {
            var resp = new BaseEntity();
            // Log.Infor(LogFile, "==========================START========================================================= ", "");
            try
            {
                var BPR_Gateway = new BPRGateway(LogFile);
                //Get  Upload Data
                var PostData = await db.RndpsRepository.GetBPRPostOutData(TxnNo);
                //PYMT_CUSTINFO_CALLBACK as Data2, CustInfodata as Data3,PYMT_IN_CALLBACK as Data4,CBSPostJson as Data5,CBS_USER as Data6,CBS_PWD as Data7
                if (PostData == null)
                {
                    //throw new Exception("No Data to be Posted for MsgId-" + MessageId);
                    resp.RespStatus = 1;
                    resp.RespMessage = "Null Post Data GetBPRPostData->" + TxnNo;
                    await db.RndpsRepository.UpdatePostOutwardStatus(TxnNo, 9, "", resp.RespMessage, resp.RespMessage);
                    //UpdatePostOutwardStatus(int code, int Status, string CBSRef, string CBSMessage, string cbsrespdata);                    
                    Log.Error(LogFile, "Bl.BPRPostOutwardtoCBS " + TxnNo, resp.RespMessage);
                    return resp;
                }
                else if (PostData.RespStatus > 0)
                {
                    resp.RespStatus = 1;
                    resp.RespMessage = PostData.RespMessage + " TxnNo-" + TxnNo;
                    await db.RndpsRepository.UpdatePostOutwardStatus(TxnNo, 9, "", resp.RespMessage, resp.RespMessage);
                    Log.Error(LogFile, "Bl.BPRPostOutwardtoCBS " + TxnNo, resp.RespMessage);
                    return resp;
                }
                //Validate Customer Account
                //PYMT_CUSTINFO_CALLBACK as Data2||CustInfodata as Data3||CBS_USER as Data6||CBS_PWD as Data7
                //var BPRcustinforeq = await BPR_Gateway.CustomerAccountStatusRequestAsync(PostData.Data3, PostData.Data6, PostData.Data7, PostData.Data2);
                //if (BPRcustinforeq == null)
                //{
                //    resp.RespStatus = 1;
                //    resp.RespMessage = "No Response from CBS";
                //    var update = db.RndpsRepository.UpdatePostOutwardStatus(TxnNo, 9, "", resp.RespMessage, resp.RespMessage);
                //    Log.Error(LogFile, "Bl.BPRPostOutwardtoCBS " + TxnNo, resp.RespMessage);
                //    return resp;
                //}

                //if (BPRcustinforeq.RespStatus > 0)
                //{
                //    resp.RespStatus = 1;
                //    resp.RespMessage = BPRcustinforeq.RespMessage;
                //    var update = db.RndpsRepository.UpdatePostOutwardStatus(TxnNo, 9, "", BPRcustinforeq.RespMessage, BPRcustinforeq.respdata);
                //    Log.Error(LogFile, "Bl.BPRPostOutwardtoCBS " + TxnNo, resp.RespMessage);
                //    return resp;
                //} 
                //Post Txns    
                //Log.Infor(LogFile, "Bl.BPRPostOutwardtoCBS " + TxnNo, PostData.Data5);
                //PYMT_IN_CALLBACK as Data4||CBSPostJson as Data5||CBS_USER as Data6||CBS_PWD as Data7
                var SendToCBSResult = await BPR_Gateway.PostTxnToCBSAsync(PostData.Data5, PostData.Data6, PostData.Data7, PostData.Data4);
                //Log.Infor(LogFile, "Bl.BPRPostOutwardtoCBS-RESPONSE_FROM CBS " + TxnNo, "RECIEVED");
                if (SendToCBSResult == null)
                {
                    Log.Error(LogFile, "Bl.BPRPostOutwardtoCBS-RESPONSE_FROM CBS " + TxnNo, "Null Response from CBS");
                    var update = db.RndpsRepository.UpdatePostOutwardStatus(TxnNo, 2, "Failed", "Null Response from CBS", SendToCBSResult.respdata);
                    resp.RespStatus = 1;
                    resp.RespMessage = "Null Response from CBS";
                }
                else
                {
                    resp.RespStatus = SendToCBSResult.RespStatus;
                    resp.RespMessage = SendToCBSResult.RespMessage;
                    Log.Infor(LogFile, "Bl.BPRPostOutwardtoCBS-RESPONSE_FROM_CBS_STAT " + TxnNo, SendToCBSResult.RespMessage);
                    if (SendToCBSResult.RespStatus == 0) //Success
                    {
                        var update = db.RndpsRepository.UpdatePostOutwardStatus(TxnNo, 1, SendToCBSResult.Data1, SendToCBSResult.RespMessage, SendToCBSResult.respdata);
                        resp.RespStatus = 0;
                        resp.RespMessage = SendToCBSResult.RespMessage;
                    }
                    else
                    {
                        var update = db.RndpsRepository.UpdatePostOutwardStatus(TxnNo, 2, SendToCBSResult.Data1 == null ? "Failed" : SendToCBSResult.Data1, SendToCBSResult.RespMessage, SendToCBSResult.respdata);
                        resp.RespStatus = 1;
                        resp.RespMessage = SendToCBSResult.RespMessage;
                    };
                };
                Log.Infor(LogFile, "==================END=================================================== ", "");
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BPRPostOutwardtoCBS-Error", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }


        public async Task<BaseEntity> APIComplete_CallBackResponseAddAsync(CallBackAddResponse model)
        {
            var resp = new BaseEntity { };
            try
            {
                resp = await db.RndpsRepository.Create_CallBackResponseAddAsync(model);
                if (resp == null)
                    throw new Exception("Null Response");
                if (resp.RespStatus > 0)
                    throw new Exception(resp.RespMessage);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.APIComplete_CallBackResponseAddAsync-Error", ex);
            }
            return resp;
        }

        #endregion

        #region API Methods 
        public ResponseData ApiTokenHeaderAsync(ApiRequest request)
        {
            ResponseData resp = new ResponseData
            {
                RespStatus = 1,
                Message = "Request received but was not processed!"
            };
            if (request == null)
                return new ResponseData { RespStatus = 1, Message = "Null Request Received hence Operation Aborted!" };
            var modeldata = new AuthApiUser();
            modeldata = JsonConvert.DeserializeObject<AuthApiUser>(request.Content.ToString());
            if (modeldata == null)
                return resp;
            string appid = modeldata.appId;
            string appKey = modeldata.appKey;
            if (string.IsNullOrEmpty(appid))
                throw new Exception("App Id is Missing");
            if (string.IsNullOrEmpty(appKey))
                throw new Exception("App Key is Missing");
            var header = Util.GenerateAuthHeader(appid, appKey);
            return new ResponseData
            {
                RespStatus = 0,
                Data = new { header_data = header },
                Message = "OK"
            };
        }
        public ResponseData ApiLoginRequestTestAsync(ApiRequest request)
        {
            ResponseData resp = new ResponseData
            {
                RespStatus = 1,
                Message = "Request received but was not processed!"
            };
            if (request == null)
                return new ResponseData { RespStatus = 1, Message = "Null Request Received hence Operation Aborted!" };
            Log.Infor(LogFile, "Bl.ApiLoginRequestTestAsync: Request -> ", JsonConvert.SerializeObject(request));
            var modeldata = new AuthApiUser();
            modeldata = JsonConvert.DeserializeObject<AuthApiUser>(request.Content.ToString());
            if (modeldata == null)
                return resp;
            string appid = modeldata.appId;
            string appKey = modeldata.appKey;
            //Log.Infor(LogFile, "ApiLoginRequestTestAsync: appId -> ", appid);
            //Log.Infor(LogFile, "ApiLoginRequestTestAsync: appKey -> ", appKey);
            if (string.IsNullOrEmpty(appid))
                throw new Exception("App Id is Missing");
            if (string.IsNullOrEmpty(appKey))
                throw new Exception("App Key is Missing");
            var header = Util.GenerateAuthHeader(appid, appKey);
            return new ResponseData
            {
                RespStatus = 0,
                Data = new { header_data = header },
                Message = "OK"
            };
        }
        public async Task<ResponseData> ApiLoginRequestAsync(ApiRequest request)
        {
            ResponseData resp = new ResponseData
            {
                RespStatus = 1,
                Message = "Request received but was not processed!"
            };
            if (request == null)
                return new ResponseData { RespStatus = 1, Message = "Null Request Received hence Operation Aborted!" };

            //Log.Infor(LogFile, "ApiLoginRequestAsync: Request -> ", JsonConvert.SerializeObject(request));
            var modeldata = new AuthApiUser();

            modeldata = JsonConvert.DeserializeObject<AuthApiUser>(request.Content.ToString());

            if (modeldata == null)
                return resp;

            string appid = modeldata.appId;
            string appKey = modeldata.appKey;


            //Log.Infor(LogFile, "ApiLoginRequestAsync: appId -> ", appid);
            //Log.Infor(LogFile, "ApiLoginRequestAsync: appKey -> ", appKey);
            var data = await db.SecurityRepository.APIAuthUsersAsync(appid, appKey);
            if (data.RespStatus > 0)
            {
                return new ResponseData
                {
                    RespStatus = data.RespStatus,
                    Data = new { ErrorCode = 401, Successful = false, AuthToken = "", Expiry = "" },
                    Message = data.RespMessage
                };
            }
            else
            {
                //Generate Token               
                var verifyResults = await db.SecurityRepository.VerifyAppAsync(appid);
                if (verifyResults.RespStatus == 0)
                {
                    int appCode = Convert.ToInt32(verifyResults.Data1);
                    var security = new BTSecurity();
                    if (verifyResults.Data2.Equals(appKey))
                    {
                        string token = security.GenerateSalt(30);
                        var tokenResult = await db.SecurityRepository.GenerateAppTokenAsync(appCode, token);
                        if (tokenResult.RespStatus == 0)
                        {
                            var authToken = Util.GenerateAuthToken(tokenResult.Data1, token);
                            return new ResponseData
                            {
                                RespStatus = 0,
                                Data = new { ErrorCode = 200, Successful = true, AuthToken = authToken, Expiry = tokenResult.Data2 },
                                Message = data.RespMessage
                            };
                        }
                        else
                        {
                            return new ResponseData
                            {
                                RespStatus = 3,
                                Data = new { ErrorCode = 401, Successful = false, AuthToken = "", Expiry = "" },
                                Message = "Token generation failed!"
                            };
                        }
                    }
                    else
                    {
                        return new ResponseData
                        {
                            RespStatus = 3,
                            Data = new { ErrorCode = 401, Successful = false, AuthToken = "", Expiry = "" },
                            Message = "App authentication failed!"
                        };
                    }
                }
                else
                {
                    return new ResponseData
                    {
                        RespStatus = 3,
                        Data = new { ErrorCode = 401, Successful = false, AuthToken = "", Expiry = "" },
                        Message = verifyResults.RespMessage
                    };
                }

            }
        }

        public async Task<ApiTokenResult> GenerateApiTokenRequestAsync(string header, string host)
        {
            Encoding encoding = Encoding.GetEncoding("iso-8859-1");

            //--- Get App Id
            string authHeader = encoding.GetString(Convert.FromBase64String(header));
            string appIdLen = authHeader.Substring(0, 3);
            string appId = authHeader.Substring(3, Convert.ToInt32(appIdLen));

            //--- Get and decode signature
            string signature = authHeader.Substring((3 + appId.Length));
            signature = encoding.GetString(Convert.FromBase64String(signature));
            string timestamp = signature.Substring(0, 12);
            string appKey = signature.Substring(12);

            //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:authHeader ", authHeader);
            //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:appIdLen ", appIdLen);
            //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:appId ", appId);
            //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:appKey ", appKey);
            //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:timestamp ", timestamp);
            //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:signature ", signature);
            //--- Validate time
            //--- UTC time should not me more than 90 seconds
            var reqTime = DateTime.ParseExact(timestamp, "yyMMddHHmmss", CultureInfo.InvariantCulture);
            var lapsedTime = DateTime.UtcNow - reqTime;

            if (lapsedTime.TotalMinutes > 2 || lapsedTime.TotalMinutes < -2)//if (lapsedTime.TotalSeconds > 90 || lapsedTime.TotalSeconds < -90)
            {
                var resp = new ApiTokenResult
                {
                    Successful = false,
                    Message = "Request time mismatch or expired! Time Now " + DateTime.UtcNow.ToString("yyMMdd HH:mm:ss tt") + " Sent Time " + reqTime.ToString("yyMMdd HH:mm:ss tt"),
                    ErrorCode = "15"
                };
                Log.Infor(LogFile, "Bl.GenerateApiTokenRequestAsync:authHeader ", authHeader);
                Log.Infor(LogFile, "Bl.GenerateApiTokenRequestAsync:appIdLen ", appIdLen);
                Log.Infor(LogFile, "Bl.GenerateApiTokenRequestAsync:appId ", appId);
                Log.Infor(LogFile, "Bl.GenerateApiTokenRequestAsync:appKey ", appKey);
                Log.Infor(LogFile, "Bl.GenerateApiTokenRequestAsync:timestamp ", timestamp);
                Log.Infor(LogFile, "Bl.GenerateApiTokenRequestAsync:signature ", signature);
                Log.Error(LogFile, "Bl.GenerateApiTokenRequestAsync:Time Validation ", resp.Message);
                return resp;
            }

            //--- Validate app details
            var verifyResults = await db.SecurityRepository.VerifyAppAsync(appId);
            if (verifyResults.RespStatus == 0)
            {
                int appCode = Convert.ToInt32(verifyResults.Data1);

                var security = new BTSecurity();
                if (verifyResults.Data2.Equals(appKey))
                {
                    string token = security.GenerateSalt(30);
                    var tokenResult = await db.SecurityRepository.GenerateAppTokenAsync(appCode, token);
                    if (tokenResult.RespStatus == 0)
                    {
                        var authToken = Util.GenerateAuthToken(tokenResult.Data1, token);
                        //Log.Infor(LogFile, "GenerateApiTokenRequestAsync:Success ", authToken);
                        return new ApiTokenResult
                        {
                            Successful = true,
                            AuthToken = authToken,
                            Expiry = tokenResult.Data2
                        };
                    }
                    else
                    {
                        Log.Error(LogFile, "Bl.GenerateApiTokenRequestAsync:VerifyAppAsync ", tokenResult.RespMessage);
                        return new ApiTokenResult
                        {
                            Successful = false,
                            ErrorCode = "18",
                            Message = "Token generation failed!"
                        };
                    }
                }
                else
                {
                    Log.Error(LogFile, "Bl.GenerateApiTokenRequestAsync:Key Validation " + appKey, "Key MisMatch");
                    return new ApiTokenResult
                    {
                        Successful = false,
                        ErrorCode = "17",
                        Message = "App authentication failed!"
                    };
                }
            }
            else
            {
                Log.Error(LogFile, "Bl.GenerateApiTokenRequestAsync:VerifyAppAsync ", verifyResults.RespMessage);
                return new ApiTokenResult
                {
                    Successful = false,
                    ErrorCode = "16",
                    Message = verifyResults.RespMessage
                };
            }
        }

        public async Task<ApiAuthResult> AuthorizeApiAsync(string header, string serviceId)
        {
            Encoding encoding = Encoding.GetEncoding("iso-8859-1");

            //--- Get raw header
            string authHeader = encoding.GetString(Convert.FromBase64String(header));

            //--- Get token details
            string tokenLen = authHeader.Substring(0, 2);
            string tokenCode = authHeader.Substring(2, Convert.ToInt32(tokenLen));
            string authToken = authHeader.Substring((2 + tokenCode.Length));

            //Log.Infor(LogFile, "AuthorizeApiAsync:authHeader ", authHeader);
            //Log.Infor(LogFile, "AuthorizeApiAsync:appIdLen ", tokenLen);
            //Log.Infor(LogFile, "AuthorizeApiAsync:tokenCode ", tokenCode);
            //Log.Infor(LogFile, "AuthorizeApiAsync:authToken ", authToken);

            var tokenResult = await db.SecurityRepository.GetAppTokenAsync(Convert.ToInt32(tokenCode), serviceId);
            db.Reset();

            if (tokenResult.RespStatus == 0)
            {
                if (tokenResult.Data1.Equals(authToken))
                {
                    //Log.Infor(LogFile, "AuthorizeApiAsync:GetAppTokenAsync-Success", authToken);
                    return new ApiAuthResult
                    {
                        Successful = true,
                        AppCode = Convert.ToInt32(tokenResult.Data2),
                        TokenCode = Convert.ToInt32(tokenCode),
                        CallLog = tokenResult.Data4 == "1"
                    };
                }
                else
                {
                    Log.Error(LogFile, "Bl.AuthorizeApiAsync:GetAppTokenAsync-Verify", "Mismatch");
                    return new ApiAuthResult
                    {
                        Successful = false,
                        Message = "Invalid authentication token!",
                        ErrorCode = "22"
                    };
                }
            }
            else
            {
                Log.Error(LogFile, "Bl.AuthorizeApiAsync:GetAppTokenAsync-GetAppTokenAsync", tokenResult.RespMessage);
                return new ApiAuthResult
                {
                    Successful = false,
                    Message = tokenResult.RespMessage,
                    ErrorCode = tokenResult.Data1
                };
            }
        }

        #endregion

        #region Account Opening         
        public async Task<APIAccountOpenResponseFinal> ProcessAccountOpeningRequestAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "ProcessAccountOpeningRequestAsync:Request->", request.Content.ToString());
            var resp = new APIAccountOpenResponseFinal
            {
                msgid = "",
                txnno = "",
                txnid = "",
                acctid = "",
                bkid = "",
                respstatus = 1,
                respmessage = "Request received but was not processed!"
            };
            var model = new APIAccountOpenRequest();
            try
            {
                if (request == null)
                    return new APIAccountOpenResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = "",
                        acctid = "",
                        bkid = "",
                        respstatus = 1,
                        respmessage = "Null Request Received hence Operation Aborted!"
                    };

                model = JsonConvert.DeserializeObject<APIAccountOpenRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Record
                var dbResponse = await db.RndpsRepository.AccountOpenRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "ProcessAccountOpeningRequestAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APIAccountOpenResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.TxnId,
                        acctid = model.acctid,
                        bkid = "",
                        respstatus = 1,
                        respmessage = "Failed to execute request due to an error!"
                    };
                }
                if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "ProcessAccountOpeningRequestAsync: ", dbResponse.RespMessage);
                    return new APIAccountOpenResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                        txnid = model.TxnId,
                        acctid = model.acctid,
                        bkid = "",
                        respstatus = dbResponse.RespStatus,
                        respmessage = dbResponse.RespStatus == 1 ? dbResponse.RespMessage : "Failed to execute request due to an error!"
                    };
                }
                if (string.IsNullOrEmpty(dbResponse.MsgId))
                    throw new Exception("Message Id Not Created");

                #region Acc Lookup  

                //Save Record
                var LkReq = await db.LookupRepository.AccountLookUpByAccountNoRequestAddAsync(new APIAccountLookUpRequest { AcctId = model.acctid, TxnId = model.TxnId }, 9999);
                if (LkReq == null)
                {
                    LkReq = new AccountRequest
                    {
                        TxnNo = "",
                        RespStatus = 1,
                        RespMessage = "Error Saving Account Lookup Request"
                    };
                }
                else if (LkReq.RespStatus > 0)
                {
                    LkReq = new AccountRequest
                    {
                        TxnNo = "",
                        RespStatus = LkReq.RespStatus,
                        RespMessage = LkReq.RespMessage
                    };
                }
                else
                {
                    LkReq.MsgId = LkReq.TxnNo;
                    LkReq.RespStatus = LkReq.RespStatus;
                    LkReq.RespMessage = LkReq.RespMessage;

                    //LkReq = new AccountRequest
                    //{
                    //    TxnNo = LkReq.TxnNo,
                    //    MsgId = LkReq.TxnNo,

                    //    //Code = LkReq.Code,
                    //    RespStatus = LkReq.RespStatus,
                    //    RespMessage = LkReq.RespMessage,
                    //    CertPath = LkReq.CertPath,
                    //    CertPwd = LkReq.CertPwd,
                    //    destFile=LkReq.destFile,

                    //};
                };
                //Look Up Create File  
                var resplk = new APIAccountLookUpResponseFinal();
                if (LkReq.RespStatus == 0)
                {
                    var LkRdata = await CreateAccountLookUpByAccountNoRequestXMLAsync(LkReq);
                    if (LkRdata == null)
                    {
                        resplk = new APIAccountLookUpResponseFinal
                        {
                            txnNo = LkReq.TxnNo,
                            orgMsgId = model.TxnId,
                            msgid = model.TxnId,
                            accname = "",
                            accno = model.acctid,
                            bankid = "",
                            ccy = "",
                            emailadr = "",
                            mobnb = "",
                            proxyid = "",
                            respStatus = 1,
                            respMessage = "Null response from RSwitch"

                        };
                    }
                    else
                    {
                        resplk = new APIAccountLookUpResponseFinal
                        {
                            txnNo = LkReq.TxnNo,
                            orgMsgId = model.TxnId,
                            msgid = LkRdata.msgid == null || LkRdata.msgid == "" ? "" : LkRdata.msgid,
                            accname = LkRdata.accname == null || LkRdata.accname == "" ? "" : LkRdata.accname,
                            accno = LkRdata.accno == null || LkRdata.accno == "" ? "" : LkRdata.accno,
                            bankid = LkRdata.bankid == null || LkRdata.bankid == "" ? "" : LkRdata.bankid,
                            ccy = LkRdata.ccy == null || LkRdata.ccy == "" ? "" : LkRdata.ccy,
                            emailadr = LkRdata.emailadr == null || LkRdata.emailadr == "" ? "" : LkRdata.emailadr,
                            mobnb = LkRdata.mobnb == null || LkRdata.mobnb == "" ? "" : LkRdata.mobnb,
                            proxyid = LkRdata.proxyid == null || LkRdata.proxyid == "" ? "" : LkRdata.proxyid,
                            respStatus = LkRdata.RespStatus,
                            respMessage = LkRdata.RespMessage

                        };
                    }
                }
                else
                {
                    resplk = new APIAccountLookUpResponseFinal
                    {
                        txnNo = LkReq.TxnNo,
                        orgMsgId = model.TxnId,
                        msgid = model.TxnId,
                        accname = "",
                        accno = model.acctid,
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = LkReq.RespStatus,
                        respMessage = LkReq.RespMessage

                    };
                }
                //End Look Up
                if (resplk.respStatus == 0)//Customer Already Exists
                {
                    await AccountOpenRequestUpdateAsync(new APIRswitchResponse
                    {
                        MsgId = resplk.msgid,
                        RespStatus = resplk.respStatus.ToString(),
                        RespMessage = "Customer Already exist in eKash-" + resplk.accno.Trim() + " " + resplk.accname.Trim()
                    });
                    return new APIAccountOpenResponseFinal
                    {
                        msgid = resplk.msgid,
                        txnno = dbResponse.TxnNo,
                        txnid = model.TxnId,
                        acctid = model.acctid,
                        bkid = "",
                        respstatus = 1,
                        respmessage = "Customer Already exist in eKash-" + resplk.accno.Trim() + " " + resplk.accname.Trim()
                    };
                };
                #endregion Acc Lookup 

                //Create File
                var Rdata = await CreateAccountOpenRequestXMLAsync(dbResponse);
                if (Rdata == null)
                {
                    resp = new APIAccountOpenResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo,
                        txnid = model.TxnId,
                        acctid = model.acctid,
                        bkid = "",
                        respstatus = 1,
                        respmessage = "Null response from RSwitch"
                    };
                }
                else
                {
                    resp = new APIAccountOpenResponseFinal
                    {
                        msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                        txnno = dbResponse.TxnNo,
                        txnid = Rdata.TxnId == null ? "" : Rdata.TxnId,
                        acctid = Rdata.AcctId == null ? "" : Rdata.AcctId,
                        bkid = Rdata.FinInstnId == null ? "" : Rdata.FinInstnId,
                        respstatus = Rdata.RespStatus,
                        respmessage = Rdata.RespMessage
                    };
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessAccountOpeningRequestAsync: ", ex);
                resp = new APIAccountOpenResponseFinal
                {
                    msgid = "",
                    txnno = "",
                    txnid = "",
                    acctid = "",
                    bkid = "",
                    respstatus = 3,
                    respmessage = "Request received but was not processed!"
                };
            };
            //Log.Infor(LogFile, "ProcessAccountOpeningRequestAsync:Response->", JsonConvert.SerializeObject(resp));             
            return resp;
        }
        public async Task<APIAccountOpenResponse> CreateAccountOpenRequestXMLAsync(AccountOpenRequest data)
        {
            var resp = new APIAccountOpenResponse();
            string ReqMsgXML_ = null;
            string RespMsgXML_ = null;
            try
            {
                //1-Load Request

                if (string.IsNullOrEmpty(data.MsgId))
                    throw new Exception("Message Id Not Created");
                if (!Directory.Exists(data.destPath))
                    Directory.CreateDirectory(data.destPath);
                if (File.Exists(data.destFile))
                    File.Delete(data.destFile);
                //2-Create XML Document
                string Req = string.Empty;
                MessagesManager achXMLWritter = new MessagesManager();
                achXMLWritter.Create_AccountOpeningRequest(data);
                //3-Sign Document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = false;
                xmlDoc.Load(data.destFile);
                SignUtil.SignXmlDoc(xmlDoc, "acmt.007.001.02", data.CertPath, data.CertPwd);
                SignUtil.VerifyXml(xmlDoc);
                var formatedXml = FormatXML(xmlDoc);
                //4-Save Signed Doc
                File.WriteAllText(data.destFile, formatedXml);
                //5-Re-Load Signed Doc
                xmlDoc = new XmlDocument();
                xmlDoc.Load(data.destFile);
                Req = xmlDoc.InnerXml;
                ReqMsgXML_ = xmlDoc.InnerXml;
                //6-Post Request to RSwitch

                using (var restApi = new RestApiClient(data.RequestURL, RestApiClient.RequestType.Post, logFile: LogFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestToRswitchAsync(Req, RestApiClient.ContentType.XML);
                    //---- Process result
                    XmlDocument docresp = new XmlDocument();
                    XmlNodeList MsgIdNode = null;
                    string MessageId = "";
                    XmlNodeList AcctIdNode = null;
                    string AccountNo = "";
                    XmlNodeList AcctCcyNode = null;
                    string Ccy = "";
                    XmlNodeList FinInstnIdNode = null;
                    string BankCode = "";
                    XmlNodeList OrgIdNode = null;
                    string OrgId = "";
                    XmlNodeList StsNode = null;
                    string Stat = "";
                    XmlNodeList ErrMsgNode = null;
                    string ErrMsg = "";
                    if (result.Success)
                    {
                        //--- Get data                       
                        docresp.LoadXml(result.Data);
                        AcctIdNode = docresp.GetElementsByTagName("AcctId");
                        if (AcctIdNode.Count == 1) AccountNo = AcctIdNode[0].InnerText;
                        if (AcctIdNode.Count == 1)//Accepted
                        {

                            MsgIdNode = docresp.GetElementsByTagName("MsgId");
                            if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].FirstChild.InnerText;

                            OrgIdNode = docresp.GetElementsByTagName("OrgId");
                            if (OrgIdNode.Count == 1) OrgId = OrgIdNode[0].InnerText;

                            AcctCcyNode = docresp.GetElementsByTagName("Ccy");
                            if (AcctCcyNode.Count == 1) Ccy = AcctCcyNode[0].InnerText;

                            StsNode = docresp.GetElementsByTagName("Sts");
                            if (StsNode.Count == 1) Stat = StsNode[0].InnerText;

                            FinInstnIdNode = docresp.GetElementsByTagName("FinInstnId");
                            if (FinInstnIdNode.Count == 1) BankCode = FinInstnIdNode[0].InnerText;
                            resp = new APIAccountOpenResponse { TxnId = data.TxnId, OrgMsgId = OrgId, TxnNo = data.TxnNo, MsgId = MessageId, AcctId = AccountNo, FinInstnId = BankCode, RespMessage = Stat, RespStatus = 0 };
                        }
                        else//Rejected
                        {
                            docresp.LoadXml(result.Data);
                            MsgIdNode = docresp.GetElementsByTagName("MsgId");
                            if (MsgIdNode.Count == 0)
                                resp = new APIAccountOpenResponse { TxnId = data.TxnId, OrgMsgId = data.TxnNo, TxnNo = data.TxnNo, MsgId = MessageId, AcctId = AccountNo, FinInstnId = BankCode, RespMessage = "Not Successful", RespStatus = 3 };
                            else
                            {
                                if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].InnerText;
                                ErrMsgNode = docresp.GetElementsByTagName("ErrMsg");
                                if (ErrMsgNode.Count == 1) ErrMsg = ErrMsgNode[0].InnerText;
                                resp = new APIAccountOpenResponse { TxnId = data.TxnId, OrgMsgId = data.TxnNo, TxnNo = data.TxnNo, MsgId = MessageId, AcctId = AccountNo, FinInstnId = BankCode, RespMessage = ErrMsg, RespStatus = 3 };
                            }
                        }
                        RespMsgXML_ = docresp.InnerXml;
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(LogFile, "Bl.CreateAccountOpenRequestXMLAsync()", result.Data + "->" + result.Exception);
                        resp = new APIAccountOpenResponse { TxnId = data.TxnId, OrgMsgId = data.TxnNo, TxnNo = data.TxnNo, MsgId = MessageId, AcctId = AccountNo, FinInstnId = BankCode, RespMessage = "Request failed due to an error!", RespStatus = 3 };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.CreateAccountOpenRequestXMLAsync: ", ex);
                resp = new APIAccountOpenResponse { OrgMsgId = "", TxnNo = data.TxnNo, AcctId = "", FinInstnId = "", RespMessage = "Request failed due to an error!", RespStatus = 3 };
            }
            await db.RndpsRepository.AccountOpenRequestUpdateAsync(
                        new APIRswitchResponse
                        {
                            MsgId = resp.MsgId,
                            TxnNo = resp.TxnNo,
                            RespStatus = resp.RespStatus.ToString(),
                            RespMessage = resp.RespMessage,
                            ReqMsgXML = ReqMsgXML_,
                            RespMsgXML = RespMsgXML_
                        });
            return resp;

        }
        public async Task<BaseEntity> AccountOpenRequestUpdateAsync(APIRswitchResponse model)
        {
            var resp = new BaseEntity();
            try
            {
                resp = await db.RndpsRepository.AccountOpenRequestUpdateAsync(model);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.AccountOpenRequestUpdateAsync: ", ex);
                resp.RespStatus = 2;
                resp.RespMessage = "Request failed due to an error!";
            }
            return resp;
        }
        public async Task<APIAccountOpenStatResp> ProcessAccountOpenStatusCheckAsync(ApiRequest request)
        {
            return await Task.Run(() =>
            {
                var resp = new APIAccountOpenStatResp { txnno = "", txnid = "", orgtxnid = "", respstatus = 1, respmessage = "Request received but was not processed!" };
                var model = new APIAccountOpenStatReq();
                try
                {
                    if (request == null)
                        return new APIAccountOpenStatResp { txnno = "", txnid = "", orgtxnid = "", respstatus = 1, respmessage = "Null Request Received hence Operation Aborted!" };

                    model = JsonConvert.DeserializeObject<APIAccountOpenStatReq>(request.Content.ToString());
                    if (model == null)
                        return resp;
                    //Append AppCode
                    model.AppCode = request.AppCode;
                    resp = new APIAccountOpenStatResp { txnno = "", txnid = model.Txnid, orgtxnid = model.OrgTxnid, respmessage = "Ok", respstatus = 0 };

                }
                catch (Exception ex)
                {
                    resp = new APIAccountOpenStatResp { txnno = "", txnid = "", orgtxnid = "", respmessage = ex.Message, respstatus = 3 };

                }
                return resp;
            });
        }

        #region Back Office Processing/Over the Counter

        public async Task<GenericModel> GetBOAccountMngtParams(int createdby)
        {
            return await db.CustomerRepository.GetBOAccountMngtParams(createdby);
        }
        //public async Task<APITokenModel> BOAGenerateToken(string appId, string appKey, string tokenurl)
        //{
        //    return await Task.Run(() =>
        //    {
        //        var resp = new APITokenModel();
        //        try
        //        {

        //            //--- Generate signature
        //            Encoding encoding = Encoding.GetEncoding("iso-8859-1");
        //            string signature = DateTime.UtcNow.ToString("yyMMddHHmmss") + appKey;
        //            signature = Convert.ToBase64String(encoding.GetBytes(signature));

        //            //    //--- Creare auth header
        //            var authHeader = string.Format("{0}{1}{2}", appId.Length.ToString().PadLeft(3, '0'), appId, signature);

        //            var authHeaderData = Convert.ToBase64String(encoding.GetBytes(authHeader));

        //            //Post
        //            string xmlDataReceive = string.Empty;
        //            byte[] byteArray = Encoding.UTF8.GetBytes(tokenurl);
        //            StreamWriter writer = null;
        //            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(tokenurl);
        //            request.Method = "GET";
        //            request.ContentType = "application/json";
        //            request.Headers.Add("Authorization", "Basic " + authHeaderData);
        //            ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
        //            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

        //            try
        //            {

        //                try
        //                {
        //                    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        //                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
        //                    {
        //                        xmlDataReceive = reader.ReadToEnd();
        //                    }
        //                    if (!string.IsNullOrEmpty(xmlDataReceive))
        //                    {
        //                        resp = JsonConvert.DeserializeObject<APITokenModel>(xmlDataReceive);
        //                        if (!string.IsNullOrEmpty(resp.err_code))
        //                        {
        //                            resp.respStatus = 2;
        //                            resp.respMessage = resp.err_msg;
        //                        }
        //                        return resp;
        //                    }
        //                    else
        //                    {
        //                        resp.respMessage = xmlDataReceive;
        //                        resp.respStatus = 2;
        //                        resp.err_code = "10";
        //                        resp.err_msg = xmlDataReceive;
        //                    }

        //                }
        //                catch (WebException wex)
        //                {
        //                    if (wex.Response == null)
        //                    {
        //                        resp.respMessage = wex.Message;
        //                        resp.respStatus = 2;
        //                        resp.err_code = "10";
        //                        resp.err_msg = wex.Message;
        //                    }
        //                    else
        //                    {
        //                        using (var stream = wex.Response.GetResponseStream())
        //                        {
        //                            using (var reader = new StreamReader(stream))
        //                            {
        //                                string respContent = reader.ReadToEnd();
        //                                if (!string.IsNullOrEmpty(respContent))
        //                                {
        //                                    resp.respMessage = respContent;
        //                                    resp.respStatus = 2;
        //                                    resp.err_code = "10";
        //                                    resp.err_msg = respContent;
        //                                }
        //                                else
        //                                {
        //                                    resp.respMessage = wex.Message;
        //                                    resp.respStatus = 2;
        //                                    resp.err_code = "10";
        //                                    resp.err_msg = wex.Message;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //            }
        //            catch (Exception ex2)
        //            {
        //                Log.Error(LogFile, "Bl.BOAGenerateToken:APICall", ex2);
        //                resp.respMessage = ex2.Message;
        //                resp.respStatus = 2;
        //                resp.err_code = "10";
        //                resp.err_msg = ex2.Message;
        //            }
        //            finally
        //            {
        //                if (writer != null)
        //                    writer.Close();
        //            }
        //            //Process Response
        //        }
        //        catch (Exception ex)
        //        {
        //            Log.Error(LogFile, "Bl.BOAGenerateToken:APICall", ex);
        //            resp.respMessage = ex.Message;
        //            resp.respStatus = 2;
        //            resp.err_code = "10";
        //            resp.err_msg = ex.Message;
        //        }
        //        return resp;
        //    });
        //}

        #region Account Opening
        public async Task<APIAccountOpenResponseFinal> BOAccountOpeningRequestAdd(APIAccountOpenRequest req, int CreatedBy)
        {
            var resp = new APIAccountOpenResponseFinal();
            try
            {

                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                req.TxnId = paramreq.Data1;
                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPIAccountOpenResponseFinal APICall = await ogateway.EKashAccountRegisterRequestAsync(JsonConvert.SerializeObject(req));
                if (APICall == null)
                    throw new Exception("Null Response from API");

                resp.respstatus = APICall.respstatus;
                resp.respmessage = APICall.respmessage;
                resp.txnno = APICall.txnno;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountOpeningRequestAdd  : ", ex);
                resp.respstatus = 3;
                resp.respmessage = ex.Message;
            }
            return resp;
        }

        public async Task<IEnumerable<BOAccountOpeningRequest>> GetBOAccountOpeningRequests(AccountOpenFilterModel model)
        {
            return await db.CustomerRepository.GetBOAccountOpeningRequests(model);

        }

        public async Task<BOAccountOpeningRequest> GetBOAccountOpeningRequestByTxnNo(string txnno, int createdby)
        {
            var respdb = new BOAccountOpeningRequest { };
            try
            {

                return await db.CustomerRepository.GetBOAccountOpeningRequestByTxnNo(txnno, createdby);

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.GetBOAccountLookUpRequestByTxnNo: ", ex);
                respdb.RespMessage = ex.Message;
                respdb.RespStatus = 2;
            }
            return respdb;
        }

        public async Task<AcctReqAck> GetAcctReqAck(string txnid)
        {
            var resp = new AcctReqAck { };
            try
            {
                resp = await db.CustomerRepository.GetAcctReqAck(txnid);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl,GetAcctReqAck", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<AcctReqAcp> GetAcctReqAcp(string txnid)
        {
            var resp = new AcctReqAcp { };
            try
            {
                resp = await db.CustomerRepository.GetAcctReqAcp(txnid);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl,GetAcctReqAcp", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<AcctRpt> GetAcctRpt(string txnid)
        {
            var resp = new AcctRpt { };
            try
            {
                resp = await db.CustomerRepository.GetAcctRpt(txnid);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl,GetAcctRpt", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<AcctReqRjctn> GetAcctReqRjctn(string txnid)
        {
            var resp = new AcctReqRjctn { };
            try
            {
                resp = await db.CustomerRepository.GetAcctReqRjctn(txnid);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl,GetAcctReqRjctn", ex);
                resp.RespStatus = 2;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        #endregion

        #region BO Account Management
        public async Task<APIAccountModifyResponseFinal> BOAccountModifyRequestAdd(BOAccountLookUpInfo reqdata)
        {
            var resp = new APIAccountModifyResponseFinal();
            var req = new APIAccountModifyRequest { };
            try
            {

                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(reqdata.CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                var postData = new APIAccountModifyRequest
                {
                    txnid = paramreq.Data1,
                    TxnNo = paramreq.Data1,
                    acctid = reqdata.AcctId,
                    acctnm = reqdata.accname,
                    PhoneNo = reqdata.mobnb,
                    emailadr = reqdata.emailadr == null ? "" : reqdata.emailadr,
                    reason = "Editing"
                };

                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPIAccountModifyResponseFinal APICall = await ogateway.EKashAccountModifyRequestAsync(JsonConvert.SerializeObject(postData));
                if (APICall == null)
                    throw new Exception("Null Response from API");

                resp.respstatus = APICall.respstatus;
                resp.respmessage = APICall.respmessage;
                resp.rsn = APICall.respmessage;
                resp.txnno = APICall.txnno;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountModifyRequestAdd  : ", ex);
                resp.respstatus = 3;
                resp.respmessage = ex.Message;
            }
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> BOAccountClosureRequestAdd(BOAccountLookUpInfo reqdata)
        {
            var resp = new APIAccountModifyResponseFinal();
            var req = new APIAccountModifyRequest { };
            try
            {
                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(reqdata.CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                var postData = new APIAccountModifyRequest
                {
                    txnid = paramreq.Data1,
                    TxnNo = paramreq.Data1,
                    acctid = reqdata.AcctId,
                    acctnm = reqdata.accname,
                    PhoneNo = reqdata.mobnb,
                    emailadr = reqdata.emailadr == null || reqdata.emailadr == "" ? "" : reqdata.emailadr,
                    ccy = reqdata.ccy == null || reqdata.ccy == "" ? "RWF" : reqdata.ccy,
                    reason = "Account Closure"
                };

                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPIAccountModifyResponseFinal APICall = await ogateway.EKashAccountClosingRequestAsync(JsonConvert.SerializeObject(postData));
                if (APICall == null)
                    throw new Exception("Null Response from API");

                resp.respstatus = APICall.respstatus;
                resp.respmessage = APICall.respmessage;
                resp.rsn = APICall.respmessage;
                resp.txnno = APICall.txnno;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountClosureRequestAdd  : ", ex);
                resp.respstatus = 3;
                resp.respmessage = ex.Message;
            }
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> BOAccountSuspendRequestAdd(BOAccountLookUpInfo reqdata)
        {
            var resp = new APIAccountModifyResponseFinal();
            var req = new APIAccountModifyRequest { };
            try
            {
                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(reqdata.CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                var postData = new APIAccountModifyRequest
                {
                    txnid = paramreq.Data1,
                    TxnNo = paramreq.Data1,
                    acctid = reqdata.AcctId,
                    acctnm = reqdata.accname,
                    PhoneNo = reqdata.mobnb,
                    emailadr = reqdata.emailadr == null || reqdata.emailadr == "" ? "" : reqdata.emailadr,
                    ccy = reqdata.ccy == null || reqdata.ccy == "" ? "RWF" : reqdata.ccy,
                    reason = "Account Suspend"
                };

                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPIAccountModifyResponseFinal APICall = await ogateway.EKashAccountModifySuspendRequestAsync(JsonConvert.SerializeObject(postData));
                if (APICall == null)
                    throw new Exception("Null Response from API");

                resp.respstatus = APICall.respstatus;
                resp.respmessage = APICall.respmessage;
                resp.rsn = APICall.respmessage;
                resp.txnno = APICall.txnno;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountSuspendRequestAdd  : ", ex);
                resp.respstatus = 3;
                resp.respmessage = ex.Message;
            }
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> BOAccountReactivateRequestAdd(BOAccountLookUpInfo reqdata)
        {
            var resp = new APIAccountModifyResponseFinal();
            var req = new APIAccountModifyRequest { };
            try
            {
                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(reqdata.CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                var postData = new APIAccountModifyRequest
                {
                    txnid = paramreq.Data1,
                    TxnNo = paramreq.Data1,
                    acctid = reqdata.AcctId,
                    acctnm = reqdata.accname,
                    PhoneNo = reqdata.mobnb,
                    emailadr = reqdata.emailadr == null || reqdata.emailadr == "" ? "" : reqdata.emailadr,
                    ccy = reqdata.ccy == null || reqdata.ccy == "" ? "RWF" : reqdata.ccy,
                    reason = "Account Reactivate"
                };

                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPIAccountModifyResponseFinal APICall = await ogateway.EKashAccountModifyReactivateRequestAsync(JsonConvert.SerializeObject(postData));
                if (resp == null)
                    throw new Exception("Null Response from API");

                resp.respstatus = APICall.respstatus;
                resp.respmessage = APICall.respmessage;
                resp.rsn = APICall.respmessage;
                resp.txnno = APICall.txnno;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountReactivateRequestAdd  : ", ex);
                resp.respstatus = 3;
                resp.respmessage = ex.Message;
            }
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> BOAccountAddProxyIdRequestAdd(BOAccountLookUpInfo reqdata)
        {
            var resp = new APIAccountModifyResponseFinal();
            var req = new APIAccountModifyRequest { };
            try
            {
                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(reqdata.CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                var postData = new APIAccountModifyRequest
                {
                    txnid = paramreq.Data1,
                    TxnNo = paramreq.Data1,
                    acctid = reqdata.AcctId,
                    ProxyId = reqdata.proxyid,
                    reason = "Account Add Proxy"
                };

                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPIAccountModifyResponseFinal APICall = await ogateway.EKashAccountProxyAddRequestAsync(JsonConvert.SerializeObject(postData));
                if (APICall == null)
                    throw new Exception("Null Response from API");

                resp.respstatus = APICall.respstatus;
                resp.respmessage = APICall.respmessage;
                resp.rsn = APICall.respmessage;
                resp.txnno = APICall.txnno;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountAddProxyIdRequestAdd  : ", ex);
                resp.respstatus = 3;
                resp.respmessage = ex.Message;
            }
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> BOAccountAmendProxyIdRequestAdd(BOAccountLookUpInfo reqdata)
        {
            var resp = new APIAccountModifyResponseFinal();
            var req = new APIAccountModifyRequest { };
            try
            {
                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(reqdata.CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                var postData = new APIAccountModifyRequest
                {
                    txnid = paramreq.Data1,
                    TxnNo = paramreq.Data1,
                    acctid = reqdata.AcctId,
                    ProxyId = reqdata.proxyid,
                    reason = "Account Edit Proxy"
                };

                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPIAccountModifyResponseFinal APICall = await ogateway.EKashAccountProxyAmendRequestAsync(JsonConvert.SerializeObject(postData));
                if (resp == null)
                    throw new Exception("Null Response from API");

                resp.respstatus = APICall.respstatus;
                resp.respmessage = APICall.respmessage;
                resp.rsn = APICall.respmessage;
                resp.txnno = APICall.txnno;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountAmendProxyIdRequestAdd  : ", ex);
                resp.respstatus = 3;
                resp.respmessage = ex.Message;
            }
            return resp;
        }


        #endregion

        #region Lookup 

        public async Task<GenericModel> GetBOAccountLookUpAdd(BOAccountLookUpInfo model)
        {
            return await db.LookupRepository.GetBOAccountLookUpAdd(model);
        }
        public async Task<List<BOAccountLookUpInfo>> GetBOAccountLookUpView(int CreatedBy)
        {
            return await db.LookupRepository.GetBOAccountLookUpView(CreatedBy);
        }

        public async Task<BOAccountLookUpInfo> BOAccountLookUpRequestAdd(BOAccountLookUpReq model)
        {
            var resp = new BOAccountLookUpInfo();
            try
            {
                if (model == null || string.IsNullOrEmpty(model.AcctId))
                    throw new Exception("Null Customer Account");
                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(model.CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");
                if (string.IsNullOrEmpty(paramreq.Data5))
                    throw new Exception("Bank Code [BANK_CODE] Not Maintained");
                if (model.Code != 90) //90 means Usacco Customer being debited Only
                    paramreq.Data5 = "00";
                switch (int.Parse(paramreq.Data5))
                {
                    case 90://USACCO:

                        var CbsSettParam = await db.RndpsRepository.GetUsaccoPostCBSSett();
                        //@Data1 =a.CBS_USER,  @Data2 = a.CBS_PWD, @Data3 = a.CBS_BASE_URL, @Data4 = a.PYMT_CUSTINFO_CALLBACK, @Data5 = a.PYMT_CUSTINFO_BAL
                        if (CbsSettParam == null)
                            throw new Exception("Null CBS Setting Data");
                        if (CbsSettParam.RespStatus > 0)
                            throw new Exception(CbsSettParam.RespMessage);
                        //
                        var UGateway = new UsaccoGateway(LogFile);
                        //Check Customer Status
                        string checkStatPostUrl = CbsSettParam.Data4 + (CbsSettParam.Data4.EndsWith("/") ? "" : "/") + model.AcctId;
                        var CustStatReq = new UsaccoALLRequestModel
                        {
                            CBSUser = CbsSettParam.Data1,
                            CBSPwd = CbsSettParam.Data2,
                            PostUrl = checkStatPostUrl,
                            PostData = ""
                        };
                        var CustStatPost = await UGateway.CustomerAccountStatusRequestAsync(CustStatReq);
                        if (CustStatPost.RespStatus > 0)//Failed or Validation
                        {
                            resp.RespStatus = CustStatPost.RespStatus;
                            resp.RespMessage = CustStatPost.RespMessage;
                            return resp;
                        };
                        //Check Customer Details
                        var customerBalBody = new
                        {
                            clientId = model.AcctId,
                            extension = 0
                        };
                        //Convert Json
                        var customerBalBodyJson = JsonConvert.SerializeObject(customerBalBody);
                        //Prepare request Final Msg
                        var CustBalReq = new UsaccoALLRequestModel
                        {
                            CBSUser = CbsSettParam.Data1,
                            CBSPwd = CbsSettParam.Data2,
                            PostUrl = CbsSettParam.Data5,
                            PostData = customerBalBodyJson
                        };
                        //Send to CBS
                        var CustBalPost = await UGateway.CustomerAccountBalanceRequestAsync(CustBalReq);
                        if (CustBalPost.RespStatus > 0)//Failed or Validation
                        {
                            resp.RespStatus = CustBalPost.RespStatus;
                            resp.RespMessage = CustBalPost.RespMessage;
                        }
                        else
                        {
                            resp.RespStatus = CustBalPost.RespStatus;
                            resp.RespMessage = CustBalPost.RespMessage;

                            resp.CreatedBy = model.CreatedBy;
                            resp.msgid = paramreq.Data1 == "" || paramreq.Data1 == null ? Guid.NewGuid().ToString() : paramreq.Data1;
                            resp.AcctId = model.AcctId == null ? CustBalPost.clientId.ToString() : model.AcctId;
                            resp.txnId = paramreq.Data1 == "" || paramreq.Data1 == null ? Guid.NewGuid().ToString() : paramreq.Data1;
                            resp.accname = CustBalPost.firstName + " " + CustBalPost.lastName;
                            resp.ccy = CustBalPost.currency == null ? "RWF" : CustBalPost.currency;
                            resp.bankid = paramreq.Data5 == null ? "090" : paramreq.Data5;
                            resp.emailadr = "";
                            resp.proxyid = "";
                            resp.mobnb = "";
                            resp.reason = "";
                            if (resp.RespStatus == 0)
                                resp.RespMessage = resp.accname != null | resp.accname != "" ? "Success" : "Failed";

                            await GetBOAccountLookUpAdd(resp);
                        };
                        break;
                    default://Others
                        var postData = new APIAccountLookUpRequest
                        {
                            TxnId = paramreq.Data1,
                            AcctId = model.AcctId,
                            TxnNo = model.TxnNo == null || model.TxnNo == "" ? paramreq.Data1 : model.TxnNo
                        };

                        OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                        eKashAPIAccountLookUpResponseFinal APICall = await ogateway.EKashAccounLookUpRequestAsync(JsonConvert.SerializeObject(postData));
                        if (APICall == null)
                            throw new Exception("Null Response from API");
                        if (APICall.respStatus == 0)
                        {
                            resp.CreatedBy = model.CreatedBy;
                            resp.msgid = postData.TxnId == "" || postData.TxnId == null ? APICall.msgid : postData.TxnId;
                            resp.AcctId = APICall.accno == "" || APICall.accno == null ? model.AcctId : APICall.accno;
                            resp.txnId = APICall.orgMsgId;
                            resp.accname = APICall.accname;
                            resp.ccy = APICall.ccy;
                            resp.bankid = APICall.bankid;
                            resp.emailadr = APICall.emailadr;
                            resp.proxyid = APICall.proxyid;
                            resp.mobnb = APICall.mobnb;
                            resp.reason = APICall.respMessage;
                            resp.RespStatus = APICall.respStatus;
                            resp.RespMessage = APICall.respMessage;

                            if (resp.RespStatus == 0)
                                resp.RespMessage = APICall.accname != null | APICall.accname != "" ? "Success" : "Failed";

                            await GetBOAccountLookUpAdd(resp);
                            return resp;
                        }
                        else
                        {
                            resp.RespMessage = APICall.respMessage;
                            resp.RespStatus = 2;
                        }
                        break;
                };
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOAccountLookUpRequestAdd  : ", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<List<BOAccountLookUpInfo>> GetBOAccountLookUpRequests(LookUpFilterModel model)
        {
            return await db.LookupRepository.GetBOAccountLookUpRequests(model);
        }


        public async Task<BOAccountLookUpInfo> GetBOAccountLookUpRequestByTxnNo(string txnno, int id, int createdby)
        {
            return await db.LookupRepository.GetBOAccountLookUpRequestByTxnNo(txnno, id, createdby);
        }


        public async Task<BOAccountLookUpInfo> GetBOAccountLookUpRequestDataByTxnNo(string txnno, int id, int createdby)
        {
            var resp = new BOAccountLookUpInfo { };
            try
            {
                resp = await db.LookupRepository.GetBOAccountLookUpRequestByTxnNo(txnno, id, createdby);
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.GetBOAccountLookUpRequestByTxnNo: ", ex);
                resp.RespMessage = ex.Message;
                resp.RespStatus = 2;
            }
            return resp;
        }

        public async Task<List<AccountLookUpRequest>> GetAccountLookUpRequests(LookUpFilterModel model)
        {
            return await db.LookupRepository.GetAccountLookUpRequests(model);
        }

        public async Task<AccountLookUpRequest> GetAccountLookUpByTxnNo(string txnno, int createdby)
        {
            return await db.LookupRepository.GetAccountLookUpByTxnNo(txnno, createdby);
        }

        #endregion

        #endregion

        #endregion

        #region Account Modification


        public async Task<APIAccountModifyResponseFinal> ProcessAccountModifyRequestAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "ProcessAccountModifyRequestAsync: Request->", request.Content.ToString());
            var resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respstatus = 1, respmessage = "Request received but was not processed!" };
            var model = new APIAccountModifyRequest();
            try
            {
                if (request == null)
                    return new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", respstatus = 1, respmessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APIAccountModifyRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                model.OperationType = 1;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Record
                var dbResponse = await db.RndpsRepository.AccountModifyRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyRequestAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = 1,
                        respmessage = "Failed to execute request due to an error"
                    };
                }
                else if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyRequestAsync: ", dbResponse.RespMessage);
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? model.txnid : dbResponse.TxnNo,
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = dbResponse.RespStatus,
                        respmessage = dbResponse.RespStatus == 1 ? dbResponse.RespMessage : "Request failed due to an error!"
                    };
                }
                else
                {
                    if (string.IsNullOrEmpty(dbResponse.MsgId))
                        throw new Exception("Message Id Not Created");
                    if (!Directory.Exists(dbResponse.destPath))
                        Directory.CreateDirectory(dbResponse.destPath);
                    if (File.Exists(dbResponse.destFile))
                        File.Delete(dbResponse.destFile);
                    //Log.Error(LogFile, "ProcessAccountModifyRequestAsync:File Create Started", dbResponse.TxnNo + " " + dbResponse.destFile);
                    //Create File 
                    var Rdata = await CreateAccountModifyRequestXMLAsync(dbResponse);
                    if (Rdata == null)
                    {
                        Log.Error(LogFile, "Bl.ProcessAccountModifyRequestAsync:Null Response", dbResponse.TxnNo + " " + dbResponse.destFile);
                        resp = new APIAccountModifyResponseFinal
                        {
                            msgid = "",
                            txnno = dbResponse.TxnNo == null ? model.txnid : dbResponse.TxnNo,//dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            status = "",
                            respstatus = 3,
                            respmessage = "No response from Rswitch"
                        };
                    }
                    else
                    {
                        //resp = new APIAccountModifyResponseFinal
                        //{
                        //    msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                        //    txnno = dbResponse.TxnNo, 
                        //    addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                        //    txnid = model.txnid,
                        //    rsn = Rdata.Rsn == null ? "" : Rdata.Rsn, 
                        //    respstatus = Rdata.RespStatus,
                        //    respmessage = Rdata.Ref == null ? "" : Rdata.Ref + " "+ Rdata.RespMessage +" " +Rdata.Status == null ? "" : Rdata.Status
                        //};
                        //Log.Error(LogFile, "ProcessAccountModifyRequestAsync:Completed-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        if (Rdata.RespStatus == 0)
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo == null ? model.txnid : dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,

                            };
                            //Log.Error(LogFile, "ProcessAccountModifyRequestAsync:Completed-Success-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                        else
                        {
                            Log.Error(LogFile, "Bl.ProcessAccountModifyRequestAsync:Completed-Error-Txn No", dbResponse.TxnNo + " " + Rdata.RespMessage);
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo == null ? model.txnid : dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespStatus == 1 ? Rdata.RespMessage : "Request failed due to an error!",
                                status = Rdata.Status == null ? "" : Rdata.Status,
                            };

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "v: ", ex);
                resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respmessage = "Failed to execute request due to an error!", respstatus = 3, };
            }
            //Log.Infor(LogFile, "ProcessAccountModifyRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> ProcessAccountClosingRequestAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "ProcessAccountClosingRequestAsync:Request->", request.Content.ToString());
            var resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respstatus = 1, respmessage = "Request received but was not processed!" };
            var model = new APIAccountModifyRequest();
            try
            {
                if (request == null)
                    return new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", respstatus = 1, respmessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APIAccountModifyRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                model.OperationType = 5;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Record
                var dbResponse = await db.RndpsRepository.AccountModifyRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountClosingRequestAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = 1,
                        respmessage = "Failed to execute request due to an error"
                    };
                }
                else if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountClosingRequestAsync: ", dbResponse.RespMessage);
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = dbResponse.RespStatus,
                        respmessage = dbResponse.RespMessage
                    };
                }
                else
                {
                    if (string.IsNullOrEmpty(dbResponse.MsgId))
                        throw new Exception("Message Id Not Created");
                    if (!Directory.Exists(dbResponse.destPath))
                        Directory.CreateDirectory(dbResponse.destPath);
                    if (File.Exists(dbResponse.destFile))
                        File.Delete(dbResponse.destFile);
                    //Log.Infor(LogFile, "Bl.ProcessAccountClosingRequestAsync:File Create Started", dbResponse.TxnNo + " " + dbResponse.destFile);
                    //Create File 
                    var Rdata = await CreateAccountModifyRequestXMLAsync(dbResponse);
                    if (Rdata == null)
                    {
                        Log.Error(LogFile, "Bl.ProcessAccountClosingRequestAsync:Null Response", dbResponse.TxnNo + " " + dbResponse.destFile);
                        resp = new APIAccountModifyResponseFinal
                        {
                            msgid = "",
                            txnno = dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            status = "",
                            respstatus = 3,
                            respmessage = "No response from Rswitch"
                        };
                    }
                    else
                    {

                        if (Rdata.RespStatus == 0)
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,

                            };
                            //Log.Error(LogFile, "Bl.ProcessAccountClosingRequestAsync:Completed-Success-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                        else
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,
                            };
                            Log.Error(LogFile, "Bl.ProcessAccountClosingRequestAsync:Completed-Error-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessAccountClosingRequestAsync: ", ex);
                resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respmessage = "Failed to execute request due to an error!", respstatus = 3, };
            }
            //Log.Infor(LogFile, "ProcessAccountClosingRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> ProcessAccountModifySuspendRequestAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "ProcessAccountModifySuspendRequestAsync:Request->", request.Content.ToString());
            var resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respstatus = 1, respmessage = "Request received but was not processed!" };
            var model = new APIAccountModifyRequest();
            try
            {
                if (request == null)
                    return new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", respstatus = 1, respmessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APIAccountModifyRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                model.OperationType = 2;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Record
                var dbResponse = await db.RndpsRepository.AccountModifyRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifySuspendRequestAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = 1,
                        respmessage = "Failed to execute request due to an error"
                    };
                }
                else if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifySuspendRequestAsync: ", dbResponse.RespMessage);
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = dbResponse.RespStatus,
                        respmessage = dbResponse.RespMessage
                    };
                }
                else
                {
                    if (string.IsNullOrEmpty(dbResponse.MsgId))
                        throw new Exception("Message Id Not Created");
                    if (!Directory.Exists(dbResponse.destPath))
                        Directory.CreateDirectory(dbResponse.destPath);
                    if (File.Exists(dbResponse.destFile))
                        File.Delete(dbResponse.destFile);
                    //Log.Infor(LogFile, "Bl.ProcessAccountModifySuspendRequestAsync:File Create Started", dbResponse.TxnNo + " " + dbResponse.destFile);
                    //Create File 
                    var Rdata = await CreateAccountModifyRequestXMLAsync(dbResponse);
                    if (Rdata == null)
                    {
                        Log.Error(LogFile, "Bl.ProcessAccountModifySuspendRequestAsync:Null Response", dbResponse.TxnNo + " " + dbResponse.destFile);
                        resp = new APIAccountModifyResponseFinal
                        {
                            msgid = "",
                            txnno = dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            status = "",
                            respstatus = 3,
                            respmessage = "No response from Rswitch"
                        };
                    }
                    else
                    {

                        //resp = new APIAccountModifyResponseFinal
                        //{
                        //    msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                        //    txnno = dbResponse.TxnNo,
                        //    addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                        //    txnid = model.txnid,
                        //    rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                        //    respstatus = Rdata.RespStatus,
                        //    respmessage = Rdata.Ref == null ? "" : Rdata.Ref + " " + Rdata.RespMessage + " " + Rdata.Status == null ? "" : Rdata.Status
                        //};
                        //Log.Error(LogFile, "ProcessAccountModifySuspendRequestAsync:Completed-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        if (Rdata.RespStatus == 0)
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,

                            };
                            //Log.Error(LogFile, "Bl.ProcessAccountModifySuspendRequestAsync:Completed-Success-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                        else
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,
                            };
                            Log.Error(LogFile, "Bl.ProcessAccountModifySuspendRequestAsync:Completed-Error-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessAccountModifySuspendRequestAsync: ", ex);
                resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respmessage = "Failed to execute request due to an error!", respstatus = 3, };
            }
            //Log.Infor(LogFile, "ProcessAccountModifySuspendRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> ProcessAccountModifyReactivateRequestAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "ProcessAccountModifyReactivateRequestAsync:Request->", request.Content.ToString());
            var resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respstatus = 1, respmessage = "Request received but was not processed!" };
            var model = new APIAccountModifyRequest();
            try
            {
                if (request == null)
                    return new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", respstatus = 1, respmessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APIAccountModifyRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                model.OperationType = 3;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Record
                var dbResponse = await db.RndpsRepository.AccountModifyRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyReactivateRequestAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = 1,
                        respmessage = "Failed to execute request due to an error"
                    };
                }
                else if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyReactivateRequestAsync: ", dbResponse.RespMessage);
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = dbResponse.RespStatus,
                        respmessage = dbResponse.RespMessage
                    };
                }
                else
                {
                    if (string.IsNullOrEmpty(dbResponse.MsgId))
                        throw new Exception("Message Id Not Created");
                    if (!Directory.Exists(dbResponse.destPath))
                        Directory.CreateDirectory(dbResponse.destPath);
                    if (File.Exists(dbResponse.destFile))
                        File.Delete(dbResponse.destFile);
                    //Log.Infor(LogFile, "Bl.ProcessAccountModifyReactivateRequestAsync:File Create Started", dbResponse.TxnNo + " " + dbResponse.destFile);
                    //Create File 
                    var Rdata = await CreateAccountModifyRequestXMLAsync(dbResponse);
                    if (Rdata == null)
                    {
                        Log.Error(LogFile, "Bl.ProcessAccountModifyReactivateRequestAsync:Null Response", dbResponse.TxnNo + " " + dbResponse.destFile);
                        resp = new APIAccountModifyResponseFinal
                        {
                            msgid = "",
                            txnno = dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            status = "",
                            respstatus = 3,
                            respmessage = "No response from Rswitch"
                        };
                    }
                    else
                    {
                        //resp = new APIAccountModifyResponseFinal
                        //{
                        //    msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                        //    txnno = dbResponse.TxnNo,
                        //    addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                        //    txnid = model.txnid,
                        //    rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                        //    respstatus = Rdata.RespStatus,
                        //    respmessage = Rdata.Ref == null ? "" : Rdata.Ref + " " + Rdata.RespMessage + " " + Rdata.Status == null ? "" : Rdata.Status
                        //};
                        //Log.Error(LogFile, "ProcessAccountModifyReactivateRequestAsync:Completed-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        if (Rdata.RespStatus == 0)
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,

                            };
                            //Log.Error(LogFile, "Bl.ProcessAccountModifyReactivateRequestAsync:Completed-Success-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                        else
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,
                            };
                            Log.Error(LogFile, "Bl.ProcessAccountModifyReactivateRequestAsync:Completed-Error-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessAccountModifyReactivateRequestAsync: ", ex);
                resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", status = "", addtlrsninf = "", rsn = "", respmessage = "Failed to execute request due to an error!", respstatus = 3, };
            }
            //Log.Infor(LogFile, "ProcessAccountModifyReactivateRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> ProcessAccountModifyAddProxyIdRequestAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "ProcessAccountModifyAddProxyIdRequestAsync:Request->", request.Content.ToString());
            var resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", status = "", txnid = "", addtlrsninf = "", rsn = "", respstatus = 1, respmessage = "Request received but was not processed!" };
            var model = new APIAccountModifyRequest();
            try
            {
                if (request == null)
                    return new APIAccountModifyResponseFinal { msgid = "", txnno = "", status = "", txnid = "", addtlrsninf = "", respstatus = 1, respmessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APIAccountModifyRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                //Save Record
                model.OperationType = 7;
                //Append AppCode
                model.AppCode = request.AppCode;
                var dbResponse = await db.RndpsRepository.AccountModifyRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyAddProxyIdRequestAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        respstatus = 1,
                        status = "",
                        respmessage = "Failed to execute request due to an error"
                    };
                }
                else if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyAddProxyIdRequestAsync: ", dbResponse.RespMessage);
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = dbResponse.RespStatus,
                        respmessage = dbResponse.RespMessage
                    };
                }
                else
                {
                    #region Acc Lookup  
                    //Save Record 
                    var LkReq = await db.LookupRepository.AccountLookUpByAccountNoRequestAddAsync(new APIAccountLookUpRequest { AcctId = model.acctid, TxnId = model.txnid }, 9999);
                    if (LkReq == null)
                    {
                        LkReq = new AccountRequest
                        {
                            TxnNo = "",
                            RespStatus = 1,
                            RespMessage = "Error Saving Account Lookup Request"
                        };
                    }
                    else if (LkReq.RespStatus > 0)
                    {
                        LkReq = new AccountRequest
                        {
                            TxnNo = "",
                            RespStatus = LkReq.RespStatus,
                            RespMessage = LkReq.RespMessage
                        };
                    }
                    else //Success 
                    {
                        LkReq.MsgId = LkReq.TxnNo;

                        //Continue
                        //LkReq = new AccountRequest
                        //{
                        //    TxnNo = LkReq.TxnNo,
                        //    //Code = LkReq.Code,
                        //    MsgId= LkReq.MsgId, 
                        //    RespStatus = LkReq.RespStatus,
                        //    RespMessage = LkReq.RespMessage
                        //};
                    };
                    //Look Up Create File 
                    var resplk = new APIAccountLookUpResponseFinal();
                    if (LkReq.RespStatus == 0)
                    {
                        var LkRdata = await CreateAccountLookUpByAccountNoRequestXMLAsync(LkReq);
                        if (LkRdata == null)
                        {
                            resplk = new APIAccountLookUpResponseFinal
                            {
                                txnNo = LkReq.TxnNo,
                                orgMsgId = model.txnid,
                                msgid = "",
                                accname = "",
                                accno = model.acctid,
                                bankid = "",
                                ccy = "",
                                emailadr = "",
                                mobnb = "",
                                proxyid = "",
                                respStatus = 1,
                                respMessage = "Null response from RSwitch"

                            };
                        }
                        else
                        {
                            resplk = new APIAccountLookUpResponseFinal
                            {
                                txnNo = LkReq.TxnNo,
                                orgMsgId = model.txnid,
                                msgid = LkRdata.msgid == null ? "" : LkRdata.msgid,
                                accname = LkRdata.accname == null ? "" : LkRdata.accname,
                                accno = LkRdata.accno == null ? "" : LkRdata.accno,
                                bankid = LkRdata.bankid == null ? "" : LkRdata.bankid,
                                ccy = LkRdata.ccy == null ? "" : LkRdata.ccy,
                                emailadr = LkRdata.emailadr == null ? "" : LkRdata.emailadr,
                                mobnb = LkRdata.mobnb == null ? "" : LkRdata.mobnb,
                                proxyid = LkRdata.proxyid == null ? "" : LkRdata.proxyid,
                                respStatus = LkRdata.RespStatus,
                                respMessage = LkRdata.RespMessage

                            };
                        }
                    }
                    else
                    {
                        resplk = new APIAccountLookUpResponseFinal
                        {
                            txnNo = LkReq.TxnNo,
                            orgMsgId = model.txnid,
                            msgid = "",
                            accname = "",
                            accno = model.acctid,
                            bankid = "",
                            ccy = "",
                            emailadr = "",
                            mobnb = "",
                            proxyid = "",
                            respStatus = LkReq.RespStatus,
                            respMessage = LkReq.RespMessage

                        };
                    }
                    //End Look Up
                    //Check whether Proxy supplied is the same as what is stored at Rswitch
                    if (model.ProxyId.ToUpper().Trim() == resplk.proxyid.ToUpper().Trim())
                    {
                        return new APIAccountModifyResponseFinal
                        {
                            msgid = dbResponse.TxnNo,
                            txnno = dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            respstatus = 1,
                            status = "Duplicate",
                            respmessage = "Duplicate Proxy Alias Detected"
                        };
                    }
                    #endregion Acc Lookup 
                    if (string.IsNullOrEmpty(dbResponse.MsgId))
                        throw new Exception("Message Id Not Created");
                    if (!Directory.Exists(dbResponse.destPath))
                        Directory.CreateDirectory(dbResponse.destPath);
                    if (File.Exists(dbResponse.destFile))
                        File.Delete(dbResponse.destFile);
                    //Log.Infor(LogFile, "Bl.ProcessAccountModifyAddProxyIdRequestAsync:File Create Started", dbResponse.TxnNo + " " + dbResponse.destFile);
                    //Create File  
                    if (resplk.respStatus == 0)
                    {
                        if (!string.IsNullOrEmpty(resplk.proxyid))
                        {
                            dbResponse.OperationType = 8;
                            dbResponse.XtnsnPlcAndNmINSE = "INSE|nickname";// resplk.proxyid == null||resplk.proxyid=="" ? "INSE|" + dbResponse.ProxyId : "INSE|" + resplk.proxyid;
                            dbResponse.XtnsnTxtINSE = dbResponse.ProxyId;
                            dbResponse.XtnsnPlcAndNmDEL = "DELT|nickname";//  resplk.proxyid == null || resplk.proxyid == "" ? "DELT|" + dbResponse.ProxyId : "DELT|" + resplk.proxyid;
                            dbResponse.XtnsnTxtDEL = resplk.proxyid == null || resplk.proxyid == "" ? dbResponse.ProxyId : resplk.proxyid;

                        }
                        else
                        {
                            dbResponse.OperationType = 7;
                            dbResponse.XtnsnPlcAndNmINSE = "INSE|nickname";
                            //dbResponse.XtnsnPlcAndNmINSE = dbResponse.ProxyId == null || dbResponse.ProxyId == "" ? "INSE|" + model.ProxyId : "INSE|" + dbResponse.ProxyId;
                        }
                    }
                    else
                    {
                        dbResponse.OperationType = 7;
                        //dbResponse.XtnsnPlcAndNmINSE = dbResponse.ProxyId == null || dbResponse.ProxyId == "" ? "INSE|" + model.ProxyId : "INSE|" + dbResponse.ProxyId;
                        dbResponse.XtnsnPlcAndNmINSE = "INSE|nickname";
                    }
                    var Rdata = await CreateAccountModifyRequestXMLAsync(dbResponse);
                    if (Rdata == null)
                    {
                        Log.Error(LogFile, "Bl.ProcessAccountModifyAddProxyIdRequestAsync:Null Response", dbResponse.TxnNo + " " + dbResponse.destFile);
                        resp = new APIAccountModifyResponseFinal
                        {
                            msgid = "",
                            txnno = dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            respstatus = 3,
                            status = "",
                            respmessage = "No response from Rswitch"
                        };
                    }
                    else
                    {
                        if (Rdata.RespStatus == 0)
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,

                            };
                            //Log.Error(LogFile, "Bl.ProcessAccountModifyAddProxyIdRequestAsync:Completed-Sucess-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                        else
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,
                            };
                            Log.Error(LogFile, "Bl.ProcessAccountModifyAddProxyIdRequestAsync:Completed-Error-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessAccountModifyAddProxyIdRequestAsync: ", ex);
                resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", status = "", txnid = "", addtlrsninf = "", rsn = "", respmessage = "Failed to execute request due to an error!", respstatus = 3, };
            }
            //Log.Infor(LogFile, "ProcessAccountModifyAddProxyIdRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountModifyResponseFinal> ProcessAccountModifyUpdateProxyIdRequestAsync(ApiRequest request)
        {
            // Log.Infor(LogFile, "ProcessAccountModifyUpdateProxyIdRequestAsync: Request-> ", request.Content.ToString());
            var resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", status = "", txnid = "", addtlrsninf = "", rsn = "", respstatus = 1, respmessage = "Request received but was not processed!" };
            var model = new APIAccountModifyRequest();
            try
            {
                if (request == null)
                    return new APIAccountModifyResponseFinal { msgid = "", txnno = "", status = "", txnid = "", addtlrsninf = "", respstatus = 1, respmessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APIAccountModifyRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                //Save Record
                model.OperationType = 8;
                //Append AppCode
                model.AppCode = request.AppCode;
                var dbResponse = await db.RndpsRepository.AccountModifyRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyUpdateProxyIdRequestAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        respstatus = 1,
                        status = "",
                        respmessage = "Failed to execute request due to an error"
                    };
                }
                else if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountModifyUpdateProxyIdRequestAsync: ", dbResponse.RespMessage);
                    return new APIAccountModifyResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                        txnid = model.txnid,
                        addtlrsninf = "",
                        rsn = "",
                        status = "",
                        respstatus = dbResponse.RespStatus,
                        respmessage = dbResponse.RespMessage
                    };
                }
                else
                {
                    #region Acc Lookup  
                    //Save Record
                    var LkReq = await db.LookupRepository.AccountLookUpByAccountNoRequestAddAsync(new APIAccountLookUpRequest { AcctId = model.acctid, TxnId = model.txnid }, 9999);
                    if (LkReq == null)
                    {
                        LkReq = new AccountRequest
                        {
                            TxnNo = "",
                            RespStatus = 1,
                            RespMessage = "Error Saving Account Lookup Request"
                        };
                    }
                    else if (LkReq.RespStatus > 0)
                    {
                        LkReq = new AccountRequest
                        {
                            TxnNo = "",
                            RespStatus = LkReq.RespStatus,
                            RespMessage = LkReq.RespMessage
                        };
                    }
                    else //Success
                    {
                        //continue
                    }
                    //else
                    //{
                    //    LkReq = new AccountRequest
                    //    {
                    //        TxnNo = LkReq.TxnNo,
                    //        //Code = LkReq.Code,
                    //        RespStatus = LkReq.RespStatus,
                    //        RespMessage = LkReq.RespMessage
                    //    };
                    //};
                    //Look Up Create File 
                    var resplk = new APIAccountLookUpResponseFinal();
                    if (LkReq.RespStatus == 0)
                    {
                        var LkRdata = await CreateAccountLookUpByAccountNoRequestXMLAsync(LkReq);
                        if (LkRdata == null)
                        {
                            resplk = new APIAccountLookUpResponseFinal
                            {
                                txnNo = LkReq.TxnNo,
                                orgMsgId = model.txnid,
                                msgid = "",
                                accname = "",
                                accno = model.acctid,
                                bankid = "",
                                ccy = "",
                                emailadr = "",
                                mobnb = "",
                                proxyid = "",
                                respStatus = 1,
                                respMessage = "Null response from RSwitch"

                            };
                        }
                        else
                        {
                            resplk = new APIAccountLookUpResponseFinal
                            {
                                txnNo = LkReq.TxnNo,
                                orgMsgId = model.txnid,
                                msgid = LkRdata.msgid == null ? "" : LkRdata.msgid,
                                accname = LkRdata.accname == null ? "" : LkRdata.accname,
                                accno = LkRdata.accno == null ? "" : LkRdata.accno,
                                bankid = LkRdata.bankid == null ? "" : LkRdata.bankid,
                                ccy = LkRdata.ccy == null ? "" : LkRdata.ccy,
                                emailadr = LkRdata.emailadr == null ? "" : LkRdata.emailadr,
                                mobnb = LkRdata.mobnb == null ? "" : LkRdata.mobnb,
                                proxyid = LkRdata.proxyid == null ? "" : LkRdata.proxyid,
                                respStatus = LkRdata.RespStatus,
                                respMessage = LkRdata.RespMessage

                            };
                        }
                    }
                    else
                    {
                        resplk = new APIAccountLookUpResponseFinal
                        {
                            txnNo = LkReq.TxnNo,
                            orgMsgId = model.txnid,
                            msgid = "",
                            accname = "",
                            accno = model.acctid,
                            bankid = "",
                            ccy = "",
                            emailadr = "",
                            mobnb = "",
                            proxyid = "",
                            respStatus = LkReq.RespStatus,
                            respMessage = LkReq.RespMessage

                        };
                    }
                    //End Look Up
                    //Check whether Proxy supplied is the same as what is stored at Rswitch
                    if (model.ProxyId.ToUpper().Trim() == resplk.proxyid.ToUpper().Trim())
                    {
                        return new APIAccountModifyResponseFinal
                        {
                            msgid = dbResponse.TxnNo,
                            txnno = dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            respstatus = 1,
                            status = "Duplicate",
                            respmessage = "Duplicate Proxy Alias Detected"
                        };
                    }
                    #endregion Acc Lookup  

                    if (string.IsNullOrEmpty(dbResponse.MsgId))
                        throw new Exception("Message Id Not Created");
                    if (!Directory.Exists(dbResponse.destPath))
                        Directory.CreateDirectory(dbResponse.destPath);
                    if (File.Exists(dbResponse.destFile))
                        File.Delete(dbResponse.destFile);
                    if (resplk.respStatus == 0)
                    {
                        if (!string.IsNullOrEmpty(resplk.proxyid))
                        {
                            dbResponse.OperationType = 8;
                            dbResponse.XtnsnPlcAndNmINSE = "INSE|nickname";// resplk.proxyid == null || resplk.proxyid == "" ? "INSE|" + dbResponse.ProxyId : "INSE|" + resplk.proxyid;
                            dbResponse.XtnsnTxtINSE = dbResponse.ProxyId;
                            dbResponse.XtnsnPlcAndNmDEL = "DELT|nickname";// resplk.proxyid == null || resplk.proxyid == "" ? "DELT|" + dbResponse.ProxyId : "DELT|" + resplk.proxyid;
                            dbResponse.XtnsnTxtDEL = resplk.proxyid == null || resplk.proxyid == "" ? dbResponse.ProxyId : resplk.proxyid;
                        }
                        else
                        {
                            dbResponse.OperationType = 7;
                            dbResponse.XtnsnPlcAndNmINSE = "INSE|nickname";
                            //dbResponse.XtnsnPlcAndNmINSE = dbResponse.ProxyId == null || dbResponse.ProxyId == "" ? "INSE|" + model.ProxyId : "INSE|" + dbResponse.ProxyId;
                        }
                    }
                    else
                    {

                        dbResponse.OperationType = 7;
                        dbResponse.XtnsnPlcAndNmINSE = "INSE|nickname";
                        //dbResponse.XtnsnPlcAndNmINSE = dbResponse.ProxyId == null || dbResponse.ProxyId == "" ? "INSE|" + model.ProxyId : "INSE|" + dbResponse.ProxyId;
                    };
                    //Log.Infor(LogFile, "Bl.ProcessAccountModifyUpdateProxyIdRequestAsync:File Create Started", dbResponse.TxnNo + " " + dbResponse.destFile);
                    //Create File 
                    var Rdata = await CreateAccountModifyRequestXMLAsync(dbResponse);
                    if (Rdata == null)
                    {
                        Log.Error(LogFile, "Bl.ProcessAccountModifyUpdateProxyIdRequestAsync:Null Response", dbResponse.TxnNo + " " + dbResponse.destFile);
                        resp = new APIAccountModifyResponseFinal
                        {
                            msgid = "",
                            txnno = dbResponse.TxnNo,
                            txnid = model.txnid,
                            addtlrsninf = "",
                            rsn = "",
                            respstatus = 3,
                            status = "",
                            respmessage = "No response from Rswitch"
                        };
                    }
                    else
                    {

                        if (Rdata.RespStatus == 0)
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,

                            };
                            //Log.Error(LogFile, "Bl.ProcessAccountModifyUpdateProxyIdRequestAsync:Completed-Success-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                        else
                        {
                            resp = new APIAccountModifyResponseFinal
                            {
                                msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                                txnno = dbResponse.TxnNo,
                                addtlrsninf = Rdata.AddtlRsnInf == null ? "" : Rdata.AddtlRsnInf,
                                txnid = model.txnid,
                                rsn = Rdata.Rsn == null ? "" : Rdata.Rsn,
                                respstatus = Rdata.RespStatus,
                                respmessage = Rdata.RespMessage,
                                status = Rdata.Status == null ? "" : Rdata.Status,
                            };
                            Log.Error(LogFile, "ProcessAccountModifyUpdateProxyIdRequestAsync:Completed-Error-Txn No", dbResponse.TxnNo + " " + dbResponse.destFile);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessAccountModifyUpdateProxyIdRequestAsync: ", ex);
                resp = new APIAccountModifyResponseFinal { msgid = "", txnno = "", txnid = "", addtlrsninf = "", rsn = "", respmessage = "Failed to execute request due to an error!", respstatus = 3, };
            }
            //Log.Infor(LogFile, "ProcessAccountModifyUpdateProxyIdRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountModifyResponse> CreateAccountModifyRequestXMLAsync(AccountModifyRequest data)
        {
            var resp = new APIAccountModifyResponse();
            string ReqMsgXML_ = null;
            string RespMsgXML_ = null;
            try
            {
                //1-Load Request
                //var data2 = await db.RndpsRepository.GetAccountModifyRequestAsync(TxnNo);
                //if (data == null)
                //    throw new Exception("File Not Processed");
                //if (data.RespStatus > 0)
                //    throw new Exception(data.RespMessage);
                //if (string.IsNullOrEmpty(data.MsgId))
                //    throw new Exception("Message Id Not Created");
                //if (!Directory.Exists(data.destPath))
                //    Directory.CreateDirectory(data.destPath);
                //if (File.Exists(data.destFile))
                //    File.Delete(data.destFile);
                //2-Create XML Document
                string Req = string.Empty;
                MessagesManager achXMLWritter = new MessagesManager();
                if (data.OperationType == 7)
                {
                    achXMLWritter.Create_AccountModificationInstruction_AddProxy_id_existing_to_account_id(data);
                }
                else if (data.OperationType == 8)
                {
                    achXMLWritter.Create_AccountModificationInstruction_update_existing_Proxy_id(data);
                }
                else if (data.OperationType == 5)
                {
                    achXMLWritter.Create_AccountClosingInstruction(data);
                }
                else
                {
                    achXMLWritter.Create_AccountModifyRequest(data);
                }
                //3-Sign Document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = false;
                xmlDoc.Load(data.destFile);
                if (data.OperationType == 5)
                    SignUtil.SignXmlDoc(xmlDoc, "acmt.019.001.03", data.CertPath, data.CertPwd);
                else
                    SignUtil.SignXmlDoc(xmlDoc, "acmt.003.001.07", data.CertPath, data.CertPwd);
                SignUtil.VerifyXml(xmlDoc);
                var formatedXml = FormatXML(xmlDoc);
                //4-Save Signed Doc
                File.WriteAllText(data.destFile, formatedXml);
                //5-Re-Load Signed Doc
                xmlDoc = new XmlDocument();
                xmlDoc.Load(data.destFile);
                Req = xmlDoc.InnerXml;
                ReqMsgXML_ = xmlDoc.InnerXml;
                string MessageId = "";
                //6-Post Request to RSwitch
                using (var restApi = new RestApiClient(data.RequestURL, RestApiClient.RequestType.Post, logFile: LogFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestToRswitchAsync(Req, RestApiClient.ContentType.XML);
                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        XmlDocument docresp = new XmlDocument();
                        XmlNodeList MsgIdNode = null;
                        XmlNodeList RefNode = null;
                        string RefNo = "";
                        XmlNodeList StsNode = null;
                        string Stat = "";
                        XmlNodeList RsnNode = null;
                        string Rsndata = "";
                        XmlNodeList ErrMsgNode = null;
                        string ErrMsg = "";
                        XmlNodeList RjctnRsnNode = null;
                        string RjctnRsndata = "";
                        docresp.LoadXml(result.Data);
                        RespMsgXML_ = docresp.InnerXml;

                        RsnNode = docresp.GetElementsByTagName("Rsn");
                        if (RsnNode.Count == 1) Rsndata = RsnNode[0].InnerText;

                        MsgIdNode = docresp.GetElementsByTagName("MsgId");
                        if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].FirstChild.InnerText;

                        RefNode = docresp.GetElementsByTagName("Ref");
                        if (RefNode.Count == 1) RefNo = RefNode[0].InnerText;

                        StsNode = docresp.GetElementsByTagName("Sts");
                        if (StsNode.Count == 1) Stat = StsNode[0].InnerText;
                        else if (StsNode.Count == 2) Stat = StsNode[0].FirstChild.InnerText;
                        else Stat = StsNode[0].InnerText;

                        ErrMsgNode = docresp.GetElementsByTagName("AddtlRsnInf");
                        if (ErrMsgNode.Count == 1) ErrMsg = ErrMsgNode[0].InnerText;

                        RjctnRsnNode = docresp.GetElementsByTagName("RjctnRsn");
                        if (RjctnRsnNode.Count == 1) RjctnRsndata = RjctnRsnNode[0].InnerText;
                        if (!string.IsNullOrWhiteSpace(RjctnRsndata))
                        {
                            Stat = RjctnRsndata;
                            ErrMsg = RjctnRsndata;
                            Rsndata = RjctnRsndata;
                        }
                        resp = new APIAccountModifyResponse
                        {
                            OrgMsgId = RefNo,
                            TxnNo = data.TxnNo,
                            MsgId = MessageId,
                            Ref = RefNo,
                            Status = ErrMsg,
                            AddtlRsnInf = ErrMsg,
                            Rsn = Rsndata,
                            RespMessage = Stat,
                            RespStatus = 0
                        };

                    }
                    else
                    {
                        //--- Error response
                        Log.Error(LogFile, "Bl.CreateAccountModifyRequestXMLAsync()", result.Data + "->" + result.Exception);
                        resp = new APIAccountModifyResponse { OrgMsgId = data.TxnNo, TxnNo = data.TxnNo, MsgId = MessageId, RespMessage = "Failed to execute request due to an error! ", RespStatus = 3 };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.CreateAccountModifyRequestXMLAsync: ", ex);
                resp = new APIAccountModifyResponse { OrgMsgId = "", TxnNo = data.TxnNo, RespMessage = "Failed to execute request due to an error! ", RespStatus = 3 };
            }
            await db.RndpsRepository.AccountModifyRequestUpdateAsync(
                        new APIRswitchResponse
                        {
                            MsgId = resp.MsgId,
                            TxnNo = resp.TxnNo,
                            RespStatus = resp.RespStatus.ToString(),
                            RespMessage = resp.RespMessage,
                            ReqMsgXML = ReqMsgXML_,
                            RespMsgXML = RespMsgXML_
                        });
            return resp;
        }

        public async Task<BaseEntity> AccountModifyRequestUpdateAsync(APIRswitchResponse model)
        {
            var resp = new BaseEntity();
            try
            {
                resp = await db.RndpsRepository.AccountModifyRequestUpdateAsync(model);
            }
            catch (Exception ex)
            {
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.AccountModifyRequestUpdateAsync: ", ex);
                resp.RespMessage = "Technical Error Occured!";
                resp.RespStatus = 2;

            }
            return resp;
        }

        #region Back Office Processing/Over the Counter
        //public async Task<APIAccountModifyResponseFinal> BOAccountModifyRequestAdd(APIAccountModifyRequest model, int CreatedBy)
        //{
        //    var resp = new APIAccountModifyResponseFinal();
        //    try
        //    {
        //        var dbReq = await db.PaymentRepository.BOAccountModifyRequestAdd(model, CreatedBy);
        //        if (dbReq != null)
        //        { 
        //            if (dbReq.RespStatus > 0)
        //                throw new Exception(dbReq.RespMessage);
        //            if (string.IsNullOrEmpty(dbReq.Data1))
        //                throw new Exception("Post URL Not Maintained is Missing");
        //            if (string.IsNullOrEmpty(dbReq.Data2))
        //                throw new Exception("Authentication URL Not Maintained is Missing");
        //            if (string.IsNullOrEmpty(dbReq.Data3))
        //                throw new Exception("App Id is Missing");
        //            if (string.IsNullOrEmpty(dbReq.Data4))
        //                throw new Exception("App Key is Missing");
        //            if (string.IsNullOrEmpty(dbReq.Data5))
        //                throw new Exception("Request Data is Missing");
        //            //Data1=Post URL,Data2=Authentication Url ,Data3=App Id,Data4=App Key,Data5=Jsondata
        //            //Data6=Cert Path,Data7=Cert Pwd
        //            //Process Header
        //            var Authheader = Util.GenerateAuthHeader(dbReq.Data3, dbReq.Data4);
        //            if (Authheader == null)
        //                throw new Exception("Authheader Not Processed");
        //            //Authentication
        //            var authResult = await GenerateApiTokenRequestAsync(Authheader, "");
        //            var auth_token = "";
        //            if (authResult.Successful)
        //                auth_token = authResult.AuthToken;
        //            else
        //                throw new Exception("AuthToken Error " + authResult.ErrorCode + " " + authResult.Message);
        //            //Process Json data
        //            string xmlDataReceive = string.Empty;
        //            byte[] byteArray = Encoding.UTF8.GetBytes(dbReq.Data5);
        //            StreamWriter writer = null;
        //            HttpWebRequest BOrequest = (HttpWebRequest)WebRequest.Create(dbReq.Data1);
        //            BOrequest.Method = "POST";
        //            BOrequest.ContentType = "application/json";
        //            BOrequest.Headers.Add("Authorization", "Basic " + auth_token);
        //            BOrequest.ContentLength = byteArray.Length;
        //            //BOrequest.ClientCertificates.Add(cert);
        //            ServicePointManager.ServerCertificateValidationCallback = delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
        //            try
        //            {
        //                using (Stream os = BOrequest.GetRequestStream())
        //                {
        //                    os.Write(byteArray, 0, byteArray.Length);
        //                }
        //                try
        //                {
        //                    HttpWebResponse response = (HttpWebResponse)BOrequest.GetResponse();
        //                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
        //                    {
        //                        xmlDataReceive = reader.ReadToEnd();
        //                    }
        //                    if (!string.IsNullOrEmpty(xmlDataReceive))
        //                    {
        //                        resp = JsonConvert.DeserializeObject<APIAccountModifyResponseFinal>(xmlDataReceive);
        //                        //resp.respMessage = xmlDataReceive;
        //                        return resp;
        //                    }
        //                    else
        //                    {
        //                        resp.RespMessage = xmlDataReceive;
        //                        resp.RespStatus = 2;
        //                    }

        //                }
        //                catch (WebException wex)
        //                {
        //                    if (wex.Response == null)
        //                    {
        //                        resp.RespMessage = wex.Message;
        //                        resp.RespStatus = 2;
        //                    }
        //                    else
        //                    {
        //                        using (var stream = wex.Response.GetResponseStream())
        //                        {
        //                            using (var reader = new StreamReader(stream))
        //                            {
        //                                string respContent = reader.ReadToEnd();
        //                                if (!string.IsNullOrEmpty(respContent))
        //                                {
        //                                    resp.RespMessage = respContent;
        //                                    resp.RespStatus = 2;
        //                                }
        //                                else
        //                                {
        //                                    resp.RespMessage = wex.Message;
        //                                    resp.RespStatus = 2;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }

        //            }
        //            catch (Exception ex2)
        //            {
        //                Log.Error(LogFile, "BOAccountModifyRequestAdd:APICall", ex2);
        //                resp.RespMessage = ex2.Message;
        //                resp.RespStatus = 2;
        //            }
        //            finally
        //            {
        //                if (writer != null)
        //                    writer.Close();
        //            }
        //            //Process Response
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(LogFile, "BOAccountModifyRequestAdd  : ", ex);
        //        resp.RespStatus = 3;
        //        resp.RespMessage = ex.Message;
        //    }
        //    return resp;
        //}

        public async Task<IEnumerable<BOAccountModifyRequestData>> GetBOAccountModifyRequests(AccountOpenFilterModel model, int createdby)
        {
            return await db.CustomerRepository.GetBOAccountModifyRequests(model, createdby);
        }

        public async Task<BOAccountModifyRequest> GetBOAccountModifyRequestByTxnNo(string txnno, int createdby)
        {
            var respdb = new BOAccountModifyRequest { };
            respdb.reqcontent = new BOAcctModInstrContent.AcctModInstr
            {
                MsgId = new BOAcctModInstrContent.MsgId { Id = "", CreDtTm = DateTime.Now },
                InvstmtAcctSelctn = new BOAcctModInstrContent.InvstmtAcctSelctn
                {
                    OthrAcctSelctnData = new BOAcctModInstrContent.OthrAcctSelctnData
                    {
                        AcctSvcr = new BOAcctModInstrContent.AcctSvcr { AnyBIC = "" },
                        SctyDtls = new BOAcctModInstrContent.SctyDtls { Id = new BOAcctModInstrContent.Id { OthrPrtryId = new BOAcctModInstrContent.OthrPrtryId { Id = "", IdSrc = new BOAcctModInstrContent.IdSrc { Prtry = "" } } } }
                    },
                },
                ModfdAcctPties = new BOAcctModInstrContent.ModfdAcctPties
                {
                    ModScpIndctn = "",
                    PrncplAcctPty = new BOAcctModInstrContent.PrncplAcctPty
                    {
                        PmryOwnr = new BOAcctModInstrContent.PmryOwnr
                        {
                            Pty = new BOAcctModInstrContent.Pty { IndvPrsn = new BOAcctModInstrContent.IndvPrsn { Nm = "" } },
                            ModfdInvstrPrflVldtn = new BOAcctModInstrContent.ModfdInvstrPrflVldtn { ModScpIndctn = "", InvstrPrflVldtn = new BOAcctModInstrContent.InvstrPrflVldtn { KnowYourCstmrDBChck = new BOAcctModInstrContent.KnowYourCstmrDBChck { Id = "", DBChck = false } } },
                            OthrId = new BOAcctModInstrContent.OthrId { Id = "", Tp = new BOAcctModInstrContent.Tp { Cd = "" } },
                            PmryComAdr = new BOAcctModInstrContent.PmryComAdr { Email = "", Mob = "" }
                        },
                    },
                },
                Xtnsn = new BOAcctModInstrContent.Xtnsn { PlcAndNm = "", Txt = "" },
            };
            respdb.respcontent = new BOAcctMgmtStsRptContent.AcctMgmtStsRpt
            {
                MsgId = new BOAcctMgmtStsRptContent.MsgId { Id = "", CreDtTm = DateTime.Now },
                RltdRef = new BOAcctMgmtStsRptContent.RltdRef { Ref = "" },
                StsRpt = new BOAcctMgmtStsRptContent.StsRpt { Sts = new BOAcctMgmtStsRptContent.StsData { Sts = "" } },
            };
            StringReader reader = null;
            try
            {
                var mainreq = await db.CustomerRepository.GetBOAccountModifyRequestByTxnNo(txnno, createdby);
                respdb.data = mainreq;
                if (!string.IsNullOrEmpty(respdb.data.ReqMsg))//Request
                {
                    try
                    {
                        respdb.data.ReqMsg = XMLFormatter(respdb.data.ReqMsg);
                        var reqready = new BOAcctModInstrContent.BusinessMessage();
                        XmlSerializer serializer = new XmlSerializer(typeof(BOAcctModInstrContent.BusinessMessage));
                        reader = new StringReader(respdb.data.ReqMsg);
                        reqready = (BOAcctModInstrContent.BusinessMessage)serializer.Deserialize(reader);
                        respdb.reqcontent = reqready.Document.AcctModInstr;
                        reader.Close();
                        reader.Dispose();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(LogFile, "Bl.GetBOAccountModifyRequestByTxnNo:respdb.ReqMsg ", ex);
                        reader.Close();
                        reader.Dispose();
                    }
                }
                else
                    respdb.data.ReqMsg = "Request XMl Missing";

                if (!string.IsNullOrEmpty(respdb.data.RespMsg))//Response
                {
                    try
                    {
                        respdb.data.RespMsg = XMLFormatter(respdb.data.RespMsg);
                        var resready = new BOAcctMgmtStsRptContent.BusinessMessage();
                        XmlSerializer serializer = new XmlSerializer(typeof(BOAcctMgmtStsRptContent.BusinessMessage));
                        reader = new StringReader(respdb.data.RespMsg);
                        resready = (BOAcctMgmtStsRptContent.BusinessMessage)serializer.Deserialize(reader);
                        respdb.respcontent = resready.Document.AcctMgmtStsRpt;
                        reader.Close();
                        reader.Dispose();
                    }
                    catch (Exception ex)
                    {
                        reader.Close();
                        reader.Dispose();
                        Log.Error(LogFile, "Bl.GetBOAccountModifyRequestByTxnNo:respdb.RespMsg ", ex);
                    }
                }
                else
                    respdb.data.RespMsg = "Response XMl Missing";

            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.GetBOAccountModifyRequestByTxnNo: ", ex);
                respdb.RespMessage = ex.Message;
                respdb.RespStatus = 2;
                reader.Close();
                reader.Dispose();
            }

            return respdb;
        }

        #endregion

        #endregion

        #region Account Lookup         

        public async Task<APIAccountLookUpResponseFinal> ProcessAccountLookUpByAccountNoRequestAsync(ApiRequest request, int makerid = 0)
        {
            ///Log.Infor(LogFile, "Lookup:Request->", request.Content.ToString());
            var resp = new APIAccountLookUpResponseFinal
            {
                txnNo = "",
                orgMsgId = "",
                msgid = "",
                accname = "",
                accno = "",
                bankid = "",
                ccy = "",
                emailadr = "",
                mobnb = "",
                proxyid = "",
                respStatus = 1,
                respMessage = "Request received but was not processed!"
            };
            var model = new APIAccountLookUpRequest();
            try
            {
                if (request == null)
                    return new APIAccountLookUpResponseFinal
                    {
                        txnNo = "",
                        orgMsgId = "",
                        msgid = "",
                        accname = "",
                        accno = "",
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = 1,
                        respMessage = "Null Request Received hence Operation Aborted!"
                    };
                model = JsonConvert.DeserializeObject<APIAccountLookUpRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Record
                //AccountRequest
                var data1 = await db.LookupRepository.AccountLookUpByAccountNoRequestAddAsync(model, makerid);
                // Log.Infor(LogFile, "Lookup:Request->", "Validation/Saved Completed");
                if (data1 == null)
                    return new APIAccountLookUpResponseFinal
                    {
                        txnNo = "",
                        orgMsgId = model.TxnId,
                        msgid = "",
                        accname = "",
                        accno = model.AcctId,
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = 1,
                        respMessage = "Error Saving Account Lookup Request"
                    };
                if (data1.RespStatus > 0)
                {
                    return new APIAccountLookUpResponseFinal
                    {
                        txnNo = data1.TxnNo == "" || data1.TxnNo == null ? model.TxnId : data1.TxnNo,
                        orgMsgId = model.TxnId,
                        msgid = "",
                        accname = "",
                        accno = model.AcctId,
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = data1.RespStatus,
                        respMessage = data1.RespStatus == 1 ? data1.RespMessage : "Request failed due to an error!"
                    };
                };
                //Log.Infor(LogFile, "ProcessAccountLookUpByAccountNoRequestAsync:DB Save->", data1.TxnNo);
                //Log.Infor(LogFile, "Lookup:Request/To Rswitch->", data1.TxnNo);
                //Create File
                var Rdata = await CreateAccountLookUpByAccountNoRequestXMLAsync(data1);
                //Log.Infor(LogFile, "Lookup:Response from Rswitch->", data1.TxnNo);
                if (Rdata == null)
                {
                    resp = new APIAccountLookUpResponseFinal
                    {
                        txnNo = data1.TxnNo,
                        orgMsgId = model.TxnId,
                        msgid = "",
                        accname = "",
                        accno = model.AcctId,
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = 1,
                        respMessage = "Null response from RSwitch"

                    };
                }
                else
                {
                    resp = new APIAccountLookUpResponseFinal
                    {
                        txnNo = data1.TxnNo,
                        orgMsgId = model.TxnId,
                        msgid = Rdata.msgid == null ? "" : Rdata.msgid,
                        accname = Rdata.accname == null ? "" : Rdata.accname,
                        accno = Rdata.accno == null ? "" : Rdata.accno,
                        bankid = Rdata.bankid == null ? "" : Rdata.bankid,
                        ccy = Rdata.ccy == null ? "" : Rdata.ccy,
                        emailadr = Rdata.emailadr == null ? "" : Rdata.emailadr,
                        mobnb = Rdata.mobnb == null ? "" : Rdata.mobnb,
                        proxyid = Rdata.proxyid == null ? "" : Rdata.proxyid,
                        respStatus = Rdata.RespStatus,
                        respMessage = Rdata.RespMessage

                    };
                }
            }
            catch (Exception ex)
            {
                resp = new APIAccountLookUpResponseFinal
                {
                    txnNo = "",
                    orgMsgId = "",
                    msgid = "",
                    accname = "",
                    accno = "",
                    bankid = "",
                    ccy = "",
                    emailadr = "",
                    mobnb = "",
                    respMessage = ex.Message,
                    respStatus = 3
                };
            }
            //Log.Infor(LogFile, "ProcessAccountLookUpByAccountNoRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountLookUpResponseFinal> ProcessAccountLookUpByMSISDNRequestAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "ProcessAccountLookUpByMSISDNRequestAsync:Request->", request.Content.ToString());
            var resp = new APIAccountLookUpResponseFinal
            {
                txnNo = "",
                orgMsgId = "",
                msgid = "",
                accname = "",
                accno = "",
                bankid = "",
                ccy = "",
                emailadr = "",
                mobnb = "",
                proxyid = "",
                respStatus = 1,
                respMessage = "Request received but was not processed!"
            };
            var model = new APIAccountLookUpMSISDNRequest();
            try
            {
                if (request == null)
                    return new APIAccountLookUpResponseFinal
                    {
                        txnNo = "",
                        orgMsgId = "",
                        msgid = "",
                        accname = "",
                        accno = "",
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = 1,
                        respMessage = "Null Request Received hence Operation Aborted!"
                    };
                model = JsonConvert.DeserializeObject<APIAccountLookUpMSISDNRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Request
                var dbResponse = await db.LookupRepository.AccountLookUpByMSISDNRequestAddAsync(model);
                if (dbResponse == null)
                {
                    return new APIAccountLookUpResponseFinal
                    {
                        txnNo = "",
                        orgMsgId = model.TxnId,
                        msgid = "",
                        accname = "",
                        accno = model.PhoneNo,
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = 1,
                        respMessage = "Error Saving Account Lookup Request"
                    };
                }
                if (dbResponse.RespStatus > 0)
                {
                    return new APIAccountLookUpResponseFinal
                    {
                        txnNo = dbResponse.TxnNo,
                        orgMsgId = model.TxnId,
                        msgid = "",
                        accname = "",
                        accno = model.PhoneNo,
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = dbResponse.RespStatus,
                        respMessage = dbResponse.RespMessage,

                    };
                }
                //Create Request  File
                var Rdata = await CreateAccountLookUpByMSISDNRequestXMLAsync(dbResponse.TxnNo);
                if (Rdata == null)
                {
                    resp = new APIAccountLookUpResponseFinal
                    {
                        txnNo = dbResponse.TxnNo,
                        orgMsgId = model.TxnId,
                        msgid = "",
                        accname = "",
                        accno = model.PhoneNo,
                        bankid = "",
                        ccy = "",
                        emailadr = "",
                        mobnb = "",
                        proxyid = "",
                        respStatus = 1,
                        respMessage = "Null response from RSwitch"
                    };
                }
                else
                {
                    resp = new APIAccountLookUpResponseFinal
                    {
                        txnNo = dbResponse.TxnNo,
                        orgMsgId = model.TxnId,
                        msgid = Rdata.msgid == null ? "" : Rdata.msgid,
                        accname = Rdata.accname == null ? "" : Rdata.accname,
                        accno = Rdata.mobnb == null ? "" : Rdata.accno,
                        bankid = Rdata.bankid == null ? "" : Rdata.bankid,
                        ccy = Rdata.ccy == null ? "" : Rdata.ccy,
                        emailadr = Rdata.emailadr == null ? "" : Rdata.emailadr,
                        mobnb = Rdata.mobnb == null ? "" : Rdata.mobnb,
                        proxyid = Rdata.proxyid == null ? "" : Rdata.proxyid,
                        respStatus = Rdata.RespStatus,
                        respMessage = Rdata.RespMessage
                    };
                }
            }
            catch (Exception ex)
            {
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.ProcessAccountLookUpByMSISDNRequestAsync: ", ex);
                resp = new APIAccountLookUpResponseFinal
                {
                    txnNo = "",
                    orgMsgId = "",
                    msgid = "",
                    accname = "",
                    accno = "",
                    bankid = "",
                    ccy = "",
                    emailadr = "",
                    mobnb = "",
                    proxyid = "",
                    respMessage = "Technical Error Occured! ",
                    respStatus = 3
                };
            }
            //Log.Infor(LogFile, "ProcessAccountLookUpByMSISDNRequestAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }

        public async Task<APIAccountLookUpResponse> CreateAccountLookUpByAccountNoRequestXMLAsync(AccountRequest dbResponse)
        {

            var resp = new APIAccountLookUpResponse();
            string ReqMsgXML_ = null;
            string RespMsgXML_ = null;
            try
            {
                //1-Load Request
                //var dbResponse = await db.LookupRepository.GetAccountLookUpAccountPhoneNoAsync(TxnNo);
                if (dbResponse == null)
                    throw new Exception("File Not Processed");
                if (dbResponse.RespStatus > 0)
                    throw new Exception(dbResponse.RespMessage);
                if (string.IsNullOrEmpty(dbResponse.MsgId))
                    throw new Exception("Message Id Not Created");
                if (!Directory.Exists(dbResponse.destPath))
                    Directory.CreateDirectory(dbResponse.destPath);
                if (File.Exists(dbResponse.destFile))
                    File.Delete(dbResponse.destFile);
                //validate Cert Path
                if (!File.Exists(dbResponse.CertPath))
                    throw new Exception("Certificate Path " + dbResponse.CertPath + " Not Reacheable");

                //2-Create XML Document
                string Req = string.Empty;
                MessagesManager achXMLWritter = new MessagesManager();
                XmlDocument doc = new XmlDocument();
                achXMLWritter.Create_GetAccountLookUpByAccountNo(dbResponse);
                //3-Sign Document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = false;
                xmlDoc.Load(dbResponse.destFile);
                SignUtil.SignXmlDoc(xmlDoc, "camt.003.001.07", dbResponse.CertPath, dbResponse.CertPwd);
                SignUtil.VerifyXml(xmlDoc);
                var formatedXml = FormatXML(xmlDoc);
                //4-Save Signed Doc
                File.WriteAllText(dbResponse.destFile, formatedXml);
                //5-Re-Load Signed Doc
                xmlDoc = new XmlDocument();
                xmlDoc.Load(dbResponse.destFile);
                Req = xmlDoc.InnerXml;
                ReqMsgXML_ = xmlDoc.InnerXml;
                //6-Post Request to RSwitch
                using (var restApi = new RestApiClient(dbResponse.RequestURL, RestApiClient.RequestType.Post, logFile: LogFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestToRswitchAsync(Req, RestApiClient.ContentType.XML);
                    //---- Process result
                    if (result.Success)
                    {
                        //Log Files
                        //await LogOutgoingResponsesAsync(result.Data);
                        //--- Get data
                        XmlDocument docresp = new XmlDocument();
                        docresp.LoadXml(result.Data);
                        RespMsgXML_ = docresp.InnerXml;

                        XmlNodeList MsgIdNode = docresp.GetElementsByTagName("MsgId");
                        string MessageId = "";
                        if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].InnerText;
                        XmlNodeList AcctIdNode = docresp.GetElementsByTagName("AcctId");
                        string AccountNo = "";
                        if (AcctIdNode.Count == 1) AccountNo = AcctIdNode[0].InnerText;
                        XmlNodeList AcctCcyNode = docresp.GetElementsByTagName("Ccy");
                        string Ccy = "";
                        if (AcctCcyNode.Count == 1) Ccy = AcctCcyNode[0].InnerText;
                        XmlNodeList FinInstnIdNode = docresp.GetElementsByTagName("FinInstnId");
                        string BankCode = "";
                        if (FinInstnIdNode.Count == 1) BankCode = FinInstnIdNode[0].InnerText;
                        XmlNodeList AcctNameNode = docresp.GetElementsByTagName("Nm");
                        string AccountName = "";
                        if (AcctNameNode.Count == 1) AccountName = AcctNameNode[0].InnerText;
                        XmlNodeList MobNbNode = docresp.GetElementsByTagName("MobNb");
                        string MobileNo = "";
                        if (MobNbNode.Count == 1) MobileNo = MobNbNode[0].InnerText;
                        XmlNodeList EmailAdrNode = docresp.GetElementsByTagName("EmailAdr");
                        string EmailAddress = "";
                        if (EmailAdrNode.Count == 1) EmailAddress = EmailAdrNode[0].InnerText;

                        //Proxyname
                        string proxyName = "";
                        var ProxyNodeList = docresp.GetElementsByTagName("PrvtId");
                        foreach (XmlNode ProxyNode in ProxyNodeList)
                        {
                            var ProxyOtherNodeList = ProxyNode.SelectSingleNode("Othr");
                            proxyName = "";
                            if (ProxyOtherNodeList != null)
                            {
                                proxyName = ProxyOtherNodeList.FirstChild.InnerText;
                            }
                        }

                        XmlNodeList PrtryNode = docresp.GetElementsByTagName("Prtry");
                        string RespMessage = "Successful";
                        if (PrtryNode.Count == 1) RespMessage = PrtryNode[0].InnerText;

                        resp = new APIAccountLookUpResponse
                        {
                            OrgMsgId = dbResponse.MsgId,
                            TxnNo = dbResponse.TxnNo,
                            msgid = MessageId,
                            accno = AccountNo,
                            ccy = Ccy,
                            accname = AccountName,
                            mobnb = MobileNo,
                            emailadr = EmailAddress,
                            bankid = BankCode,
                            RespMessage = RespMessage,
                            proxyid = proxyName,
                            RespStatus = AccountNo == null || AccountNo == "" ? 2 : 0
                        };
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(LogFile, "Bl.CreateAccountLookUpByAccountNoRequestXMLAsync()", result.Data + "->" + result.Exception);
                        resp = new APIAccountLookUpResponse { OrgMsgId = dbResponse.MsgId, TxnNo = dbResponse.TxnNo, RespMessage = "Request failed due to an error!", RespStatus = 3 };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.CreateAccountLookUpByAccountNoRequestXMLAsync: ", ex);
                resp = new APIAccountLookUpResponse { OrgMsgId = dbResponse.TxnNo, TxnNo = dbResponse.TxnNo, RespMessage = "Request failed due to an error!", RespStatus = 3 };
            }
            await db.LookupRepository.AccountLookUpRequestUpdateAsync(
                        new APIRswitchResponse
                        {
                            MsgId = resp.msgid,
                            TxnNo = resp.TxnNo,
                            RespStatus = resp.RespStatus.ToString(),
                            RespMessage = resp.RespMessage,
                            ReqMsgXML = ReqMsgXML_,
                            RespMsgXML = RespMsgXML_
                        });

            return resp;
        }

        public async Task<APIAccountLookUpResponse> CreateAccountLookUpByMSISDNRequestXMLAsync(string TxnNo)
        {
            var resp = new APIAccountLookUpResponse();
            string ReqMsgXML_ = null;
            string RespMsgXML_ = null;
            string OutFilepath = "";
            try
            {
                //1-Load Request
                var dbResponse = await db.LookupRepository.GetAccountLookUpAccountPhoneNoAsync(TxnNo);
                if (dbResponse == null)
                    throw new Exception("File Not Processed");
                if (dbResponse.RespStatus > 0)
                    throw new Exception(dbResponse.RespMessage);
                if (string.IsNullOrEmpty(dbResponse.MsgId))
                    throw new Exception("Message Id Not Created");

                OutFilepath = dbResponse.destPath;
                if (!Directory.Exists(dbResponse.destPath))
                    Directory.CreateDirectory(dbResponse.destPath);
                if (File.Exists(dbResponse.destFile))
                    File.Delete(dbResponse.destFile);
                //2-Create XML Document
                string Req = string.Empty;
                MessagesManager achXMLWritter = new MessagesManager();
                XmlDocument doc = new XmlDocument();
                achXMLWritter.Create_GetAccountLookUpByMSISDN(dbResponse);
                //3-Sign Document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = false;
                xmlDoc.Load(dbResponse.destFile);
                SignUtil.SignXmlDoc(xmlDoc, "camt.003.001.07", dbResponse.CertPath, dbResponse.CertPwd);
                SignUtil.VerifyXml(xmlDoc);
                var formatedXml = FormatXML(xmlDoc);
                //4-Save Signed Doc
                File.WriteAllText(dbResponse.destFile, formatedXml);
                //5-Re-Load Signed Doc
                xmlDoc = new XmlDocument();
                xmlDoc.Load(dbResponse.destFile);
                Req = xmlDoc.InnerXml;
                ReqMsgXML_ = xmlDoc.InnerXml;
                //6-Post Request to RSwitch
                using (var restApi = new RestApiClient(dbResponse.RequestURL, RestApiClient.RequestType.Post, logFile: LogFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestToRswitchAsync(Req, RestApiClient.ContentType.XML);
                    //---- Process result
                    if (result.Success)
                    {
                        //Log Files
                        //await LogOutgoingResponsesAsync(result.Data);
                        //--- Get data
                        XmlDocument docresp = new XmlDocument();
                        docresp.LoadXml(result.Data);
                        RespMsgXML_ = docresp.InnerXml;
                        XmlNodeList MsgIdNode = docresp.GetElementsByTagName("MsgId");
                        string MessageId = "";
                        if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].InnerText;
                        XmlNodeList AcctIdNode = docresp.GetElementsByTagName("AcctId");
                        string AccountNo = "";
                        if (AcctIdNode.Count == 1) AccountNo = AcctIdNode[0].InnerText;
                        XmlNodeList AcctCcyNode = docresp.GetElementsByTagName("Ccy");
                        string Ccy = "";
                        if (AcctCcyNode.Count == 1) Ccy = AcctCcyNode[0].InnerText;
                        XmlNodeList FinInstnIdNode = docresp.GetElementsByTagName("FinInstnId");
                        string BankCode = "";
                        if (FinInstnIdNode.Count == 1) BankCode = FinInstnIdNode[0].InnerText;
                        XmlNodeList AcctNameNode = docresp.GetElementsByTagName("Nm");
                        string AccountName = "";
                        if (AcctNameNode.Count == 1) AccountName = AcctNameNode[0].InnerText;
                        XmlNodeList MobNbNode = docresp.GetElementsByTagName("MobNb");
                        string MobileNo = "";
                        if (MobNbNode.Count == 1) MobileNo = MobNbNode[0].InnerText;
                        XmlNodeList EmailAdrNode = docresp.GetElementsByTagName("EmailAdr");
                        string EmailAddress = "";
                        if (EmailAdrNode.Count == 1) EmailAddress = EmailAdrNode[0].InnerText;

                        //Proxyname
                        string proxyName = "";
                        var ProxyNodeList = docresp.GetElementsByTagName("PrvtId");
                        foreach (XmlNode ProxyNode in ProxyNodeList)
                        {
                            var ProxyOtherNodeList = ProxyNode.SelectSingleNode("Othr");
                            proxyName = "";
                            if (ProxyOtherNodeList != null)
                            {
                                proxyName = ProxyOtherNodeList.FirstChild.InnerText;
                            }
                        }
                        XmlNodeList PrtryNode = docresp.GetElementsByTagName("Prtry");
                        string RespMessage = "Successful";
                        if (PrtryNode.Count == 1) RespMessage = PrtryNode[0].InnerText;
                        resp = new APIAccountLookUpResponse
                        {
                            OrgMsgId = dbResponse.MsgId,
                            TxnNo = TxnNo,
                            msgid = MessageId,
                            accno = AccountNo,
                            ccy = Ccy,
                            accname = AccountName,
                            mobnb = MobileNo,
                            emailadr = EmailAddress,
                            bankid = BankCode,
                            proxyid = proxyName,
                            RespMessage = RespMessage,
                            RespStatus = AccountNo == null || AccountNo == "" ? 2 : 0
                        };
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(LogFile, "Bl.CreateAccountLookUpByMSISDNRequestXMLAsync()", result.Data + "->" + result.Exception);
                        resp = new APIAccountLookUpResponse { OrgMsgId = dbResponse.MsgId, TxnNo = TxnNo, RespMessage = "Request failed due to an error!", RespStatus = 3 };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "CreateAccountLookUpByMSISDNRequestXMLAsync: ", ex);
                resp = new APIAccountLookUpResponse { OrgMsgId = TxnNo, TxnNo = TxnNo, RespMessage = "Request failed due to an error!", RespStatus = 3 };
            }



            await db.LookupRepository.AccountLookUpRequestUpdateAsync(
                        new APIRswitchResponse
                        {
                            MsgId = resp.msgid,
                            TxnNo = resp.TxnNo,
                            RespStatus = resp.RespStatus.ToString(),
                            RespMessage = resp.RespMessage,
                            ReqMsgXML = ReqMsgXML_,
                            RespMsgXML = RespMsgXML_
                        });

            return resp;
        }

        public async Task<BaseEntity> AccountLookUpRequestUpdateAsync(APIRswitchResponse model)
        {
            var resp = new BaseEntity();
            try
            {
                resp = await db.LookupRepository.AccountLookUpRequestUpdateAsync(model);
            }
            catch (Exception ex)
            {
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.AccountLookUpRequestUpdateAsync: ", ex);
                resp.RespMessage = "Technical Error Occured! ";
                resp.RespStatus = 2;
            }
            return resp;
        }


        #region Back Office Processing/Over the Counter

        #endregion

        #endregion


        #region Account Transfer        

        public async Task<APICreditResponseFinal> BOEkashTransferRequestAdd(string txnno, int CreatedBy)
        {
            var resp = new APICreditResponseFinal();
            try
            {
                //Get Parameters
                var paramreq = await GetBOAccountMngtParams(CreatedBy);
                if (paramreq.RespStatus > 0)
                    throw new Exception(paramreq.RespMessage);
                if (string.IsNullOrEmpty(paramreq.Data4))
                    throw new Exception("BackOffice Base URL EndPoint [BO_BASEURL] Not Maintained");

                var Debit = await GetBODepositByTxnNo(txnno, CreatedBy);
                if (Debit == null)
                    throw new Exception("Unable to Query Data ");
                if (Debit.RespStatus > 0)
                    throw new Exception(Debit.RespMessage);
                //CBS Validation and Post to CBS
                //Check Balance 
                if (Debit == null || string.IsNullOrEmpty(Debit.DbtrAcct))
                    throw new Exception("Null Customer Account");

                switch (int.Parse(Debit.DbtrAgt))
                {
                    case 90://USACCO:

                        var CbsSettParam = await db.RndpsRepository.GetUsaccoPostCBSSett();
                        //@Data1 =a.CBS_USER,  @Data2 = a.CBS_PWD, @Data3 = a.CBS_BASE_URL, @Data4 = a.PYMT_CUSTINFO_CALLBACK, @Data5 = a.PYMT_CUSTINFO_BAL, @Data6 = a.PYMT_OUT_CALLBACK
                        if (CbsSettParam == null)
                            throw new Exception("Null CBS Setting Data");
                        if (CbsSettParam.RespStatus > 0)
                            throw new Exception(CbsSettParam.RespMessage);
                        if (string.IsNullOrEmpty(CbsSettParam.Data6.Trim()))
                        {
                            resp.RespStatus = 1;
                            resp.RespMessage = "CBS Outward Debit Payment URL [PYMT_OUT_DEBIT] Not Maintained";
                            return resp;
                        }
                        var UGateway = new UsaccoGateway(LogFile);
                        //Check Customer Status
                        string checkStatPostUrl = CbsSettParam.Data4 + (CbsSettParam.Data4.EndsWith("/") ? "" : "/") + Debit.DbtrAcct;
                        var CustStatReq = new UsaccoALLRequestModel
                        {
                            CBSUser = CbsSettParam.Data1,
                            CBSPwd = CbsSettParam.Data2,
                            PostUrl = checkStatPostUrl,
                            PostData = ""
                        };
                        var CustStatPost = await UGateway.CustomerAccountStatusRequestAsync(CustStatReq);
                        if (CustStatPost.RespStatus > 0)//Failed or Validation
                        {
                            resp.RespStatus = CustStatPost.RespStatus;
                            resp.RespMessage = CustStatPost.RespMessage;
                            return resp;
                        };
                        //Check Customer Details
                        var customerBalBody = new
                        {
                            clientId = Debit.DbtrAcct,
                            extension = 0
                        };
                        //Convert Json
                        var customerBalBodyJson = JsonConvert.SerializeObject(customerBalBody);
                        //Prepare request Final Msg
                        var CustBalReq = new UsaccoALLRequestModel
                        {
                            CBSUser = CbsSettParam.Data1,
                            CBSPwd = CbsSettParam.Data2,
                            PostUrl = CbsSettParam.Data5,
                            PostData = customerBalBodyJson
                        };
                        //Send to CBS
                        var CustBalPost = await UGateway.CustomerAccountBalanceRequestAsync(CustBalReq);
                        if (CustBalPost.RespStatus > 0)//Failed or Validation
                        {
                            resp.RespStatus = CustBalPost.RespStatus;
                            resp.RespMessage = CustBalPost.RespMessage;
                            return resp;
                        }
                        else
                        {
                            resp.RespStatus = CustBalPost.RespStatus;
                            resp.RespMessage = CustBalPost.RespMessage;
                            double customerBalance = CustBalPost.balance;
                            double enteredAmount = 0;
                            decimal AmountandCharge = Debit.Amnt + Debit.Charge;
                            double.TryParse(AmountandCharge.ToString(), out enteredAmount);
                            if (customerBalance < enteredAmount)
                            {
                                resp.RespStatus = 1;
                                resp.RespMessage = "Insufficient Balance. Entered(Amount+Charge): " + enteredAmount.ToString() + " " + CustBalPost.currency + " Available: " + CustBalPost.balance.ToString() + " " + CustBalPost.currency + " ";
                                return resp;
                            }
                            else
                            {
                                //Post Data Preparation
                                var CustDebitBody = new
                                {
                                    txnId = Debit.TxnId == null || Debit.TxnId == "" ? paramreq.Data1.Trim() : Debit.TxnId.Trim(),
                                    destinationBank = Debit.CdtrAgt.Trim(),
                                    destinationBankCode = Debit.CdtrAgt.Trim(),
                                    amount = Debit.Amnt,
                                    currency = Debit.Ccy.Trim(),
                                    paymentDate = DateTime.Now.ToString("yyyy-MM-dd"),
                                    senderName = Debit.DbtrNm.Trim(),
                                    senderAcct = Debit.DbtrAcct.Trim(),
                                    beneficiaryName = Debit.CdtrNm.Trim(),
                                    beneficiaryAcct = Debit.CdtrAcct.Trim(),
                                    paymentDetails = Debit.Descr == null || Debit.Descr == "" ? "eKash Payment" : Debit.Descr.Trim(),
                                    chargeAmount = Debit.Charge
                                };
                                //Convert Json
                                var CustDebitBodyJson = JsonConvert.SerializeObject(CustDebitBody);
                                Log.Infor(LogFile, "Bl.BOEkashTransferRequestAdd.Payload  : ", CustDebitBodyJson);
                                //Prepare request Final Msg
                                var CustDebitReqData = new UsaccoALLRequestModel
                                {
                                    CBSUser = CbsSettParam.Data1,
                                    CBSPwd = CbsSettParam.Data2,
                                    PostUrl = CbsSettParam.Data6,
                                    PostData = CustDebitBodyJson
                                };
                                //Post to CBS
                                var CustDebitPost = await UGateway.PostTxnToCBSAsync(CustDebitReqData);
                                if (CustDebitPost == null)
                                {
                                    resp.RespStatus = 2;
                                    resp.RespMessage = "Upload to CBS Failure: Null Response";
                                    Debit.CbsRef = "";
                                    Debit.CbsMsg = resp.RespMessage;
                                    await GetBODepositCBS(Debit);
                                    return resp;
                                }
                                else if (CustDebitPost.RespStatus > 0)
                                {
                                    resp.RespStatus = 2;
                                    resp.RespMessage = CustDebitPost.RespMessage;
                                    Debit.CbsRef = CustDebitPost.transferId.ToString();
                                    Debit.CbsMsg = CustDebitPost.respdata;
                                    await GetBODepositCBS(Debit);
                                    return resp;
                                }
                                else
                                {
                                    //Success
                                    resp.RespStatus = 0;
                                    resp.RespMessage = CustDebitPost.RespMessage;
                                    Debit.CbsRef = CustDebitPost.transferId.ToString();
                                    Debit.CbsMsg = CustDebitPost.respdata;
                                    await GetBODepositCBS(Debit);
                                }
                            }
                        };
                        break;
                    default://Others

                        break;
                };
                //Post to OrionGateSTPA/Rswitch
                OrionGateGateway ogateway = new OrionGateGateway(paramreq.Data4, paramreq.Data2, paramreq.Data3, LogFile);
                eKashAPITransferResponseFinal APICall = new eKashAPITransferResponseFinal();
                //Post Message
                var OutTxnRequestBody = new APICreditRequest
                {
                    TxnId = Debit.TxnId == null || Debit.TxnId == "" ? paramreq.Data1.Trim() : Debit.TxnId.Trim(),
                    DestBank = Debit.CdtrAgt.Trim(),
                    Amount = Debit.Amnt,
                    Currency = Debit.Ccy.Trim(),
                    SettlementDate = DateTime.Now.ToString("yyyyMMdd"),
                    DbtrName = Debit.DbtrNm.Trim(),
                    DbtrAcct = Debit.DbtrAcct.Trim(),
                    CdtrName = Debit.CdtrNm.Trim(),
                    CdtrAcct = Debit.CdtrAcct.Trim(),
                    RmtInf = Debit.Descr == null || Debit.Descr == "" ? "eKash Payment" : Debit.Descr.Trim(),
                    TxnNo = Debit.TxnNo == null || Debit.TxnNo == "" ? paramreq.Data1.Trim() : Debit.TxnNo.Trim()
                };
                string OutTxnRequestBodyJson = JsonConvert.SerializeObject(OutTxnRequestBody);
                APICall = await ogateway.EKashTransferRequestAsync(OutTxnRequestBodyJson);
                if (APICall == null)
                    throw new Exception("Null Response from OrionGateSTPA API");

                resp.RespStatus = APICall.RespStatus;
                resp.RespMessage = APICall.RespMessage;
                resp.TxnNo = APICall.TxnNo;
                resp.TxSts = APICall.TxSts;
                return resp;
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.BOEkashTransferRequestAdd  : ", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;

        }

        public async Task<APICreditResponseFinal> ProcessAccountTransferRequestAddAsync(ApiRequest request)
        {
            //Log.Infor(LogFile, "Bl.ProcessAccountTransferRequestAddAsync.Request->", request.Content.ToString());
            var resp = new APICreditResponseFinal
            {
                MsgId = "",
                TxnNo = "",
                OrgMsgId = "",
                TxSts = "",
                RespStatus = 1,
                RespMessage = "Request received but was not processed!"
            };
            var model = new APICreditRequest();
            try
            {
                if (request == null)
                    return new APICreditResponseFinal { MsgId = "", TxnNo = "", OrgMsgId = "", TxSts = "", RespStatus = 1, RespMessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APICreditRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Request
                var dbResponse = await db.RndpsRepository.AccountTransferRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountTransferRequestAddAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APICreditResponseFinal
                    {
                        MsgId = "",
                        TxnNo = "",
                        OrgMsgId = model.TxnId,
                        TxSts = "",
                        RespStatus = 1,
                        RespMessage = "Failed to execute request due to an error!"
                    };
                };
                int bank = 0;
                var SendBk = await db.GenericRepository.GetParamAsync("BANK_CODE");
                if (SendBk != null && SendBk.RespStatus == 0)
                {
                    if (!string.IsNullOrEmpty(SendBk.ParamValue))
                    {
                        bank = int.Parse(SendBk.ParamValue);
                    }
                }
                if (dbResponse.RespStatus > 0)
                {
                    //Get Bank Details...If MTN then Proceed 

                    if (bank == 78) //Cater for MTN Retries
                    {
                        if (dbResponse.RespStatus == 9)//Trigger Check Status ProcessOutCreditPaymentCheckStatusRequestAddAsync
                        {
                            Log.Infor(LogFile, "Bl.ProcessAccountTransferRequestAddAsync: Trigger Check Status ", dbResponse.RespMessage);
                            var req = new APIOutCreditPaymentCheckStatusRequest
                            {
                                orgnltxnid = model.TxnId,
                                TxnId = dbResponse.TxnNo
                            };
                            var reqjson = JsonConvert.SerializeObject(req);
                            ApiRequest ReqBody = new ApiRequest
                            {
                                Timestamp = DateTime.UtcNow.ToString("yyMMddHHmmss"),
                                Action = 0,
                                Content = reqjson,
                                HeaderData = new ApiRequestHeaderData
                                {
                                    ReferenceNo = dbResponse.TxnNo,
                                    SourceID = "AccountTransferCheckStatusRequest",
                                    UserID = "999"
                                },
                            };
                            var chkstat = await ProcessOutCreditPaymentCheckStatusRequestAddAsync(ReqBody);
                            int finalstatus = 1;
                            if (chkstat.status.Trim().ToUpper() == "ACSC")
                            {
                                finalstatus = 0;
                            }
                            else if (chkstat.status.Trim().ToUpper() == "CANC" || chkstat.status.Trim().ToUpper() == "RJCT")
                            {
                                finalstatus = 1;
                            }
                            else
                                finalstatus = 1;
                            return new APICreditResponseFinal
                            {
                                MsgId = chkstat.msgid,
                                TxnNo = dbResponse.TxnNo == null || dbResponse.TxnNo == "" ? "" : dbResponse.TxnNo,
                                OrgMsgId = model.TxnId,
                                TxSts = chkstat.status,
                                RespStatus = finalstatus,
                                RespMessage = chkstat.RespMessage == null || chkstat.RespMessage == "" ? "OK" : chkstat.RespMessage
                            };
                        }
                        else
                        {
                            Log.Error(LogFile, "Bl.ProcessAccountTransferRequestAddAsync: ", dbResponse.RespMessage);
                            return new APICreditResponseFinal
                            {
                                MsgId = "",
                                TxnNo = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                                OrgMsgId = model.TxnId,
                                TxSts = "",
                                RespStatus = dbResponse.RespStatus,
                                RespMessage = dbResponse.RespStatus == 1 ? dbResponse.RespMessage : "Failed to execute request due to an error"
                            };
                        };
                    }
                    else//Others
                    {
                        return new APICreditResponseFinal
                        {
                            MsgId = "",
                            TxnNo = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                            OrgMsgId = model.TxnId,
                            TxSts = "",
                            RespStatus = dbResponse.RespStatus,
                            RespMessage = dbResponse.RespStatus == 1 ? dbResponse.RespMessage : "Failed to execute request due to an error"
                        };
                    };

                }
                //PBR Outward Upload
                if (bank == 44)
                {
                    //Post Outwards to CBS
                    var postOuttoCBS = await BPRPostOutwardtoCBS(dbResponse.TxnNo);
                    if (postOuttoCBS == null)
                    {
                        return new APICreditResponseFinal
                        {
                            MsgId = "",
                            TxnNo = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                            OrgMsgId = model.TxnId,
                            TxSts = "",
                            RespStatus = 2,
                            RespMessage = "Failed to execute request due to an error"
                        };
                    }
                    if (postOuttoCBS.RespStatus > 0)
                    {
                        return new APICreditResponseFinal
                        {
                            MsgId = "",
                            TxnNo = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                            OrgMsgId = model.TxnId,
                            TxSts = "",
                            RespStatus = dbResponse.RespStatus,
                            RespMessage = dbResponse.RespStatus > 0 ? dbResponse.RespMessage : "Failed to execute request due to an error"
                        };
                    }
                }

                //Create File
                var Rdata = await CreateAccountTransferRequestXMLAsync(dbResponse.TxnNo);
                if (Rdata == null)
                {
                    Log.Error(LogFile, "Bl.ProcessAccountTransferRequestAddAsync: Rswitch ", "Null Response");
                    resp = new APICreditResponseFinal
                    {
                        MsgId = "",
                        TxnNo = dbResponse.TxnNo,
                        OrgMsgId = model.TxnId,
                        TxSts = "",
                        RespStatus = 1,
                        RespMessage = "Null response from RSwitch"
                    };
                }
                else
                {
                    if (Rdata.RespStatus == 0)
                    {
                        Log.Infor(LogFile, "Bl.ProcessAccountTransferRequestAddAsync.Completed-Success", $"{Rdata.RespMessage}");
                        resp = new APICreditResponseFinal
                        {
                            MsgId = Rdata.MsgId == null ? "" : Rdata.MsgId,
                            TxnNo = dbResponse.TxnNo,
                            TxSts = Rdata.TxSts == null ? "" : Rdata.TxSts,
                            OrgMsgId = model.TxnId,
                            RespStatus = Rdata.RespStatus,
                            RespMessage = Rdata.RespMessage
                        };
                    }
                    else
                    {
                        Log.Error(LogFile, "Bl.ProcessAccountTransferRequestAddAsync: Completed-Error ", Rdata.RespMessage);
                        resp = new APICreditResponseFinal
                        {
                            MsgId = Rdata.MsgId == null ? "" : Rdata.MsgId,
                            TxnNo = dbResponse.TxnNo,
                            TxSts = Rdata.TxSts == null ? "" : Rdata.TxSts,
                            OrgMsgId = model.TxnId,
                            RespStatus = Rdata.RespStatus,
                            RespMessage = Rdata.RespMessage
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                resp = new APICreditResponseFinal
                {
                    MsgId = "",
                    TxnNo = "",
                    OrgMsgId = "",
                    TxSts = "",
                    RespMessage = "Failed to execute request due to an error! ",
                    RespStatus = 3
                };
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.ProcessAccountTransferRequestAddAsync:Error ", ex);
            }
            Log.Infor(LogFile, "Bl.ProcessAccountTransferRequestAddAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }
        public async Task<APICreditResponse> CreateAccountTransferRequestXMLAsync(string TxnNo)
        {
            var resp = new APICreditResponse();
            string ReqMsgXML_ = null;
            string RespMsgXML_ = null;
            try
            {
                //1-Load Request
                var dbResponse = await db.RndpsRepository.GetAccountTransferRequestAsync(TxnNo);
                if (dbResponse == null)
                    throw new Exception("File Not Processed");
                if (dbResponse.RespStatus > 0)
                    throw new Exception(dbResponse.RespMessage);
                if (string.IsNullOrEmpty(dbResponse.MsgId))
                    throw new Exception("Message Id Not Created");
                if (!Directory.Exists(dbResponse.destPath))
                    Directory.CreateDirectory(dbResponse.destPath);
                if (File.Exists(dbResponse.destFile))
                    File.Delete(dbResponse.destFile);
                //2-Create XML Document
                string Req = string.Empty;
                MessagesManager achXMLWritter = new MessagesManager();
                achXMLWritter.Create_CreditTransfer(dbResponse);
                //3-Sign Document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = false;
                xmlDoc.Load(dbResponse.destFile);
                SignUtil.SignXmlDoc(xmlDoc, "pacs.008.001.08", dbResponse.CertPath, dbResponse.CertPwd);
                SignUtil.VerifyXml(xmlDoc);
                var formatedXml = FormatXML(xmlDoc);
                //4-Save Signed Doc
                File.WriteAllText(dbResponse.destFile, formatedXml);
                //5-Re-Load Signed Doc
                xmlDoc = new XmlDocument();
                xmlDoc.Load(dbResponse.destFile);
                Req = xmlDoc.InnerXml;
                ReqMsgXML_ = xmlDoc.InnerXml;
                //6-Post Request to RSwitch
                using (var restApi = new RestApiClient(dbResponse.RequestURL, RestApiClient.RequestType.Post, logFile: LogFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestToRswitchAsync(Req, RestApiClient.ContentType.XML);
                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        XmlDocument docresp = new XmlDocument();
                        docresp.LoadXml(result.Data);
                        RespMsgXML_ = docresp.InnerXml;
                        XmlNodeList MsgIdNode = docresp.GetElementsByTagName("MsgId");
                        string MessageId = "";
                        if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].InnerText;

                        XmlNodeList OrgnlInstrIdNode = docresp.GetElementsByTagName("OrgnlInstrId");
                        string OrginallInstrId = "";
                        if (OrgnlInstrIdNode.Count == 1) OrginallInstrId = OrgnlInstrIdNode[0].InnerText;

                        XmlNodeList TxStsNode = docresp.GetElementsByTagName("TxSts");
                        string TxnStatus = "";
                        if (TxStsNode.Count == 1) TxnStatus = TxStsNode[0].InnerText;
                        string ErrMsgStatus = "";
                        if (string.IsNullOrEmpty(TxnStatus) || TxnStatus == "")
                        {
                            XmlNodeList ErrMsgNode = docresp.GetElementsByTagName("ErrMsg");
                            if (ErrMsgNode.Count == 1) ErrMsgStatus = ErrMsgNode[0].InnerText;
                            if (ErrMsgStatus == "" || string.IsNullOrEmpty(ErrMsgStatus))
                            {
                                ErrMsgStatus = "RJCT";
                            }
                            TxnStatus = ErrMsgStatus == null ? "NO Response from Rswitch" : ErrMsgStatus;
                            TxnStatus = "RJCT";
                        }
                        if (!string.IsNullOrEmpty(ErrMsgStatus))
                        {
                            resp = new APICreditResponse { OrgMsgId = OrginallInstrId, TxnNo = TxnNo, MsgId = MessageId, TxSts = TxnStatus, RespMessage = ErrMsgStatus, RespStatus = 2 };
                        }
                        else
                            resp = new APICreditResponse { OrgMsgId = OrginallInstrId, TxnNo = TxnNo, MsgId = MessageId, TxSts = TxnStatus, RespMessage = "OK", RespStatus = 0 };
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(LogFile, "Bl.CreateAccountTransferRequestXMLAsync()", result.Data + "->" + result.Exception);
                        resp = new APICreditResponse { TxnNo = TxnNo, RespMessage = "Request failed due to an error!", RespStatus = 3 };
                    }
                }
            }
            catch (Exception ex)
            {
                resp = new APICreditResponse { TxnNo = TxnNo, RespMessage = "Failed to execute request due to an error! ", RespStatus = 3 };
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.CreateAccountTransferRequestXMLAsync: ", ex);
            }
            await db.RndpsRepository.AccountTransferRequestUpdateAsync(
                       new APIRswitchResponse
                       {
                           MsgId = resp.MsgId,
                           TxnNo = resp.TxnNo,
                           RespStatus = resp.RespStatus.ToString(),
                           RespMessage = resp.RespMessage,
                           ReqMsgXML = ReqMsgXML_,
                           RespMsgXML = RespMsgXML_
                       });
            return resp;
        }

        public async Task<BaseEntity> AccountTransferRequestUpdateAsync(APIRswitchResponse model)
        {
            var resp = new BaseEntity();
            try
            {
                resp = await db.RndpsRepository.AccountTransferRequestUpdateAsync(model);
            }
            catch (Exception ex)
            {
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.AccountTransferRequestUpdateAsync: ", ex);
                resp.RespMessage = "Technical Error Occured! ";
                resp.RespStatus = 2;
            }
            return resp;
        }

        #endregion

        #region Out Credit Transfer Payment Check Status
        public async Task<APICreditStatusResponseFinal> ProcessOutCreditPaymentCheckStatusRequestAddAsync(ApiRequest request)
        {
            // Log.Infor(LogFile, "ProcessOutCreditPaymentCheckStatusRequestAddAsync:Request->", request.Content.ToString());
            var resp = new APICreditStatusResponseFinal
            {
                msgid = "",
                txnno = "",
                txnid = "",
                orgnltxnid = "",
                status = "",
                RespStatus = 1,
                RespMessage = "Request received but was not processed!"
            };
            var model = new APIOutCreditPaymentCheckStatusRequest();
            try
            {
                if (request == null)
                    return new APICreditStatusResponseFinal { msgid = "", txnno = "", txnid = "", orgnltxnid = "", status = "", RespStatus = 1, RespMessage = "Null Request Received hence Operation Aborted!" };

                model = JsonConvert.DeserializeObject<APIOutCreditPaymentCheckStatusRequest>(request.Content.ToString());
                if (model == null)
                    return resp;
                //Append AppCode
                model.AppCode = request.AppCode;
                //Save Request                
                var dbResponse = await db.RndpsRepository.OutCreditPaymentCheckStatusRequestAddAsync(model);
                if (dbResponse == null)
                {
                    Log.Error(LogFile, "Bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync: ", "Failed to execute request due to an error! DB Level");
                    return new APICreditStatusResponseFinal
                    {
                        msgid = "",
                        txnno = "",
                        txnid = model.TxnId,
                        orgnltxnid = model.orgnltxnid,
                        status = "",
                        RespStatus = 1,
                        RespMessage = "Failed to execute request due to an error!"
                    };
                };
                if (dbResponse.RespStatus > 0)
                {
                    Log.Error(LogFile, "Bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync: ", dbResponse.RespMessage);
                    return new APICreditStatusResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo == null ? "" : dbResponse.TxnNo,
                        txnid = model.TxnId,
                        orgnltxnid = model.orgnltxnid,
                        status = "",
                        RespStatus = dbResponse.RespStatus,
                        RespMessage = dbResponse.RespMessage
                    };
                };
                //Create File
                var Rdata = await CreateOutCreditPaymentCheckStatusRequestXMLAsync(dbResponse.TxnNo);
                if (Rdata == null)
                {
                    Log.Error(LogFile, "Bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync:Rswitch ", "Null Response");
                    resp = new APICreditStatusResponseFinal
                    {
                        msgid = "",
                        txnno = dbResponse.TxnNo,
                        txnid = model.TxnId,
                        orgnltxnid = model.orgnltxnid,
                        status = "",
                        RespStatus = 1,
                        RespMessage = "Null response from RSwitch"
                    };
                }
                else
                {
                    if (Rdata.RespStatus == 0)
                    {
                        Log.Infor(LogFile, "Bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync:File Completed-Success ", Rdata.RespMessage);
                        resp = new APICreditStatusResponseFinal
                        {
                            msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                            txnno = dbResponse.TxnNo,
                            status = Rdata.TxSts == null ? "" : Rdata.TxSts,
                            txnid = model.TxnId,
                            orgnltxnid = model.orgnltxnid,
                            RespStatus = Rdata.RespStatus,
                            RespMessage = Rdata.RespMessage
                        };

                    }
                    else
                    {
                        Log.Error(LogFile, "Bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync:File Completed-Error ", Rdata.RespMessage);
                        resp = new APICreditStatusResponseFinal
                        {
                            msgid = Rdata.MsgId == null ? "" : Rdata.MsgId,
                            txnno = dbResponse.TxnNo,
                            status = Rdata.TxSts == null ? "" : Rdata.TxSts,
                            txnid = model.TxnId,
                            orgnltxnid = model.orgnltxnid,
                            RespStatus = Rdata.RespStatus,
                            RespMessage = Rdata.RespMessage
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync:ERROR ", ex);
                resp = new APICreditStatusResponseFinal
                {
                    msgid = "",
                    txnno = "",
                    txnid = "",
                    orgnltxnid = "",
                    status = "",
                    RespMessage = "Failed to execute request due to an error! ",
                    RespStatus = 3
                };
            }
            Log.Infor(LogFile, "Bl.ProcessOutCreditPaymentCheckStatusRequestAddAsync:Response->", JsonConvert.SerializeObject(resp));
            return resp;
        }
        public async Task<APICreditResponse> CreateOutCreditPaymentCheckStatusRequestXMLAsync(string TxnNo)
        {
            var resp = new APICreditResponse();
            string ReqMsgXML_ = null;
            string RespMsgXML_ = null;
            try
            {
                //1-Load Request
                var data2 = await db.RndpsRepository.GetOutCreditPaymentCheckStatusRequestAsync(TxnNo);
                if (data2 == null)
                    throw new Exception("File Not Processed");
                if (data2.RespStatus > 0)
                    throw new Exception(data2.RespMessage);
                if (string.IsNullOrEmpty(data2.MsgId))
                    throw new Exception("Message Id Not Created");
                if (!Directory.Exists(data2.destPath))
                    Directory.CreateDirectory(data2.destPath);
                if (File.Exists(data2.destFile))
                    File.Delete(data2.destFile);
                //2-Create XML Document
                string Req = string.Empty;
                MessagesManager achXMLWritter = new MessagesManager();
                achXMLWritter.Create_CheckCreditPaymentStatusRequest(data2);
                //3-Sign Document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = false;
                xmlDoc.Load(data2.destFile);
                SignUtil.SignXmlDoc(xmlDoc, "pacs.028.001.03", data2.CertPath, data2.CertPwd);
                SignUtil.VerifyXml(xmlDoc);
                var formatedXml = FormatXML(xmlDoc);
                //4-Save Signed Doc
                File.WriteAllText(data2.destFile, formatedXml);
                //5-Re-Load Signed Doc
                xmlDoc = new XmlDocument();
                xmlDoc.Load(data2.destFile);
                Req = xmlDoc.InnerXml;
                ReqMsgXML_ = xmlDoc.InnerXml;
                //6-Post Request to RSwitch                 
                using (var restApi = new RestApiClient(data2.RequestURL, RestApiClient.RequestType.Post, logFile: LogFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestToRswitchAsync(Req, RestApiClient.ContentType.XML);
                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data
                        XmlDocument docresp = new XmlDocument();
                        docresp.LoadXml(result.Data);
                        RespMsgXML_ = docresp.InnerXml;
                        XmlNodeList MsgIdNode = docresp.GetElementsByTagName("MsgId");
                        string MessageId = "";
                        if (MsgIdNode.Count == 1) MessageId = MsgIdNode[0].InnerText;

                        XmlNodeList OrgnlInstrIdNode = docresp.GetElementsByTagName("OrgnlInstrId");
                        string OrginallInstrId = "";
                        if (OrgnlInstrIdNode.Count == 1) OrginallInstrId = OrgnlInstrIdNode[0].InnerText;

                        XmlNodeList TxStsNode = docresp.GetElementsByTagName("TxSts");
                        string TxnStatus = "";
                        if (TxStsNode.Count == 1) TxnStatus = TxStsNode[0].InnerText;
                        resp = new APICreditResponse { OrgMsgId = OrginallInstrId, TxnNo = TxnNo, MsgId = MessageId, TxSts = TxnStatus, RespMessage = TxnStatus, RespStatus = 0 };
                        //Process PAC002
                        await CreateIncomingCallBack(RespMsgXML_);
                    }
                    else
                    {
                        //--- Error response
                        Log.Error(LogFile, "Bl.CreateOutCreditPaymentCheckStatusRequestXMLAsync()", result.Data + "->" + result.Exception);
                        resp = new APICreditResponse { TxnNo = TxnNo, RespMessage = "Request failed due to an error!", RespStatus = 3 };
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "Bl.CreateOutCreditPaymentCheckStatusRequestXMLAsync: ", ex);
                resp = new APICreditResponse { TxnNo = TxnNo, RespMessage = "Request failed due to an error!", RespStatus = 3 };
            }
            //OutCreditPaymentCheckRequestUpdateAsync
            await db.RndpsRepository.OutCreditPaymentCheckRequestUpdateAsync(
                       new APIRswitchResponse
                       {
                           MsgId = resp.MsgId,
                           TxnNo = resp.TxnNo,
                           RespStatus = resp.RespStatus.ToString(),
                           RespMessage = resp.RespMessage,
                           ReqMsgXML = ReqMsgXML_,
                           RespMsgXML = RespMsgXML_
                       });
            return resp;
        }

        public async Task<BaseEntity> OutCreditPaymentCheckStatusRequestUpdateAsync(APIRswitchResponse model)
        {
            var resp = new BaseEntity();
            try
            {
                resp = await db.RndpsRepository.AccountTransferRequestUpdateAsync(model);
            }
            catch (Exception ex)
            {
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.OutCreditPaymentCheckStatusRequestUpdateAsync: ", ex);
                resp.RespMessage = "Technical Error Occured!";
                resp.RespStatus = 2;
            }
            return resp;
        }

        #endregion

        #region Incoming Credit Transfer Payment Response Status
        public async Task<APIInCreditPaymentFeedBackResponse> GetAPICreditPaymentFeedBackStatusAddAsync(APIInCreditPaymentFeedbackRequest req)
        {
            var resp = new APIInCreditPaymentFeedBackResponse();
            var data1 = new BaseEntity();
            try
            {
                //Log.Infor(LogFile, "GetAPICreditPaymentFeedBackStatusAddAsync=>Saving......", "Start");
                //Save Request 
                var resultdata = JsonConvert.SerializeObject(req);
                //Log.Infor(LogFile, "GetAPICreditPaymentFeedBackStatusAddAsync=>Saving Data......", resultdata);
                data1 = await db.RndpsRepository.InCreditPaymentFeedBackStatusAddAsync(req);

                if (data1 == null)
                    throw new Exception("Record Not Processed");
                //Log.Infor(LogFile, "GetAPICreditPaymentFeedBackStatusAddAsync=>Saving Data......", data1.RespMessage);
                if (data1.RespStatus > 0)
                    throw new Exception(data1.RespMessage);
                //Log.Infor(LogFile, "GetAPICreditPaymentFeedBackStatusAddAsync=>File Creation......", data1.RespMessage);
                //Create File
                return await CreateAccountPaymentFeedBackRequestXMLAsync(data1.TxnNo);
            }
            catch (Exception ex)
            {
                //resp.RespMessage = "Technical Error Occured! "dbResponse;
                Log.Error(LogFile, "Bl.GetAPICreditPaymentFeedBackStatusAddAsync: ", ex);
                resp = new APIInCreditPaymentFeedBackResponse { OrgMsgId = req.OrgMsgId, TxnNo = data1.TxnNo, RespMessage = ex.Message, RespStatus = 3 };

            }
            return resp;
        }
        public async Task<APIInCreditPaymentFeedBackResponse> CreateAccountPaymentFeedBackRequestXMLAsync(string TxnNo)
        {
            var resp = new APIInCreditPaymentFeedBackResponse();
            string ReqMsgXML_ = null;
            string RespMsgXML_ = ""; //We removed null here.
            try
            {
                //1-Load Request
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync=>Data Load Start......", TxnNo);
                var data2 = await db.RndpsRepository.GetInCreditPaymentFeedBackStatusAsync(TxnNo);
                if (data2 == null)
                    throw new Exception("File Not Processed");
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync=>Data Loaded......", "OK");
                if (data2.RespStatus > 0)
                {
                    //Log.Error(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync=>Data Loaded......ERROR", data2.RespMessage);
                    throw new Exception(data2.RespMessage);
                }
                if (string.IsNullOrEmpty(data2.MsgId))
                    throw new Exception("Message Id Not Created");
                if (!Directory.Exists(data2.destPath))
                    Directory.CreateDirectory(data2.destPath);
                if (File.Exists(data2.destFile))
                    File.Delete(data2.destFile);
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync_MsgId=>", data2.MsgId);
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync_CreDtTm=>", data2.CreDtTm.ToString()); 
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync_OrgnlInstrId=>", data2.OrgnlInstrId); 
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync_OrgnlEndToEndId=>", data2.OrgnlEndToEndId); 
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync_OrgnlTxId=>", data2.OrgnlTxId); 
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync_TxSts=>", data2.TxSts); 

                //2-Create XML Document
                string Req = string.Empty;
                MessagesManager achXMLWritter = new MessagesManager();
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync=>File Creation......", "Start....");
                //data2.CreDtTm = DateTime.Now;
                if (data2.StsId.Trim() == "RJCT")//Reject
                    achXMLWritter.Create_InCreditPaymentResponse_REJECTED(data2);
                else//Pending/Successful
                    achXMLWritter.Create_InCreditPaymentResponse_PNGACCPT(data2);
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync=>File Creation......", "Completed....");
                //3-Sign Document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.PreserveWhitespace = false;
                xmlDoc.Load(data2.destFile);
                SignUtil.SignXmlDoc(xmlDoc, "pacs.002.001.10", data2.CertPath, data2.CertPwd);
                SignUtil.VerifyXml(xmlDoc);
                var formatedXml = FormatXML(xmlDoc);
                //4-Save Signed Doc
                File.WriteAllText(data2.destFile, formatedXml);
                //5-Re-Load Signed Doc
                xmlDoc = new XmlDocument();
                xmlDoc.Load(data2.destFile);
                Req = xmlDoc.InnerXml;
                ReqMsgXML_ = xmlDoc.InnerXml;
                //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync=>File Rswitch Load......", "Start....");
                //Log.Infor(LogFile, "APIComplete_CallBackIncomingTransfer_Pac008_callback:pacs.002.001.10 to Rswitch Req ", formatedXml);
                //6-Post Request to RSwitch
                using (var restApi = new RestApiClient(data2.RequestURL, RestApiClient.RequestType.Post, logFile: LogFile))
                {
                    //--- Make request

                    var result = await restApi.SendRequestToRswitchAsync(Req, RestApiClient.ContentType.XML);
                    var resultdata = JsonConvert.SerializeObject(result);
                    //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync=>File Rswitch Result......", resultdata);
                    //---- Process result

                    if (result.Success)
                    {
                        Log.Infor(LogFile, "Bl.CreateAccountPaymentFeedBackRequestXMLAsync:pacs.002.001.10 from Rswitch ", result.Data);
                        //XmlDocument docresp = new XmlDocument();
                        //docresp.LoadXml(result.Data);
                        RespMsgXML_ = result.Data.Trim();
                        //--- Get data
                        //We should confirm if we have received 200 OK or not--by jean Claude

                        //Log.Infor(LogFile, "CreateAccountPaymentFeedBackRequestXMLAsync:pacs.002.001.10 to Rswitch Response ", RespMsgXML_);
                        //==================Added by Jean Claude on 2022-12-29==========================================
                        if (RespMsgXML_ == "ACK")//Successful acknowledgement by Rswitch
                        {
                            resp = new APIInCreditPaymentFeedBackResponse { TxnNo = TxnNo, MsgId = TxnNo, RespMessage = "Successful", RespStatus = 0 };
                        }
                        else //NOT_OK MISSING CONTENT or anything
                            resp = new APIInCreditPaymentFeedBackResponse { TxnNo = TxnNo, MsgId = TxnNo, RespMessage = RespMsgXML_, RespStatus = 1 };
                    }
                    else
                    {

                        //--- Error response
                        Log.Error(LogFile, "Bl.CreateAccountPaymentFeedBackRequestXMLAsync()-Error", resultdata);
                        resp = new APIInCreditPaymentFeedBackResponse { TxnNo = TxnNo, RespMessage = resultdata, RespStatus = 2 };
                    }
                    //Sp_AccountInCrPaymentStatusResponseProcess
                }
            }
            catch (Exception ex)
            {
                resp = new APIInCreditPaymentFeedBackResponse { TxnNo = TxnNo, RespMessage = ex.ToString(), RespStatus = 3 };
                Log.Error(LogFile, "Bl.CreateAccountPaymentFeedBackRequestXMLAsync:pacs.002.001.10 to Rswitch Exception ", ex.Message);
            }
            await db.RndpsRepository.InCreditPaymentResponseStatusUpdateAsync(
                       new APIRswitchResponse
                       {
                           MsgId = resp.MsgId,
                           TxnNo = resp.TxnNo,
                           RespStatus = resp.RespStatus.ToString(),
                           RespMessage = resp.RespMessage,
                           ReqMsgXML = ReqMsgXML_,
                           RespMsgXML = RespMsgXML_
                       });
            return resp;
        }

        #endregion


        #endregion


        #region Helps

        private string FormatXML(XmlDocument doc)
        {
            using (var mStream = new MemoryStream())
            {
                using (var writer = new XmlTextWriter(mStream, Encoding.Unicode))
                {

                    writer.Formatting = System.Xml.Formatting.Indented;
                    doc.WriteContentTo(writer);
                    writer.Flush();
                    mStream.Flush();

                    mStream.Position = 0;
                    using (var sReader = new StreamReader(mStream))
                    {
                        // Extract the text from the StreamReader.
                        return sReader.ReadToEnd();
                    }
                }
            }
        }

        #endregion

        #region Common



        private void SendMail(string host, int port, bool ssl, string user, string pass, string subject, string toEmail, string mailMessage, List<MailAttachment> attachments = null)
        {
            Task.Run(() =>
            {
                try
                {
                    string[] userData = user.Split(',');
                    string userName = userData[0];
                    string userTitle = "";
                    if (userData.Length == 2)
                        userTitle = userData[1];

                    MailMessage mail = new MailMessage()
                    {
                        From = new MailAddress(userName, userTitle),
                        IsBodyHtml = true
                    };

                    string[] emails = toEmail.Split(',');
                    foreach (string email in emails)
                    {
                        mail.To.Add(new MailAddress(email.Trim()));
                    }

                    mail.Subject = subject;
                    mail.Priority = MailPriority.High;
                    mail.Body = mailMessage;

                    //================== Attachments ===================
                    if (attachments != null)
                    {
                        foreach (var att in attachments)
                        {
                            if (att.ItemStream != null)
                                mail.Attachments.Add(new Attachment(att.ItemStream, att.ItemName, att.MediaType));
                        }
                    }
                    //===================================================

                    using (SmtpClient smtp = new SmtpClient(host, port))
                    {
                        smtp.Credentials = new NetworkCredential(userName, pass);
                        smtp.EnableSsl = ssl;
                        smtp.Send(mail);
                    }
                }
                catch (Exception) { }
            });
        }

        private async void SendSMS(string url, string userName, string password, string[] sendTo, string message)
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(message))
                return;


            try
            {
                //----- Send the sms to the gateway
                string timeStamp = DateTime.Now.ToString("yyMMddHHmmss");

                string authHeader = timeStamp + password;
                Encoding encoding = Encoding.GetEncoding("iso-8859-1");
                authHeader = Convert.ToBase64String(encoding.GetBytes(authHeader));

                authHeader = userName + ":" + authHeader;
                authHeader = Convert.ToBase64String(encoding.GetBytes(authHeader));

                var headers = new Dictionary<string, string>();
                headers.Add("Authorization", "Basic " + authHeader);

                SendSMSRequest request = new SendSMSRequest
                {
                    TimeStamp = timeStamp,
                    BatchType = 1,
                    MessageData = new RequestMessageData
                    {
                        Recipients = sendTo,
                        Message = message
                    }
                };

                string jsonData = JsonConvert.SerializeObject(request);
                using (var restApi = new RestApiClient(url, RestApiClient.RequestType.Post, headers, logFile: LogFile))
                {
                    //--- Make request
                    var result = await restApi.SendRequestAsync(jsonData, RestApiClient.ContentType.JSON);
                    //---- Process result
                    if (result.Success)
                    {
                        //--- Get data

                    }
                    else
                    {
                        //--- Error response 
                        Log.Error(LogFile, "Bl.SendSMS()", result.Data + "->" + result.Exception);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(LogFile, "SendSMS", ex);
            }
        }

        #endregion
    }
}
