using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.UserModels
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "اسم الدور")]
        public string RoleName { get; set; }

        [Display(Name = "الوصف")]
        public string Description { get; set; }

        // Navigation Property
        public ICollection<UserPermission> UserPermissions { get; set; }
    }
}
