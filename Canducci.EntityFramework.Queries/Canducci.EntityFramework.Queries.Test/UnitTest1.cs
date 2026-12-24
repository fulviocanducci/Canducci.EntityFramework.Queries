using System;
using System.Linq;
using Canducci.EntityFramework.Queries.Date;
using Xunit;

namespace Canducci.EntityFramework.Queries.Test
{
    public class WhereDateExtensionsTests
    {
        [Fact]
        public void WhereDate_WithYear_FiltersCompleteYear()
        {
            DateTimeEntity[] items =
            {
                new DateTimeEntity { CreatedAt = new DateTime(2025, 1, 1) },
                new DateTimeEntity { CreatedAt = new DateTime(2025, 12, 31, 23, 59, 59) },
                new DateTimeEntity { CreatedAt = new DateTime(2026, 1, 1) }
            };

            DateTimeEntity[] result = items.AsQueryable().WhereDate(item => item.CreatedAt, 2025).ToArray();

            Assert.Equal(2, result.Length);
        }

        [Fact]
        public void WhereDate_WithMonthAndYear_FiltersCompleteMonth()
        {
            DateTimeEntity[] items =
            {
                new DateTimeEntity { CreatedAt = new DateTime(2025, 1, 31, 23, 59, 59) },
                new DateTimeEntity { CreatedAt = new DateTime(2025, 2, 1) },
                new DateTimeEntity { CreatedAt = new DateTime(2025, 2, 28, 23, 59, 59) },
                new DateTimeEntity { CreatedAt = new DateTime(2025, 3, 1) }
            };

            DateTimeEntity[] result = items.AsQueryable().WhereDate(item => item.CreatedAt, 2, 2025).ToArray();

            Assert.Equal(2, result.Length);
        }

        [Fact]
        public void WhereDate_WithDayHourMinuteAndSecond_FiltersExpectedPeriod()
        {
            DateTimeEntity[] items =
            {
                new DateTimeEntity { CreatedAt = new DateTime(2025, 2, 3, 13, 40, 4, 999) },
                new DateTimeEntity { CreatedAt = new DateTime(2025, 2, 3, 13, 40, 5) },
                new DateTimeEntity { CreatedAt = new DateTime(2025, 2, 3, 13, 40, 5, 999) },
                new DateTimeEntity { CreatedAt = new DateTime(2025, 2, 3, 13, 40, 6) }
            };

            DateTimeEntity[] result = items.AsQueryable().WhereDate(item => item.CreatedAt, 3, 2, 2025, 13, 40, 5).ToArray();

            Assert.Equal(2, result.Length);
        }

        [Fact]
        public void WhereDate_WithExactDateTime_UsesExactEquality()
        {
            DateTime value = new DateTime(2025, 2, 3, 13, 40, 5, 123);
            DateTimeEntity[] items =
            {
                new DateTimeEntity { CreatedAt = value },
                new DateTimeEntity { CreatedAt = value.AddTicks(1) }
            };

            DateTimeEntity[] result = items.AsQueryable().WhereDate(item => item.CreatedAt, value).ToArray();

            Assert.Single(result);
            Assert.Equal(value, result[0].CreatedAt);
        }

        [Fact]
        public void WhereDate_WithNullableDateTime_ExcludesNullValues()
        {
            DateTimeEntity[] items =
            {
                new DateTimeEntity { OptionalCreatedAt = new DateTime(2025, 6, 1) },
                new DateTimeEntity { OptionalCreatedAt = null },
                new DateTimeEntity { OptionalCreatedAt = new DateTime(2024, 12, 31) }
            };

            DateTimeEntity[] result = items.AsQueryable().WhereDate(item => item.OptionalCreatedAt, 2025).ToArray();

            Assert.Single(result);
            Assert.Equal(new DateTime(2025, 6, 1), result[0].OptionalCreatedAt);
        }

        [Fact]
        public void WhereDate_WithExplicitRange_UsesInclusiveStartAndExclusiveEnd()
        {
            DateTime start = new DateTime(2025, 1, 1);
            DateTime end = new DateTime(2025, 2, 1);
            DateTimeEntity[] items =
            {
                new DateTimeEntity { CreatedAt = start.AddTicks(-1) },
                new DateTimeEntity { CreatedAt = start },
                new DateTimeEntity { CreatedAt = end.AddTicks(-1) },
                new DateTimeEntity { CreatedAt = end }
            };

            DateTimeEntity[] result = items.AsQueryable().WhereDate(item => item.CreatedAt, start, end).ToArray();

            Assert.Equal(2, result.Length);
        }

        [Fact]
        public void WhereDate_WithInvalidRange_ThrowsArgumentException()
        {
            IQueryable<DateTimeEntity> query = Array.Empty<DateTimeEntity>().AsQueryable();

            Assert.Throws<ArgumentException>(() => query.WhereDate(item => item.CreatedAt, new DateTime(2025, 2, 1), new DateTime(2025, 1, 1)));
        }

        [Fact]
        public void WhereDate_WithDateOnlyYear_FiltersCompleteYear()
        {
            DateOnlyEntity[] items =
            {
                new DateOnlyEntity { CreatedDate = new DateOnly(2025, 1, 1) },
                new DateOnlyEntity { CreatedDate = new DateOnly(2025, 12, 31) },
                new DateOnlyEntity { CreatedDate = new DateOnly(2026, 1, 1) }
            };

            DateOnlyEntity[] result = items.AsQueryable().WhereDate(item => item.CreatedDate, 2025).ToArray();

            Assert.Equal(2, result.Length);
        }

        [Fact]
        public void WhereDate_WithNullableDateOnly_ExcludesNullValues()
        {
            DateOnlyEntity[] items =
            {
                new DateOnlyEntity { OptionalCreatedDate = new DateOnly(2025, 6, 1) },
                new DateOnlyEntity { OptionalCreatedDate = null },
                new DateOnlyEntity { OptionalCreatedDate = new DateOnly(2024, 12, 31) }
            };

            DateOnlyEntity[] result = items.AsQueryable().WhereDate(item => item.OptionalCreatedDate, 2025).ToArray();

            Assert.Single(result);
            Assert.Equal(new DateOnly(2025, 6, 1), result[0].OptionalCreatedDate);
        }

        [Fact]
        public void WhereDate_WithDateOnlyRange_UsesInclusiveStartAndExclusiveEnd()
        {
            DateOnly start = new DateOnly(2025, 1, 1);
            DateOnly end = new DateOnly(2025, 2, 1);
            DateOnlyEntity[] items =
            {
                new DateOnlyEntity { CreatedDate = start.AddDays(-1) },
                new DateOnlyEntity { CreatedDate = start },
                new DateOnlyEntity { CreatedDate = end.AddDays(-1) },
                new DateOnlyEntity { CreatedDate = end }
            };

            DateOnlyEntity[] result = items.AsQueryable().WhereDate(item => item.CreatedDate, start, end).ToArray();

            Assert.Equal(2, result.Length);
        }
    }

    public class DateTimeEntity
    {
        public DateTime CreatedAt { get; set; }
        public DateTime? OptionalCreatedAt { get; set; }
    }

    public class DateOnlyEntity
    {
        public DateOnly CreatedDate { get; set; }
        public DateOnly? OptionalCreatedDate { get; set; }
    }
}
