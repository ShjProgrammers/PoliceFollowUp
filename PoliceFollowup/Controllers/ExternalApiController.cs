using RepositoryLayer.ReportRepo;
using SharedLayer.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace PoliceFollowup.Controllers
{
    // Read-only API for external partner entities. Not behind the session login filter.
    // Every call passes, in order: HTTPS only → IP allow-list → rate limit → API key (X-Api-Key header only),
    // and every call (accepted or refused) is written to dbo.ApiCallLog.
    public class ExternalApiController : Controller
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(ExternalApiController));

        readonly ConvictFileRepo CFRepo = new ConvictFileRepo();
        readonly AttachmentRepo AttRepo = new AttachmentRepo();
        readonly ApiCallLogRepo CallLog = new ApiCallLogRepo();

        // rate limiting: request timestamps per client IP (in memory, per server)
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Queue<DateTime>> CallsByIp =
            new System.Collections.Concurrent.ConcurrentDictionary<string, Queue<DateTime>>();
        private string _outcome = "ok";

        // مؤسسة الشارقة للقرآن الكريم والسنة النبوية — LIKE pattern tolerant of the spellings found in migrated data (قرآن / قران / قرأن)
        private const string QuranFoundationPattern = "%للقر_ن%";

        // Optional extra rule: only students with this الحكم (setting QuranFoundationVerdict). Empty = no الحكم filter.
        private static string QuranFoundationVerdict =>
            (ConfigurationManager.AppSettings["QuranFoundationVerdict"] ?? "").Trim();

        #region Security : HTTPS, IP allow-list, rate limit, API key, call log
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var ip = Request.UserHostAddress;

            // HTTPS only. Refused rather than redirected, so a client sending the key over plain HTTP notices.
            if (!Request.IsSecureConnection)
            {
                _outcome = "https required";
                filterContext.Result = ApiError(HttpStatusCode.Forbidden, "HTTPS is required.");
                return;
            }

            // IP allow-list (QuranFoundationAllowedIps, comma-separated). Empty = no IP restriction.
            var allowed = (ConfigurationManager.AppSettings["QuranFoundationAllowedIps"] ?? "")
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (allowed.Length > 0 && !allowed.Contains(ip))
            {
                _outcome = "ip not allowed";
                filterContext.Result = ApiError(HttpStatusCode.Forbidden, "Access denied.");
                return;
            }

            // rate limit (QuranFoundationRateLimitPerMinute, default 30)
            if (!int.TryParse(ConfigurationManager.AppSettings["QuranFoundationRateLimitPerMinute"], out var limit) || limit <= 0)
                limit = 30;
            var calls = CallsByIp.GetOrAdd(ip ?? "unknown", _ => new Queue<DateTime>());
            lock (calls)
            {
                var now = DateTime.UtcNow;
                while (calls.Count > 0 && (now - calls.Peek()).TotalSeconds >= 60) calls.Dequeue();
                if (calls.Count >= limit)
                {
                    _outcome = "rate limited";
                    Response.AddHeader("Retry-After", "60");
                    filterContext.Result = ApiError((HttpStatusCode)429, "Too many requests. Try again in a minute.");
                    return;
                }
                calls.Enqueue(now);
            }

            if (!IsAuthorized("QuranFoundationApiKey"))
            {
                _outcome = "invalid key";
                filterContext.Result = ApiError(HttpStatusCode.Unauthorized, "Invalid or missing API key.");
                return;
            }

            base.OnActionExecuting(filterContext);
        }

        protected override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            base.OnResultExecuted(filterContext);
            var ip = Request.UserHostAddress;
            var method = Request.HttpMethod;
            var path = Request.Url?.PathAndQuery;
            var status = Response.StatusCode;
            var outcome = status >= 400 && _outcome == "ok" ? "error" : _outcome;
            try
            {
                // Task.Run avoids blocking on the ASP.NET synchronization context
                Task.Run(() => CallLog.AddAsync("QuranFoundation", ip, method, path, status, outcome)).Wait();
            }
            catch (Exception ex)
            {
                Log.Error("Failed to write ApiCallLog", ex);
            }
        }
        #endregion

        #region Quran Foundation : Students
        // GET api/quran-foundation/students[?updatedSince=YYYY-MM-DD]
        [HttpGet]
        public async Task<ActionResult> QuranFoundationStudents(string updatedSince = null)
        {
            DateTime? since = null;
            if (!string.IsNullOrWhiteSpace(updatedSince))
            {
                if (!DateTime.TryParseExact(updatedSince, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
                    return ApiError(HttpStatusCode.BadRequest, "updatedSince must be in YYYY-MM-DD format.");
                since = parsed;
            }

            try
            {
                var files = await CFRepo.GetConvictFilesByAuthorityAsync(QuranFoundationPattern, since, QuranFoundationVerdict);
                var attachments = (await AttRepo.GetAttachmentsByAuthorityAsync(QuranFoundationPattern))
                    .GroupBy(a => a.FileNo)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var students = files.Select(f => MapStudent(f, attachments.TryGetValue(f.ReportID, out var list) ? list : null)).ToList();

                var result = Json(new
                {
                    count = students.Count,
                    generatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
                    students
                }, JsonRequestBehavior.AllowGet);
                result.MaxJsonLength = int.MaxValue;
                return result;
            }
            catch (Exception ex)
            {
                Log.Error("QuranFoundationStudents failed", ex);
                return ApiError(HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }
        #endregion

        #region Quran Foundation : One student
        // GET api/quran-foundation/students/{referenceId}
        [HttpGet]
        public async Task<ActionResult> QuranFoundationStudent(int referenceId)
        {
            try
            {
                var file = (await CFRepo.GetConvictFilesByAuthorityAsync(QuranFoundationPattern, null, QuranFoundationVerdict))
                    .FirstOrDefault(x => x.ReportID == referenceId);
                if (file == null)
                    return ApiError(HttpStatusCode.NotFound, "Student not found.");

                var attachments = (await AttRepo.GetAttachmentsByAuthorityAsync(QuranFoundationPattern))
                    .Where(a => a.FileNo == referenceId).ToList();

                var result = Json(MapStudent(file, attachments), JsonRequestBehavior.AllowGet);
                result.MaxJsonLength = int.MaxValue;
                return result;
            }
            catch (Exception ex)
            {
                Log.Error("QuranFoundationStudent failed", ex);
                return ApiError(HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }
        #endregion

        #region Quran Foundation : Attachment download
        // GET api/quran-foundation/attachments/{token}   token = cf-{fileNo} | att-{attachmentId}
        // Same key as the students endpoint; only files belonging to students assigned to the Foundation are served.
        [HttpGet]
        public async Task<ActionResult> QuranFoundationAttachment(string token)
        {
            try
            {
                string storedPath = null;
                int fileNo = 0;
                var parts = (token ?? "").Split('-');
                if (parts.Length == 2 && int.TryParse(parts[1], out var id))
                {
                    if (parts[0] == "cf")
                    {
                        var cf = await CFRepo.GetConvictFileByIdAsync(id);
                        fileNo = id; storedPath = cf?.Attachments;
                    }
                    else if (parts[0] == "att")
                    {
                        var att = await AttRepo.GetAttachmentByIdAsync(id);
                        fileNo = att?.FileNo ?? 0; storedPath = att?.Attachments;
                    }
                }
                if (string.IsNullOrWhiteSpace(storedPath))
                    return ApiError(HttpStatusCode.NotFound, "Attachment not found.");

                var allowed = await CFRepo.GetConvictFilesByAuthorityAsync(QuranFoundationPattern, null, QuranFoundationVerdict);
                if (!allowed.Any(x => x.ReportID == fileNo))
                    return ApiError(HttpStatusCode.NotFound, "Attachment not found.");

                var root = Server.MapPath("~/Content/Documents/");
                var full = System.IO.Path.GetFullPath(Server.MapPath(storedPath));
                if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(full))
                    return ApiError(HttpStatusCode.NotFound, "Attachment not found.");

                return File(full, MimeMapping.GetMimeMapping(full), System.IO.Path.GetFileName(full));
            }
            catch (Exception ex)
            {
                Log.Error("QuranFoundationAttachment failed", ex);
                return ApiError(HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }
        #endregion

        #region Helpers
        private object MapStudent(ConvictFileDTO f, List<AttachmentDTO> extraAttachments)
        {
            int? age = null;
            if (f.BirthDate.HasValue)
            {
                var today = DateTime.Today;
                var a = today.Year - f.BirthDate.Value.Year;
                if (f.BirthDate.Value.Date > today.AddYears(-a)) a--;
                age = a;
            }

            // attachment links point to the key-protected download endpoint, never to the raw file path
            var files = new List<object>();
            if (!string.IsNullOrWhiteSpace(f.Attachments))
                files.Add(new { name = "ملف المحكوم", url = AttachmentUrl("cf-" + f.ReportID) });
            if (extraAttachments != null)
                files.AddRange(extraAttachments.Select(a => new { name = a.AttachmentName, url = AttachmentUrl("att-" + a.AttachmentID) }));

            return new
            {
                referenceId = f.ReportID,
                studentArabicName = f.Name,
                studentEnglishName = f.NameEn,
                emiratesIdNumber = f.EmiratesID,
                dateOfBirth = f.BirthDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                gender = MapGender(f.Gender),
                nationality = f.Nationality,
                mobileNumber = ToInternational(f.Phone),
                isMinor = age.HasValue ? (bool?)(age.Value < 18) : null,
                guardianName = f.GuardianName,
                guardianMobileNumber = ToInternational(f.GuardianPhone),
                emailAddress = f.Email,
                requestedProgram = f.Judgment,
                currentMemorizationLevel = string.IsNullOrWhiteSpace(f.Notes) ? null : f.Notes.Trim(),   // entered in الملاحظات on the convict file
                attachments = files
            };
        }

        private static string MapGender(string gender)
        {
            if (string.IsNullOrWhiteSpace(gender)) return null;
            var g = gender.Trim();
            if (g == "ذكر") return "Male";
            if (g == "أنثى" || g == "انثى") return "Female";
            return g;
        }

        // UAE numbers → +971XXXXXXXXX ; anything else is returned as entered
        private static string ToInternational(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return null;
            var d = new string(phone.Where(char.IsDigit).ToArray());
            if (d.StartsWith("00971")) d = d.Substring(5);
            else if (d.StartsWith("971")) d = d.Substring(3);
            else if (d.StartsWith("0")) d = d.Substring(1);
            else return phone.Trim();
            return d.Length == 9 ? "+971" + d : phone.Trim();
        }

        private string AttachmentUrl(string token)
        {
            return new Uri(Request.Url, Url.Content("~/api/quran-foundation/attachments/" + token)).ToString();
        }

        private string AbsoluteUrl(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;
            if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return new Uri(Request.Url, Url.Content(path)).ToString();
        }

        private bool IsAuthorized(string configKey)
        {
            var expected = ConfigurationManager.AppSettings[configKey];
            var provided = Request.Headers["X-Api-Key"];
            if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrEmpty(provided))
                return false;

            // constant-time comparison of hashes
            using (var sha = SHA256.Create())
            {
                var a = sha.ComputeHash(Encoding.UTF8.GetBytes(expected));
                var b = sha.ComputeHash(Encoding.UTF8.GetBytes(provided));
                int diff = 0;
                for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
                return diff == 0;
            }
        }

        private ActionResult ApiError(HttpStatusCode status, string message)
        {
            Response.StatusCode = (int)status;
            Response.TrySkipIisCustomErrors = true;
            return Json(new { error = message }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}
