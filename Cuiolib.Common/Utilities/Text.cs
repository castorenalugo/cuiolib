using Cuiolib.Common.Exceptions;

namespace Cuiolib.Common.Utilities;

// Subclasses must set their own [Example] if this is not valid for them.
[Example("a")]
public abstract class Text
{
    public string Value { get; }
    public int MaxLength { get; }
    public int? MinLength { get; }

    protected Text(string value, int maxLength, int? minLength = null)
    {
        var name = GetType().Name;

        if (value is null)
            throw new Ex(ExType.Validation, $"{name} is null.");

        if (minLength is not null && value!.Length < minLength)
            throw new Ex(ExType.Validation, $"{name} must be at least {minLength} character.");

        if (value!.Length > maxLength)
            throw new Ex(ExType.Validation, $"{name} must be at most {maxLength} characters.");

        Value = value;
        MaxLength = maxLength;
        MinLength = minLength;
    }

    public override string ToString() => Value;
    //public override bool Equals(object? obj) => 
    public override int GetHashCode() => Value.GetHashCode();

    public static implicit operator string(Text text) => text.Value;

    //try create out
}

