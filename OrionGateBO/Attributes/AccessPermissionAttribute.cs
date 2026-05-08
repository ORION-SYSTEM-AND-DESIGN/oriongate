//REF: https://stackoverflow.com/questions/31464359/how-do-you-create-a-custom-authorizeattribute-in-asp-net-core

using Microsoft.AspNetCore.Authorization;
using System;

namespace OrionGateBO.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class AccessPermissionAttribute : AuthorizeAttribute
    {
        public int MenuCode { get; }
        public PermissionLevel Level { get; }

        public AccessPermissionAttribute(int menuCode, PermissionLevel level = PermissionLevel.View) : base("AccessPerm")
        {
            MenuCode = menuCode;
            Level = level;
        }
    }

    public enum PermissionLevel
    {
        View = 0,
        Create = 1,
        Modify = 2,
        Remove = 3,
        Special = 4
    }
}
