using RepositoryLayer.MasterRepo;
using RepositoryLayer.ReportRepo;
using SecurityReports.Helper;
using SecurityReports.Utilities;
using SharedLayer.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace PoliceFollowup.Controllers
{
    [CustomAuthenticationFilter]

    public class FinalReportsController : Controller
    {
        #region Repositories and Logs

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ConvictFileController));
        readonly FinalReportsRepo FRRepo = new FinalReportsRepo();
        readonly AuthorityRepo MasterAth = new AuthorityRepo();
        readonly ConvictFileRepo CFRepo = new ConvictFileRepo();
        readonly PunishmentTypeRepo MasterPT = new PunishmentTypeRepo();
        readonly FinalStatusRepo MasterFS = new FinalStatusRepo();

        #endregion

        #region Final Reports : View All reports
        [RoleAuthorize("1", "2", "3", "5")]

        public ActionResult FinalReportsList()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetListOfFinalReportsJson()
        {
            var FinalReports = await FRRepo.GetListOfFinalReportsAsync();
            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = FinalReports.FileNo
            var joinedList = (from fr in FinalReports
                              join cf in convict on fr.FileNo equals cf.ReportID
                              select new
                              {
                                  // From FinalReports
                                  ReportID = fr.ReportID,
                                  FileNo = fr.FileNo,
                                  CaseNo = fr.CaseNo,
                                  ImplementingAuthority = fr.ImplementingAuthority,
                                  PunishmentType = fr.PunishmentType,
                                  FinalStatus = fr.FinalStatus,
                                  Status = fr.Status,
                                  CreatedDate = fr.CreatedDate,
                                  CreatedBy = fr.CreatedBy,
                                  // From ConvictFile
                                  Name = cf.Name,
                                  UnifiedNo = cf.UnifiedNo
                              }).ToList();

            return Json(joinedList, JsonRequestBehavior.AllowGet);
        }
        #endregion


        #region Final Reports : Update Report
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpGet]

        public async Task<ActionResult> UpdateReport(int id)
        {
            ViewBag.AuthorityMaster = await MasterAth.GetListAuthorityAsync();
            ViewBag.MasterPunishmentType = await MasterPT.GetListPunishmentTypeAsync();
            ViewBag.MasterStatus = await MasterFS.GetListFinalStatusAsync();


            var FinalReports = await FRRepo.GetFinalReportsByIdAsync(id);
            if (FinalReports == null)
                return HttpNotFound();


            return View("UpdateReport", FinalReports);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateReport(FinalReportsDTO model)
        {
            ViewBag.AuthorityMaster = await MasterAth.GetListAuthorityAsync();

            model.EditDate = DateTime.Now;
            model.Status = "تم التعديل";
            model.ApprovedBy = " ";
            model.ApproveDate = DateTime.Now;
            model.ApproveNotes = " ";

            // Use the key from the model (ReportID) instead of a separate id param
            var existingReport = await FRRepo.GetFinalReportsByIdAsync(model.ReportID);
            if (existingReport == null)
            {
                TempData["ErrorMessage"] = "Report not found";
                return RedirectToAction("FinalReportsList", "FinalReports");
            }


            if (!ModelState.IsValid)
            {
                LogErrors();
                TempData["ErrorMessage"] = "Model validation failed";
                return View("UpdateReport", model);
            }

            await FRRepo.UpdateFinalReportsAsync(model);
            TempData["SuccessMessage"] = "تم تعديل التقرير بنجاح";
            return RedirectToAction("FinalReportsList", "FinalReports"); // adjust if you meant another page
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


        #region Final Reports : Details
        [RoleAuthorize("1", "2", "3", "5")]

        public async Task<ActionResult> FinalReportsDetails(int id)
        {
            try
            {
                var model = await FRRepo.GetFinalReportsByIdAsync(id);

                if (model == null)
                {
                    TempData["Error"] = "لم يتم العثور على التقرير";
                    return RedirectToAction("FinalReportsList");
                }

                // Get convict information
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

                // Set default values for approval section display
                if (model.ApproveDate == null)
                {
                    model.ApproveDate = DateTime.Now;
                }

                if (string.IsNullOrWhiteSpace(model.ApprovedBy))
                {
                    model.ApprovedBy = "مريم سالم الحمادي";
                }

              
                Log.Info($"Final Reports Details Loaded Successfully for ReportID: {id}");
                return View(model);
            }
            catch (Exception ex)
            {
                Log.Error($"Error loading Final Reports Details for ReportID: {id}", ex);
                TempData["Error"] = "حدث خطأ أثناء تحميل تفاصيل التقرير";
                return RedirectToAction("FinalReportsList");
            }
        }
        #endregion

        #region Final Reports : AproveSign
        [RoleAuthorize("1", "2", "3")]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SignAndApprove(int ReportID, string Signature, string Status, string ApproveNotes)
        {
            try
            {
                Log.Info($"=== SignAndApprove Started === ReportID: {ReportID}");

                // Get the existing report data
                var report = await FRRepo.GetFinalReportsByIdAsync(ReportID);
                if (report == null)
                {
                    Log.Info($"Report not found: {ReportID}");
                    TempData["Error"] = "لم يتم العثور على التقرير.";
                    return RedirectToAction("FinalReportsList");
                }

                Log.Info($"Report found - Current Signature: {report.Signature}, Current Status: {report.Status}");

                // Validate Status (REQUIRED)
                if (string.IsNullOrWhiteSpace(Status))
                {
                    Log.Info("Status is missing");
                    TempData["Error"] = "الرجاء اختيار الحالة.";
                    return RedirectToAction("FinalReportsDetails", new { id = ReportID });
                }

                // ========== Handle Signature (OPTIONAL) ==========
                if (!string.IsNullOrWhiteSpace(Signature) && Signature.StartsWith("data:image/png;base64,"))
                {
                    // Signature provided and valid - save it
                    Log.Info("Signature provided - processing...");

                    try
                    {
                        // Extract base64 data
                        string base64Data = Signature.Replace("data:image/png;base64,", "");
                        byte[] imageBytes = Convert.FromBase64String(base64Data);

                        // Generate filename and path
                        string fileName = $"Signature_{ReportID}_{DateTime.Now:yyyyMMddHHmmss}.png";
                        string folderPath = Server.MapPath("~/Content/Documents/Signatures/");
                        Log.Info($"Target folder: {folderPath}, Filename: {fileName}");

                        // Create directory if not exists
                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                            Log.Info("Signatures directory created");
                        }

                        // Save image file
                        string filePath = Path.Combine(folderPath, fileName);
                        System.IO.File.WriteAllBytes(filePath, imageBytes);
                        Log.Info($"Image file saved: {filePath}");

                        // Update signature property
                        report.Signature = $"~/Content/Documents/Signatures/{fileName}";
                        Log.Info($"Updated - New Signature: {report.Signature}");

                        // Store base64 in session for PDF
                        Session[$"Signature_Base64_{ReportID}"] = Signature;
                        Log.Info("Signature stored in session");
                    }
                    catch (Exception sigEx)
                    {
                        // Log signature error but continue - signature is optional
                        Log.Warn($"Signature save failed but continuing: {sigEx.Message}");
                        report.Signature = null;
                    }
                }
                else
                {
                    // No signature provided or invalid format - this is OK (optional)
                    Log.Info("No signature provided - continuing without signature");
                    report.Signature = null; // Keep existing signature or set to null
                }

                // ========== Prepare Complete Model for Single SP Call ==========
                var completeModel = new FinalReportsDTO
                {
                    ReportID = ReportID,
                    FileNo = report.FileNo,
                    Signature = report.Signature,           // ✅ التوقيع الجديد (أو null)
                    Status = Status,                        // ✅ الحالة من الـ dropdown
                    ApproveDate = DateTime.Now,             // ✅ تاريخ الاعتماد
                    ApprovedBy = Session["EmployeeName"].ToString(),       // ✅ المعتمد
                    ApproveNotes = ApproveNotes             // ✅ ملاحظات الاعتماد
                };

                #region Logs
                log4net.LogicalThreadContext.Properties["Controller"] = this.ControllerContext.RouteData.Values["controller"];
                log4net.LogicalThreadContext.Properties["Action"] = "SignAndApprove";
                log4net.LogicalThreadContext.Properties["UserName"] = Session["EmployeeName"].ToString();
                log4net.LogicalThreadContext.Properties["ReportID"] = ReportID;
                log4net.LogicalThreadContext.Properties["Status"] = Status;
                log4net.LogicalThreadContext.Properties["HasSignature"] = !string.IsNullOrWhiteSpace(report.Signature);
                #endregion

                // ========== Single SP Call ==========
                Log.Info($"Calling SignFinalReportsAsync with Status: {Status}, Signature: {(report.Signature != null ? "Yes" : "No")}");
                await FRRepo.SignFinalReportsAsync(completeModel);
                Log.Info("SignFinalReportsAsync completed successfully");

                TempData["Success"] = $"تم التوقيع وتحديث الحالة إلى '{Status}' بنجاح.";
                Log.Info($"=== SignAndApprove Completed Successfully === ReportID: {ReportID}, Status: {Status}");

                return RedirectToAction("FinalReportsList");
            }
            catch (Exception ex)
            {
                Log.Error($"=== SignAndApprove Exception === ReportID: {ReportID}", ex);
                Log.Error($"Exception Message: {ex.Message}");
                Log.Error($"Stack Trace: {ex.StackTrace}");

                log4net.LogicalThreadContext.Properties["Error"] = ex.Message;

                TempData["Error"] = $"حدث خطأ أثناء التوقيع والاعتماد: {ex.Message}";
                return RedirectToAction("FinalReportsDetails", new { id = ReportID });
            }
        }
        #endregion

      
      
    }
}