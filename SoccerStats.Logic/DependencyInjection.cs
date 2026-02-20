using Microsoft.Extensions.DependencyInjection;
using SoccerStats.Logic.Services;

namespace SoccerStats.Logic;

public static class DependencyInjection
{
    public static IServiceCollection AddLogicServices(this IServiceCollection services)
    {
        services.AddScoped<TeamService>();
        services.AddScoped<PlayerService>();
        services.AddScoped<MatchService>();
        services.AddScoped<StatsService>();
        return services;
    }
}
