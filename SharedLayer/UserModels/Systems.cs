using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.UserModels
{
    public class Systems
    {
        [Key]
        public int SystemId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "اسم النظام")]
        public string SystemName { get; set; }

        [StringLength(500)]
        [Display(Name = "الوصف")]
        public string Description { get; set; }

        // Navigation Property
        public ICollection<UserPermission> UserPermissions { get; set; }
        public ICollection<LoginLog> LoginLogs { get; set; }
    }
}
