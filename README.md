# CDMS バックエンド

入居者と衣類を管理する ASP.NET Core API です。データベースには SQLite を使用します。

## 起動方法

.NET 10 SDK と `dotnet-ef` を用意し、このディレクトリで実行します。

```bash
dotnet ef database update
dotnet run --launch-profile http
```

起動後は `http://localhost:5297` でアクセスできます。SQLite のファイルは `clothes.db`、アップロードした写真は `data/photos/` に保存されます。

## 主な API

| メソッド | パス | 内容 |
| --- | --- | --- |
| GET / POST | `/api/residents` | 入居者の一覧・登録 |
| GET | `/api/residents/{id}` | 入居者の詳細と衣類一覧 |
| POST | `/api/residents/{id}/garments` | 衣類の登録 |
| GET / PATCH | `/api/garments/{id}` | 衣類の詳細・編集 |
| POST | `/api/garments/{id}/status` | 衣類の状態変更 |
| GET | `/api/garments/{id}/photo` | 写真の取得 |

衣類の登録・編集は `multipart/form-data` を使用します。フォームを送る際は、`GET /api/residents` で取得した Cookie と `X-CSRF-TOKEN` ヘッダーの値を送信してください。
