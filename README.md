# Canducci.EntityFramework.Queries

Composable LINQ query extensions for .NET applications.

## Target frameworks

- .NET Standard 2.0
- .NET Standard 2.1
- .NET 6.0

## WhereDate

Import the date extensions namespace:

```csharp
using Canducci.EntityFramework.Queries.Date;
```

The `WhereDate` extension filters an `IQueryable<TEntity>` by date values or calendar components. It builds expression trees and keeps filtering in the query provider; it does not materialize the query.

### DateTime

```csharp
query.WhereDate(x => x.CreatedAt, new DateTime(2025, 2, 3, 13, 40, 5)); // Exact date and time.
query.WhereDate(x => x.CreatedAt, 2025); // Entire year.
query.WhereDate(x => x.CreatedAt, 2, 2025); // February 2025.
query.WhereDate(x => x.CreatedAt, 3, 2, 2025); // February 3, 2025.
query.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13); // The 13th hour.
query.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13, 40); // The 13:40 minute.
query.WhereDate(x => x.CreatedAt, 3, 2, 2025, 13, 40, 5); // The 13:40:05 second.
```

Nullable `DateTime?` properties are also supported.

### DateOnly

`DateOnly` and `DateOnly?` are supported on the .NET 6.0 target.

```csharp
query.WhereDate(x => x.CreatedDate, new DateOnly(2025, 2, 3)); // Exact date.
query.WhereDate(x => x.CreatedDate, 2025); // Entire year.
query.WhereDate(x => x.CreatedDate, 2, 2025); // February 2025.
query.WhereDate(x => x.CreatedDate, 3, 2, 2025); // February 3, 2025.
```

### Explicit ranges

Ranges use an inclusive start and an exclusive end:

```csharp
query.WhereDate(x => x.CreatedAt, startDateTime, endDateTime);
query.WhereDate(x => x.CreatedDate, startDateOnly, endDateOnly);
```

The end value must be greater than the start value. Calendar-component overloads build range predicates using direct comparisons against the property, which avoids applying date-part functions to the database column.

## Database integration tests

The `Canducci.EntityFramework.Queries.TestIntegration` project executes LINQ queries against real database engines using Testcontainers for .NET. Docker must be running before executing these tests.

The integration suite currently covers:

- SQL Server
- MySQL
- PostgreSQL

Each test starts its own database container, creates the schema, inserts representative `DateTime` and `DateOnly` rows, executes `WhereDate` queries, validates the returned records, and disposes the container.

Run the integration tests:

```bash
dotnet test Canducci.EntityFramework.Queries/Canducci.EntityFramework.Queries.TestIntegration/Canducci.EntityFramework.Queries.TestIntegration.csproj --configuration Release
```

The GitHub Actions workflow runs unit tests and database integration tests separately. Oracle remains covered by provider SQL translation tests; it is not part of the Testcontainers runtime suite.

## License

See [LICENSE](LICENSE) if present.
