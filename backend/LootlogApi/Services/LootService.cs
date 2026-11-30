using LootlogApi.Models;

namespace LootlogApi.Services;

public class LootService
{
    private readonly List<LootEntry> _entries = new()
    {
        new LootEntry { Id = 1, MonsterName = "Młody smok", ItemName = "Smocza łuska", Rarity = Rarity.Zwykly },
        new LootEntry { Id = 2, MonsterName = "Młody smok", ItemName = null, Rarity = null },
        new LootEntry { Id = 3, MonsterName = "Młody smok", ItemName = "Smoczy kieł", Rarity = Rarity.Heroiczny },
        new LootEntry { Id = 4, MonsterName = "Karmazynowy Mściciel", ItemName = "Pierścień ognia", Rarity = Rarity.Legendarny }
    };

    public List<LootEntry> GetAll()
    {
        return _entries;
    }

    public int GetKillCount(string monsterName)
    {
        return _entries.Count(entry => entry.MonsterName == monsterName);
    }

    public List<LootEntry> GetByRarity(Rarity rarity)
    {
        return _entries.Where(entry => entry.Rarity == rarity).ToList();
    }

    public LootEntry Add(LootEntry newEntry)
    {
        newEntry.Id = _entries.Count + 1;
        newEntry.DroppedAt = DateTime.UtcNow;
        _entries.Add(newEntry);
        return newEntry;
    }
}