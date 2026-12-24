using System.Data.Common;
using Canducci.EntityFramework.Queries.Date;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Canducci.EntityFramework.Queries.Test;

public sealed class WhereDateSqliteTests
{
    [Fact]
    public async Task WhereDate_DateTimeOverloads_FilterCorrectlyAndGenerateSql()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();
        SqliteCommandInterceptor interceptor = new();
        DbContextOptions<DateQueryContext> options = new DbContextOptionsBuilder<DateQueryContext>().UseSqlite(connection).AddInterceptors(interceptor).Options;
        await using DateQueryContext context = new(options);
        await context.Database.EnsureCreatedAsync();
        context.DateTimes.AddRange(CreateDateTimeItems());
        await context.SaveChangesAsync();
        interceptor.Commands.Clear();

        Assert.Equal(1, (await context.DateTimes.WhereDate(x => x.CreatedAt, new DateTime(2025, 2, 3, 13, 40, 5)).ToListAsync()).Count);
        Assert.Equal(5, (await context.DateTimes.WhereDate(x => x.CreatedAt, 2025).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.CreatedAt, 2, 2025).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13, 40).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateTimes.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13, 40, 5).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateTimes.WhereDate(x => x.CreatedAt, new DateTime(2025, 2, 3, 13, 40, 5), new DateTime(2025, 2, 3, 13, 40, 6)).ToListAsync()).Count);

        Assert.Equal(1, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, new DateTime(2025, 2, 3, 13, 40, 5)).ToListAsync()).Count);
        Assert.Equal(4, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 2025).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 2, 2025).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025, 13).ToListAsync()).Count);
        Assert.Equal(3, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025, 13, 40).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025, 13, 40, 5).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateTimes.WhereDate(x => x.OptionalCreatedAt, new DateTime(2025, 2, 3, 13, 40, 5), new DateTime(2025, 2, 3, 13, 40, 6)).ToListAsync()).Count);

        AssertSqlWasExecuted(interceptor.Commands, 16, new[] { 0, 8 });
    }

    [Fact]
    public async Task WhereDate_DateOnlyOverloads_FilterCorrectlyAndGenerateSql()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();
        SqliteCommandInterceptor interceptor = new();
        DbContextOptions<DateQueryContext> options = new DbContextOptionsBuilder<DateQueryContext>().UseSqlite(connection).AddInterceptors(interceptor).Options;
        await using DateQueryContext context = new(options);
        await context.Database.EnsureCreatedAsync();
        context.DateOnlyItems.AddRange(CreateDateOnlyItems());
        await context.SaveChangesAsync();
        interceptor.Commands.Clear();

        Assert.Equal(1, (await context.DateOnlyItems.WhereDate(x => x.CreatedDate, new DateOnly(2025, 2, 3)).ToListAsync()).Count);
        Assert.Equal(4, (await context.DateOnlyItems.WhereDate(x => x.CreatedDate, 2025).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateOnlyItems.WhereDate(x => x.CreatedDate, 2, 2025).ToListAsync()).Count);
        Assert.Equal(1, (await context.DateOnlyItems.WhereDate(x => x.CreatedDate, 3, 2, 2025).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateOnlyItems.WhereDate(x => x.CreatedDate, new DateOnly(2025, 2, 3), new DateOnly(2025, 2, 5)).ToListAsync()).Count);

        Assert.Equal(1, (await context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, new DateOnly(2025, 2, 3)).ToListAsync()).Count);
        Assert.Equal(4, (await context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, 2025).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, 2, 2025).ToListAsync()).Count);
        Assert.Equal(1, (await context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, 3, 2, 2025).ToListAsync()).Count);
        Assert.Equal(2, (await context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, new DateOnly(2025, 2, 3), new DateOnly(2025, 2, 5)).ToListAsync()).Count);

        AssertSqlWasExecuted(interceptor.Commands, 10, new[] { 0, 5 });
    }

    [Fact]
    public async Task WhereDate_AllRangeOverloads_RejectInvalidRanges()
    {
        await using SqliteConnection connection = new("Data Source=:memory:");
        await connection.OpenAsync();
        DbContextOptions<DateQueryContext> options = new DbContextOptionsBuilder<DateQueryContext>().UseSqlite(connection).Options;
        await using DateQueryContext context = new(options);

        DateTime dateTime = new(2025, 2, 3);
        DateOnly dateOnly = new(2025, 2, 3);

        Assert.Throws<ArgumentException>(() => context.DateTimes.WhereDate(x => x.CreatedAt, dateTime.AddDays(1), dateTime));
        Assert.Throws<ArgumentException>(() => context.DateTimes.WhereDate(x => x.OptionalCreatedAt, dateTime.AddDays(1), dateTime));
        Assert.Throws<ArgumentException>(() => context.DateOnlyItems.WhereDate(x => x.CreatedDate, dateOnly.AddDays(1), dateOnly));
        Assert.Throws<ArgumentException>(() => context.DateOnlyItems.WhereDate(x => x.OptionalCreatedDate, dateOnly.AddDays(1), dateOnly));
    }

    private static void AssertSqlWasExecuted(IReadOnlyList<string> commands, int expectedCount, int[] equalityIndexes)
    {
        Assert.Equal(expectedCount, commands.Count);

        for (int i = 0; i < commands.Count; i++)
        {
            string sql = commands[i];
            string normalizedSql = sql.ToUpperInvariant();

            Assert.Contains("WHERE", normalizedSql);
            Assert.DoesNotContain("STRFTIME", normalizedSql);
            Assert.DoesNotContain("DATE(", normalizedSql);

            if (equalityIndexes.Contains(i))
            {
                Assert.Contains("=", sql);
                Assert.DoesNotContain(">=", sql);
                Assert.DoesNotContain("<", sql);
            }
            else
            {
                Assert.Contains(">=", sql);
                Assert.Contains("<", sql);
            }
        }
    }

    private static List<DateTimeRecord> CreateDateTimeItems()
    {
        DateTime[] dates =
        {
            new(2025, 1, 1),
            new(2025, 2, 3, 13, 40, 5),
            new(2025, 2, 3, 13, 40, 5, 500),
            new(2025, 2, 3, 13, 40, 6),
            new(2025, 3, 1),
            new(2026, 1, 1)
        };

        return dates.Select((date, index) => new DateTimeRecord { CreatedAt = date, OptionalCreatedAt = index == 0 ? null : date }).ToList();
    }

    private static List<DateOnlyRecord> CreateDateOnlyItems()
    {
        DateOnly[] dates =
        {
            new(2024, 12, 31),
            new(2025, 1, 1),
            new(2025, 2, 3),
            new(2025, 2, 4),
            new(2025, 12, 31),
            new(2026, 1, 1)
        };

        return dates.Select((date, index) => new DateOnlyRecord { CreatedDate = date, OptionalCreatedDate = index == 0 ? null : date }).ToList();
    }
}

public sealed class SqliteCommandInterceptor : DbCommandInterceptor
{
    public List<string> Commands { get; } = new();

    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        Commands.Add(command.CommandText);
        return base.ReaderExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        Commands.Add(command.CommandText);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }
}

public sealed class DateQueryContext(DbContextOptions<DateQueryContext> options) : DbContext(options)
{
    public DbSet<DateTimeRecord> DateTimes => Set<DateTimeRecord>();
    public DbSet<DateOnlyRecord> DateOnlyItems => Set<DateOnlyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DateTimeRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<DateOnlyRecord>().HasKey(x => x.Id);

        if (Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
        {
            modelBuilder.Entity<DateTimeRecord>().Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
            modelBuilder.Entity<DateTimeRecord>().Property(x => x.OptionalCreatedAt).HasColumnType("timestamp without time zone");
        }
    }
}

public sealed class DateTimeRecord
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? OptionalCreatedAt { get; set; }
}

public sealed class DateOnlyRecord
{
    public int Id { get; set; }
    public DateOnly CreatedDate { get; set; }
    public DateOnly? OptionalCreatedDate { get; set; }
}
