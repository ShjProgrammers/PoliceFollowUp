using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace RepositoryLayer.ReportRepo
{
    public class DashboardStatRow
    {
        public string Metric { get; set; }
        public string Label { get; set; }
        public int Value { get; set; }
        public int SortKey { get; set; }
    }

    public class ProductivityRow
    {
        public string UserName { get; set; }
        public string Activity { get; set; }
        public string Month { get; set; }
        public int Count { get; set; }
        public DateTime? LastDate { get; set; }
    }

    public class DashboardRepo
    {
        private readonly SqlHelper _helper = new SqlHelper();

        #region Dashboard statistics
        public async Task<List<DashboardStatRow>> GetStatsAsync()
        {
            DataTable dt = await _helper.GetDataTableAsync("[dbo].[SP_Dashboard_Stats]");
            var rows = new List<DashboardStatRow>();

            foreach (DataRow dr in dt.Rows)
            {
                rows.Add(new DashboardStatRow
                {
                    Metric = Convert.ToString(dr["Metric"]),
                    Label = Convert.ToString(dr["Label"]),
                    Value = dr["Value"] != DBNull.Value ? Convert.ToInt32(dr["Value"]) : 0,
                    SortKey = dr["SortKey"] != DBNull.Value ? Convert.ToInt32(dr["SortKey"]) : 0
                });
            }

            return rows;
        }
        #endregion

        #region Users productivity
        public async Task<List<ProductivityRow>> GetProductivityAsync(DateTime? from, DateTime? to)
        {
            var parameters = new IDbDataParameter[]
            {
                new SqlParameter("@From", from.HasValue ? (object)from.Value.Date : DBNull.Value),
                new SqlParameter("@To", to.HasValue ? (object)to.Value.Date : DBNull.Value)
            };
            DataTable dt = await _helper.GetDataTableAsync("[dbo].[SP_Productivity_Stats]", parameters);
            var rows = new List<ProductivityRow>();

            foreach (DataRow dr in dt.Rows)
            {
                rows.Add(new ProductivityRow
                {
                    UserName = Convert.ToString(dr["UserName"]),
                    Activity = Convert.ToString(dr["Activity"]),
                    Month = Convert.ToString(dr["Ym"]),
                    Count = dr["Cnt"] != DBNull.Value ? Convert.ToInt32(dr["Cnt"]) : 0,
                    LastDate = dr["LastDate"] != DBNull.Value ? Convert.ToDateTime(dr["LastDate"]) : (DateTime?)null
                });
            }

            return rows;
        }
        #endregion
    }
}
