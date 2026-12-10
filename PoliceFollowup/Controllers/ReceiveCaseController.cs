using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using RepositoryLayer.MasterRepo;
using RepositoryLayer.ReportRepo;
using SecurityReports.Helper;
using SecurityReports.Utilities;
using SharedLayer.Models;

namespace PoliceFollowup.Controllers
{
    [CustomAuthenticationFilter]

    public class ReceiveCaseController : Controller
    {
        #region Repositories and Logs

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ConvictFileController));
        readonly ReceiveCaseRepo RCRepo = new ReceiveCaseRepo();
        readonly DecisionRepo MasterD = new DecisionRepo();
        readonly AuthorityRepo MasterAth = new AuthorityRepo();
        readonly JudgmentSourceRepo MasterJS = new JudgmentSourceRepo();
        readonly VerdictRepo MasterVd = new VerdictRepo();
                readonly ConvictFileRepo CFRepo = new ConvictFileRepo();

        #endregion


        #region ReceiveCase : View All reports
        [RoleAuthorize("1", "2", "3", "5")]

        public ActionResult ReceiveCaseList()
        {
            return View();
        }


        [HttpGet]
        public async Task<JsonResult> GetListOfReceiveCaseJson()
        {
            var ReceiveCase = await RCRepo.GetListOfReceiveCaseAsync();

            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = ElectronicMonitoring.FileNo
            var joinedList = (from em in ReceiveCase
                              join cf in convict on em.FileNo equals cf.ReportID
                              select new
                              {
                                  // From ElectronicMonitoring
                                  ReportID = em.ReportID,
                                  FileNo = em.FileNo,
                                  StatusType = em.StatusType,
                                  Decision = em.Decision,
                                  JudgmentSource = em.JudgmentSource,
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

        #region ReceiveCase : Update Report
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpGet]

        public async Task<ActionResult> UpdateReport(int id)
        {
            ViewBag.DecisionMaster = await MasterD.GetListDecisionAsync();
            ViewBag.AuthorityMaster = await MasterAth.GetListAuthorityAsync();
            ViewBag.JudgmentSourceMaster = await MasterJS.GetListJudgmentSourceAsync();
            ViewBag.VerdictMaster = await MasterVd.GetListVerdictAsync();

            var ReceiveCase = await RCRepo.GetReceiveCaseByIdAsync(id);
            if (ReceiveCase == null)
                return HttpNotFound();


            return View("UpdateReport", ReceiveCase);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateReport(ReceiveCaseDTO model)
        {
            ViewBag.DecisionMaster = await MasterD.GetListDecisionAsync();
            ViewBag.AuthorityMaster = await MasterAth.GetListAuthorityAsync();
            ViewBag.JudgmentSourceMaster = await MasterJS.GetListJudgmentSourceAsync();
            ViewBag.VerdictMaster = await MasterVd.GetListVerdictAsync();

            model.EditedBy = Session["EmployeeName"].ToString();
            model.EditDate = DateTime.Now;
            model.Status = "تم التعديل";
            model.ApprovedBy = " ";
            model.ApproveDate = DateTime.Now;
            model.ApproveNotes = " ";

            // Use the key from the model (ReportID) instead of a separate id param
            var existingReport = await RCRepo.GetReceiveCaseByIdAsync(model.ReportID);
            if (existingReport == null)
            {
                TempData["ErrorMessage"] = "Report not found";
                return RedirectToAction("ReceiveCaseList", "ReceiveCase");
            }


            if (!ModelState.IsValid)
            {
                LogErrors();
                TempData["ErrorMessage"] = "Model validation failed";
                return View("UpdateReport", model);
            }

            await RCRepo.UpdateReceiveCaseAsync(model);
            TempData["SuccessMessage"] = "تم تعديل التقرير بنجاح";
            return RedirectToAction("ReceiveCaseList", "ReceiveCase"); // adjust if you meant another page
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


        #region ReceiveCase : Details
        [RoleAuthorize("1", "2", "3", "5")]

        public async Task<ActionResult> ReceiveCaseDetails(int id)
        {
            var model = await RCRepo.GetReceiveCaseByIdAsync(id);
            if (model == null)
            {
                TempData["Error"] = "لم يتم العثور على التقرير";
                return RedirectToAction("ReceiveCaseList");
            }

            var convict = await CFRepo.GetConvictFileByIdAsync(model.FileNo);
            ViewBag.Data = new ConvictFileDTO
            {
                ReportID = model.FileNo,
                UnifiedNo = convict?.UnifiedNo,
                Name = convict?.Name
            };
            // تعبئة افتراضية للعرض الأولي في صفحة التفاصيل
            if (model.ApproveDate == null) model.ApproveDate = DateTime.Now;
            if (string.IsNullOrWhiteSpace(model.ApprovedBy)) model.ApprovedBy = Session["EmployeeName"].ToString();

            return View(model);
        }

        #endregion

        #region ReceiveCase : Aprove
        [RoleAuthorize("1", "2", "3")]

        // ReceiveCaseController.cs

        public async Task<ActionResult> Approve(int id)
        {
            try
            {
                // Properly await the async method
                var existingCase = await RCRepo.GetReceiveCaseByIdAsync(id);

                if (existingCase == null)
                {
                    TempData["Error"] = "لم يتم العثور على التقرير";
                    return RedirectToAction("ReceiveCaseList");
                }

                // Create the approval model with the ReportID
                var approveModel = new ReceiveCaseDTO
                {
                    ReportID = id, // IMPORTANT: Set the ReportID
                    FileNo = existingCase.FileNo,
                    ApproveDate = DateTime.Now,
                    ApprovedBy = Session["EmployeeName"].ToString(),

                };

                return View(approveModel);
            }
            catch (Exception ex)
            {
                log4net.LogicalThreadContext.Properties["Controller"] = "ReceiveCase";
                log4net.LogicalThreadContext.Properties["Action"] = "Approve";
                log4net.LogicalThreadContext.Properties["Error"] = ex.Message;

                TempData["Error"] = "حدث خطأ في تحميل البيانات";
                return RedirectToAction("ReceiveCaseList");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Approve(ReceiveCaseDTO rc)
        {
            try
            {
                // Validate ReportID
                if (rc.ReportID <= 0)
                {
                    TempData["Error"] = "رقم التقرير غير صحيح";
                    return RedirectToAction("ReceiveCaseList");
                }

                // Set default values if not provided
                rc.ApprovedBy = string.IsNullOrWhiteSpace(rc.ApprovedBy) ? Session["EmployeeName"].ToString() : rc.ApprovedBy;
                rc.ApproveDate = rc.ApproveDate ?? DateTime.Now;

                #region Logs
                log4net.LogicalThreadContext.Properties["Controller"] = this.ControllerContext.RouteData.Values["controller"];
                log4net.LogicalThreadContext.Properties["Action"] = this.ControllerContext.RouteData.Values["action"];
                log4net.LogicalThreadContext.Properties["UserName"] = "HAJER EISA";
                log4net.LogicalThreadContext.Properties["ReportID"] = rc.ReportID;
                #endregion

                await RCRepo.ApproveReceiveCaseAsync(rc);

                TempData["Success"] = "تم اعتماد التقرير بنجاح";
                return RedirectToAction("ReceiveCaseDetails", new { id = rc.ReportID });
            }
            catch (Exception ex)
            {
                log4net.LogicalThreadContext.Properties["Error"] = ex.Message;

                ModelState.AddModelError("", "حدث خطأ أثناء اعتماد التقرير: " + ex.Message);
                TempData["Error"] = "حدث خطأ ما أثناء اعتماد التقرير";

                // Return the view with the model to show errors
                return View(rc);
            }
        }

        #endregion


    }
}