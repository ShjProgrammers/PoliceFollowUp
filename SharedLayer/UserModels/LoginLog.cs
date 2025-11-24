using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.UserModels
{
    public class LoginLog
    {
        [Key]
        public int LogId { get; set; }

        [ForeignKey("User")]
        [Display(Name = "المستخدم")]
        public int? UserId { get; set; }

        [ForeignKey("SystemModel")]
        [Display(Name = "النظام")]
        public int? SystemId { get; set; }

        [Display(Name = "وقت تسجيل الدخول")]
        public DateTime? LoginTime { get; set; }

        [StringLength(45)]
        [Display(Name = "عنوان IP")]
        public string IpAddress { get; set; }

        [Display(Name = "نجاح الدخول")]
        public bool? Success { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public Systems SystemModel { get; set; }
    }
}
