using FootballFantasy.Application.Players;
using FootballFantasy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FootballFantasy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // Null fallback lets integration tests replace this DbContext before any connection is made
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString ?? string.Empty));

        services.AddScoped<IPlayerRepository, PlayerRepository>();

        return services;
    }
}
