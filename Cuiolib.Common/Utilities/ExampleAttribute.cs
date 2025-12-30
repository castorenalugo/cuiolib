using System.Reflection;

namespace Cuiolib.Common.Utilities;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ExampleAttribute : Attribute
{
    public object Value { get; }

    public ExampleAttribute(string value)
    {
        Value = value;
    }

    public ExampleAttribute(int value)
    {
        Value = value;
    }
}

public static class ExampleAttributeExtensions
{
    public static object? GetExample(this Type type) => type.GetCustomAttribute<ExampleAttribute>()!.Value;
}

