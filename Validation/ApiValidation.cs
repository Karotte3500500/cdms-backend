using ClothesManager.Api.Contracts;
using ClothesManager.Api.Models;

namespace ClothesManager.Api.Validation;

public static class ApiValidation
{
    public const int NameMax = 100;
    public const int CategoryMax = 50;
    public const int NoteMax = 500;
    public const long PhotoMaxBytes = 5 * 1024 * 1024;

    public static Dictionary<string, string[]> Resident(CreateResidentRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        RequiredText(errors, "name", request.Name, NameMax);
        OptionalText(errors, "note", request.Note, NoteMax);
        return errors;
    }

    public static Dictionary<string, string[]> Garment(
        string? name, string? category, string? note, string? status)
    {
        var errors = new Dictionary<string, string[]>();
        RequiredText(errors, "name", name, NameMax);
        RequiredText(errors, "category", category, CategoryMax);
        OptionalText(errors, "note", note, NoteMax);
        if (status is not null && !GarmentStatus.IsValid(status))
            errors["status"] = ["有効な状態を指定してください。"];
        return errors;
    }

    public static Dictionary<string, string[]> Status(ChangeGarmentStatusRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (!GarmentStatus.IsValid(request.Status))
            errors["status"] = ["有効な状態を指定してください。"];
        return errors;
    }

    // 写真のサイズ・拡張子・実際のファイル署名は別途ファイル受信時に検証する。
    // ContentType と FileName はブラウザからの申告であり、それだけを信用しない。
    private static void RequiredText(
        Dictionary<string, string[]> errors, string key, string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
            errors[key] = ["必須項目です。"];
        else if (value.Trim().Length > max)
            errors[key] = [$"{max}文字以内で入力してください。"];
    }

    private static void OptionalText(
        Dictionary<string, string[]> errors, string key, string? value, int max)
    {
        if (value is not null && value.Trim().Length > max)
            errors[key] = [$"{max}文字以内で入力してください。"];
    }
}
