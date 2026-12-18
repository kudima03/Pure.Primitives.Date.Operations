using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Number;
using Pure.Primitives.Random.Date;

namespace Pure.Primitives.Date.Operations.Tests;

public sealed record NotNotEqualConditionTests
{
    [Fact]
    public void TakesNegativeResultOnSameValues()
    {
        IDate date = new CurrentDateSnapshot();

        IBool equality = new NotEqualCondition(date, date, date, date, date);

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnTwoSameValues()
    {
        IDate date = new CurrentDateSnapshot();

        IBool equality = new NotEqualCondition(date, date);

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDifferentValues()
    {
        IBool equality = new NotEqualCondition(new RandomDateCollection(new UShort(10)));

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnAllSameOneDifferentValue()
    {
        IDate date = new CurrentDateSnapshot();

        IBool equality = new NotEqualCondition(
            date,
            date,
            date,
            date,
            date,
            new RandomDate()
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ProduceFalseOnSingleElementInCollection()
    {
        IBool equality = new NotEqualCondition(new CurrentDateSnapshot());
        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new NotEqualCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new CurrentDate()).Equals(
                new NotEqualCondition(new CurrentDate())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new CurrentDate()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new CurrentDate()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new CurrentDate()).ToString()
        );
    }
}
