using MudBlazor;

namespace MiniKanban.Models;

public class KanbanItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string[] Tags { get; set; } = Array.Empty<string>();
    public Color Color { get; set; } = Color.Default;
}
