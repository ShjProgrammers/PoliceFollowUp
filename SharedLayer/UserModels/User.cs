using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.UserModels
{
    public class User
    {

        [Key]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "اسم المستخدم")]
        public string UserName { get; set; }

        [Required, StringLength(500)]
        [Display(Name = "اسم الموظف")]
        public string EmployeeName { get; set; }

        [Required, EmailAddress, StringLength(150)]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; }

        [Required, StringLength(500)]
        [Display(Name = "الإدارة")]
        public string Department { get; set; }

        [Required, StringLength(500)]
        [Display(Name = "القسم")]
        public string Section { get; set; }

        [Required, StringLength(500)]
        [Display(Name = "الفرع")]
        public string Branch { get; set; }

        [Required, StringLength(255)]
        [Display(Name = "كلمة المرور")]
        public string PasswordHash { get; set; }

        [Display(Name = "فعال؟")]
        public bool? IsActive { get; set; }

        [Display(Name = "تاريخ الإنشاء")]
        public DateTime? CreatedOn { get; set; }

        [Required, StringLength(500)]
        [Display(Name = "أنشئ بواسطة")]
        public string CreatedBy { get; set; }

        [Display(Name = "تاريخ التعديل")]
        public DateTime? EditOn { get; set; }

        [Required, StringLength(500)]
        [Display(Name = "تم التعديل بواسطة")]
        public string EditBy { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "رقم الهاتف")]
        public string Mobile { get; set; }

        // Navigation Properties
        public ICollection<UserPermission> UserPermissions { get; set; }
        public ICollection<LoginLog> LoginLogs { get; set; }
    }

}

