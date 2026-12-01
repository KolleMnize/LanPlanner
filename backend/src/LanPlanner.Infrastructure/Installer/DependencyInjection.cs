using LanPlanner.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using LanPlanner.Domain.Users;
using LanPlanner.Infrastructure.Persistence.Users;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Infrastructure.Installer;

public static class DependencyInjection
{
    public static void RegisterInfrastructureServices(IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LanPlannerDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IUserRepository, UserRepository>();
    }
}
