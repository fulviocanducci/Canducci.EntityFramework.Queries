using Canducci.EntityFramework.Queries.Date;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using Testcontainers.MsSql;
using Testcontainers.MySql;
using Testcontainers.PostgreSql;

namespace Canducci.EntityFramework.Queries.TestIntegration;

public sealed class WhereDateDatabaseIntegrationTests
{
    [Fact]
    public async Task SqlServer_ExecutesWhereDateQueriesAgainstDatabase()
    {
        await using var container = new MsSqlBuilder()
            .WithPassword("TestPassword123!")
            .Build();

        await container.StartAsync();

        CommandParameterInterceptor interceptor = new();
        DbContextOptions<DateQueryIntegrationContext> options = new DbContextOptionsBuilder<DateQueryIntegrationContext>()
            .UseSqlServer(container.GetConnectionString())
            .AddInterceptors(interceptor)
            .Options;

        await AssertQueriesAsync(options, interceptor);
    }

    [Fact]
    public async Task MySql_ExecutesWhereDateQueriesAgainstDatabase()
    {
        await using var container = new MySqlBuilder()
            .WithDatabase("datequeries")
            .WithUsername("test")
            .WithPassword("TestPassword123!")
            .Build();

        await container.StartAsync();

        CommandParameterInterceptor interceptor = new();
        DbContextOptions<DateQueryIntegrationContext> options = new DbContextOptionsBuilder<DateQueryIntegrationContext>()
            .UseMySQL(container.GetConnectionString())
            .AddInterceptors(interceptor)
            .Options;

        await AssertQueriesAsync(options, interceptor);
    }

    [Fact]
    public async Task PostgreSql_ExecutesWhereDateQueriesAgainstDatabase()
    {
        await using var container = new PostgreSqlBuilder()
            .WithDatabase("datequeries")
            .WithUsername("postgres")
            .WithPassword("TestPassword123!")
            .Build();

        await container.StartAsync();

        CommandParameterInterceptor interceptor = new();
        DbContextOptions<DateQueryIntegrationContext> options = new DbContextOptionsBuilder<DateQueryIntegrationContext>()
            .UseNpgsql(container.GetConnectionString())
            .AddInterceptors(interceptor)
            .Options;

        await AssertQueriesAsync(options, interceptor);
    }

