using FootballFantasy.Application.Players;
using FootballFantasy.Domain.Entities;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace FootballFantasy.UnitTests.Players;

public class PlayerServiceTests
{
    private readonly IPlayerRepository _mockRepo;
    private readonly PlayerService _service;
    private static readonly DateTime SeedDate = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public PlayerServiceTests()
    {
        _mockRepo = Substitute.For<IPlayerRepository>();
        _service = new PlayerService(_mockRepo);
    }

    [Fact]
    public async Task GetAllAsync_WhenPlayersExist_ReturnsMappedDtos()
    {
        _mockRepo.GetAllAsync(default).Returns(new List<Player> { MakeSalah() });

        var result = await _service.GetAllAsync();

        Assert.Single(result);
        var dto = result[0];
        Assert.Equal(1, dto.PlayerId);
        Assert.Equal("Mohamed", dto.FirstName);
        Assert.Equal("Salah", dto.LastName);
        Assert.Equal("Liverpool", dto.Club);
        Assert.Equal("Forward", dto.Position);
        Assert.Equal(13.5m, dto.Price);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoPlayersExist_ReturnsEmptyList()
    {
        _mockRepo.GetAllAsync(default).Returns(new List<Player>());

        var result = await _service.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPlayerExists_ReturnsMappedDto()
    {
        _mockRepo.GetByIdAsync(1, default).Returns(MakeSalah());

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.PlayerId);
        Assert.Equal("Mohamed", result.FirstName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenPlayerDoesNotExist_ReturnsNull()
    {
        _mockRepo.GetByIdAsync(999, default).ReturnsNull();

        var result = await _service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ReturnsCreatedPlayerDto()
    {
        var request = new PlayerRequest
        {
            FirstName = "Bukayo",
            LastName = "Saka",
            Club = "Arsenal",
            Position = "Midfielder",
            Price = 8.5m
        };

        var savedPlayer = new Player
        {
            PlayerId = 5,
            FirstName = "Bukayo",
            LastName = "Saka",
            Club = "Arsenal",
            Position = Position.Midfielder,
            Price = 8.5m,
            CreatedAt = SeedDate,
            UpdatedAt = SeedDate
        };
        _mockRepo.CreateAsync(Arg.Any<Player>(), default).Returns(savedPlayer);

        var result = await _service.CreateAsync(request);

        Assert.Equal(5, result.PlayerId);
        Assert.Equal("Bukayo", result.FirstName);
        Assert.Equal("Midfielder", result.Position);
        await _mockRepo.Received(1).CreateAsync(
            Arg.Is<Player>(p => p.FirstName == "Bukayo" && p.LastName == "Saka" && p.Position == Position.Midfielder),
            default);
    }

    [Fact]
    public async Task CreateAsync_WithInvalidPosition_ThrowsArgumentException()
    {
        var request = new PlayerRequest
        {
            FirstName = "Test",
            LastName = "Player",
            Club = "Test FC",
            Position = "Winger",
            Price = 5.0m
        };

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));

        Assert.Contains("Winger", exception.Message);
        await _mockRepo.DidNotReceive().CreateAsync(Arg.Any<Player>(), default);
    }

    [Fact]
    public async Task UpdateAsync_WhenPlayerExists_ReturnsUpdatedDto()
    {
        var request = new PlayerRequest
        {
            FirstName = "Mohamed",
            LastName = "Salah",
            Club = "Al-Hilal",
            Position = "Forward",
            Price = 10.0m
        };

        var updatedPlayer = new Player
        {
            PlayerId = 1,
            FirstName = "Mohamed",
            LastName = "Salah",
            Club = "Al-Hilal",
            Position = Position.Forward,
            Price = 10.0m,
            CreatedAt = SeedDate,
            UpdatedAt = DateTime.UtcNow
        };
        _mockRepo.UpdateAsync(Arg.Any<Player>(), default).Returns(updatedPlayer);

        var result = await _service.UpdateAsync(1, request);

        Assert.NotNull(result);
        Assert.Equal("Al-Hilal", result.Club);
        Assert.Equal(10.0m, result.Price);
    }

    [Fact]
    public async Task UpdateAsync_WhenPlayerDoesNotExist_ReturnsNull()
    {
        _mockRepo.UpdateAsync(Arg.Any<Player>(), default).ReturnsNull();

        var result = await _service.UpdateAsync(999, new PlayerRequest
        {
            FirstName = "Ghost",
            LastName = "Player",
            Club = "Unknown FC",
            Position = "Defender",
            Price = 1.0m
        });

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenPlayerExists_ReturnsTrue()
    {
        _mockRepo.DeleteAsync(1, default).Returns(true);

        Assert.True(await _service.DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_WhenPlayerDoesNotExist_ReturnsFalse()
    {
        _mockRepo.DeleteAsync(999, default).Returns(false);

        Assert.False(await _service.DeleteAsync(999));
    }

    private static Player MakeSalah() => new()
    {
        PlayerId = 1,
        FirstName = "Mohamed",
        LastName = "Salah",
        Club = "Liverpool",
        Position = Position.Forward,
        Price = 13.5m,
        CreatedAt = SeedDate,
        UpdatedAt = SeedDate
    };
}
