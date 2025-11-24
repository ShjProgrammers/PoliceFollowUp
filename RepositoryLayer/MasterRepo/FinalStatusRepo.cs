using SharedLayer.Master;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace RepositoryLayer.MasterRepo
{
    public class FinalStatusRepo
    {
        private readonly SqlHelper _helper = new SqlHelper();

        #region Get List Of FinalStatus
        public async Task<List<FinalStatusDTO>> GetListFinalStatusAsync()
        {
            DataTable dt = await _helper.GetDataTableAsync("[Master].[SP_FinalStatus_GetList]");
            var allFinalStatusList = new List<FinalStatusDTO>();

            foreach (DataRow dr in dt.Rows)
            {
                var FinalStatus = new FinalStatusDTO
                {
                    StatusId = int.Parse(dr["StatusId"].ToString()),
                    StatusName = dr["StatusName"].ToString()
                };

                allFinalStatusList.Add(FinalStatus);
            }

            return allFinalStatusList;
        }
        #endregion

        #region Add FinalStatus
        public async Task AddFinalStatusAsync(FinalStatusDTO finalStatus)
        {
            IDbDataParameter[] parameters =
            {
        new SqlParameter("@StatusName", finalStatus.StatusName)
    };
            await _helper.ExecuteNonQueryAsync("[Master].[SP_FinalStatus_Add]", parameters);
        }
        #endregion

        #region Get FinalStatus By Id
        public async Task<FinalStatusDTO> GetFinalStatusByIdAsync(int id)
        {
            IDbDataParameter[] parameters =
            {
        new SqlParameter("@FinalStatusId", id)
    };
            DataTable dt = await _helper.GetDataTableAsync("[Master].[SP_FinalStatus_GetById]", parameters);
            FinalStatusDTO FinalStatus = null;

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                FinalStatus = new FinalStatusDTO
                {
                    StatusId = int.Parse(dr["StatusId"].ToString()),
                    StatusName = dr["StatusName"].ToString()
                };
            }

            return FinalStatus;
        }
        #endregion

        #region Update FinalStatus
        public async Task UpdateFinalStatusAsync(FinalStatusDTO finalStatus)
        {
            IDbDataParameter[] parameters =
            {
            new SqlParameter("@StatusId", finalStatus.StatusId),
            new SqlParameter("@StatusName", finalStatus.StatusName)

};

            await _helper.ExecuteNonQueryAsync("[Master].[SP_FinalStatus_Update]", parameters);
        }
        #endregion

        #region Delete FinalStatus
        public async Task DeleteFinalStatusAsync(int id)
        {
            IDbDataParameter[] parameters =
            {
        new SqlParameter("@StatusId", id)
    };
            await _helper.ExecuteNonQueryAsync("[Master].[SP_FinalStatus_Delete]", parameters);
        }
        #endregion
    }
}
