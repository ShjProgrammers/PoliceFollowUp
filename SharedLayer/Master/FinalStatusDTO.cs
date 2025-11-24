using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLayer.Master
{
    public class FinalStatusDTO
    {
        [Display(Name = "معرف الحالة النهائية")]
        public int StatusId { get; set; }

        [Display(Name = "اسم الحالة النهائية")]
        public string StatusName { get; set; }
    }
}
