using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.UserModels
{
    public class UserPermission
    {
        [Key]
        public int UsrSysRoleId { get; set; }

        [ForeignKey("User")]
        [Display(Name = "المستخدم")]
        public int UserId { get; set; }

        [ForeignKey("Role")]
        [Display(Name = "الدور")]
        public int RoleId { get; set; }

        [ForeignKey("SystemModel")]
        [Display(Name = "النظام")]
        public int SystemId { get; set; }

        [Display(Name = "تاريخ التعيين")]
        public DateTime? AssignedAt { get; set; }

        [StringLength(500)]
        [Display(Name = "تم التعيين بواسطة")]
        public string AssignedBy { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public Role Role { get; set; }
        public Systems SystemModel { get; set; }
    }
}
