using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace PoliceFollowup
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "QuranFoundationAttachment",
                url: "api/quran-foundation/attachments/{token}",
                defaults: new { controller = "ExternalApi", action = "QuranFoundationAttachment" }
            );

            routes.MapRoute(
                name: "QuranFoundationStudent",
                url: "api/quran-foundation/students/{referenceId}",
                defaults: new { controller = "ExternalApi", action = "QuranFoundationStudent" },
                constraints: new { referenceId = @"\d+" }
            );

            routes.MapRoute(
                name: "QuranFoundationApi",
                url: "api/quran-foundation/students",
                defaults: new { controller = "ExternalApi", action = "QuranFoundationStudents" }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "User", action = "Login", id = UrlParameter.Optional }
            );
        }
    }
}