    private static async Task AssertQueriesAsync(DbContextOptions<DateQueryIntegrationContext> options, CommandParameterInterceptor interceptor)
    {
        await using DateQueryIntegrationContext context = new(options);

        await context.Database.EnsureCreatedAsync();

        context.DateTimes.AddRange(
            new DateTimeRecord { Id = 1, CreatedAt = new DateTime(2025, 2, 2, 23, 59, 59), OptionalCreatedAt = new DateTime(2025, 2, 2, 23, 59, 59) },
            new DateTimeRecord { Id = 2, CreatedAt = new DateTime(2025, 2, 3), OptionalCreatedAt = new DateTime(2025, 2, 3) },
            new DateTimeRecord { Id = 3, CreatedAt = new DateTime(2025, 2, 3, 12, 30, 0), OptionalCreatedAt = new DateTime(2025, 2, 3, 12, 30, 0) },
            new DateTimeRecord { Id = 4, CreatedAt = new DateTime(2025, 2, 4), OptionalCreatedAt = null },
            new DateTimeRecord { Id = 5, CreatedAt = new DateTime(2026, 1, 1), OptionalCreatedAt = new DateTime(2026, 1, 1) });

        context.DateOnlyItems.AddRange(
            new DateOnlyRecord { Id = 1, CreatedDate = new DateOnly(2025, 2, 2), OptionalCreatedDate = null },
            new DateOnlyRecord { Id = 2, CreatedDate = new DateOnly(2025, 2, 3), OptionalCreatedDate = new DateOnly(2025, 2, 3) },
            new DateOnlyRecord { Id = 3, CreatedDate = new DateOnly(2025, 2, 4), OptionalCreatedDate = new DateOnly(2025, 2, 4) },
            new DateOnlyRecord { Id = 4, CreatedDate = new DateOnly(2026, 1, 1), OptionalCreatedDate = new DateOnly(2026, 1, 1) });

        await context.SaveChangesAsync();


        DateTime exactDateTimeValue = new DateTime(2025, 2, 3, 12, 30, 0);
        List<DateTimeRecord> exactDateTime = await context.DateTimes
            .WhereDate(x => x.CreatedAt, exactDateTimeValue)
            .ToListAsync();

        Assert.Single(exactDateTime);
        Assert.Equal(3, exactDateTime[0].Id);
        AssertSqlParametersWereUsed(interceptor);

        List<DateTimeRecord> exactNullableDateTime = await context.DateTimes
            .WhereDate(x => x.OptionalCreatedAt, exactDateTimeValue)
            .ToListAsync();

        Assert.Single(exactNullableDateTime);
        Assert.Equal(3, exactNullableDateTime[0].Id);
        AssertSqlParametersWereUsed(interceptor);

        List<DateTimeRecord> dateTimeDay = await context.DateTimes
            .WhereDate(x => x.CreatedAt, 3, 2, 2025)
            .OrderBy(x => x.Id)
            .ToListAsync();

        Assert.Equal(new[] { 2, 3 }, dateTimeDay.Select(x => x.Id));
        AssertSqlParametersWereUsed(interceptor);

        List<DateTimeRecord> dateTimeYear = await context.DateTimes
            .WhereDate(x => x.CreatedAt, 2025)
            .ToListAsync();

        Assert.Equal(4, dateTimeYear.Count);
        AssertSqlParametersWereUsed(interceptor);

        List<DateTimeRecord> nullableDateTimeDay = await context.DateTimes
            .WhereDate(x => x.OptionalCreatedAt, 3, 2, 2025)
            .ToListAsync();

        Assert.Equal(2, nullableDateTimeDay.Count);
        AssertSqlParametersWereUsed(interceptor);


        DateOnly exactDateOnlyValue = new DateOnly(2025, 2, 3);
        List<DateOnlyRecord> exactDateOnly = await context.DateOnlyItems
            .WhereDate(x => x.CreatedDate, exactDateOnlyValue)
            .ToListAsync();

        Assert.Single(exactDateOnly);
        Assert.Equal(2, exactDateOnly[0].Id);
        AssertSqlParametersWereUsed(interceptor);

        List<DateOnlyRecord> exactNullableDateOnly = await context.DateOnlyItems
            .WhereDate(x => x.OptionalCreatedDate, exactDateOnlyValue)
            .ToListAsync();

        Assert.Single(exactNullableDateOnly);
        Assert.Equal(2, exactNullableDateOnly[0].Id);
        AssertSqlParametersWereUsed(interceptor);

        List<DateOnlyRecord> dateOnlyDay = await context.DateOnlyItems
            .WhereDate(x => x.CreatedDate, 3, 2, 2025)
            .ToListAsync();

        Assert.Single(dateOnlyDay);
        Assert.Equal(2, dateOnlyDay[0].Id);
        AssertSqlParametersWereUsed(interceptor);

        List<DateOnlyRecord> dateOnlyYear = await context.DateOnlyItems
            .WhereDate(x => x.CreatedDate, 2025)
            .ToListAsync();

        Assert.Equal(3, dateOnlyYear.Count);
        AssertSqlParametersWereUsed(interceptor);

        List<DateOnlyRecord> nullableDateOnlyYear = await context.DateOnlyItems
            .WhereDate(x => x.OptionalCreatedDate, 2025)
            .ToListAsync();

        Assert.Equal(2, nullableDateOnlyYear.Count);
        AssertSqlParametersWereUsed(interceptor);
    }
    private static void AssertSqlParametersWereUsed(CommandParameterInterceptor interceptor)
    {
        Assert.NotEmpty(interceptor.LastParameterNames);
        Assert.False(string.IsNullOrWhiteSpace(interceptor.LastCommandText));

        foreach (string parameterName in interceptor.LastParameterNames)
        {
            string normalizedParameterName = parameterName.TrimStart('@', ':', '?', ' : DbCommandInterceptor
{
    public int LastParameterCount { get; private set; }
    public string LastCommandText { get; private set; } = string.Empty;
    public IReadOnlyList<string> LastParameterNames { get; private set; } = Array.Empty<string>();

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        LastParameterCount = command.Parameters.Count;
        LastCommandText = command.CommandText;
        LastParameterNames = command.Parameters.Cast<DbParameter>().Select(parameter => parameter.ParameterName).ToArray();
        return new ValueTask<InterceptionResult<DbDataReader>>(result);
    }
}

public sealed class DateQueryIntegrationContext(DbContextOptions<DateQueryIntegrationContext> options) : DbContext(options)
{
    public DbSet<DateTimeRecord> DateTimes => Set<DateTimeRecord>();
    public DbSet<DateOnlyRecord> DateOnlyItems => Set<DateOnlyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DateTimeRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<DateTimeRecord>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<DateOnlyRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<DateOnlyRecord>().Property(x => x.Id).ValueGeneratedNever();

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
);
            Assert.Contains(normalizedParameterName, interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
        }

        Assert.DoesNotContain("2025-02-03", interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("2025-01-01", interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("2026-01-01", interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
    }

}

public sealed class CommandParameterInterceptor : DbCommandInterceptor
{
    public int LastParameterCount { get; private set; }
    public string LastCommandText { get; private set; } = string.Empty;
    public IReadOnlyList<string> LastParameterNames { get; private set; } = Array.Empty<string>();

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        LastParameterCount = command.Parameters.Count;
        LastCommandText = command.CommandText;
        LastParameterNames = command.Parameters.Cast<DbParameter>().Select(parameter => parameter.ParameterName).ToArray();
        return new ValueTask<InterceptionResult<DbDataReader>>(result);
    }
}

public sealed class DateQueryIntegrationContext(DbContextOptions<DateQueryIntegrationContext> options) : DbContext(options)
{
    public DbSet<DateTimeRecord> DateTimes => Set<DateTimeRecord>();
    public DbSet<DateOnlyRecord> DateOnlyItems => Set<DateOnlyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DateTimeRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<DateTimeRecord>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<DateOnlyRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<DateOnlyRecord>().Property(x => x.Id).ValueGeneratedNever();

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
);
            Assert.Contains(normalizedParameterName, interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
        }

        Assert.DoesNotContain("2025-02-03", interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("2025-01-01", interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("2026-01-01", interceptor.LastCommandText, StringComparison.OrdinalIgnoreCase);
    }

}

public sealed class CommandParameterInterceptor : DbCommandInterceptor
{
    public int LastParameterCount { get; private set; }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        LastParameterCount = command.Parameters.Count;
        return new ValueTask<InterceptionResult<DbDataReader>>(result);
    }
}

public sealed class DateQueryIntegrationContext(DbContextOptions<DateQueryIntegrationContext> options) : DbContext(options)
{
    public DbSet<DateTimeRecord> DateTimes => Set<DateTimeRecord>();
    public DbSet<DateOnlyRecord> DateOnlyItems => Set<DateOnlyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DateTimeRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<DateTimeRecord>().Property(x => x.Id).ValueGeneratedNever();
        modelBuilder.Entity<DateOnlyRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<DateOnlyRecord>().Property(x => x.Id).ValueGeneratedNever();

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
