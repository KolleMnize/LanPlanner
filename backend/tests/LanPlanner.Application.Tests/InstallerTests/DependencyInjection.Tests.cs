using LanPlanner.Application.Features.Games;
using LanPlanner.Application.Features.LanParties;
using LanPlanner.Application.Installer;
using LanPlanner.Application.Interfaces;
using LanPlanner.Application.Tests.Fakes;
using LanPlanner.Domain.Games.Events;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Users.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace LanPlanner.Application.Tests.InstallerTests;

[TestClass]
public class DependencyInjectionTests
{
    [TestMethod]
    [DataRow(typeof(LanPartyCreated))]
    [DataRow(typeof(LanPartyDetailsChanged))]
    [DataRow(typeof(ParticipantJoined))]
    [DataRow(typeof(ParticipantLeft))]
    [DataRow(typeof(ModeratorAppointed))]
    [DataRow(typeof(ModeratorDismissed))]
    [DataRow(typeof(VotingOpened))]
    [DataRow(typeof(VotingClosed))]
    [DataRow(typeof(LanPartyEnded))]
    [DataRow(typeof(GameModeProposed))]
    [DataRow(typeof(ProposalRemoved))]
    [DataRow(typeof(GameModeUpvoted))]
    [DataRow(typeof(GameModeDownvoted))]
    [DataRow(typeof(VoteChanged))]
    [DataRow(typeof(VoteRemoved))]
    [DataRow(typeof(GameModeVetoed))]
    [DataRow(typeof(VetoRemoved))]
    public void RegisterApplicationServices_LanPartyEvents_ResolveNotifyLanPartyChangedHandler(Type eventType)
    {
        //Arrange
        using var scope = BuildServiceProvider().CreateScope();

        //Act
        var handlers = ResolveHandlers(scope.ServiceProvider, eventType);

        //Assert
        Assert.ContainsSingle(handlers.OfType<NotifyLanPartyChangedHandler>());
    }

    [TestMethod]
    [DataRow(typeof(GameCreated))]
    [DataRow(typeof(GameRenamed))]
    [DataRow(typeof(GameDeleted))]
    [DataRow(typeof(GameModeAdded))]
    [DataRow(typeof(GameModeRenamed))]
    [DataRow(typeof(GameModeMaxPlayersChanged))]
    [DataRow(typeof(GameModeRemoved))]
    [DataRow(typeof(GameRated))]
    [DataRow(typeof(GameRatingChanged))]
    [DataRow(typeof(GameRatingRemoved))]
    [DataRow(typeof(GameOwnershipReported))]
    [DataRow(typeof(GameOwnershipWithdrawn))]
    public void RegisterApplicationServices_GameEvents_ResolveNotifyCatalogChangedHandler(Type eventType)
    {
        //Arrange
        using var scope = BuildServiceProvider().CreateScope();

        //Act
        var handlers = ResolveHandlers(scope.ServiceProvider, eventType);

        //Assert
        Assert.ContainsSingle(handlers.OfType<NotifyCatalogChangedHandler>());
    }

    [TestMethod]
    public void RegisterApplicationServices_UserCreated_ResolvesNoNotifyHandler()
    {
        //Arrange
        using var scope = BuildServiceProvider().CreateScope();

        //Act
        var handlers = ResolveHandlers(scope.ServiceProvider, typeof(UserCreated));

        //Assert
        Assert.IsEmpty(handlers.OfType<NotifyLanPartyChangedHandler>());
        Assert.IsEmpty(handlers.OfType<NotifyCatalogChangedHandler>());
    }

    private static ServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();
        services.AddSingleton(typeof(ILogger<>), typeof(NullLogger<>));
        services.AddScoped<ILiveNotifier, FakeLiveNotifier>();
        DependencyInjection.RegisterApplicationServices(services, new StubHostEnvironment());
        return services.BuildServiceProvider();
    }

    private static List<object?> ResolveHandlers(IServiceProvider serviceProvider, Type eventType)
    {
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
        return serviceProvider.GetServices(handlerType).ToList();
    }

    private sealed class StubHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "LanPlanner.Application.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
