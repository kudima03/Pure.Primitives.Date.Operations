using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Date;

namespace Pure.Primitives.Date.Operations;

public sealed record NotBeforeCondition : IBool
{
    private readonly IEnumerable<IDate> _values;

    public NotBeforeCondition(params IEnumerable<IDate> values)
    {
        _values = values;
    }

    public bool BoolValue
    {
        get
        {
            IEnumerable<DateOnly> dates = _values.Select(x => new DateOnly(
                x.Year.NumberValue,
                x.Month.NumberValue,
                x.Day.NumberValue
            ));

            using IEnumerator<DateOnly> enumerator = dates.GetEnumerator();

            if (!enumerator.MoveNext())
            {
                throw new ArgumentException();
            }

            DateOnly previous = enumerator.Current;

            while (enumerator.MoveNext())
            {
                if (previous > enumerator.Current)
                {
                    return false;
                }

                previous = enumerator.Current;
            }

            return true;
        }
    }

    public bool Equals(NotBeforeCondition? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
