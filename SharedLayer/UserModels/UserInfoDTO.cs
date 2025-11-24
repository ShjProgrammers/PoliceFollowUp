using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.UserModels
{
    public class UserInfoDTO
    {
        [Display(Name = "الاسم الكامل")]
        public string FullNameEn { get; set; }

        [Display(Name = "اسم المستخدم")]
        public string Username { get; set; }

        [Display(Name = "نوع المستخدم")]
        public string UserType { get; set; }

        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; }

        [Display(Name = "رقم الهاتف")]
        public string Mobile { get; set; }

        [Display(Name = "المسمى الوظيفي")]
        public string JobTitle { get; set; }

        [Display(Name = "الرقم العسكري")]
        public string Description { get; set; }
    }
}
