namespace Showroom.Models;

public sealed class MotorcycleImage : AuditableEntity
{
    public Guid MotorcycleId { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public string AltText { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsPrimary { get; set; }

    public Motorcycle Motorcycle { get; set; } = null!;
}
