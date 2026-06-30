using FootballFantasy.Domain.Entities;

namespace FootballFantasy.Application.Players;

public interface IPlayerService
{
    Task<IReadOnlyList<PlayerDto>> GetAllAsync(CancellationToken ct = default);
    Task<PlayerDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PlayerDto> CreateAsync(PlayerRequest request, CancellationToken ct = default);
    Task<PlayerDto?> UpdateAsync(int id, PlayerRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public class PlayerService : IPlayerService
{
    private readonly IPlayerRepository _repository;

    public PlayerService(IPlayerRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<PlayerDto>> GetAllAsync(CancellationToken ct = default)
    {
        var players = await _repository.GetAllAsync(ct);
        return players.Select(ToDto).ToList();
    }

    public async Task<PlayerDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var player = await _repository.GetByIdAsync(id, ct);
        return player is null ? null : ToDto(player);
    }

    public async Task<PlayerDto> CreateAsync(PlayerRequest request, CancellationToken ct = default)
    {
        var player = new Player
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Club = request.Club.Trim(),
            Position = ParsePosition(request.Position),
            Price = request.Price
        };

        var created = await _repository.CreateAsync(player, ct);
        return ToDto(created);
    }

    public async Task<PlayerDto?> UpdateAsync(int id, PlayerRequest request, CancellationToken ct = default)
    {
        var player = new Player
        {
            PlayerId = id,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Club = request.Club.Trim(),
            Position = ParsePosition(request.Position),
            Price = request.Price
        };

        var updated = await _repository.UpdateAsync(player, ct);
        return updated is null ? null : ToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => await _repository.DeleteAsync(id, ct);

    private static PlayerDto ToDto(Player p) => new(
        p.PlayerId,
        p.FirstName,
        p.LastName,
        p.Club,
        p.Position.ToString(),
        p.Price,
        p.CreatedAt,
        p.UpdatedAt
    );

    private static Position ParsePosition(string value)
    {
        if (!Enum.TryParse<Position>(value, ignoreCase: true, out var position))
            throw new ArgumentException(
                $"'{value}' is not a valid position. Valid values: {string.Join(", ", Enum.GetNames<Position>())}.");
        return position;
    }
}
