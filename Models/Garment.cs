namespace ClothesManager.Api.Models;

public sealed class Garment
{
    public int Id { get; set; }
    public int ResidentId { get; set; }
    public Resident Resident { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string? PhotoFilename { get; set; }

    public string Status { get; set; } = GarmentStatus.Stored;
    public DateTime CreatedAtUtc { get; set; }

    public List<GarmentEvent> Events { get; set; } = new();
}
