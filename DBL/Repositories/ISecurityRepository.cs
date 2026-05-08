using OrionGate.DBL.Entities;
using OrionGate.DBL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OrionGate.DBL.Repositories
{
    public interface ISecurityRepository
    {

        #region Profile
        Task<GenericModel> CreateProfileAsync(Profile group);
        Task<GenericModel> ModifyProfileAsync(Profile group);
        Task<GenericModel> ProfileCreateAccess(ProfileAccess paccess);
        Task<Profile> GetProfileAsync(int code);
        Task<IEnumerable<Profile>> GetProfileListAsync(string query);
        Task<IEnumerable<Viewmenus>> GetProfileAccess(int code);
        Task<IEnumerable<ProfileAccess>> GetProfileAccessListAsync(int code);
        Task<ProfileAccess> GetProfileAccessViewAsync(int code);
        Task<GenericModel> ChangeProfileStatusAsync(int profileCode, int status, int changedBy);
        #endregion

        #region Users   
        Task<IEnumerable<SysUserModel>> GetUsersAllAsync();
        Task<IEnumerable<GenericModel>> UserLoginAsync(int userCode, int status);
        Task<SysUserModel> GetUserAsync(int code);
        Task<User> GetUser(int code);
        Task<IEnumerable<SysUserModel>> GetUsersAsync(int groupCode, string query = "");
        Task<GenericModel> CreateUserAsync(User user, string password);
        Task<GenericModel> ModifyUserAsync(User user);
        Task<GenericModel> GetUserPasswordAsync(int userCode);
        Task<BaseEntity> ChangeUserPasswordAsync(int userCode, string password, string salt, string rawpwd);
        Task<BaseEntity> ResetUserPasswordAsync(int userCode, string salt, string password, string newPass, int resetBy);
        Task<BaseEntity> ChangeUserStatusAsync(int userCode, int status, int changedBy);

        #endregion

        #region Audit Trail
        Task<IEnumerable<ViewAuditTrail>> GetAuditTrailsAsync(AuditFilterModel req);
        Task<BaseEntity> CreateAuditActionAsync(UserAudit data);
        #endregion



        #region Commom
        Task<GenericModel> APIAuthUsersAsync(string appCode, string appkey);
        Task<GenericModel> GenerateAppTokenAsync(int appCode, string token);
        Task<GenericModel> GetAppTokenAsync(int tokenCode, string serviceId);
        Task<GenericModel> VerifyAppAsync(string appId);
        Task<GenericModel> VerifyAsync(string userName);
        Task<BaseEntity> ValidateOperSessionAsync(int operCode, string sessionId);
        #endregion
        #region Third Party Log
        Task<BaseEntity> CreateTPRequestAsync(ThirdPartyRequest req);
        #endregion
    }
}
