using Newtonsoft.Json;
using OrionGate.DBL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OrionGate.DBL.Models
{
    public class UserModel
    {
        public int UserCode { get; set; }
        public string ClientCode { get; set; }
        public string ClientName { get; set; }
        public string FullNames { get; set; }
        public int UserGroup { get; set; }
        public int GroupRole { get; set; }
        public string Title { get; set; }
        public string SessionID { get; set; }
        public string LoginTime { get; set; }

        public bool ChangePass { get; set; }
        public bool SetSecurityQstn { get; set; }
        public int RespStatus { get; set; }
        public string RespMessage { get; set; }
        public string Extra1 { get; set; }
        public string Extra2 { get; set; }
        public string Extra3 { get; set; }

        public List<Viewmenus> ProfileAccessData { get; set; }
    }
    
    public class UserList
    {
        public int UserCode { get; set; }
        public string GroupName { get; set; }
        public string UserName { get; set; }
        public string FullNames { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime LastLogin { get; set; }
        public string Email { get; set; }
        public string StatusName { get; set; }
        public int UserStat { get; set; }
    }

    public class UserLoginModel
    {
        [Required]
        [Display(Name = "Username", Prompt = "Username")]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password", Prompt = "Password")]
        public string Password { get; set; }
    }

    public class ForgotPassModel
    {
        [Required]
        [Display(Name = "Username", Prompt = "Username")]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "E-Mail", Prompt = "E-Mail")]
        public string EMail { get; set; }
    }

    public class ChangeUserPassModel
    {
        [Required]
        public int UserCode { get; set; }

        [Required]
        [Display(Name = "Old Password", Prompt = "Old Password")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Required]
        [Display(Name = "New Password", Prompt = "New Password")]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8)]
        public string NewPassword { get; set; }

        [Required]
        [Display(Name = "Re-type Password", Prompt = "Re-type Password")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do no match!")]
        public string ConfirmPassword { get; set; }
        public string RawPwd { get; set; }
    }

    public class ModifyUserPassModel
    {
        [Required]
        public int UserCode { get; set; }
        [Required]
        public int ProfileCode { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "New Password", Prompt = "New Password")]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8)]
        public string NewPassword { get; set; }

        [Required]
        [Display(Name = "Re-type Password", Prompt = "Re-type Password")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do no match!")]
        public string ConfirmPassword { get; set; }
        public string RawPwd { get; set; }
        public int CreatedBy { get; set; }
    }

    public class ChangeUserDataModel
    {
        public bool ChangeData { get; set; }
        public bool ChangeSA { get; set; }
        public bool ChangePass { get; set; }
        public string ChangeMessage { get; set; }

        [Required]
        public int UserCode { get; set; }

        [Display(Name = "Old Password", Prompt = "Old Password")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; }

        [Display(Name = "New Password", Prompt = "New Password")]
        [DataType(DataType.Password)]
        [StringLength(20)]
        public string NewPassword { get; set; }

        [Display(Name = "Re-type Password", Prompt = "Re-type Password")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Passwords do no match!")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "Security Question")]
        public int SecurityQstn { get; set; }

        [Display(Name = "Answer")]
        public string QstnAnswer { get; set; }

        public dynamic DataList1 { get; set; }
    }

    public class PasswordPolicyModel : BaseEntity
    {
        public string PolicyText { get; set; }
    }
    
    public class ResetPassModel
    {
        [Required]
        [Display(Name = "Username", Prompt = "Username")]
        public string Username { get; set; }
    }
   
    public class ViewUserList : BaseEntity
    {
        public int Id { get; set; }
        public int UserCode { get; set; }
        public int GroupCode { get; set; }
        public string GroupName { get; set; }
        public string UserName { get; set; }
        public string FullNames { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public int UserStat { get; set; }
        public string StatName { get; set; }
        public DateTime LastLogin { get; set; }
        public DateTime CreateDate { get; set; }
        public int AuthStat { get; set; }
        public string StatusName { get; set; }
        public string AuthStatus { get; set; }
        public int Attempts { get; set; }
        public DateTime PwdChangeDate { get; set; }
        public int stage { get; set; }
        public string Accept { get; set; }
        public string Reject { get; set; }
    }
   
    public class ViewUserGroupsModel
    {
        public List<Profile> Txns { get; set; }
    }

    public class UserGroupRightView : GenericModel
    {
        public int Id { get; set; }
        public int RightId { get; set; }
        public int MenuCode { get; set; }
        public string MenuName { get; set; }
        public int GroupCode { get; set; }
        public string GroupName { get; set; }
        public int ParentId { get; set; }
        public string ParentName { get; set; }
        public bool StatusId { get; set; }
        public int MenuLevel { get; set; }
    }

    public class ViewAdminRights : BaseEntity
    {
        public int Id { get; set; }
        public int MenuCode { get; set; }
        public string MenuName { get; set; }
        public int GroupCode { get; set; }
        public int StatusId { get; set; }
        public DateTime CreateDate { get; set; }
        public int CreatedBy { get; set; }
        public int AuthStat { get; set; }
        public string StatName { get; set; }
        public string AuthStatus { get; set; }
        public string RoleName { get; set; }
        public int stage { get; set; }
        public string Accept { get; set; }
        public string Reject { get; set; }
    }

    public class Viewmenus : BaseEntity
    {
        public int MenuId { get; set; }
        public int MenuCode { get; set; }
        public string MenuName { get; set; }
        public string Controller { get; set; }
        public string ActionName { get; set; }
        public string IconName { get; set; }
        public string OrderBy { get; set; }
        public int GroupCode { get; set; }
        public int MenuLevel { get; set; }
        public int ParentId { get; set; }
        public bool StatusId { get; set; }
    }
   
    public class UserRight : BaseEntity
    {
        [JsonProperty("fc")]
        public int FACode { get; set; }

        [JsonProperty("grp")]
        public int GroupCode { get; set; }

        [JsonProperty("gc")]
        public int GrantCreate { get; set; }

        [JsonProperty("gm")]
        public int GrantModify { get; set; }

        [JsonProperty("gr")]
        public int GrantRemove { get; set; }

        [JsonProperty("gs")]
        public int GrantSpecial { get; set; }
    }
    
    public class UserSession : BaseEntity
    {
        public int Id { get; set; }
        public int UserCode { get; set; }
        public string SessionId { get; set; }
        public DateTime SessionDate { get; set; }
        public DateTime SessionTimeIn { get; set; }
        public DateTime SessionTimeOut { get; set; }
    }

}
