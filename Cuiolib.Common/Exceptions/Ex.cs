namespace Cuiolib.Common.Exceptions;

public class Ex : Exception
{
    public ExType Type { get; private set; }
    public Enum? Code { get; private set; }

    public Ex(ExType type, string message, Enum code) :base(message)
    {
        Type = type;
        Code = code;
    }

    public Ex(ExType type, string message) : base(message) => Type = type;
}
