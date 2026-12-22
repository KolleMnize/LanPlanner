using LanPlanner.Infrastructure.Persistence;
using LanPlanner.Domain.LanParties;
using LanPlanner.Infrastructure.Persistence.LanParties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence.Users;
using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Games;
using LanPlanner.Infrastructure.Persistence.Games;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Application.Features.Games.GetGameCatalog;
using LanPlanner.Application.Features.LanParties.GetLanParty;
using LanPlanner.Application.Features.LanParties.GetLanPartyList;
using LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

namespace LanPlanner.Infrastructure.Installer;

public static class DependencyInjection
{
    public static void RegisterInfrastructureServices(IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LanPlannerDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IGameCatalogQuery, GameCatalogQuery>();
        services.AddScoped<IGameDetailsQuery, GameDetailsQuery>();
        services.AddScoped<ILanPartyRepository, LanPartyRepository>();
        services.AddScoped<ILanPartyListQuery, LanPartyListQuery>();
        services.AddScoped<ILanPartyDetailsQuery, LanPartyDetailsQuery>();
        services.AddScoped<IRankingQuery, RankingQuery>();
    }
}
