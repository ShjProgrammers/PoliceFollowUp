using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.Master
{
    public class PunishmentTypeDTO
    {
        [Display(Name = "معرف نوع العقوبة")]
        public int PunishmentTypeId { get; set; }

        [Display(Name = "اسم نوع العقوبة")]
        public string PunishmentTypeName { get; set; }
    }
}
