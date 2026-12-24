using Canducci.EntityFramework.Queries.Date;
using Microsoft.EntityFrameworkCore;

namespace Canducci.EntityFramework.Queries.Test;

public sealed class WhereDateProviderTranslationTests
{
    [Fact]
    public void SqlServer_TranslatesDateTimeAndDateOnlyQueries()
    {
        DbContextOptions<DateQueryContext> options = new DbContextOptionsBuilder<DateQueryContext>().UseSqlServer("Server=localhost;Database=DateQueries;User Id=sa;Password=Password123!;TrustServerCertificate=True").Options;
        AssertProviderTranslations(options);
    }

    [Fact]
    public void MySql_TranslatesDateTimeAndDateOnlyQueries()
    {
        DbContextOptions<DateQueryContext> options = new DbContextOptionsBuilder<DateQueryContext>().UseMySQL("Server=localhost;Database=datequeries;User=root;Password=Password123!").Options;
        AssertProviderTranslations(options);
    }

    [Fact]
    public void PostgreSql_TranslatesDateTimeAndDateOnlyQueries()
    {
        DbContextOptions<DateQueryContext> options = new DbContextOptionsBuilder<DateQueryContext>().UseNpgsql("Host=localhost;Database=datequeries;Username=postgres;Password=Password123!").Options;
        AssertProviderTranslations(options);
    }

    [Fact]
    public void Oracle_TranslatesDateTimeAndDateOnlyQueries()
    {
        DbContextOptions<DateQueryContext> options = new DbContextOptionsBuilder<DateQueryContext>().UseOracle("User Id=system;Password=Password123!;Data Source=localhost:1521/FREEPDB1").Options;
        AssertProviderTranslations(options);
    }

    private static void AssertProviderTranslations(DbContextOptions<DateQueryContext> options)
    {
        using DateQueryContext context = new(options);
        DateTime startDateTime = new(2025, 2, 3, 13, 40, 5);
        DateTime endDateTime = new(2025, 2, 4);
        DateOnly startDate = new(2025, 2, 3);
        DateOnly endDate = new(2025, 2, 4);

        IQueryable[] queries =
        {
            context.DateTimes.WhereDate(x => x.CreatedAt, startDateTime),
            context.DateTimes.WhereDate(x => x.CreatedAt, 2025),
            context.DateTimes.WhereDate(x => x.CreatedAt, 2, 2025),
            context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025),
            context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13),
            context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13, 40),
            context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13, 40, 5),
            context.DateTimes.WhereDate(x => x.CreatedAt, startDateTime, endDateTime),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, startDateTime),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 2025),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 2, 2025),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025, 13),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025, 13, 40),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025, 13, 40, 5),
            context.DateTimes.WhereDate(x => x.OptionalCreatedAt, startDateTime, endDateTime),
            context.DateOnlyItems.WhereDate(x => x.CreatedDate, startDate),
            context.DateOnlyItems.WhereDate(x => x.CreatedDate, 2025),
            context.DateOnlyItems.WhereDate(x => x.CreatedDate, 2, 2025),
            context.DateOnlyItems.WhereDate(x => x.CreatedDate, 3, 2, 2025),
            context.DateOnlyItems.WhereDate(x => x.CreatedDate, startDate, endDate),
            context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, startDate),
            context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, 2025),
            context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, 2, 2025),
            context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, 3, 2, 2025),
            context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, startDate, endDate)
        };

        Assert.Equal(26, queries.Length);

        foreach (IQueryable query in queries)
        {
            string sql = query.ToQueryString();
            Assert.Contains("WHERE", sql, StringComparison.OrdinalIgnoreCase);
        }
    }
}
