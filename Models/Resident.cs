namespace ClothesManager.Api.Models;

public sealed class Resident
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Note { get; set; }

    public List<Garment> Garments { get; set; } = new();
}
