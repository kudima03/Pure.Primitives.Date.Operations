using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Materialized.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Date;

namespace Pure.Primitives.Date.Operations.Tests;

public sealed record AfterConditionTests
{
    [Fact]
    public void TakesNegativeResultOnUnOrderedLast()
    {
        INumber<ushort> year = new UShort(2000);
        INumber<ushort> month = new UShort(2);

        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(4), month, year),
            new Date(new UShort(2), month, year),
            new Date(new UShort(3), month, year)
        );

        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnOrderedRandoms()
    {
        IEnumerable<IDate> randomDates = new RandomDateCollection(new UShort(1000))
            .Select(x => new MaterializedDate(x).Value)
            .Distinct()
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ThenBy(x => x.Day)
            .Select(x => new Date(x));

        IBool isAfter = new AfterCondition(randomDates);

        Assert.True(isAfter.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnSameValues()
    {
        IDate date = new CurrentDateSnapshot();

        IBool isGreaterThan = new AfterCondition(date, date, date);
        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllAscendingAndDescendingDays()
    {
        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(3), new UShort(1), new UShort(2000)),
            new Date(new UShort(2), new UShort(2), new UShort(2001)),
            new Date(new UShort(1), new UShort(3), new UShort(2002))
        );

        Assert.True(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllAscendingAndDescendingMonths()
    {
        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), new UShort(3), new UShort(2000)),
            new Date(new UShort(2), new UShort(2), new UShort(2001)),
            new Date(new UShort(3), new UShort(1), new UShort(2002))
        );

        Assert.True(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllAscendingAndDescendingYears()
    {
        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), new UShort(1), new UShort(2002)),
            new Date(new UShort(2), new UShort(2), new UShort(2001)),
            new Date(new UShort(3), new UShort(3), new UShort(2000))
        );

        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingDays()
    {
        INumber<ushort> year = new UShort(2000);
        INumber<ushort> month = new UShort(2);

        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), month, year),
            new Date(new UShort(2), month, year),
            new Date(new UShort(3), month, year)
        );

        Assert.True(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingMonths()
    {
        INumber<ushort> year = new UShort(2000);

        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), new UShort(1), year),
            new Date(new UShort(1), new UShort(2), year),
            new Date(new UShort(1), new UShort(3), year)
        );

        Assert.True(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingYears()
    {
        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), new UShort(1), new UShort(2000)),
            new Date(new UShort(1), new UShort(1), new UShort(2001)),
            new Date(new UShort(1), new UShort(1), new UShort(2002))
        );

        Assert.True(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescendingDays()
    {
        INumber<ushort> year = new UShort(2000);
        INumber<ushort> month = new UShort(2);

        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(3), month, year),
            new Date(new UShort(2), month, year),
            new Date(new UShort(1), month, year)
        );

        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescendingMonths()
    {
        INumber<ushort> year = new UShort(2000);

        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), new UShort(3), year),
            new Date(new UShort(1), new UShort(2), year),
            new Date(new UShort(1), new UShort(1), year)
        );

        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescendingYears()
    {
        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), new UShort(1), new UShort(2003)),
            new Date(new UShort(1), new UShort(1), new UShort(2002)),
            new Date(new UShort(1), new UShort(1), new UShort(2001))
        );

        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllAscendingOneSameValue()
    {
        IBool isGreaterThan = new AfterCondition(
            new Date(new UShort(1), new UShort(1), new UShort(2000)),
            new Date(new UShort(1), new UShort(1), new UShort(2001)),
            new Date(new UShort(1), new UShort(1), new UShort(2002)),
            new Date(new UShort(1), new UShort(1), new UShort(2002))
        );

        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleElementInCollection()
    {
        IBool isGreaterThan = new AfterCondition(new CurrentDateSnapshot());
        Assert.True(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleMinimumDate()
    {
        IBool condition = new AfterCondition(new Date(DateOnly.MinValue));

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleMaximumDate()
    {
        IBool condition = new AfterCondition(new Date(DateOnly.MaxValue));

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnMinimumDateFollowedByLaterDate()
    {
        IBool condition = new AfterCondition(
            new Date(DateOnly.MinValue),
            new Date(DateOnly.MinValue.AddDays(1))
        );

        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnMaximumDateFollowedByEarlierDate()
    {
        IBool condition = new AfterCondition(
            new Date(DateOnly.MaxValue),
            new Date(DateOnly.MaxValue.AddDays(-1))
        );

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnTwoMinimumDates()
    {
        IBool condition = new AfterCondition(
            new Date(DateOnly.MinValue),
            new Date(DateOnly.MinValue)
        );

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnTwoMaximumDates()
    {
        IBool condition = new AfterCondition(
            new Date(DateOnly.MaxValue),
            new Date(DateOnly.MaxValue)
        );

        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void EnumeratesValuesOnce()
    {
        int enumerations = 0;

        IEnumerable<IDate> Dates()
        {
            enumerations++;
            yield return new Date(new DateOnly(2000, 1, 1));
            yield return new Date(new DateOnly(2000, 1, 2));
        }

        IBool condition = new AfterCondition(Dates());

        Assert.True(condition.BoolValue);
        Assert.Equal(1, enumerations);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyCollection()
    {
        IBool isGreaterThan = new AfterCondition();
        _ = Assert.Throws<ArgumentException>(() => isGreaterThan.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new AfterCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new CurrentDate()).Equals(
                new AfterCondition(new CurrentDate())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new CurrentDate()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new CurrentDate()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new AfterCondition(new CurrentDate()).ToString()
        );
    }
}
