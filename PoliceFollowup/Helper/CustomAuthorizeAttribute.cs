using SharedLayer.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace SecurityReports.Helper
{
    public class CustomAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string[] allowedroles;

        public CustomAuthorizeAttribute(params string[] roles)
        {
            this.allowedroles = roles;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            bool authorize = false;
            var UserName = Convert.ToString(httpContext.Session["UserName"]);
            var systemIdObj = httpContext.Session["SystemId"];
            int systemId = systemIdObj != null ? Convert.ToInt32(systemIdObj) : 0;

            if (!string.IsNullOrEmpty(UserName) && systemId > 0)
            {
                using (var context = new UserContext())
                {
                    var userPermission = (from up in context.UsersPermissions
                                          join u in context.Users on up.UserId equals u.UserId
                                          join r in context.Roles on up.RoleId equals r.RoleId
                                          where u.UserName == UserName && up.SystemId == systemId
                                          select r.RoleName).FirstOrDefault();

                    if (!string.IsNullOrEmpty(userPermission) && allowedroles.Contains(userPermission))
                    {
                        authorize = true;
                    }
                }
            }

            return authorize;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(
               new RouteValueDictionary
               {
                { "controller", "Home" },
                { "action", "AccessDenied" }
               });
        }
    }

}