using RepositoryLayer.MasterRepo;
using RepositoryLayer.ReportRepo;
using SecurityReports.Helper;
using SecurityReports.Utilities;
using SharedLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace PoliceFollowup.Controllers
{
    [CustomAuthenticationFilter]

    public class ElectronicMonitoringController : Controller
    {
        #region Repositories and Logs

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ConvictFileController));
        readonly ElectronicMonitoringRepo EMRepo = new ElectronicMonitoringRepo();
        readonly JudgmentSourceRepo MasterJS = new JudgmentSourceRepo();
        readonly JudgmentTypeRepo MasterJT = new JudgmentTypeRepo();
        readonly MonitoringAreaRepo MasterM = new MonitoringAreaRepo();
        readonly BlameRepo MasterB = new BlameRepo();
        readonly ConvictFileRepo CFRepo = new ConvictFileRepo();

        #endregion

        #region Electronic Monitoring : View All reports
        [RoleAuthorize("1", "2", "3", "5")]

        public ActionResult ElectronicMonitoringList()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetListOfElectronicMonitoringJson()
        {
            var ElectronicMonitoring = await EMRepo.GetListOfElectronicMonitoringAsync();
            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = ElectronicMonitoring.FileNo
            var joinedList = (from em in ElectronicMonitoring
                              join cf in convict on em.FileNo equals cf.ReportID
                              select new
                              {
                                  // From ElectronicMonitoring
                                  ReportID = em.ReportID,
                                  FileNo = em.FileNo,
                                  Blame = em.Blame,
                                  CaseNo = em.CaseNo,
                                  JudgmentType = em.JudgmentType,
                                  StartMonitoringDate = em.StartMonitoringDate,
                                  EndMonitoringDate = em.EndMonitoringDate,
                                  CreatedDate = em.CreatedDate,
                                  CreatedBy = em.CreatedBy,
                                  // From ConvictFile
                                  Name = cf.Name,
                                  UnifiedNo = cf.UnifiedNo
                              }).ToList();

            return Json(joinedList, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Electronic Monitoring : Add new Report

        public ActionResult AddElectronicMonitoring()

        {

            var model = new ElectronicMonitoringDTO
            {
                CreatedDate = DateTime.Now,
                CreatedBy = "مريم سالم الحمادي",
                Status = "جديد",

                EditNote = " ",
                EditedBy = " "


            };
            return View(model);
        }
        [HttpPost]
        public async Task<ActionResult> AddElectronicMonitoring(ElectronicMonitoringDTO EM)
        {

            try
            {
                EM.CreatedDate = DateTime.Now;
                EM.CreatedBy = string.IsNullOrWhiteSpace(EM.CreatedBy) ? "مريم سالم الحمادي" : EM.CreatedBy;
                EM.EditDate = DateTime.Now;
                EM.EditedBy = string.IsNullOrWhiteSpace(EM.EditedBy) ? " " : EM.EditedBy;
                EM.EditNote = string.IsNullOrWhiteSpace(EM.EditNote) ? " " : EM.EditNote;
                EM.ApproveDate = DateTime.Now;
                EM.ApprovedBy = string.IsNullOrWhiteSpace(EM.ApprovedBy) ? " " : EM.ApprovedBy;
                EM.ApproveNotes = string.IsNullOrWhiteSpace(EM.ApproveNotes) ? " " : EM.ApproveNotes;

                #region Logs

                log4net.LogicalThreadContext.Properties["Controller"] = this.ControllerContext.RouteData.Values["controller"];
                log4net.LogicalThreadContext.Properties["Action"] = this.ControllerContext.RouteData.Values["action"];
                log4net.LogicalThreadContext.Properties["UserName"] = "HAJER EISA";

                #endregion

                if (ModelState.IsValid)
                {

                    await EMRepo.AddElectronicMonitoringAsync(EM);

                    ViewBag.Success = "تم إضافة البيانات بنجاح!";
                    Log.Info("success");

                    return RedirectToAction("ElectronicMonitoringList", "CommunityService"); ;
                }
                else
                {

                    foreach (var state in ModelState)
                    {
                        foreach (var error in state.Value.Errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Field: {state.Key}, Error: {error.ErrorMessage}");
                        }
                    }

                    TempData["CommunityServiceErrorMessage"] = "يرجى التحقق من جميع الحقول قبل الإدراج!";
                    return View(EM);
                }
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while adding Convict File.", ex);
                ViewBag.error = ex.Message;
                return RedirectToAction("Error", "NotFound");
            }
        }


        #endregion

        #region Electronic Monitoring : Update Report
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpGet]

        public async Task<ActionResult> UpdateReport(int id)
        {
            ViewBag.JudgmentSourceMaster = await MasterJS.GetListJudgmentSourceAsync();
            ViewBag.JudgmentTypeMaster = await MasterJT.GetListJudgmentTypeAsync();
            ViewBag.MonitoringAreaMaster = await MasterM.GetListMonitoringAreaAsync();
            ViewBag.BlameMaster = await MasterB.GetListBlameAsync();

            var ElectronicMonitoring = await EMRepo.GetElectronicMonitoringByIdAsync(id);
            if (ElectronicMonitoring == null)
                return HttpNotFound();


            return View("UpdateReport", ElectronicMonitoring);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateReport(ElectronicMonitoringDTO model)
        {
            ViewBag.JudgmentSourceMaster = await MasterJS.GetListJudgmentSourceAsync();
            ViewBag.JudgmentTypeMaster = await MasterJT.GetListJudgmentTypeAsync();
            ViewBag.MonitoringAreaMaster = await MasterM.GetListMonitoringAreaAsync();
            ViewBag.BlameMaster = await MasterB.GetListBlameAsync();

            model.EditDate = DateTime.Now;
            model.Status = "تم التعديل";
            model.ApprovedBy = " ";
            model.ApproveDate = DateTime.Now;
            model.ApproveNotes = " ";

            // Use the key from the model (ReportID) instead of a separate id param
            var existingReport = await EMRepo.GetElectronicMonitoringByIdAsync(model.ReportID);
            if (existingReport == null)
            {
                TempData["ErrorMessage"] = "Report not found";
                return RedirectToAction("ElectronicMonitoringList", "ElectronicMonitoring");
            }


            if (!ModelState.IsValid)
            {
                LogErrors();
                TempData["ErrorMessage"] = "Model validation failed";
                return View("UpdateReport", model);
            }

            await EMRepo.UpdateElectronicMonitoringAsync(model);
            TempData["SuccessMessage"] = "تم تعديل التقرير بنجاح";
            return RedirectToAction("ElectronicMonitoringList", "ElectronicMonitoring"); // adjust if you meant another page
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


        #region Electronic Monitoring : Details
        [RoleAuthorize("1", "2", "3", "5")]

        public async Task<ActionResult> ElectronicMonitoringDetails(int id)
        {
            var model = await EMRepo.GetElectronicMonitoringByIdAsync(id);

            var convict = await CFRepo.GetConvictFileByIdAsync(model.FileNo);
            ViewBag.Data = new ConvictFileDTO
            {
                ReportID = model.FileNo,
                UnifiedNo = convict?.UnifiedNo,
                Name = convict?.Name
            };

            return View(model);
        }

        #endregion

        #region Electronic Monitoring : View oneWeek
        [RoleAuthorize("1", "2", "3", "5")]

        public ActionResult OneWeekList()
        {
            return View();
        }


        [HttpGet]
        public async Task<JsonResult> GetListOfOneWeekJson()
        {
            var ElectronicMonitoring = await EMRepo.GetListOfElectronicMonitoringAsync();
            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = ElectronicMonitoring.FileNo
            var joinedList = (from em in ElectronicMonitoring
                              join cf in convict on em.FileNo equals cf.ReportID
                              select new
                              {
                                  // From ElectronicMonitoring
                                  ReportID = em.ReportID,
                                  FileNo = em.FileNo,
                                  Blame = em.Blame,
                                  CaseNo = em.CaseNo,
                                  JudgmentType = em.JudgmentType,
                                  StartMonitoringDate = em.StartMonitoringDate,
                                  EndMonitoringDate = em.EndMonitoringDate,
                                  CreatedDate = em.CreatedDate,
                                  CreatedBy = em.CreatedBy,
                                  // From ConvictFile
                                  Name = cf.Name,
                                  UnifiedNo = cf.UnifiedNo
                              }).ToList();

            return Json(joinedList, JsonRequestBehavior.AllowGet);
        }

        #endregion
      
    }
}