namespace Showroom.Models;

public sealed class Category : AuditableEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<Motorcycle> Motorcycles { get; set; } = [];
}
