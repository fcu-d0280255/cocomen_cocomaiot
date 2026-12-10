using System;
using System.Linq.Expressions;

namespace Binodata.Web.Common.Extensions.Scaffold
{
    public static partial class ScaffoldExtenstion
    {
        public static Expression<Func<T, R>> GetPropertyExpress<T, R>(this T model, R placeHolder, string propertyName)
        {
            return Expression.Lambda<Func<T, R>>
            (
                Expression.Property(Expression.Constant(model), typeof(T).GetProperty(propertyName)),
                new ParameterExpression[] { Expression.Parameter(typeof(T), "m") }
            );
        }
    }
}