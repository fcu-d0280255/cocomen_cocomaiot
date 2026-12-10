using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.ViewModels.Web;

namespace Cocoma.ClawApp.Business.Common.Web
{
    /// <summary>
    /// 前台用-分頁
    /// </summary>
    public class QueryHelper
    {
        /// <summary>
        /// 進入資料庫，取得分頁資料
        /// </summary>
        /// <typeparam name="T">資料Entity</typeparam>
        /// <param name="query">查詢參數</param>
        /// <param name="param">分頁資訊</param>
        /// <returns>回傳 List Entity</returns>
        public static List<T> ToPage<T>(IQueryable<T> query, QueryVm param) where T : class
        {
            return query.Skip((param.CurrentPage - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToList();
        }

        /// <summary>
        /// 進入資料庫，取得分頁資料
        /// </summary>
        /// <typeparam name="T">資料Entity</typeparam>
        /// <param name="query">查詢參數</param>
        /// <param name="param">分頁資訊</param>
        /// <returns>回傳 PageResult entity</returns>
        public static PageResult<T> ToPageResult<T>(IQueryable<T> query, QueryVm param) where T : class
        {
            var result = new PageResult<T>();

            // 若指定頁數大於總頁數, 將指定頁數改回1;
            var subtotal = query.Count();
            if (param.CurrentPage > (subtotal / param.PageSize) + 1)
            {
                param.CurrentPage = 1;
            }

            var data = query.Skip((param.CurrentPage - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToList();

            result.Data = data;
            result.PageSize = param.PageSize;
            result.CurrentPage = param.CurrentPage;
            result.TotalNumber = query.Count();

            return result;
        }
    }
}
