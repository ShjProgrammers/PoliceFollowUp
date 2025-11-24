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

    public class VisitController : Controller
    {


        #region Repositories and Logs

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ConvictFileController));
        readonly VisitRepo VRepo = new VisitRepo();
        readonly AuthorityRepo MasterAth = new AuthorityRepo();
        readonly ConvictFileRepo CFRepo = new ConvictFileRepo();

        #endregion

        #region Visit : View All reports
        [RoleAuthorize("1", "2", "3", "5")]

        public ActionResult VisitList()
        {
            return View();
        }


        [HttpGet]
        public async Task<JsonResult> GetListOfVisitJson()
        {
            var Visit = await VRepo.GetListOfVisitAsync();
            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = ElectronicMonitoring.FileNo
            var joinedList = (from em in Visit
                              join cf in convict on em.FileNo equals cf.ReportID
                              select new
                              {
                                  // From ElectronicMonitoring
                                  ReportID = em.ReportID,
                                  FileNo = em.FileNo,
                                  VisitDate = em.VisitDate,
                                  VisitPlace = em.VisitPlace,
                                  ImplementingAuthority = em.ImplementingAuthority,
                                  CreatedDate = em.CreatedDate,
                                  CreatedBy = em.CreatedBy,
                                  // From ConvictFile
                                  Name = cf.Name,
                                  UnifiedNo = cf.UnifiedNo
                              }).ToList();

            return Json(joinedList, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Visit : Update Report
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpGet]

        public async Task<ActionResult> UpdateReport(int id)
        {
            ViewBag.AuthorityMaster = await MasterAth.GetListAuthorityAsync();

            var Visit = await VRepo.GetVisitByIdAsync(id);
            if (Visit == null)
                return HttpNotFound();


            return View("UpdateReport", Visit);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateReport(VisitDTO model)
        {
            ViewBag.AuthorityMaster = await MasterAth.GetListAuthorityAsync();

            model.EditedBy = Session["EmployeeName"].ToString();
            model.EditDate = DateTime.Now;
            model.Status = "تم التعديل";
            model.ApprovedBy = " ";
            model.ApproveDate = DateTime.Now;
            model.ApproveNotes = " ";

            // Use the key from the model (ReportID) instead of a separate id param
            var existingReport = await VRepo.GetVisitByIdAsync(model.ReportID);
            if (existingReport == null)
            {
                TempData["ErrorMessage"] = "Report not found";
                return RedirectToAction("VisitList", "Visit");
            }


            if (!ModelState.IsValid)
            {
                LogErrors();
                TempData["ErrorMessage"] = "Model validation failed";
                return View("UpdateReport", model);
            }

            await VRepo.UpdateVisitAsync(model);
            TempData["SuccessMessage"] = "تم تعديل التقرير بنجاح";
            return RedirectToAction("VisitList", "Visit");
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

        #region Visit : Details
        [RoleAuthorize("1", "2", "3", "5")]

        public async Task<ActionResult> VisitDetails(int id)
        {
            var model = await VRepo.GetVisitByIdAsync(id);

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
      
    }
}