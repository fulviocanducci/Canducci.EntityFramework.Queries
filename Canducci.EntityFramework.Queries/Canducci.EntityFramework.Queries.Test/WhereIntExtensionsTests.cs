using Canducci.EntityFramework.Queries.Int;

namespace Canducci.EntityFramework.Queries.Test;

public class WhereIntExtensionsTests
{
    [Fact]
    public void WhereInt_WithValue_FiltersByExactInteger()
    {
        IQueryable<IntRecord> source = new[]
        {
            new IntRecord { Id = 1, Value = 10 },
            new IntRecord { Id = 2, Value = 20 },
            new IntRecord { Id = 3, Value = 30 }
        }.AsQueryable();

        List<IntRecord> result = source.WhereInt(x => x.Value, 20).ToList();

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public void WhereInt_WithRange_FiltersInclusively()
    {
        IQueryable<IntRecord> source = new[]
        {
            new IntRecord { Id = 1, Value = 10 },
            new IntRecord { Id = 2, Value = 20 },
            new IntRecord { Id = 3, Value = 30 }
        }.AsQueryable();

        List<IntRecord> result = source.WhereInt(x => x.Value, 10, 20).ToList();

        Assert.Equal(new[] { 1, 2 }, result.Select(x => x.Id));
    }

    [Fact]
    public void WhereInt_WithNullableValue_FiltersByExactInteger()
    {
        IQueryable<IntRecord> source = new[]
        {
            new IntRecord { Id = 1, OptionalValue = 10 },
            new IntRecord { Id = 2, OptionalValue = null },
            new IntRecord { Id = 3, OptionalValue = 20 }
        }.AsQueryable();

        List<IntRecord> result = source.WhereInt(x => x.OptionalValue, 20).ToList();

        Assert.Single(result);
        Assert.Equal(3, result[0].Id);
    }

    [Fact]
    public void WhereInt_WithNullableRange_FiltersInclusively()
    {
        IQueryable<IntRecord> source = new[]
        {
            new IntRecord { Id = 1, OptionalValue = 10 },
            new IntRecord { Id = 2, OptionalValue = null },
            new IntRecord { Id = 3, OptionalValue = 20 },
            new IntRecord { Id = 4, OptionalValue = 30 }
        }.AsQueryable();

        List<IntRecord> result = source.WhereInt(x => x.OptionalValue, 10, 20).ToList();

        Assert.Equal(new[] { 1, 3 }, result.Select(x => x.Id));
    }

    [Fact]
    public void WhereInt_WithInvalidRange_ThrowsArgumentException()
    {
        IQueryable<IntRecord> source = Array.Empty<IntRecord>().AsQueryable();

        Assert.Throws<ArgumentException>(() => source.WhereInt(x => x.Value, 20, 10));
    }

    private sealed class IntRecord
    {
        public int Id { get; set; }
        public int Value { get; set; }
        public int? OptionalValue { get; set; }
    }
}
