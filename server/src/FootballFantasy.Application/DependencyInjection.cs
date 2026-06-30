using FootballFantasy.Application.Players;
using Microsoft.Extensions.DependencyInjection;

namespace FootballFantasy.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPlayerService, PlayerService>();
        return services;
    }
}
