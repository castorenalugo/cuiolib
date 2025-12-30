using Cuiolib.Common.Exceptions;

namespace Cuiolib.Common.Utilities;

// Subclasses must set their own [Example] if this is not valid for them.
[Example(0)]
public abstract class Number
{
    public int Value { get; }
    public int Min { get; }
    public int? Max { get; }

    public Number(int value, int minValue = 0, int? maxValue = null)
    {
        var name = GetType().Name;

        if (value < minValue)
            throw new Ex(ExType.Validation, $"{name} must be greater or equal than {minValue}.");

        if (maxValue != null && value > maxValue)
            throw new Ex(ExType.Validation, $"{name} must be less or equal than {maxValue}.");

        Value = value;
        Min = minValue;
        Max = maxValue;
    }

    public static implicit operator int(Number number) => number.Value;
    public override string ToString() => Value.ToString();
    public override int GetHashCode() => Value.GetHashCode();
}
