
using LanPlanner.Application.Actors;
using LanPlanner.Application.Events;
using LanPlanner.Application.Features.Games.CreateGame;
using LanPlanner.Application.Features.Games.GetGame;
using LanPlanner.Application.Features.Users;
using LanPlanner.Application.Features.Users.GetCurrentUser;
using LanPlanner.Application.Features.Users.RegisterUser;
using LanPlanner.Application.Features.Games.AddGameMode;
using LanPlanner.Application.Features.Games.RenameGameMode;
using LanPlanner.Application.Features.Games.ChangeGameModeMaxPlayers;
using LanPlanner.Application.Features.Games.RemoveGameMode;
using LanPlanner.Application.Features.Games.DeleteGame;
using LanPlanner.Domain.Games.Events;
using LanPlanner.Domain.LanParties.Events;
using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Users.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using LanPlanner.Application.Features.Games.RenameGame;
using LanPlanner.Application.Features.Games.RateGame;
using LanPlanner.Application.Features.Games.ChangeGameRating;
using LanPlanner.Application.Features.Games.RemoveGameRating;
using LanPlanner.Application.Features.Games.ReportGameOwnership;
using LanPlanner.Application.Features.Games.WithdrawGameOwnership;
using LanPlanner.Application.Features.Games.GetGameCatalog;
using LanPlanner.Application.Features.LanParties.CreateLanParty;
using LanPlanner.Application.Features.LanParties.ChangeLanPartyDetails;
using LanPlanner.Application.Features.LanParties.JoinLanParty;
using LanPlanner.Application.Features.LanParties.LeaveLanParty;
using LanPlanner.Application.Features.LanParties.AppointLanPartyModerator;
using LanPlanner.Application.Features.LanParties.DismissLanPartyModerator;
using LanPlanner.Application.Features.LanParties.OpenLanPartyVoting;
using LanPlanner.Application.Features.LanParties.CloseLanPartyVoting;
using LanPlanner.Application.Features.LanParties.EndLanParty;
using LanPlanner.Application.Features.LanParties.ProposeGameMode;
using LanPlanner.Application.Features.LanParties.RemoveLanPartyProposal;
using LanPlanner.Application.Features.LanParties.CastLanPartyVote;
using LanPlanner.Application.Features.LanParties.ChangeLanPartyVote;
using LanPlanner.Application.Features.LanParties.RemoveLanPartyVote;
using LanPlanner.Application.Features.LanParties.CastLanPartyVeto;
using LanPlanner.Application.Features.LanParties.RemoveLanPartyVeto;
using LanPlanner.Application.Features.LanParties.GetLanParty;
using LanPlanner.Application.Features.LanParties.GetLanPartyList;
using LanPlanner.Application.Features.LanParties.GetLanPartyRanking;
using LanPlanner.Application.Features.Games;
using LanPlanner.Application.Features.LanParties;
using LanPlanner.Application.Features.LanParties.CheckLanPartyLiveAccess;

namespace LanPlanner.Application.Installer;

public class DependencyInjection
{
    public static void RegisterApplicationServices(IServiceCollection services, IHostEnvironment environment)
    {
        services.AddScoped<IActorProvider, ActorProvider>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IDomainEventHandler<UserCreated>, LogUserCreatedHandler>();
        services.AddScoped<GetCurrentUserHandler>();
        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<CreateGameHandler>();
        services.AddScoped<GetGameHandler>();
        services.AddScoped<RenameGameHandler>();
        services.AddScoped<AddGameModeHandler>();
        services.AddScoped<RenameGameModeHandler>();
        services.AddScoped<ChangeGameModeMaxPlayersHandler>();
        services.AddScoped<RemoveGameModeHandler>();
        services.AddScoped<DeleteGameHandler>();
        services.AddScoped<RateGameHandler>();
        services.AddScoped<ChangeGameRatingHandler>();
        services.AddScoped<RemoveGameRatingHandler>();
        services.AddScoped<ReportGameOwnershipHandler>();
        services.AddScoped<WithdrawGameOwnershipHandler>();
        services.AddScoped<GetGameCatalogHandler>();

        services.AddScoped<CreateLanPartyHandler>();
        services.AddScoped<ChangeLanPartyDetailsHandler>();
        services.AddScoped<JoinLanPartyHandler>();
        services.AddScoped<LeaveLanPartyHandler>();
        services.AddScoped<AppointLanPartyModeratorHandler>();
        services.AddScoped<DismissLanPartyModeratorHandler>();
        services.AddScoped<OpenLanPartyVotingHandler>();
        services.AddScoped<CloseLanPartyVotingHandler>();
        services.AddScoped<EndLanPartyHandler>();
        services.AddScoped<ProposeGameModeHandler>();
        services.AddScoped<RemoveLanPartyProposalHandler>();
        services.AddScoped<CastLanPartyVoteHandler>();
        services.AddScoped<ChangeLanPartyVoteHandler>();
        services.AddScoped<RemoveLanPartyVoteHandler>();
        services.AddScoped<CastLanPartyVetoHandler>();
        services.AddScoped<RemoveLanPartyVetoHandler>();
        services.AddScoped<GetLanPartyHandler>();
        services.AddScoped<GetLanPartyListHandler>();
        services.AddScoped<GetLanPartyRankingHandler>();

        services.AddScoped<CheckLanPartyLiveAccessHandler>();

        services.AddScoped<IDomainEventHandler<GameCreated>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameRenamed>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameDeleted>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeAdded>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeRenamed>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeMaxPlayersChanged>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeRemoved>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameRated>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameRatingChanged>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameRatingRemoved>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameOwnershipReported>, NotifyCatalogChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameOwnershipWithdrawn>, NotifyCatalogChangedHandler>();

        services.AddScoped<IDomainEventHandler<LanPartyCreated>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<LanPartyDetailsChanged>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<ParticipantJoined>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<ParticipantLeft>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<ModeratorAppointed>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<ModeratorDismissed>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<VotingOpened>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<VotingClosed>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<LanPartyEnded>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeProposed>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<ProposalRemoved>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeUpvoted>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeDownvoted>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<VoteChanged>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<VoteRemoved>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<GameModeVetoed>, NotifyLanPartyChangedHandler>();
        services.AddScoped<IDomainEventHandler<VetoRemoved>, NotifyLanPartyChangedHandler>();
    }
}
