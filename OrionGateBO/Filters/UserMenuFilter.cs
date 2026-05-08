using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace OrionGateBO
{
    public class AuthorizeByMenuAttribute : TypeFilterAttribute
    {
        public AuthorizeByMenuAttribute(int menuCode)
        : base(typeof(AuthorizeActionFilter))
        {
            Arguments = new object[] { menuCode };
        }
    }

    public class AuthorizeActionFilter : IAuthorizationFilter
    {
        private readonly int _menuCode;

        public AuthorizeActionFilter(int menuCode)
        {
            _menuCode = menuCode;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            bool allowAccess = false;

            var userData = Util.GetCurrentUserData(context.HttpContext.User.Identities);

            //---- Get menus
            //
            //int[] menuCodes = new int[] { 10, 21, 11 };
            var menuCodes = userData.ProfileAccessData;
            if (menuCodes.Exists(x => x.MenuCode == _menuCode))
                allowAccess = true;

            if (!allowAccess)
            {
                context.Result = new ForbidResult();
            }
        }


    }
}
