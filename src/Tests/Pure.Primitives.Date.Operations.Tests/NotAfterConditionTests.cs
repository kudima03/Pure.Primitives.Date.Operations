using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Materialized.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Date;

namespace Pure.Primitives.Date.Operations.Tests;

public sealed record NotAfterConditionTests
{
    [Fact]
    public void TakesNegativeResultOnUnorderedLast()
    {
        INumber<ushort> year = new UShort(2000);
        INumber<ushort> month = new UShort(2);

        IBool condition = new NotAfterCondition(
            new Date(new UShort(1), month, year),
            new Date(new UShort(3), month, year),
            new Date(new UShort(2), month, year)
        );

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnOrderedRandoms()
    {
        IEnumerable<IDate> randomDates = new RandomDateCollection(new UShort(1000))
            .Select(x => new MaterializedDate(x).Value)
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ThenByDescending(x => x.Day)
            .Select(x => new Date(x));

        IBool condition = new NotAfterCondition(randomDates);

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSameValues()
    {
        IDate date = new CurrentDateSnapshot();

        IBool condition = new NotAfterCondition(date, date, date);
        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnAllAscendingOneSameValue()
    {
        IBool condition = new NotAfterCondition(
            new Date(new UShort(1), new UShort(1), new UShort(2000)),
            new Date(new UShort(1), new UShort(1), new UShort(2001)),
            new Date(new UShort(1), new UShort(1), new UShort(2002)),
            new Date(new UShort(1), new UShort(1), new UShort(2002))
        );

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleElementInCollection()
    {
        IBool condition = new NotAfterCondition(new CurrentDateSnapshot());
        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleMinimumDate()
    {
        IBool condition = new NotAfterCondition(new Date(DateOnly.MinValue));

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleMaximumDate()
    {
        IBool condition = new NotAfterCondition(new Date(DateOnly.MaxValue));

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnMinimumDateFollowedByLaterDate()
    {
        IBool condition = new NotAfterCondition(
            new Date(DateOnly.MinValue),
            new Date(DateOnly.MinValue.AddDays(1))
        );

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnMaximumDateFollowedByEarlierDate()
    {
        IBool condition = new NotAfterCondition(
            new Date(DateOnly.MaxValue),
            new Date(DateOnly.MaxValue.AddDays(-1))
        );

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnTwoMinimumDates()
    {
        IBool condition = new NotAfterCondition(
            new Date(DateOnly.MinValue),
            new Date(DateOnly.MinValue)
        );

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnTwoMaximumDates()
    {
        IBool condition = new NotAfterCondition(
            new Date(DateOnly.MaxValue),
            new Date(DateOnly.MaxValue)
        );

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void EnumeratesValuesOnce()
    {
        int enumerations = 0;

        IEnumerable<IDate> Dates()
        {
            enumerations++;
            yield return new Date(new DateOnly(2000, 1, 2));
            yield return new Date(new DateOnly(2000, 1, 1));
        }

        IBool condition = new NotAfterCondition(Dates());

        Assert.True(condition.BoolValue);
        Assert.Equal(1, enumerations);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyCollection()
    {
        IBool condition = new NotAfterCondition();
        _ = Assert.Throws<ArgumentException>(() => condition.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool condition = new NotAfterCondition();
        _ = Assert.Throws<ArgumentException>(() => condition.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new CurrentDate()).Equals(
                new NotAfterCondition(new CurrentDate())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new CurrentDate()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new CurrentDate()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotAfterCondition(new CurrentDate()).ToString()
        );
    }
}
