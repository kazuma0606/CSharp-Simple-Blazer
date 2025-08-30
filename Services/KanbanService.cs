using MudBlazor;
using MiniKanban.Models;

namespace MiniKanban.Services;

public class KanbanService
{
    public List<KanbanColumn> Columns { get; } = new()
    {
        new KanbanColumn
        {
            Key = "todo",
            Title = "To Do",
            Items = new()
            {
                new KanbanItem{ Title = "プロジェクト初期化", Description = ".NET 8 + MudBlazor セットアップ", Color = Color.Primary, Tags = new[]{"setup"}},
                new KanbanItem{ Title = "UIテーマ", Description = "ダークテーマの調整", Color = Color.Secondary, Tags = new[]{"ui","theme"}},
            }
        },
        new KanbanColumn { Key = "doing", Title = "Doing", Items = new() {
            new KanbanItem{ Title = "ドラッグ&ドロップ", Description = "MudDropZone の組込み", Color = Color.Info, Tags = new[]{"dnd"}},
        }},
        new KanbanColumn { Key = "done", Title = "Done", Items = new() {
            new KanbanItem{ Title = "骨組みページ", Description = "Kanban ボードの雛形", Color = Color.Success },
        }},
    };

    public KanbanColumn? GetColumn(string key) => Columns.FirstOrDefault(c => c.Key == key);

    public void MoveItem(Guid itemId, string fromKey, string toKey, int toIndex)
    {
        if (fromKey == toKey) return;
        var from = GetColumn(fromKey);
        var to = GetColumn(toKey);
        if (from is null || to is null) return;

        var item = from.Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null) return;

        from.Items.Remove(item);
        toIndex = Math.Clamp(toIndex, 0, to.Items.Count);
        to.Items.Insert(toIndex, item);
    }

    public void AddItem(string toKey, KanbanItem item)
    {
        GetColumn(toKey)?.Items.Add(item);
    }

    public void UpdateItem(KanbanItem item)
    {
        // No-op for in-memory; items are reference types in lists
    }

    public void DeleteItem(string fromKey, Guid itemId)
    {
        var col = GetColumn(fromKey);
        if (col is null) return;
        var it = col.Items.FirstOrDefault(i => i.Id == itemId);
        if (it != null) col.Items.Remove(it);
    }
}
