using System.Net;
using System.Net.Http.Json;
using FootballFantasy.Application.Players;

namespace FootballFantasy.IntegrationTests.Players;

public class PlayersControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public PlayersControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithPlayerList()
    {
        var response = await _client.GetAsync("/api/v1/players");

        response.EnsureSuccessStatusCode();
        var players = await response.Content.ReadFromJsonAsync<List<PlayerDto>>();
        Assert.NotNull(players);
    }

    [Fact]
    public async Task GetById_WhenPlayerExists_ReturnsOkWithPlayer()
    {
        var created = await CreateTestPlayer();

        var response = await _client.GetAsync($"/api/v1/players/{created.PlayerId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var player = await response.Content.ReadFromJsonAsync<PlayerDto>();
        Assert.NotNull(player);
        Assert.Equal(created.PlayerId, player.PlayerId);
    }

    [Fact]
    public async Task GetById_WhenPlayerDoesNotExist_Returns404()
    {
        var response = await _client.GetAsync("/api/v1/players/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithValidRequest_Returns201WithPlayer()
    {
        var request = new PlayerRequest
        {
            FirstName = "Kevin",
            LastName = "De Bruyne",
            Club = "Manchester City",
            Position = "Midfielder",
            Price = 12.0m
        };

        var response = await _client.PostAsJsonAsync("/api/v1/players", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<PlayerDto>();
        Assert.NotNull(created);
        Assert.True(created.PlayerId > 0);
        Assert.Equal("Kevin", created.FirstName);
        Assert.NotNull(response.Headers.Location);
        Assert.Contains($"/players/{created.PlayerId}", response.Headers.Location.ToString());
    }

    [Fact]
    public async Task Create_WithMissingFirstName_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/players", new
        {
            LastName = "Player",
            Club = "Test FC",
            Position = "Forward",
            Price = 5.0
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithInvalidPosition_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/players", new PlayerRequest
        {
            FirstName = "Test",
            LastName = "Player",
            Club = "Test FC",
            Position = "Winger",
            Price = 5.0m
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_WhenPlayerExists_Returns200WithUpdatedPlayer()
    {
        var created = await CreateTestPlayer();

        var response = await _client.PutAsJsonAsync($"/api/v1/players/{created.PlayerId}", new PlayerRequest
        {
            FirstName = created.FirstName,
            LastName = created.LastName,
            Club = "New Club FC",
            Position = "Defender",
            Price = 5.5m
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<PlayerDto>();
        Assert.NotNull(updated);
        Assert.Equal("New Club FC", updated.Club);
    }

    [Fact]
    public async Task Update_WhenPlayerDoesNotExist_Returns404()
    {
        var response = await _client.PutAsJsonAsync("/api/v1/players/999999", new PlayerRequest
        {
            FirstName = "Ghost",
            LastName = "Player",
            Club = "Unknown FC",
            Position = "Goalkeeper",
            Price = 4.0m
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenPlayerExists_Returns204()
    {
        var created = await CreateTestPlayer();

        var response = await _client.DeleteAsync($"/api/v1/players/{created.PlayerId}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var getResponse = await _client.GetAsync($"/api/v1/players/{created.PlayerId}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenPlayerDoesNotExist_Returns404()
    {
        var response = await _client.DeleteAsync("/api/v1/players/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task HealthCheck_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private async Task<PlayerDto> CreateTestPlayer()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/players", new PlayerRequest
        {
            FirstName = "Test",
            LastName = "Player",
            Club = "Test United",
            Position = "Defender",
            Price = 5.0m
        });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PlayerDto>()
            ?? throw new InvalidOperationException("Failed to create test player");
    }
}
