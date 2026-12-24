using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Collections.Generic;

namespace Canducci.EntityFramework.Queries.Date
{
    /// <summary>
    /// Provides date-based filtering extensions for queryable data sources.
    /// </summary>
    public static class WhereDateExtensions
    {
        /// <summary>
        /// Filters a query by an exact date value.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, DateTime value)
        {
            return WhereDateEqual(source, selector, value);
        }

        /// <summary>
        /// Filters a query by the specified year period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, int year)
        {
            return WhereDateRange(source, selector, new DateTime(year, 1, 1), new DateTime(year + 1, 1, 1));
        }

        /// <summary>
        /// Filters a query by the specified month period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, int month, int year)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, 1), new DateTime(year, month, 1).AddMonths(1));
        }

        /// <summary>
        /// Filters a query by the specified day period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, int day, int month, int year)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day), new DateTime(year, month, day).AddDays(1));
        }

        /// <summary>
        /// Filters a query by the specified hour period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, int day, int month, int year, int hour)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day, hour, 0, 0), new DateTime(year, month, day, hour, 0, 0).AddHours(1));
        }

        /// <summary>
        /// Filters a query by the specified minute period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, int day, int month, int year, int hour, int minute)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day, hour, minute, 0), new DateTime(year, month, day, hour, minute, 0).AddMinutes(1));
        }

        /// <summary>
        /// Filters a query by the specified second period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, int day, int month, int year, int hour, int minute, int second)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day, hour, minute, second), new DateTime(year, month, day, hour, minute, second).AddSeconds(1));
        }

        /// <summary>
        /// Filters a query by an explicit date range.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime>> selector, DateTime start, DateTime end)
        {
            return WhereDateRange(source, selector, start, end);
        }

        /// <summary>
        /// Filters a query by an exact date value.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, DateTime value)
        {
            return WhereDateEqual(source, selector, value);
        }

        /// <summary>
        /// Filters a query by the specified year period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, int year)
        {
            return WhereDateRange(source, selector, new DateTime(year, 1, 1), new DateTime(year + 1, 1, 1));
        }

        /// <summary>
        /// Filters a query by the specified month period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, int month, int year)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, 1), new DateTime(year, month, 1).AddMonths(1));
        }

        /// <summary>
        /// Filters a query by the specified day period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, int day, int month, int year)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day), new DateTime(year, month, day).AddDays(1));
        }

        /// <summary>
        /// Filters a query by the specified hour period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, int day, int month, int year, int hour)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day, hour, 0, 0), new DateTime(year, month, day, hour, 0, 0).AddHours(1));
        }

        /// <summary>
        /// Filters a query by the specified minute period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, int day, int month, int year, int hour, int minute)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day, hour, minute, 0), new DateTime(year, month, day, hour, minute, 0).AddMinutes(1));
        }

        /// <summary>
        /// Filters a query by the specified second period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, int day, int month, int year, int hour, int minute, int second)
        {
            return WhereDateRange(source, selector, new DateTime(year, month, day, hour, minute, second), new DateTime(year, month, day, hour, minute, second).AddSeconds(1));
        }

        /// <summary>
        /// Filters a query by an explicit date range.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateTime?>> selector, DateTime start, DateTime end)
        {
            return WhereDateRange(source, selector, start, end);
        }

#if NET6_0_OR_GREATER
        /// <summary>
        /// Filters a query by an exact date value.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly>> selector, DateOnly value)
        {
            return WhereDateEqual(source, selector, value);
        }

        /// <summary>
        /// Filters a query by the specified year period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly>> selector, int year)
        {
            return WhereDateRange(source, selector, new DateOnly(year, 1, 1), new DateOnly(year + 1, 1, 1));
        }

        /// <summary>
        /// Filters a query by the specified month period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly>> selector, int month, int year)
        {
            return WhereDateRange(source, selector, new DateOnly(year, month, 1), new DateOnly(year, month, 1).AddMonths(1));
        }

        /// <summary>
        /// Filters a query by the specified day period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly>> selector, int day, int month, int year)
        {
            return WhereDateRange(source, selector, new DateOnly(year, month, day), new DateOnly(year, month, day).AddDays(1));
        }

        /// <summary>
        /// Filters a query by an explicit date range.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly>> selector, DateOnly start, DateOnly end)
        {
            return WhereDateRange(source, selector, start, end);
        }

