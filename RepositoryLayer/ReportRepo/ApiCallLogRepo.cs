using DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace RepositoryLayer.ReportRepo
{
    // Audit log of calls to the external API.
    public class ApiCallLogRepo
    {
        private readonly SqlHelper _helper = new SqlHelper();

        public async Task AddAsync(string consumer, string clientIp, string method, string path, int statusCode, string outcome)
        {
            IDbDataParameter[] parameters =
            {
                new SqlParameter("@Consumer", consumer ?? (object)DBNull.Value),
                new SqlParameter("@ClientIp", clientIp ?? (object)DBNull.Value),
                new SqlParameter("@Method", method ?? (object)DBNull.Value),
                new SqlParameter("@Path", path ?? (object)DBNull.Value),
                new SqlParameter("@StatusCode", statusCode),
                new SqlParameter("@Outcome", outcome ?? (object)DBNull.Value)
            };
            await _helper.ExecuteNonQueryAsync("[dbo].[SP_ApiCallLog_Add]", parameters);
        }
    }
}
