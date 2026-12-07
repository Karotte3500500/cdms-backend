using Microsoft.AspNetCore.Http;

namespace ClothesManager.Api.Contracts;

// 入居者詳細の衣類一覧
public sealed record GarmentSummaryResponse(
    string Id, string Name, string Category, string Status, string? PhotoUrl);

// 履歴は変更不能: eventId は必要になるまで公開しない
public sealed record GarmentHistoryResponse(
    string? FromStatus, string ToStatus, DateTime ChangedAtUtc);

// GET /api/garments/{id} と更新・登録成功後の返却値
public sealed record GarmentDetailResponse(
    string Id,
    string Name,
    string Category,
    string? Note,
    string Status,
    string? PhotoUrl,
    DateTime CreatedAtUtc,
    ResidentSummaryResponse Resident,
    IReadOnlyList<GarmentHistoryResponse> History);

// multipart/form-data 用。Endpoint 側では [FromForm] で束縛する。
// 画像なしを許可し、React はプレースホルダーで表示する。
public sealed class CreateGarmentFormRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string Status { get; set; } = "stored";
    public IFormFile? Photo { get; set; }
}

// PATCH はフォーム上の文字列項目全体を送る方式。
// Photo 未送信 = 画像は変更しない。Note 空文字 = メモを消す。
// 状態や所有者は変更しない。状態変更専用 API を利用する。
public sealed class EditGarmentFormRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Note { get; set; }
    public IFormFile? Photo { get; set; }
}

public sealed record ChangeGarmentStatusRequest(string Status);
