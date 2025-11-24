using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using RepositoryLayer.MasterRepo;
using RepositoryLayer.ReportRepo;
using SecurityReports.Helper;
using SecurityReports.Utilities;
using SharedLayer.Models;


namespace PoliceFollowup.Controllers
{
    [CustomAuthenticationFilter]

    public class CommunityServicePledgeController : Controller
    {
        #region Repositories and Logs

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(CommunityServicePledgeController));
        readonly CommunityServicePledgeRepo CPRepo = new CommunityServicePledgeRepo();
        readonly ConvictFileRepo CFRepo = new ConvictFileRepo();
        readonly AccusationTypeRepo MasterAT = new AccusationTypeRepo();

        private readonly string controllerName;
        private readonly string username;
        #endregion
        public CommunityServicePledgeController()
        {
            controllerName = nameof(CommunityServicePledgeController);
            TempData["Controller"] = controllerName;
            string user = username;
            username = user;
        }


        #region Community Pledge : View All reports
        [RoleAuthorize("1", "2", "3", "5")]

        public ActionResult CommunityPledgeList()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetListOfCommunityPledgeJson()
        {
            var CommunityPledge = await CPRepo.GetListOfCommunityServicePledgeAsync();
            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = CommunityService.FileNo
            var joinedList = (from cs in CommunityPledge
                              join cf in convict on cs.FileNo equals cf.ReportID
                              select new
                              {
                                  // From CommunityService
                                  ReportID = cs.ReportID,
                                  FileNo = cs.FileNo,
                                  AccusationType = cs.AccusationType,
                                  Status = cs.Status,
                                  StartDate = cs.StartDate?.ToString("dd/MM/yyyy"),
                                  EndDate = cs.EndDate?.ToString("dd/MM/yyyy"),
                                  CreatedDate = cs.CreatedDate.ToString("dd/MM/yyyy"),
                                  CreatedBy = cs.CreatedBy,
                                  // From ConvictFile
                                  Name = cf.Name,
                                  UnifiedNo = cf.UnifiedNo,
                              }).ToList();

            return Json(joinedList, JsonRequestBehavior.AllowGet); // Changed from CommunityPledge to joinedList
        }
        #endregion

