using DAL;
using SharedLayer.Master;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.MasterRepo
{
    public class VerdictRepo
    {
        private readonly SqlHelper _helper = new SqlHelper();

        #region Get List Of Verdict
        public async Task<List<VerdictDTO>> GetListVerdictAsync()
        {
            DataTable dt = await _helper.GetDataTableAsync("[Master].[SP_Verdict_GetList]");
            var allVerdictList = new List<VerdictDTO>();

            foreach (DataRow dr in dt.Rows)
            {
                var verdict = new VerdictDTO
                {
                    VerdictId = int.Parse(dr["VerdictId"].ToString()),
                    VerdictName = dr["VerdictName"].ToString()
                };

                allVerdictList.Add(verdict);
            }

            return allVerdictList;
        }
        #endregion

        #region Add Verdict
        public async Task AddVerdictAsync(VerdictDTO verdict)
        {
            IDbDataParameter[] parameters =
            {
                new SqlParameter("@VerdictName", verdict.VerdictName)
            };
            await _helper.ExecuteNonQueryAsync("[Master].[SP_Verdict_Add]", parameters);
        }
        #endregion

        #region Get Verdict By Id
        public async Task<VerdictDTO> GetVerdictByIdAsync(int id)
        {
            IDbDataParameter[] parameters =
            {
                new SqlParameter("@VerdictId", id)
            };
            DataTable dt = await _helper.GetDataTableAsync("[Master].[SP_Verdict_GetById]", parameters);
            VerdictDTO verdict = null;

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                verdict = new VerdictDTO
                {
                    VerdictId = int.Parse(dr["VerdictId"].ToString()),
                    VerdictName = dr["VerdictName"].ToString()
                };
            }

            return verdict;
        }
        #endregion

        #region Update Verdict
        public async Task UpdateVerdictAsync(VerdictDTO verdict)
        {
            IDbDataParameter[] parameters =
            {
                new SqlParameter("@VerdictId", verdict.VerdictId),
                new SqlParameter("@VerdictName", verdict.VerdictName)
            };

            await _helper.ExecuteNonQueryAsync("[Master].[SP_Verdict_Update]", parameters);
        }
        #endregion

        #region Delete Verdict
        public async Task DeleteVerdictAsync(int id)
        {
            IDbDataParameter[] parameters =
            {
                new SqlParameter("@VerdictId", id)
            };
            await _helper.ExecuteNonQueryAsync("[Master].[SP_Verdict_Delete]", parameters);
        }
        #endregion
    }
}
