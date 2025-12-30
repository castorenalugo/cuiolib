namespace Cuiolib.Common.Utilities;

public class BaseEntity
{
    public required Guid Id { get; init; }
    public bool Deleted { get; set; }
}
