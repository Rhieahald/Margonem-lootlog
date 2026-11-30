using LootlogApi.Models;
using LootlogApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<LootService>();

var app = builder.Build();

app.MapGet("/api/loots", (string? monsterName, Rarity? rarity, LootService lootService) =>
{
    var results = lootService.GetAll().AsEnumerable();

    if (!string.IsNullOrWhiteSpace(monsterName))
    {
        results = results.Where(entry =>
            entry.MonsterName.Equals(monsterName, StringComparison.OrdinalIgnoreCase));
    }

    if (rarity.HasValue)
    {
        results = results.Where(entry => entry.Rarity == rarity.Value);
    }

    return Results.Ok(results.ToList());
});

app.MapPost("/api/loots", (LootEntry entry, LootService lootService) =>
{
    var created = lootService.Add(entry);
    return Results.Created($"/api/loots/{created.Id}", created);
});

app.Run();