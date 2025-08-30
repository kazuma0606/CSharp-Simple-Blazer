namespace MiniKanban.Models;

public class KanbanColumn
{
    public string Key { get; set; } = string.Empty; // e.g., todo, doing, done
    public string Title { get; set; } = string.Empty;
    public List<KanbanItem> Items { get; set; } = new();
}

