using RepositoryLayer.ReportRepo;
using SecurityReports.Helper;
using SecurityReports.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace PoliceFollowup.Controllers
{
    [CustomAuthenticationFilter]
    public class DashboardController : Controller
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(DashboardController));
        readonly DashboardRepo DashRepo = new DashboardRepo();

        #region Dashboard : page
        [RoleAuthorize("1", "2", "3", "5")]
        public ActionResult Index()
        {
            return View();
        }
        #endregion

        #region Dashboard : data (JSON)
        [HttpGet]
        [RoleAuthorize("1", "2", "3", "5")]
        public async Task<JsonResult> GetStatsJson()
        {
            try
            {
                var rows = await DashRepo.GetStatsAsync();

                Func<string, int> kpi = key => rows.FirstOrDefault(r => r.Metric == "kpi" && r.Label == key)?.Value ?? 0;

                // categories: largest first; anything past `top` folds into «أخرى»
                Func<string, int, object> cats = (metric, top) =>
                {
                    var list = rows.Where(r => r.Metric == metric).OrderByDescending(r => r.Value).ToList();
                    var shown = list.Take(top).Select(r => new { label = r.Label, value = r.Value }).ToList();
                    var rest = list.Skip(top).Sum(r => r.Value);
                    if (rest > 0) shown.Add(new { label = "أخرى", value = rest });
                    return shown;
                };

                // years: continuous range, missing years shown as 0
                Func<string, object> years = metric =>
                {
                    var list = rows.Where(r => r.Metric == metric && r.SortKey > 0).ToList();
                    if (!list.Any()) return new object[0];
                    int min = list.Min(r => r.SortKey), max = Math.Max(list.Max(r => r.SortKey), DateTime.Today.Year);
                    return Enumerable.Range(min, max - min + 1)
                        .Select(y => new { label = y.ToString(), value = list.FirstOrDefault(r => r.SortKey == y)?.Value ?? 0 })
                        .ToList();
                };

                // fixed-order groups (e.g. age bands): ordered by SortKey, never folded
                Func<string, object> ordered = metric => rows.Where(r => r.Metric == metric)
                    .OrderBy(r => r.SortKey).Select(r => new { label = r.Label, value = r.Value }).ToList();

                return Json(new
                {
                    ok = true,
                    generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                    kpis = new
                    {
                        convictFiles = kpi("convictFiles"),
                        emTotal = kpi("emTotal"),
                        csTotal = kpi("csTotal"),
                        emActive = kpi("emActive"),
                        csActive = kpi("csActive"),
                        emEndingWeek = kpi("emEndingWeek"),
                        rcPending = kpi("rcPending"),
                        frPending = kpi("frPending"),
                        frApproved = kpi("frApproved"),
                        rcTotal = kpi("rcTotal"),
                        frTotal = kpi("frTotal"),
                        avgAge = kpi("avgAge"),
                        minors = kpi("minors"),
                        emAvgDays = kpi("emAvgDays"),
                        csAvgDays = kpi("csAvgDays")
                    },
                    ageGroup = ordered("ageGroup"),
                    residence = cats("residence", 7),
                    emArea = cats("emArea", 5),
                    blame = cats("blame", 9),
                    marital = cats("marital", 5),
                    profession = cats("profession", 6),
                    frFinalStatus = cats("frFinalStatus", 5),
                    csPlaces = cats("csPlaces", 7),
                    emJudgmentType = cats("emJudgmentType", 6),
                    emSource = cats("emSource", 8),
                    rcType = cats("rcType", 4),
                    gender = cats("gender", 3),
                    nationality = cats("nationality", 7),
                    emByYear = years("emByYear"),
                    csByYear = years("csByYear")
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Dashboard GetStatsJson failed", ex);
                return Json(new { ok = false, error = "تعذر تحميل الإحصائيات" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Productivity : page
        [RoleAuthorize("1", "2")]
        public ActionResult Productivity()
        {
            return View();
        }
        #endregion

        #region Productivity : data (JSON)
        [HttpGet]
        [RoleAuthorize("1", "2")]
        public async Task<JsonResult> GetProductivityJson(string from, string to)
        {
            try
            {
                DateTime? fromDate = ParseDate(from), toDate = ParseDate(to);
                if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
                    return Json(new { ok = false, error = "تاريخ البداية بعد تاريخ النهاية" }, JsonRequestBehavior.AllowGet);

                var rows = await DashRepo.GetProductivityAsync(fromDate, toDate);
                return Json(new
                {
                    ok = true,
                    generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                    rows = rows.Select(r => new
                    {
                        user = r.UserName,
                        activity = r.Activity,
                        month = r.Month,
                        count = r.Count,
                        last = r.LastDate.HasValue ? r.LastDate.Value.ToString("yyyy-MM-dd HH:mm") : null
                    })
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Dashboard GetProductivityJson failed", ex);
                return Json(new { ok = false, error = "تعذر تحميل بيانات الإنتاجية" }, JsonRequestBehavior.AllowGet);
            }
        }

        private static DateTime? ParseDate(string value)
        {
            DateTime d;
            return DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ? d : (DateTime?)null;
        }
        #endregion
    }
}
