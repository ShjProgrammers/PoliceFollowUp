using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SecurityReports.Utilities
{
    public class RoleAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly string[] allowedRoles;

        public RoleAuthorizeAttribute(params string[] roles)
        {
            this.allowedRoles = roles;
        }

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            string userRole = httpContext.Session["RoleId"]?.ToString(); // Retrieve user's role from session
            return allowedRoles.Contains(userRole); // Check if the user's role is in the allowed roles
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            // Redirect to access denied or home page
            filterContext.Result = new RedirectToRouteResult(new System.Web.Routing.RouteValueDictionary
        {
            { "controller", "Home" },
            { "action", "AccessDenied" }
        });
        }
    }
}