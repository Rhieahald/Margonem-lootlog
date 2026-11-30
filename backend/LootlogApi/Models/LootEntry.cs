namespace LootlogApi.Models;

public class LootEntry
{
    public int Id { get; set; }
    public string MonsterName { get; set; } = string.Empty;
    public string? ItemName { get; set; }
    public Rarity? Rarity { get; set; }
    public DateTime DroppedAt { get; set; } = DateTime.UtcNow;
}