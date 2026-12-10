using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.ExchangeRecordBusiness.ViewModel
{
    public class ExchangeUpdateStatusViewModel
    {
        [Required]
        [System.Web.Mvc.Remote("HasLowerId", "ExchangeRecord")]
        public long LowerId { get; set; }
        [Required]
        [System.Web.Mvc.Remote("HasUpperId", "ExchangeRecord")]
        public long UpperId { get; set; }
        [Required]
        public int Status { get; set; }
        [Required]
        public int Condition { get; set; }

        //public ExchangeUpdateStatusViewModel()
        //{
        //    Condition = true; //default為排除未填寫資料的紀錄
        //}

    }
}
