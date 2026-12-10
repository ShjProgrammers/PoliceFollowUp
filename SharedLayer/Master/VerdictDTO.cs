using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.Master
{
    public class VerdictDTO
    {
        [Display(Name = "معرف الحكم")]
        public int VerdictId { get; set; }

        [Display(Name = "اسم الحكم")]
        public string VerdictName { get; set; }
    }
}
