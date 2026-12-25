using System;
using System.Linq.Expressions;
using System.Reflection;

namespace Canducci.EntityFramework.Queries.Internals
{
    internal static class ExpressionHelper
    {
        internal static MemberExpression GetMemberExpression<TEntity, TProperty>(Expression<Func<TEntity, TProperty>> selector)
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

        internal static Expression CreateTypedParameter<TValue, TTarget>(TValue value)
        {
            TTarget typedValue = (TTarget)(object)value;
            Expression<Func<TTarget>> capturedValue = () => typedValue;
            return capturedValue.Body;
        }
    }
}
