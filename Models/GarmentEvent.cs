namespace ClothesManager.Api.Models;

public sealed class GarmentEvent
{
    public int Id { get; set; }
    public int GarmentId { get; set; }
    public Garment Garment { get; set; } = null!;

    // NULL for the initial registration event.
    public string? FromStatus { get; set; }
    public string ToStatus { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; }
}
