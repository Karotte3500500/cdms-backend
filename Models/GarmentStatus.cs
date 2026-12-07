namespace ClothesManager.Api.Models;

public static class GarmentStatus
{
    public const string Stored = "stored";
    public const string Washing = "washing";
    public const string Ready = "ready";
    public const string Missing = "missing";

    public static readonly string[] All = [Stored, Washing, Ready, Missing];

    public static bool IsValid(string? value) =>
        value is not null && All.Contains(value, StringComparer.Ordinal);
}
