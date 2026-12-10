using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Services.Common
{
    /// <summary>
    /// page result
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
        public int Total { get; set; }

        /// <summary>
        /// 該次查詢的資料ID(匯出用)
        /// </summary>
        //public System.Linq.IQueryable<string> dataIds { get; set; }

        /// <summary>
        /// 總頁數，自動計算
        /// </summary>
        public int TotalPages
        {
            get
            {
                // 不整除多一頁
                var plus = Total % PageSize == 0 ? 0 : 1;
                return (Total / PageSize) + plus;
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
        int Total { get; set; }

        /// <summary>
        /// TotalPages
        /// </summary>
        int TotalPages { get; }
    }
}
