-- Dashboard (لوحة الإحصائيات): every figure as rows of (Metric, Label, Value, SortKey). Safe to run more than once.
USE [PoliceFollowup];
GO

IF OBJECT_ID('dbo.SP_Dashboard_Stats', 'P') IS NULL
    EXEC('CREATE PROCEDURE [dbo].[SP_Dashboard_Stats] AS RETURN 0');
GO

ALTER PROCEDURE [dbo].[SP_Dashboard_Stats]
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @today DATE = CAST(GETDATE() AS DATE);

    DECLARE @r TABLE (Metric NVARCHAR(50), Label NVARCHAR(400), Value INT, SortKey INT);

    -- ===== KPIs =====
    INSERT @r SELECT 'kpi', 'convictFiles', COUNT(*), 0 FROM ConvictFile;
    INSERT @r SELECT 'kpi', 'emActive', COUNT(*), 0 FROM ElectronicMonitoring
        WHERE CAST(StartMonitoringDate AS DATE) <= @today AND CAST(EndMonitoringDate AS DATE) >= @today;
    INSERT @r SELECT 'kpi', 'emEndingWeek', COUNT(*), 0 FROM ElectronicMonitoring
        WHERE CAST(EndMonitoringDate AS DATE) BETWEEN @today AND DATEADD(DAY, 7, @today);
    INSERT @r SELECT 'kpi', 'csActive', COUNT(*), 0 FROM CommunityService
        WHERE CAST(StartDate AS DATE) <= @today AND CAST(EndDate AS DATE) >= @today;
    INSERT @r SELECT 'kpi', 'rcPending', COUNT(*), 0 FROM ReceiveCase
        WHERE ISNULL(Status, N'') IN (N'', N'جديد', N'تم التعديل', N'قيد المراجعة');
    INSERT @r SELECT 'kpi', 'frPending', COUNT(*), 0 FROM FinalReports
        WHERE ISNULL(Status, N'') IN (N'', N'جديد', N'تم التعديل', N'قيد المراجعة');
    INSERT @r SELECT 'kpi', 'frApproved', COUNT(*), 0 FROM FinalReports WHERE Status = N'معتمد';
    INSERT @r SELECT 'kpi', 'rcTotal', COUNT(*), 0 FROM ReceiveCase WHERE ISNULL(Status, N'') <> N'ملغي';
    INSERT @r SELECT 'kpi', 'frTotal', COUNT(*), 0 FROM FinalReports WHERE ISNULL(Status, N'') <> N'ملغي';
    INSERT @r SELECT 'kpi', 'emTotal', COUNT(*), 0 FROM ElectronicMonitoring;
    INSERT @r SELECT 'kpi', 'csTotal', COUNT(*), 0 FROM CommunityService;

    -- ===== community service by implementing place (Quran Foundation spellings merged) =====
    INSERT @r
    SELECT 'csPlaces', Label, COUNT(*), 0 FROM (
        SELECT CASE
                 WHEN CommunityServicePlaces LIKE N'%للقر_ن%' THEN N'مؤسسة الشارقة للقرآن الكريم والسنة النبوية'
                 WHEN LTRIM(RTRIM(ISNULL(CommunityServicePlaces, N''))) IN (N'', N'غير محدد') OR CommunityServicePlaces LIKE N'%لم يتم تحديد%' THEN N'غير محدد'
                 WHEN CommunityServicePlaces LIKE N'%بلدية%' THEN N'البلديات'
                 WHEN CommunityServicePlaces LIKE N'%الشؤون الاسلامية%' OR CommunityServicePlaces LIKE N'%الشؤون الإسلامية%' THEN N'دائرة الشؤون الإسلامية والأوقاف'
                 WHEN CommunityServicePlaces LIKE N'%دنوك%' THEN N'أدنوك'
                 WHEN CommunityServicePlaces LIKE N'%الخدمات الاجتماعية%' THEN N'دائرة الخدمات الاجتماعية'
                 WHEN CommunityServicePlaces LIKE N'%المسنين%' THEN N'دار رعاية المسنين'
                 ELSE LTRIM(RTRIM(CommunityServicePlaces)) END AS Label
        FROM CommunityService) x
    GROUP BY Label;

    -- ===== electronic monitoring by judgment type =====
    INSERT @r
    SELECT 'emJudgmentType', Label, COUNT(*), 0 FROM (
        SELECT CASE WHEN JudgmentType LIKE N'%بقوة القانون%' THEN N'بقوة القانون'
                    WHEN LTRIM(RTRIM(ISNULL(JudgmentType, N''))) = N'' THEN N'غير محدد'
                    ELSE LTRIM(RTRIM(JudgmentType)) END AS Label
        FROM ElectronicMonitoring) x
    GROUP BY Label;

    -- ===== electronic monitoring by judgment source =====
    INSERT @r
    SELECT 'emSource', Label, COUNT(*), 0 FROM (
        SELECT CASE WHEN LTRIM(RTRIM(ISNULL(JudgmentSource, N''))) = N'' THEN N'غير محدد'
                    WHEN JudgmentSource LIKE N'%النائب العام%' THEN N'النائب العام'
                    WHEN JudgmentSource LIKE N'%الذيد%' THEN N'نيابة الذيد'
                    WHEN JudgmentSource LIKE N'%كلباء%' THEN N'نيابة كلباء'
                    WHEN JudgmentSource LIKE N'%سامي%' OR JudgmentSource LIKE N'%سامية%' THEN N'أوامر وعفو سامٍ'
                    ELSE LTRIM(RTRIM(JudgmentSource)) END AS Label
        FROM ElectronicMonitoring) x
    GROUP BY Label;

    -- ===== per year (start date) =====
    INSERT @r
    SELECT 'emByYear', CAST(YEAR(StartMonitoringDate) AS NVARCHAR(4)), COUNT(*), YEAR(StartMonitoringDate)
    FROM ElectronicMonitoring WHERE StartMonitoringDate IS NOT NULL GROUP BY YEAR(StartMonitoringDate);

    INSERT @r
    SELECT 'csByYear', CAST(y AS NVARCHAR(4)), COUNT(*), y FROM (
        SELECT YEAR(COALESCE(StartDate, JudgmentDate, EndDate)) y FROM CommunityService) x
    WHERE y IS NOT NULL GROUP BY y;

    -- ===== intake forms by case type =====
    INSERT @r
    SELECT 'rcType', ISNULL(NULLIF(LTRIM(RTRIM(StatusType)), N''), N'غير محدد'), COUNT(*), 0
    FROM ReceiveCase WHERE ISNULL(Status, N'') <> N'ملغي'
    GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(StatusType)), N''), N'غير محدد');

    -- ===== convicts by gender / nationality =====
    INSERT @r
    SELECT 'gender', CASE WHEN Gender IN (N'أنثى', N'انثى') THEN N'أنثى' WHEN Gender = N'ذكر' THEN N'ذكر' ELSE N'غير محدد' END, COUNT(*), 0
    FROM ConvictFile
    GROUP BY CASE WHEN Gender IN (N'أنثى', N'انثى') THEN N'أنثى' WHEN Gender = N'ذكر' THEN N'ذكر' ELSE N'غير محدد' END;

    INSERT @r
    SELECT 'nationality', ISNULL(NULLIF(LTRIM(RTRIM(Nationality)), N''), N'غير محدد'), COUNT(*), 0
    FROM ConvictFile GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(Nationality)), N''), N'غير محدد');

    -- ===== convicts by age group (age today, from date of birth); SortKey keeps the groups in order =====
    INSERT @r
    SELECT 'ageGroup', Label, COUNT(*), MIN(Ord) FROM (
        SELECT CASE WHEN a IS NULL OR a < 0 OR a > 110 THEN N'غير محدد'
                    WHEN a < 18 THEN N'أقل من 18'
                    WHEN a <= 25 THEN N'18 إلى 25'
                    WHEN a <= 35 THEN N'26 إلى 35'
                    WHEN a <= 45 THEN N'36 إلى 45'
                    WHEN a <= 60 THEN N'46 إلى 60'
                    ELSE N'أكثر من 60' END AS Label,
               CASE WHEN a IS NULL OR a < 0 OR a > 110 THEN 9
                    WHEN a < 18 THEN 1 WHEN a <= 25 THEN 2 WHEN a <= 35 THEN 3
                    WHEN a <= 45 THEN 4 WHEN a <= 60 THEN 5 ELSE 6 END AS Ord
        FROM (SELECT DATEDIFF(YEAR, BirthDate, @today)
                     - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, BirthDate, @today), BirthDate) > @today THEN 1 ELSE 0 END AS a
              FROM ConvictFile) t) x
    GROUP BY Label;

    INSERT @r SELECT 'kpi', 'avgAge',
        ISNULL(AVG(DATEDIFF(YEAR, BirthDate, @today)), 0), 0
    FROM ConvictFile WHERE BirthDate IS NOT NULL AND DATEDIFF(YEAR, BirthDate, @today) BETWEEN 0 AND 110;
    INSERT @r SELECT 'kpi', 'minors', COUNT(*), 0 FROM ConvictFile
    WHERE BirthDate IS NOT NULL AND DATEADD(YEAR, 18, BirthDate) > @today;

    -- ===== average durations (days) =====
    INSERT @r SELECT 'kpi', 'emAvgDays', ISNULL(AVG(DATEDIFF(DAY, StartMonitoringDate, EndMonitoringDate)), 0), 0
    FROM ElectronicMonitoring WHERE StartMonitoringDate IS NOT NULL AND EndMonitoringDate >= StartMonitoringDate;
    INSERT @r SELECT 'kpi', 'csAvgDays', ISNULL(AVG(DATEDIFF(DAY, StartDate, EndDate)), 0), 0
    FROM CommunityService WHERE StartDate IS NOT NULL AND EndDate >= StartDate;

    -- ===== residence =====
    INSERT @r
    SELECT 'residence', ISNULL(NULLIF(LTRIM(RTRIM(REPLACE(Residence, N'أم القيوين', N'ام القيوين'))), N''), N'غير محدد'), COUNT(*), 0
    FROM ConvictFile GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(REPLACE(Residence, N'أم القيوين', N'ام القيوين'))), N''), N'غير محدد');

    -- ===== electronic monitoring area =====
    INSERT @r
    SELECT 'emArea', Label, COUNT(*), 0 FROM (
        SELECT CASE WHEN LTRIM(RTRIM(ISNULL(MonitoringArea, N''))) IN (N'', N'غير محدد') THEN N'غير محدد'
                    WHEN MonitoringArea LIKE N'%المنزل%' AND MonitoringArea NOT LIKE N'%امارة%' THEN N'المنزل'
                    WHEN MonitoringArea LIKE N'%امارة%' OR MonitoringArea LIKE N'%الامارة%' THEN N'الإمارة'
                    WHEN MonitoringArea LIKE N'%منطقة%' OR MonitoringArea LIKE N'%المنطقة%' OR MonitoringArea LIKE N'%النطقة%' THEN N'المنطقة'
                    ELSE LTRIM(RTRIM(MonitoringArea)) END AS Label
        FROM ElectronicMonitoring) x
    GROUP BY Label;

    -- ===== charges (التهمة) across monitoring and community service =====
    INSERT @r
    SELECT 'blame', Label, COUNT(*), 0 FROM (
        SELECT CASE WHEN LTRIM(RTRIM(ISNULL(b, N''))) IN (N'', N'غير محدد') THEN N'غير محدد'
                    WHEN b LIKE N'%تعاطي%' OR b LIKE N'%مخدر%' OR b LIKE N'%المؤثرات%' THEN N'تعاطي المخدرات والمؤثرات'
                    WHEN b LIKE N'%خمر%' OR b LIKE N'%الكحولية%' THEN N'شرب الخمر والكحول'
                    WHEN b LIKE N'%اعتداء%' OR b LIKE N'%اعتادء%' OR b LIKE N'%مشاجرة%' THEN N'اعتداء ومشاجرة'
                    WHEN b LIKE N'%شيك%' THEN N'الشيكات'
                    WHEN b LIKE N'%تحسين%' THEN N'تحسين المعصية'
                    WHEN b LIKE N'السب%' OR b LIKE N'سب %' OR b LIKE N'%قذف%' THEN N'السب والقذف'
                    WHEN b LIKE N'%احتيال%' OR b LIKE N'%نصب%' THEN N'النصب والاحتيال'
                    WHEN b LIKE N'%سامي%' OR b LIKE N'%النائب العام%' THEN N'أوامر وعفو'
                    WHEN b LIKE N'%سرقة%' OR b LIKE N'%السرقة%' THEN N'السرقة'
                    WHEN b LIKE N'%مرور%' OR b LIKE N'%مركبة%' OR b LIKE N'%قيادة%' THEN N'مخالفات وقضايا مرورية'
                    WHEN b LIKE N'%هتك%' THEN N'هتك عرض'
                    WHEN b LIKE N'%تهديد%' THEN N'التهديد'
                    WHEN b LIKE N'%اتلاف%' OR b LIKE N'%إتلاف%' THEN N'الإتلاف'
                    ELSE LTRIM(RTRIM(b)) END AS Label
        FROM (SELECT Blame AS b FROM ElectronicMonitoring UNION ALL SELECT Blame FROM CommunityService) u) x
    GROUP BY Label;

    -- ===== convict profile: marital status / profession =====
    -- (education level is left out: it is blank for almost all migrated files)
    INSERT @r
    SELECT 'marital', ISNULL(NULLIF(LTRIM(RTRIM(REPLACE(MaritalStatus, N'اعزب', N'أعزب'))), N''), N'غير محدد'), COUNT(*), 0
    FROM ConvictFile GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(REPLACE(MaritalStatus, N'اعزب', N'أعزب'))), N''), N'غير محدد');
    INSERT @r
    SELECT 'profession', ISNULL(NULLIF(LTRIM(RTRIM(Profession)), N''), N'غير محدد'), COUNT(*), 0
    FROM ConvictFile GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(Profession)), N''), N'غير محدد');

    -- ===== final reports by final status =====
    INSERT @r
    SELECT 'frFinalStatus', ISNULL(NULLIF(LTRIM(RTRIM(FinalStatus)), N''), N'غير محدد'), COUNT(*), 0
    FROM FinalReports WHERE ISNULL(Status, N'') <> N'ملغي'
    GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(FinalStatus)), N''), N'غير محدد');

    SELECT Metric, Label, Value, SortKey FROM @r;
END
GO
