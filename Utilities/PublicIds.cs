using System.Globalization;

namespace ClothesManager.Api.Utilities;

/// <summary>DB は int。API と QR では R001 / G001 の形式。</summary>
public static class PublicIds
{
    public static string Resident(int id) => $"R{id:D3}";
    public static string Garment(int id) => $"G{id:D3}";

    public static bool TryParseResident(string? code, out int id) =>
        TryParse(code, 'R', out id);

    public static bool TryParseGarment(string? code, out int id) =>
        TryParse(code, 'G', out id);

    private static bool TryParse(string? code, char prefix, out int id)
    {
        id = 0;
        if (string.IsNullOrEmpty(code) || code[0] != prefix)
            return false;
        if (!int.TryParse(code.AsSpan(1), NumberStyles.None,
                CultureInfo.InvariantCulture, out var parsed) || parsed <= 0)
            return false;

        // G1 や G0001 などは拒否し、正規表現 G001 に統一する。
        if (code != $"{prefix}{parsed:D3}") return false;
        id = parsed;
        return true;
    }
}
