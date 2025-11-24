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
    public class PunishmentTypeRepo
    {
        private readonly SqlHelper _helper = new SqlHelper();

        #region Get List Of PunishmentType
        public async Task<List<PunishmentTypeDTO>> GetListPunishmentTypeAsync()
        {
            DataTable dt = await _helper.GetDataTableAsync("[Master].[SP_PunishmentType_GetList]");
            var allPunishmentTypeList = new List<PunishmentTypeDTO>();

            foreach (DataRow dr in dt.Rows)
            {
                var punishmentType = new PunishmentTypeDTO
                {
                    PunishmentTypeId = int.Parse(dr["PunishmentTypeId"].ToString()),
                    PunishmentTypeName = dr["PunishmentTypeName"].ToString()
                };

                allPunishmentTypeList.Add(punishmentType);
            }

            return allPunishmentTypeList;
        }
        #endregion

        #region Add PunishmentType
        public async Task AddPunishmentTypeAsync(PunishmentTypeDTO punishmentType)
        {
            IDbDataParameter[] parameters =
            {
            new SqlParameter("@PunishmentTypeName", punishmentType.PunishmentTypeName)
        };
            await _helper.ExecuteNonQueryAsync("[Master].[SP_PunishmentType_Add]", parameters);
        }
        #endregion

        #region Get PunishmentType By Id
        public async Task<PunishmentTypeDTO> GetPunishmentTypeByIdAsync(int id)
        {
            IDbDataParameter[] parameters =
            {
            new SqlParameter("@PunishmentTypeId", id)
        };
            DataTable dt = await _helper.GetDataTableAsync("[Master].[SP_PunishmentType_GetById]", parameters);
            PunishmentTypeDTO punishmentType = null;

            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                punishmentType = new PunishmentTypeDTO
                {
                    PunishmentTypeId = int.Parse(dr["PunishmentTypeId"].ToString()),
                    PunishmentTypeName = dr["PunishmentTypeName"].ToString()
                };
            }

            return punishmentType;
        }
        #endregion

        #region Update PunishmentType
        public async Task UpdatePunishmentTypeAsync(PunishmentTypeDTO punishmentType)
        {
            IDbDataParameter[] parameters =
            {
                new SqlParameter("@PunishmentTypeId", punishmentType.PunishmentTypeId),
                new SqlParameter("@PunishmentTypeName", punishmentType.PunishmentTypeName)

    };

            await _helper.ExecuteNonQueryAsync("[Master].[SP_PunishmentType_Update]", parameters);
        }
        #endregion

        #region Delete PunishmentType
        public async Task DeletePunishmentTypeAsync(int id)
        {
            IDbDataParameter[] parameters =
            {
            new SqlParameter("@PunishmentTypeId", id)
        };
            await _helper.ExecuteNonQueryAsync("[Master].[SP_PunishmentType_Delete]", parameters);
        }
        #endregion
    }
}