#endif

#if NET6_0_OR_GREATER
        /// <summary>
        /// Filters a query by an exact date value.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly?>> selector, DateOnly value)
        {
            return WhereDateEqual(source, selector, value);
        }

        /// <summary>
        /// Filters a query by the specified year period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly?>> selector, int year)
        {
            return WhereDateRange(source, selector, new DateOnly(year, 1, 1), new DateOnly(year + 1, 1, 1));
        }

        /// <summary>
        /// Filters a query by the specified month period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly?>> selector, int month, int year)
        {
            return WhereDateRange(source, selector, new DateOnly(year, month, 1), new DateOnly(year, month, 1).AddMonths(1));
        }

        /// <summary>
        /// Filters a query by the specified day period.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly?>> selector, int day, int month, int year)
        {
            return WhereDateRange(source, selector, new DateOnly(year, month, day), new DateOnly(year, month, day).AddDays(1));
        }

        /// <summary>
        /// Filters a query by an explicit date range.
        /// </summary>
        public static IQueryable<TEntity> WhereDate<TEntity>(this IQueryable<TEntity> source, Expression<Func<TEntity, DateOnly?>> selector, DateOnly start, DateOnly end)
        {
            return WhereDateRange(source, selector, start, end);
        }

#endif

        private static IQueryable<TEntity> WhereDateEqual<TEntity, TProperty, TDate>(IQueryable<TEntity> source, Expression<Func<TEntity, TProperty>> selector, TDate value)
            where TDate : struct
        {
            MemberExpression member = GetMemberExpression(selector);
            Expression constant = CreateTypedParameter(value, member.Type);
            Expression body = Expression.Equal(member, constant);
            Expression<Func<TEntity, bool>> predicate = Expression.Lambda<Func<TEntity, bool>>(body, selector.Parameters);
            return source.Where(predicate);
        }

        private static IQueryable<TEntity> WhereDateRange<TEntity, TProperty, TDate>(IQueryable<TEntity> source, Expression<Func<TEntity, TProperty>> selector, TDate start, TDate end)
            where TDate : struct, IComparable<TDate>
        {
            if (Comparer<TDate>.Default.Compare(start, end) >= 0)
            {
                throw new ArgumentException("The end date must be greater than the start date.", nameof(end));
            }

            MemberExpression member = GetMemberExpression(selector);
            Expression startParameter = CreateTypedParameter(start, member.Type);
            Expression endParameter = CreateTypedParameter(end, member.Type);
            Expression greaterThanOrEqual = Expression.GreaterThanOrEqual(member, startParameter);
            Expression lessThan = Expression.LessThan(member, endParameter);
            Expression body = Expression.AndAlso(greaterThanOrEqual, lessThan);
            Expression<Func<TEntity, bool>> predicate = Expression.Lambda<Func<TEntity, bool>>(body, selector.Parameters);
            return source.Where(predicate);
        }

        private static MemberExpression GetMemberExpression<TEntity, TProperty>(Expression<Func<TEntity, TProperty>> selector)
        {
            if (selector == null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            MemberExpression member = selector.Body as MemberExpression;
            if (member == null || (member.Member.MemberType != MemberTypes.Property && member.Member.MemberType != MemberTypes.Field))
            {
                throw new ArgumentException("The selector must point to a property or field.", nameof(selector));
            }

            return member;
        }

        private static Expression CreateTypedParameter<TValue>(TValue value, Type targetType)
        {
            var parameterHolder = new { Value = value };
            Expression parameter = Expression.Property(Expression.Constant(parameterHolder), nameof(parameterHolder.Value));
            Type underlyingType = Nullable.GetUnderlyingType(targetType);
            if (underlyingType != null)
            {
                return Expression.Convert(parameter, targetType);
            }
            return parameter;
        }
    }
}
