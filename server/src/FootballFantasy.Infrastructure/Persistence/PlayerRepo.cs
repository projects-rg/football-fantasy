using FootballFantasy.Application.Players;
using FootballFantasy.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FootballFantasy.Infrastructure.Persistence;

public class PlayerRepository : IPlayerRepository
{
    private readonly AppDbContext _db;

    public PlayerRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Player>> GetAllAsync(CancellationToken ct = default)
        => await _db.Players
            .AsNoTracking() // read-only — skips EF change tracking overhead
            .OrderBy(p => p.LastName)
            .ToListAsync(ct);

    public async Task<Player?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Players.FindAsync([id], ct);

    public async Task<Player> CreateAsync(Player player, CancellationToken ct = default)
    {
        _db.Players.Add(player);
        await _db.SaveChangesAsync(ct);
        return player;
    }

    public async Task<Player?> UpdateAsync(Player player, CancellationToken ct = default)
    {
        var existing = await _db.Players.FindAsync([player.PlayerId], ct);
        if (existing is null) return null;

        _db.Entry(existing).CurrentValues.SetValues(player);
        await _db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var player = await _db.Players.FindAsync([id], ct);
        if (player is null) return false;

        _db.Players.Remove(player);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
