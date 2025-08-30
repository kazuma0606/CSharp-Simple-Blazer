MiniKanban (Blazor + MudBlazor)
================================

小さなKanbanボードのデモアプリです。.NET 8 Blazor Web App と MudBlazor を使用し、ダーク基調の美しいUIを目指しています。

機能
- 3カラム: To Do / Doing / Done
- Drag & Drop によるカード移動
- カードの追加・編集・削除（ダイアログ）
- ダークテーマ（DeepPurple × Cyan アクセント）

セットアップ
1. .NET 8 SDK をインストール
2. 依存パッケージの復元と起動
   - `cd MiniKanban`
   - `dotnet restore`
   - `dotnet run`
3. ブラウザで表示（起動時に表示される URL）

主なファイル
- `Program.cs`: Razor Components + MudBlazor のサービス登録
- `Components/Layout/MainLayout.razor`: レイアウト、Mudテーマ、AppBar/Drawer
- `Components/Pages/Kanban.razor`: Kanban ボード本体
- `Components/Dialogs/EditDialog.razor`: カード追加/編集ダイアログ
- `Services/KanbanService.cs`: インメモリのボード状態
- `wwwroot/app.css`: ダークスタイルのアクセント

メモ
- `MudBlazor` 静的資産（CSS/JS）は `MainLayout.razor` の `<HeadContent>` で参照しています。
- Drag & Drop のイベント引数（`MudItemDropInfo<T>`）のプロパティ名は MudBlazor バージョンにより差異がある場合があります。ビルドエラー時は `SourceZoneIdentifier`/`ZoneIdentifier`/`Index` などの名称を IDE の候補から調整してください。

