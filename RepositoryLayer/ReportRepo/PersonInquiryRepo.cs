using DAL;
using SharedLayer.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace RepositoryLayer.ReportRepo
{
    public class PersonInquiryRepo
    {
        private readonly SqlHelper _helper = new SqlHelper();

        #region Add PersonInquiry (MOI lookup audit)
        public async Task AddPersonInquiryAsync(PersonInquiryDTO inquiry)
        {
            IDbDataParameter[] parameters =
            {
                new SqlParameter("@EmirateId", inquiry.EmirateId ?? (object)DBNull.Value),
                new SqlParameter("@UnifiedId", inquiry.UnifiedId ?? (object)DBNull.Value),
                new SqlParameter("@NameAr", inquiry.NameAr ?? (object)DBNull.Value),
                new SqlParameter("@NameEn", inquiry.NameEn ?? (object)DBNull.Value),
                new SqlParameter("@MobileNo", inquiry.MobileNo ?? (object)DBNull.Value),
                new SqlParameter("@CountryCode", inquiry.CountryCode ?? (object)DBNull.Value),
                new SqlParameter("@DateOfBirth", inquiry.DateOfBirth ?? (object)DBNull.Value),
                new SqlParameter("@IsInsideCountry", inquiry.IsInsideCountry ?? (object)DBNull.Value),
                new SqlParameter("@EmiratesExpiryDate", inquiry.EmiratesExpiryDate ?? (object)DBNull.Value),
                new SqlParameter("@RetrievedByUsername", inquiry.RetrievedByUsername ?? (object)DBNull.Value),
                new SqlParameter("@RetrievedByFullName", inquiry.RetrievedByFullName ?? (object)DBNull.Value),
                new SqlParameter("@RetrievedByDepartment", inquiry.RetrievedByDepartment ?? (object)DBNull.Value),
                new SqlParameter("@RetrievedFromIp", inquiry.RetrievedFromIp ?? (object)DBNull.Value)
            };

            await _helper.ExecuteNonQueryAsync("[dbo].[SP_PersonInquiry_Add]", parameters);
        }
        #endregion
    }
}
