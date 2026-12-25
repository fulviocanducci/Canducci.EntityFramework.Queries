using System;
using System.Linq;
using System.Linq.Expressions;
using Canducci.EntityFramework.Queries.Internals;

namespace Canducci.EntityFramework.Queries.Int
{
    /// <summary>
    /// Provides integer-based filtering extensions for queryable data sources.
    /// </summary>
    public static class WhereIntExtensions
    {
        /// <summary>
        /// Filters a query by an exact integer value.
        /// </summary>
        public static IQueryable<TEntity> WhereInt<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, int>> selector, int value)
        {
            return WhereIntEqual(source, selector, value);
        }

        /// <summary>
        /// Filters a query by an inclusive integer range.
        /// </summary>
        public static IQueryable<TEntity> WhereInt<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, int>> selector, int start, int end)
        {
            return WhereIntRange(source, selector, start, end);
        }

        /// <summary>
        /// Filters a query by an exact nullable integer value.
        /// </summary>
        public static IQueryable<TEntity> WhereInt<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, int?>> selector, int value)
        {
            return WhereIntEqual(source, selector, value);
        }

        /// <summary>
        /// Filters a query by an inclusive nullable integer range.
        /// </summary>
        public static IQueryable<TEntity> WhereInt<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, int?>> selector, int start, int end)
        {
            return WhereIntRange(source, selector, start, end);
        }

        private static IQueryable<TEntity> WhereIntEqual<TEntity, TProperty>(IQueryable<TEntity> source, Expression<Func<TEntity, TProperty>> selector, int value)
        {
            MemberExpression member = ExpressionHelper.GetMemberExpression(selector);
            Expression parameter = ExpressionHelper.CreateTypedParameter<int, TProperty>(value);
            Expression body = Expression.Equal(member, parameter);
            Expression<Func<TEntity, bool>> predicate = Expression.Lambda<Func<TEntity, bool>>(body, selector.Parameters);
            return source.Where(predicate);
        }

        private static IQueryable<TEntity> WhereIntRange<TEntity, TProperty>(IQueryable<TEntity> source, Expression<Func<TEntity, TProperty>> selector, int start, int end)
        {
            if (start > end)
            {
                throw new ArgumentException("The end value must be greater than or equal to the start value.", nameof(end));
            }

            MemberExpression member = ExpressionHelper.GetMemberExpression(selector);
            Expression startParameter = ExpressionHelper.CreateTypedParameter<int, TProperty>(start);
            Expression endParameter = ExpressionHelper.CreateTypedParameter<int, TProperty>(end);
            Expression greaterThanOrEqual = Expression.GreaterThanOrEqual(member, startParameter);
            Expression lessThanOrEqual = Expression.LessThanOrEqual(member, endParameter);
            Expression body = Expression.AndAlso(greaterThanOrEqual, lessThanOrEqual);
            Expression<Func<TEntity, bool>> predicate = Expression.Lambda<Func<TEntity, bool>>(body, selector.Parameters);
            return source.Where(predicate);
        }

    }
}
