using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Cocoma.ClawApp.Business.ViewModels.AdminWeb;

namespace Cocoma.ClawApp.Services.Common
{
    public class QueryHelper
    {
        /// <summary>
        /// 進入資料庫，取得分頁資料
        /// </summary>
        /// <typeparam name="T">資料Entity</typeparam>
        /// <param name="query">查詢參數</param>
        /// <param name="param">分頁資訊</param>
        /// <returns>回傳 List Entity</returns>
        public static List<T> ToPage<T>(IQueryable<T> query, SearchVm param) where T : class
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
        public static PageResult<T> ToPageResult<T>(IQueryable<T> query, SearchVm param) where T : class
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
            result.Total = query.Count();

            return result;
        }

        /// <summary>
        /// 依指定欄位、指定排序方式做排序
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source">資料集合</param>
        /// <param name="sortExpression">排序欄位</param>
        /// <param name="sortingDesc">排序方式true：遞減排序，false：遞增排序</param>
        /// <returns></returns>
        public static IQueryable<T> Sorting<T>(IQueryable<T> source, string sortExpression, bool sortingDesc)
        {
            //遞減排序、遞增排序
            var sortingDir = sortingDesc ? "OrderByDescending" : "OrderBy";

            var param = Expression.Parameter(typeof(T), sortExpression);
            var pi = typeof(T).GetProperty(sortExpression);

            if (pi != null)
            {
                var types = new Type[2];
                types[0] = typeof(T);
                types[1] = pi.PropertyType;

                //產生LINQ 查詢的運算式樹狀架構
                Expression expr = Expression.Call(typeof(Queryable), sortingDir, types, source.Expression, Expression.Lambda(Expression.Property(param, sortExpression), param));
                var query = source.AsQueryable().Provider.CreateQuery<T>(expr);

                return query;
            }
            else
            {
                return source;
            }
        }
    }
}
