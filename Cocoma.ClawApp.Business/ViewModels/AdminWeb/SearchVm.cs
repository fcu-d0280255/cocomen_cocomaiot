using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.ViewModels.AdminWeb
{
    /// <summary>
    /// search view model
    /// </summary>
    public class SearchVm
    {
        private int _currentPage;

        /// <summary>
        /// 第幾頁
        /// </summary>
        public int CurrentPage {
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

        /// <summary>
        /// 關鍵字
        /// </summary>
        public string KeyWord { get; set; } = string.Empty;

        /// <summary>
        /// 排序(ColumnIndex)
        /// </summary>
        public string Sorting { get; set; } = string.Empty;

        /// <summary>
        /// 排序方式true：遞減排序，false：遞增排序
        /// </summary>
        public bool SortingDesc { get; set; } = false;
    }
}
