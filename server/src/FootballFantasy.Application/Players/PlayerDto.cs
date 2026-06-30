using System.ComponentModel.DataAnnotations;

namespace FootballFantasy.Application.Players;

public record PlayerDto(
    int PlayerId,
    string FirstName,
    string LastName,
    string Club,
    string Position,
    decimal Price,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

// Used for both POST (create) and PUT (update) — the fields are identical.
public class PlayerRequest
{
    [Required]
    [MaxLength(200)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Club { get; set; } = string.Empty;

    [Required]
    public string Position { get; set; } = string.Empty;

    [Range(0.01, 9_999_999.99)]
    public decimal Price { get; set; }
}
