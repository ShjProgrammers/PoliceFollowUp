using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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

    public class CommunityServiceController : Controller
    {
        #region Repositories and Logs

        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ConvictFileController));
        readonly CommunityServiceRepo CSRepo = new CommunityServiceRepo();
        readonly BlameRepo MasterB = new BlameRepo();
        readonly VisitsRepo MasterV = new VisitsRepo();
        readonly SupervisorRepo MasterS = new SupervisorRepo();
        readonly OfficerRepo MasterO = new OfficerRepo();
        readonly PlacesRepo MasterP = new PlacesRepo();
        readonly ConvictFileRepo CFRepo = new ConvictFileRepo();

        #endregion

        #region Community Service : View All reports
        [RoleAuthorize( "1","2", "3", "5")]

        public ActionResult CommunityServiceList()
        {
            return View();
        }

        [HttpGet]
        public async Task<JsonResult> GetListOfCommunityServiceJson()
        {
            var CommunityService = await CSRepo.GetListOfCommunityServiceAsync();
            var convict = await CFRepo.GetListOfConvictFileAsync();

            // Join the two lists where convict.ReportID = CommunityService.FileNo
            var joinedList = (from cs in CommunityService
                              join cf in convict on cs.FileNo equals cf.ReportID
                              select new
                              {
                                  // From CommunityService
                                  ReportID = cs.ReportID,
                                  FileNo = cs.FileNo,
                                  Blame = cs.Blame,
                                  CaseNo = cs.CaseNo,
                                  StartDate = cs.StartDate,
                                  EndDate = cs.EndDate,
                                  CreatedDate = cs.CreatedDate,
                                  CreatedBy = cs.CreatedBy,

                                  // From ConvictFile
                                  Name = cf.Name,
                                  UnifiedNo = cf.UnifiedNo,
                              }).ToList();

            return Json(joinedList, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Community Service : Add new Report

        public ActionResult AddCommunityService()

        {

            var model = new CommunityServiceDTO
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
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCommunityService(CommunityServiceDTO CS)
        {
            try
            {
                CS.CreatedDate = DateTime.Now;
                CS.CreatedBy = string.IsNullOrWhiteSpace(CS.CreatedBy) ? "مريم سالم الحمادي" : CS.CreatedBy;
                CS.EditDate = DateTime.Now;
                CS.ApproveDate = DateTime.Now;

                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "يرجى التحقق من جميع الحقول قبل الإدراج!";
                    return View(CS); // same request -> ViewBag visible
                }

                await CSRepo.AddCommunityServiceAsync(CS);

                TempData["Success"] = "تم إضافة البيانات بنجاح!";
                ModelState.Clear();                 // so the form fields reset
                return View(new CommunityServiceDTO()); // stay on same page with success msg
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(CS);
            }
        }


        #endregion

        #region Community Service : Update Report
        [RoleAuthorize("1", "2", "3", "5")]

        [HttpGet]

        public async Task<ActionResult> UpdateReport(int id)
        {
            ViewBag.OfficerMaster = await MasterO.GetListOfficerAsync();
            ViewBag.PlacesMaster = await MasterP.GetListPlacesAsync();
            ViewBag.SupervisorMaster = await MasterS.GetListSupervisorAsync();
            ViewBag.VisitsMaster = await MasterV.GetListVisitsAsync();
            ViewBag.BlameMaster = await MasterB.GetListBlameAsync();

            var CommunityService = await CSRepo.GetCommunityServiceByIdAsync(id);
            if (CommunityService == null)
                return HttpNotFound();
         

            return View("UpdateReport", CommunityService);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateReport(CommunityServiceDTO model)
        {
            ViewBag.OfficerMaster = await MasterO.GetListOfficerAsync();
            ViewBag.PlacesMaster = await MasterP.GetListPlacesAsync();
            ViewBag.SupervisorMaster = await MasterS.GetListSupervisorAsync();
            ViewBag.VisitsMaster = await MasterV.GetListVisitsAsync();
            ViewBag.BlameMaster = await MasterB.GetListBlameAsync();

            model.EditedBy = Session["EmployeeName"].ToString();
            model.EditDate = DateTime.Now;
            model.Status = "تم التعديل";
            model.ApprovedBy = " ";
            model.ApproveDate = DateTime.Now;
            model.ApproveNotes = " ";

            // Use the key from the model (ReportID) instead of a separate id param
            var existingReport = await CSRepo.GetCommunityServiceByIdAsync(model.ReportID);
            if (existingReport == null)
            {
                TempData["ErrorMessage"] = "Report not found";
                return RedirectToAction("CommunityServiceList", "CommunityService");
            }


            if (!ModelState.IsValid)
            {
                LogErrors();
                TempData["ErrorMessage"] = "Model validation failed";
                return View("UpdateReport", model);
            }

            await CSRepo.UpdateCommunityServiceAsync(model);
            TempData["SuccessMessage"] = "تم تعديل التقرير بنجاح";
            return RedirectToAction("CommunityServiceList", "CommunityService"); // adjust if you meant another page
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


        #region Community Service : Details
        [RoleAuthorize("1", "2", "3", "5")]

        public async Task<ActionResult> CommunityServiceDetails(int id)
        {
            var model = await CSRepo.GetCommunityServiceByIdAsync(id);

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