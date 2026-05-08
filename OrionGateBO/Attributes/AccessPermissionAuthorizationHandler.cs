using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using OrionGate.DBL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OrionGateBO.Attributes
{
    public class AccessPermissionAuthorizationHandler : AttributeAuthorizationHandler<AccessPermissionAuthorizationRequirement, AccessPermissionAttribute>
    {
        protected async override Task HandleRequirementAsync(AuthorizationHandlerContext context, AccessPermissionAuthorizationRequirement requirement, IEnumerable<AccessPermissionAttribute> attributes)
        {
            foreach (var permissionAttribute in attributes)
            {
                if (!await AuthorizeAsync(context.User, permissionAttribute.MenuCode, permissionAttribute.Level))
                {
                    return;
                }
            }

            context.Succeed(requirement);
        }

        private async Task<bool> AuthorizeAsync(ClaimsPrincipal user, int menuCode, PermissionLevel level)
        {
            return await Task.Run(() =>
            {
                try
                {
                    //Implement your custom user permission logic here
                    var userData = user.Identities.First(u => u.IsAuthenticated && u.HasClaim(c => c.Type == "userData")).FindFirst("userData").Value;
                    if (string.IsNullOrEmpty(userData))
                        return false;

                    var userObject = JsonConvert.DeserializeObject<UserModel>(userData);
                    if (userObject != null)
                    {
                        var role = userObject.GroupRole;
                        if (role == 2)
                            return true;

                        var rights = userObject.Extra1;
                        if (string.IsNullOrEmpty(rights))
                            return false;

                        var userRights = JsonConvert.DeserializeObject<List<UserRight>>(rights);

                        var right = userRights.Where(x => x.FACode == menuCode).FirstOrDefault();
                        if (right != null)
                        {
                            switch (level)
                            {
                                case PermissionLevel.Create:
                                    return right.GrantCreate == 1;
                                case PermissionLevel.Modify:
                                    return right.GrantModify == 1;
                                case PermissionLevel.Remove:
                                    return right.GrantRemove == 1;
                                case PermissionLevel.Special:
                                    return right.GrantSpecial == 1;
                                case PermissionLevel.View:
                                    return true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    //Log.Error("AccessPermission", ex);
                }
                return false;
            });
        }
    }
}
