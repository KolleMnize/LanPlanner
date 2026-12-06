
using LanPlanner.Application.Actors;
using LanPlanner.Application.Events;
using LanPlanner.Application.Features.Users.GetCurrentUser;
using LanPlanner.Application.Features.Users.RegisterUser;
using LanPlanner.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LanPlanner.Application.Installer;

public class DependencyInjection
{
    public static void RegisterApplicationServices(IServiceCollection services, IHostEnvironment environment)
    {
        services.AddScoped<IActorProvider, ActorProvider>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<GetCurrentUserHandler>();
        services.AddScoped<RegisterUserHandler>();
    }
}
