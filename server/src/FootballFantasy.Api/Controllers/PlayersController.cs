using Asp.Versioning;
using FootballFantasy.Application.Players;
using Microsoft.AspNetCore.Mvc;

namespace FootballFantasy.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/players")]
public class PlayersController : ControllerBase
{
    private readonly IPlayerService _playerService;
    private readonly ILogger<PlayersController> _logger;

    public PlayersController(IPlayerService playerService, ILogger<PlayersController> logger)
    {
        _playerService = playerService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        _logger.LogInformation("GET /api/v1/players");
        return Ok(await _playerService.GetAllAsync(ct));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        _logger.LogInformation("GET /api/v1/players/{Id}", id);
        var player = await _playerService.GetByIdAsync(id, ct);
        return player is null ? NotFound() : Ok(player);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PlayerRequest request, CancellationToken ct)
    {
        _logger.LogInformation("POST /api/v1/players");
        var player = await _playerService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = player.PlayerId, version = "1" }, player);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] PlayerRequest request, CancellationToken ct)
    {
        _logger.LogInformation("PUT /api/v1/players/{Id}", id);
        var player = await _playerService.UpdateAsync(id, request, ct);
        return player is null ? NotFound() : Ok(player);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        _logger.LogInformation("DELETE /api/v1/players/{Id}", id);
        return await _playerService.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}
