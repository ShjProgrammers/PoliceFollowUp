using SharedLayer.UserModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PoliceFollowup.Controllers
{
    public class UserController : Controller
    {
        private const int SYSTEM_ID = 5;

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User model)
        {
            using (var context = new UserContext())
            {
                string userIpAddress = Request.UserHostAddress; // Capture IP Address

                var user = context.Users
                                  .Where(u => u.UserName == model.UserName && u.PasswordHash == model.PasswordHash)
                                  .FirstOrDefault();

                bool loginSuccess = false; // Default login result
                int? userId = null;

                if (user != null)
                {
                    var userPermission = (from up in context.UsersPermissions
                                          join r in context.Roles on up.RoleId equals r.RoleId
                                          where up.UserId == user.UserId && up.SystemId == SYSTEM_ID
                                          select new
                                          {
                                              up.SystemId,
                                              Role = r.RoleId,
                                              Name = r.RoleName
                                          }).FirstOrDefault();

                    if (userPermission != null)
                    {
                        // Login successful
                        loginSuccess = true;
                        userId = user.UserId;

                        // Set session variables
                        Session["UserName"] = user.UserName;
                        Session["EmployeeName"] = user.EmployeeName;
                        Session["UserId"] = user.UserId;
                        Session["RoleId"] = userPermission.Role;
                        Session["RoleName"] = userPermission.Name;
                        Session["Department"] = user.Department;
                        Session["Section"] = user.Section;
                        Session["Branch"] = user.Branch;
                        Session["SystemId"] = SYSTEM_ID;

                        userIpAddress = GetClientIpAddress(Request);

                        context.LoginLogs.Add(new LoginLog
                        {
                            UserId = user.UserId,
                            SystemId = SYSTEM_ID,
                            LoginTime = DateTime.Now,
                            IpAddress = userIpAddress,
                            Success = true
                        });


                        // Log successful login
                        context.LoginLogs.Add(new LoginLog
                        {
                            UserId = user.UserId,
                            SystemId = SYSTEM_ID,
                            LoginTime = DateTime.Now,
                            IpAddress = userIpAddress,
                            Success = true
                        });
                        context.SaveChanges();

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        // User exists but no permission for system
                        userId = user.UserId;
                        ViewBag.error = "لا تملك صلاحية الدخول إلى هذا النظام. يرجى تقدم طلب صلاحية";
                        ModelState.Clear();
                    }
                }
                else
                {
                    ViewBag.error = "اسم المستخدم أو رمز المرور غير صحيح الرجاء المحاولة مرة أخرى";
                    ModelState.Clear();
                }

                // Log failed login attempt
                context.LoginLogs.Add(new LoginLog
                {
                    UserId = userId, // Can be null if user not found
                    SystemId = SYSTEM_ID,
                    LoginTime = DateTime.Now,
                    IpAddress = userIpAddress,
                    Success = false
                });
                context.SaveChanges();

                return View(model);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            Session.Clear();
            return RedirectToAction("Login", "User");
        }

        private string GetClientIpAddress(HttpRequestBase request)
        {
            string ipAddress = request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipAddress))
            {
                // Handle multiple forwarded IPs (take the first one)
                string[] addresses = ipAddress.Split(',');
                if (addresses.Length != 0)
                {
                    return addresses[0];
                }
            }

            // Fall back to remote IP address
            return request.ServerVariables["REMOTE_ADDR"];
        }
    }
}
