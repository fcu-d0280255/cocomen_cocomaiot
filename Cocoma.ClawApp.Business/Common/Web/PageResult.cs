using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.Common.Web
{
    /// <summary>
    /// 前台用-page result
    /// </summary>
    /// <typeparam name="T">Model</typeparam>
    public class PageResult<T> : IPageResult<T>
         where T : class
    {
        /// <summary>
        /// 泛型查詢結果資料
        /// </summary>
        public IEnumerable<T> Data { get; set; }

        /// <summary>
        /// 一頁幾筆
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 目前頁數
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// 總筆數
        /// </summary>
        public int TotalNumber { get; set; }

        /// <summary>
        /// 總頁數，自動計算
        /// </summary>
        public int TotalPage
        {
            get
            {
                // 不整除多一頁
                var plus = TotalNumber % PageSize == 0 ? 0 : 1;
                return (TotalNumber / PageSize) + plus;
            }
        }
    }

    /// <summary>
    /// Result
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IPageResult<T> where T : class
    {
        /// <summary>
        /// Data
        /// </summary>
        IEnumerable<T> Data { get; set; }

        /// <summary>
        /// PageSize
        /// </summary>
        int PageSize { get; set; }

        /// <summary>
        /// CurrentPage
        /// </summary>
        int CurrentPage { get; set; }

        /// <summary>
        /// Total
        /// </summary>
        int TotalNumber { get; set; }

        /// <summary>
        /// TotalPages
        /// </summary>
        int TotalPage { get; }
    }
}
