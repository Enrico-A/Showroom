namespace Showroom.Models;

public sealed class Motorcycle : AuditableEntity
{
    public Guid BrandId { get; set; }

    public Guid CategoryId { get; set; }

    public string ModelName { get; set; } = string.Empty;

    public string? Version { get; set; }

    public int ModelYear { get; set; }

    public int? EngineDisplacementCc { get; set; }

    public int? PowerHp { get; set; }

    public int? MileageKm { get; set; }

    public InventoryCondition Condition { get; set; } = InventoryCondition.New;

    public decimal? Price { get; set; }

    public AvailabilityStatus AvailabilityStatus { get; set; } = AvailabilityStatus.Available;

    public string? Description { get; set; }

    public string? TechnicalSpecifications { get; set; }

    public bool IsFeatured { get; set; }

    public Brand Brand { get; set; } = null!;

    public Category Category { get; set; } = null!;

    public ICollection<MotorcycleImage> Images { get; set; } = [];
}
