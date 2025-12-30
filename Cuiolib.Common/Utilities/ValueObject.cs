namespace Cuiolib.Common.Utilities;

public static class ValueObject
{
    public static object CreateInstance(Type type)
    {
        if (type.IsText())
        {
            var value = type.GetExample() ?? typeof(Text).GetExample();
            return Activator.CreateInstance(type, value!)!;
        }
        else if (type.IsNumber())
        {
            var value = type.GetExample() ?? typeof(Number).GetExample();
            return Activator.CreateInstance(type, value!)!;
        }
        else
        {
            Console.WriteLine("UNEXPECTED " + type.Name);
            throw new ArgumentException($"Type {type.Name} must be a subclass of either {nameof(Text)} or {nameof(Number)}.");
        }
    }

    public static bool IsText(this Type type) => typeof(Text).IsAssignableFrom(type);

    public static bool IsNumber(this Type type) => typeof(Number).IsAssignableFrom(type);
}
