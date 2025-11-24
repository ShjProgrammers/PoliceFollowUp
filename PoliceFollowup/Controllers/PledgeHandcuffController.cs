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

    public class PledgeHandcuffController : Controller
    {

        #region Repositories and Logs

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ConvictFileController));
        readonly PledgeHandcuffRepo PHRepo = new PledgeHandcuffRepo();
        readonly ConvictFileRepo CFRepo = new ConvictFileRepo();

        readonly DecisionRepo MasterD = new DecisionRepo();
        readonly DeviceNoRepo MasterDN = new DeviceNoRepo();

        #endregion

        #region Pledge Handcuff : View All reports
        [RoleAuthorize("1", "2", "3", "5")]

        public ActionResult PledgeHandcuffList()
        {
            return View();
        }


        [HttpGet]
        public async Task<JsonResult> GetListOfPledgeHandcuffJson()
        {
            var PledgeHandcuff = await PHRepo.GetListOfPledgeHandcuffAsync();
            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = ElectronicMonitoring.FileNo
            var joinedList = (from em in PledgeHandcuff
                              join cf in convict on em.FileNo equals cf.ReportID
                              select new
                              {
                                  // From ElectronicMonitoring
                                  ReportID = em.ReportID,
                                  FileNo = em.FileNo,
                                  CaseNo = em.CaseNo,
                                  JudgmentIssued = em.JudgmentIssued,
                                  DeviceNo = em.DeviceNo,
                                  Status = em.Status,
                                  CreatedDate = em.CreatedDate,
                                  CreatedBy = em.CreatedBy,
                                  // From ConvictFile
                                  Name = cf.Name,
                                  UnifiedNo = cf.UnifiedNo
                              }).ToList();

            return Json(joinedList, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Pledge Handcuff : Update Report
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpGet]

        public async Task<ActionResult> UpdateReport(int id)
        {
            ViewBag.DecisionMaster = await MasterD.GetListDecisionAsync();
            ViewBag.DeviceNoMaster = await MasterDN.GetListDeviceNoAsync();

            var PledgeHandcuff = await PHRepo.GetPledgeHandcuffByIdAsync(id);
            if (PledgeHandcuff == null)
                return HttpNotFound();


            return View("UpdateReport", PledgeHandcuff);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateReport(PledgeHandcuffDTO model)
        {
            ViewBag.DecisionMaster = await MasterD.GetListDecisionAsync();
            ViewBag.DeviceNoMaster = await MasterDN.GetListDeviceNoAsync();

            model.EditedBy = Session["EmployeeName"].ToString();
            model.EditDate = DateTime.Now;
            model.Status = "تم التعديل";
            model.ApprovedBy = " ";
            model.ApproveDate = DateTime.Now;
            model.ApproveNotes = " ";

            // Use the key from the model (ReportID) instead of a separate id param
            var existingReport = await PHRepo.GetPledgeHandcuffByIdAsync(model.ReportID);
            if (existingReport == null)
            {
                TempData["ErrorMessage"] = "Report not found";
                return RedirectToAction("PledgeHandcuffList", "PledgeHandcuff");
            }


            if (!ModelState.IsValid)
            {
                LogErrors();
                TempData["ErrorMessage"] = "Model validation failed";
                return View("UpdateReport", model);
            }

            await PHRepo.UpdatePledgeHandcuffAsync(model);
            TempData["SuccessMessage"] = "تم تعديل التقرير بنجاح";
            return RedirectToAction("PledgeHandcuffList", "PledgeHandcuff");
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

        #region Pledge Handcuff : Details
        [RoleAuthorize("1", "2", "3", "5")]

        public async Task<ActionResult> PledgeHandcuffDetails(int id)
        {
            try
            {
                var model = await PHRepo.GetPledgeHandcuffByIdAsync(id);
                if (model == null) return HttpNotFound();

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

                ViewBag.CreatedDate = DateTime.Now;
                ViewBag.CreatedBy = Session["EmployeeName"]?.ToString();
                Log.Info("Pledge Handcuff Details Loaded Successfully");
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex.Message;
                ViewBag.ControllerName = ControllerContext.RouteData.Values["controller"];
                ViewBag.ActionName = ControllerContext.RouteData.Values["action"];
                Log.Error($"An error occurred while viewing Pledge Handcuff details ID: {id}", ex);
                return RedirectToAction("Error", "Error");
            }
        }

        #endregion

        #region Pledge Handcuff: Sign File
        [RoleAuthorize("1", "2", "3")]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SignFile(int ReportID, string Signature)
        {
            try
            {
                // First, get the existing pledge data
                var pledge = await PHRepo.GetPledgeHandcuffByIdAsync(ReportID);

                if (pledge == null)
                {
                    TempData["Error"] = "لم يتم العثور على التقرير.";
                    return RedirectToAction("PledgeHandcuffList");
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
                    return RedirectToAction("PledgeHandcuffDetails", new { id = ReportID });
                }

                // Update the pledge in database
                await PHRepo.SignPledgeHandcuffAsync(pledge);

                TempData["Success"] = "تم التوقيع بنجاح.";
                return RedirectToAction("PledgeHandcuffDetails", new { id = ReportID });
            }
            catch (Exception ex)
            {
                ViewBag.Exception = ex.Message;
                Log.Error($"An error occurred while signing pledge ID: {ReportID}", ex);
                TempData["Error"] = "حدث خطأ أثناء حفظ التوقيع.";
                return RedirectToAction("PledgeHandcuffDetails", new { id = ReportID });
            }
        }
        #endregion

        
    }
}