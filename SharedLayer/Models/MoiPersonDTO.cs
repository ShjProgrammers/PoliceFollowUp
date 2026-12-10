using System;
using System.Collections.Generic;
using System.Linq;

namespace SharedLayer.Models
{
    // Person data returned by the MOI Emirates ID service (نظام الهوية).
    public class MoiPersonDTO
    {
        public string EmirateId { get; set; }
        public string UnifiedId { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string CountryCode { get; set; }
        public string NationalityAr { get; set; }
        public bool? IsInsideCountry { get; set; }
        public DateTime? EmiratesExpiryDate { get; set; }
        public List<string> Mobiles { get; set; } = new List<string>();

        public IEnumerable<string> GetAvailableMobiles()
        {
            return (Mobiles ?? new List<string>()).Where(m => !string.IsNullOrWhiteSpace(m)).Distinct();
        }
    }

    // Audit record: every MOI lookup made from this system.
    public class PersonInquiryDTO
    {
        public string EmirateId { get; set; }
        public string UnifiedId { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public string MobileNo { get; set; }
        public string CountryCode { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool? IsInsideCountry { get; set; }
        public DateTime? EmiratesExpiryDate { get; set; }
        public string RetrievedByUsername { get; set; }
        public string RetrievedByFullName { get; set; }
        public string RetrievedByDepartment { get; set; }
        public string RetrievedFromIp { get; set; }
    }
}
