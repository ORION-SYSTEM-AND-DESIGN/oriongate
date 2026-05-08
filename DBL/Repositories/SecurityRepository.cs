using Dapper;
using OrionGate.DBL.Entities;
using OrionGate.DBL.Extensions;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static OrionGate.DBL.Util;

namespace OrionGate.DBL.Repositories
{
    public class SecurityRepository : BaseRepository, ISecurityRepository
    {


        private string logFile;
        public SecurityRepository(string connectionString, int dbType, string _logFile) : base(connectionString, dbType, _logFile)
        {
            logFile = _logFile;
        }

        #region Profile
        public async Task<GenericModel> CreateProfileAsync(Profile group)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ProfileName", group.ProfileName);
                    parameters.Add("@Descr", group.Descr);
                    parameters.Add("@Mail", group.GroupMail);
                    parameters.Add("@CreatedBy", group.CreatedBy);
                    parameters.Add("@Role", 1);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_ProfileCreate", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.CreateProfileAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;

            }
            return resp;
        }

        public async Task<GenericModel> ModifyProfileAsync(Profile group)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ProfileCode", group.ProfileCode);
                    parameters.Add("@ProfileName", group.ProfileName);
                    parameters.Add("@Descr", group.Descr);
                    parameters.Add("@Mail", group.GroupMail);
                    parameters.Add("@CreatedBy", group.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_ProfileModify", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ModifyProfileAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> ProfileCreateAccess(ProfileAccess paccess)
        {
            var resp = new GenericModel();
            try
            {
                int IsAllowed = paccess.Granted == true ? 1 : 0;
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ProfileAccessCode", paccess.ProfileAccessCode);
                    parameters.Add("@Stat", IsAllowed);
                    parameters.Add("@MakerId", paccess.CreatedBy);
                    parameters = parameters.Rename(_dbType);
                    //p_ProfileAccessCode IN NUMBER,
                    //p_Stat IN NUMBER,
                    //p_MakerId IN NUMBER

                    resp = (await connection.QueryAsync<GenericModel>("SP_ProfileAccessAssign", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ProfileAdminCreateAccess", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<Profile> GetProfileAsync(int code)
        {
            var resp = new Profile();
            try
            {
                using (var connection = GetDbConnection())
                {
                    string sql = "Select * from vw_Profiles where ProfileCode=" + code + "";
                    connection.Open();
                    resp = (await connection.QueryAsync<Profile>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetProfileAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<IEnumerable<Profile>> GetProfileListAsync(string query)
        {
            var resp = new List<Profile>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    string sql = "select * from vw_Profiles";
                    if (!string.IsNullOrEmpty(query))
                        sql += " Where ProfileName like '%" + query + "%'";
                    resp = (await connection.QueryAsync<Profile>(sql)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetProfileListAsync", ex);
                resp.Add(new Profile
                {
                    RespStatus = 3,
                    RespMessage = ex.Message
                });
            }
            return resp.ToList();
        }

        public async Task<IEnumerable<Viewmenus>> GetProfileAccess(int code)
        {
            var resp = new List<Viewmenus>();
            try
            {
                using (var Connection = GetDbConnection())
                {
                    Connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ProfileCode", code);
                    parameters = parameters.Rename(_dbType);

                    resp = (await Connection.QueryAsync<Viewmenus>("sp_ProfileAccess ", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetProfileAccess", ex);
                resp.Add(new Viewmenus { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }

        public async Task<IEnumerable<ProfileAccess>> GetProfileAccessListAsync(int code)
        {
            var resp = new List<ProfileAccess>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ProfileCode", code);
                    parameters = parameters.Rename(_dbType);
                    resp = (await connection.QueryAsync<ProfileAccess>("SP_ProfileAccessRight ", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetProfileAccessListAsync", ex);
                resp.Add(new ProfileAccess
                {
                    RespStatus = 3,
                    RespMessage = ex.Message
                });
            }
            return resp.ToList();
        }

        public async Task<ProfileAccess> GetProfileAccessViewAsync(int code)
        {
            var resp = new ProfileAccess();
            try
            {
                using (var connection = GetDbConnection())
                {
                    string sql = "select * from vw_ProfileAccess where ProfileAccessCode=" + code + "";
                    connection.Open();
                    resp = (await connection.QueryAsync<ProfileAccess>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetProfileAccessViewAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> ChangeProfileStatusAsync(int profileCode, int status, int changedBy)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@ProfileCode", profileCode);
                    parameters.Add("@Stat", status);
                    parameters.Add("@ActionBy", changedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_ProfileChangeStatus", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ChangeProfileStatusAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion

        #region Users
        public async Task<IEnumerable<SysUserModel>> GetUsersAllAsync()
        {
            using (var connection = GetDbConnection())
            {
                connection.Open();

                return (await connection.QueryAsync<SysUserModel>(GetAllStatement("vw_Users"))).ToList();
            }
        }

        public async Task<IEnumerable<GenericModel>> UserLoginAsync(int userCode, int status)
        {
            var resp = new List<GenericModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserCode", userCode);
                    parameters.Add("@LoginStat", status);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_UserLogin", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.UserLoginAsync", ex);
                resp.Add(new GenericModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }

        public async Task<SysUserModel> GetUserAsync(int code)
        {
            var resp = new SysUserModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Id", code);

                    resp = (await connection.QueryAsync<SysUserModel>(FindStatement("vw_Users", "UserCode", dbType: _dbType), parameters)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetUserAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<User> GetUser(int code)
        {
            var resp = new User();
            try
            {
                using (var connection = GetDbConnection())
                {
                    string sql = "select * from vw_Users where UserCode=" + code + "";
                    connection.Open();
                    resp = (await connection.QueryAsync<User>(sql)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetUser", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<IEnumerable<SysUserModel>> GetUsersAsync(int groupCode, string query = "")
        {
            var resp = new List<SysUserModel>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Id", groupCode);

                    string sql = FindStatement("vw_Users", "ProfileCode", dbType: _dbType); //"Select * From vw_Users Where ProfileCode = @Id";
                    if (!string.IsNullOrEmpty(query))
                        sql += " and UserName Like '%" + query + "%'";

                    resp = (await connection.QueryAsync<SysUserModel>(sql, parameters)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetUsersAsync", ex);
                resp.Add(new SysUserModel { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }

        public async Task<GenericModel> CreateUserAsync(User user, string password)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Username", user.UserName);
                    parameters.Add("@ProfileCode", user.ProfileCode);
                    parameters.Add("@FullNames", user.FullNames);
                    parameters.Add("@Email", user.Email);
                    parameters.Add("@PhoneNo", user.PhoneNo);
                    parameters.Add("@Salt", user.Salt);
                    parameters.Add("@Pwd", user.Pwd);
                    parameters.Add("@CreatedBy", user.CreatedBy);
                    parameters.Add("@RawPwd", password);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_UserCreate", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.CreateUserAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> ModifyUserAsync(User user)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserCode", user.UserCode);
                    parameters.Add("@Username", user.UserName);
                    parameters.Add("@ProfileCode", user.ProfileCode);
                    parameters.Add("@FullNames", user.FullNames);
                    parameters.Add("@Email", user.Email);
                    parameters.Add("@PhoneNo", user.PhoneNo);
                    parameters.Add("@CreatedBy", user.CreatedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_UserModify", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ModifyUserAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> GetUserPasswordAsync(int userCode)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserCode", userCode);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_UserGetPassword", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetUserPasswordAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> ChangeUserPasswordAsync(int userCode, string password, string salt, string rawpwd)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserCode", userCode);
                    parameters.Add("@Pwd", password);
                    parameters.Add("@Salt", salt);
                    parameters.Add("@RawPwd", rawpwd);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("sp_UserChangePassword", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ChangeUserPasswordAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> ResetUserPasswordAsync(int userCode, string salt, string password, string newPass, int resetBy)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserCode", userCode);
                    parameters.Add("@Salt", salt);
                    parameters.Add("@Password", password);
                    parameters.Add("@NewPass", newPass);
                    parameters.Add("@ResetBy", resetBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("sp_UserResetPassword", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ResetUserPasswordAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> ChangeUserStatusAsync(int userCode, int status, int changedBy)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserCode", userCode);
                    parameters.Add("@Stat", status);
                    parameters.Add("@ActionBy", changedBy);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("sp_UserChangeStatus", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ChangeUserStatusAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        #endregion

        #region Audit Trail
        public async Task<IEnumerable<ViewAuditTrail>> GetAuditTrailsAsync(AuditFilterModel req)
        {
            var resp = new List<ViewAuditTrail>();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@MakerId", req.CreatedBy);
                    parameters.Add("@ModuleId", 1);
                    parameters.Add("@DateFrom", req.DateFrom);
                    parameters.Add("@DateTo", req.DateTo);
                    parameters.Add("@UserCode", req.UserCode);
                    parameters = parameters.Rename(_dbType);

                    return (await connection.QueryAsync<ViewAuditTrail>("Sp_AuditTrails", parameters, commandType: CommandType.StoredProcedure)).ToList();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetAuditTrailsAsync", ex);
                resp.Add(new ViewAuditTrail { RespStatus = 3, RespMessage = ex.Message });
            }
            return resp;
        }

        public async Task<BaseEntity> CreateAuditActionAsync(UserAudit data)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UsrCode", data.UserCode);
                    parameters.Add("@ActDescr", data.ActionDescr);
                    parameters.Add("@Modid", data.ModuleId);
                    parameters.Add("@ModFunc", data.MdlFunction);
                    parameters.Add("@ClntIP", data.ClntIP);
                    parameters.Add("@location", data.Location_);
                    parameters.Add("@Browser", data.Browser);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("sp_AuditAdd", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.CreateAuditActionAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        #endregion

        #region Third Party Log
        public async Task<BaseEntity> CreateTPRequestAsync(ThirdPartyRequest req)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@header", req.Header);
                    parameters.Add("@body", req.Body);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<BaseEntity>("sp_TPRequest", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.CreateTPRequestAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        #endregion

        #region Commom

        public async Task<GenericModel> APIAuthUsersAsync(string appCode, string appkey)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@AppCode", appCode);
                    parameters.Add("@AppKey", appkey);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_GetClientApps", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.APIAuthUsersAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> GenerateAppTokenAsync(int appCode, string token)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@AppCode", appCode);
                    parameters.Add("@Token", token);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_GenerateAppToken", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GenerateAppTokenAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> GetAppTokenAsync(int tokenCode, string serviceId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@TokenCode", tokenCode);
                    parameters.Add("@ServiceId", serviceId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_GetAppToken", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.GetAppTokenAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> VerifyAppAsync(string appId)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@AppId", appId);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_VerifyApp", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.VerifyAppAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<GenericModel> VerifyAsync(string userName)
        {
            var resp = new GenericModel();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@UserName", userName);
                    parameters = parameters.Rename(_dbType);

                    resp = (await connection.QueryAsync<GenericModel>("sp_UserValidity", parameters, commandType: CommandType.StoredProcedure)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.VerifyAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }

        public async Task<BaseEntity> ValidateOperSessionAsync(int operCode, string sessionId)
        {
            var resp = new BaseEntity();
            try
            {
                using (var connection = GetDbConnection())
                {
                    connection.Open();
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@OperCode", operCode);
                    parameters.Add("@SessionID", sessionId);
                    parameters.Add("@Stat", 0, DbType.Int32, ParameterDirection.Output);
                    parameters.Add("@Msg", "", DbType.String, ParameterDirection.Output);
                    parameters = parameters.Rename(_dbType);

                    var data = (await connection.QueryAsync("sp_ValidateSession", parameters, commandType: CommandType.StoredProcedure));
                    int stat = parameters.Get<int>("Stat");
                    string message = parameters.Get<string>("Msg");
                    resp.RespStatus = stat;
                    resp.RespMessage = message;
                }
            }
            catch (Exception ex)
            {
                Log.Error(logFile, "SecurityRepository.ValidateOperSessionAsync", ex);
                resp.RespStatus = 3;
                resp.RespMessage = ex.Message;
            }
            return resp;
        }
        public Task<BaseEntity> ChangeItemStatusAsync(int itemType, int itemCode, int status, int userCode)
        {
            throw new NotImplementedException();
        }
        #endregion
    
    }
}
