using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.Mascot.ViewModels
{
    /// <summary>
    /// 分頁
    /// </summary>
    public class QueryVm
    {
        private int _currentPage;

        /// <summary>
        /// 第幾頁
        /// </summary>
        public int CurrentPage
        {
            get
            {
                if (_currentPage < 1)
                {
                    return 1;
                }
                else
                {
                    return _currentPage;
                }
            }

            set
            {
                if (value < 1)
                {
                    value = 1;
                }
                _currentPage = value;
            }
        }

        /// <summary>
        /// 每頁幾筆
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