        #region Community Pledge : Update Report
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpGet]

        public async Task<ActionResult> UpdateReport(int id)
        {
            ViewBag.AccusationTypeMaster = await MasterAT.GetListAccusationTypeAsync();

            var CommunityPledge = await CPRepo.GetCommunityServicePledgeByIdAsync(id);
            if (CommunityPledge == null)
                return HttpNotFound();


            return View("UpdateReport", CommunityPledge);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateReport(CommunityServicePledgeDTO model)
        {
            ViewBag.AccusationTypeMaster = await MasterAT.GetListAccusationTypeAsync();

            model.EditedBy = Session["EmployeeName"].ToString();
            model.EditDate = DateTime.Now;
            model.Status = "تم التعديل";
            model.ApprovedBy = " ";
            model.ApproveDate = DateTime.Now;
            model.ApproveNotes = " ";

            // Use the key from the model (ReportID) instead of a separate id param
            var existingReport = await CPRepo.GetCommunityServicePledgeByIdAsync(model.ReportID);
            if (existingReport == null)
            {
                TempData["ErrorMessage"] = "Report not found";
                return RedirectToAction("CommunityPledgeList", "CommunityServicePledge");
            }


            if (!ModelState.IsValid)
            {
                LogErrors();
                TempData["ErrorMessage"] = "Model validation failed";
                return View("UpdateReport", model);
            }

            await CPRepo.UpdateCommunityServicePledgeAsync(model);
            TempData["SuccessMessage"] = "تم تعديل التقرير بنجاح";
            return RedirectToAction("CommunityPledgeList", "CommunityServicePledge"); // adjust if you meant another page
        }




        private void LogErrors()
        {
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            foreach (var error in errors)
            {
                Log.Error(error.ErrorMessage);
            }
        }

        #endregion

        #region Community Pledge : Details
        [RoleAuthorize("1", "2", "3", "5")]

        public async Task<ActionResult> CommunityPledgeDetails(int id)
        {
            try
            {
                var model = await CPRepo.GetCommunityServicePledgeByIdAsync(id);
                if (model == null) return HttpNotFound();

                var convict = await CFRepo.GetConvictFileByIdAsync(model.FileNo);
                ViewBag.Data = new ConvictFileDTO
                {
                    ReportID = model.FileNo,
                    UnifiedNo = convict?.UnifiedNo,
                    Name = convict?.Name
                };

                // Check if base64 signature exists in session
                string base64Key = $"Signature_Base64_{id}";
                if (Session[base64Key] != null)
                {
                    ViewBag.SignatureBase64 = Session[base64Key].ToString();
                }
                else if (!string.IsNullOrWhiteSpace(model.Signature))
                {
                    // Convert existing signature file to base64 for PDF
                    try
                    {
                        string signaturePath = Server.MapPath(model.Signature);
                        if (System.IO.File.Exists(signaturePath))
                        {
                            byte[] imageBytes = System.IO.File.ReadAllBytes(signaturePath);
                            string base64String = Convert.ToBase64String(imageBytes);
                            ViewBag.SignatureBase64 = $"data:image/png;base64,{base64String}";
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Error converting signature to base64 for ReportID: {id}", ex);
                    }
                }

                ViewBag.CreatedDate = DateTime.Now;
                ViewBag.CreatedBy = Session["EmployeeName"]?.ToString();
                Log.Info("Community Pledge Details Loaded Successfully");
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex.Message;
                ViewBag.ControllerName = ControllerContext.RouteData.Values["controller"];
                ViewBag.ActionName = ControllerContext.RouteData.Values["action"];
                Log.Error($"An error occurred while viewing Community Pledge details ID: {id}", ex);
                return RedirectToAction("Error", "Error");
            }
        }

        #endregion

        #region Community Pledge: Sign File
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SignFile(int ReportID, string Signature)
        {
            try
            {
                // First, get the existing pledge data
                var pledge = await CPRepo.GetCommunityServicePledgeByIdAsync(ReportID);

                if (pledge == null)
                {
                    TempData["Error"] = "لم يتم العثور على التقرير.";
                    return RedirectToAction("CommunityPledgeList");
                }

                // Save the drawn canvas signature as image file
                if (!string.IsNullOrWhiteSpace(Signature) &&
                    Signature.StartsWith("data:image/png;base64,"))
                {
                    string base64Data = Signature.Replace("data:image/png;base64,", "");
                    byte[] imageBytes = Convert.FromBase64String(base64Data);
                    string fileName = $"Signature_{ReportID}_{DateTime.Now:yyyyMMddHHmmss}.png";
                    string folderPath = Server.MapPath("~/Content/Documents/Signatures/");

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string filePath = Path.Combine(folderPath, fileName);
                    System.IO.File.WriteAllBytes(filePath, imageBytes);

                    // Update the signature path
                    pledge.Signature = $"~/Content/Documents/Signatures/{fileName}";

                    // Update the status to "تم التوقيع على التعهد"
                    pledge.Status = "تم التوقيع على التعهد";

                    // Store base64 data in session for PDF export
                    Session[$"Signature_Base64_{ReportID}"] = Signature;
                }
                else
                {
                    TempData["Error"] = "التوقيع غير صالح.";
                    return RedirectToAction("CommunityPledgeDetails", new { id = ReportID });
                }

                // Update the pledge in database
                await CPRepo.SignCommunityPledgeAsync(pledge);

                TempData["Success"] = "تم التوقيع بنجاح.";
                return RedirectToAction("CommunityPledgeDetails", new { id = ReportID });
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex.Message;
                Log.Error($"An error occurred while signing pledge ID: {ReportID}", ex);
                TempData["Error"] = "حدث خطأ أثناء حفظ التوقيع.";
                return RedirectToAction("CommunityPledgeDetails", new { id = ReportID });
            }
        }
        #endregion
      
    }
}