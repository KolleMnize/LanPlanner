using LanPlanner.Api.Extensions;
using LanPlanner.Application.Features.LanParties.ChangeLanPartyDetails;
using LanPlanner.Application.Features.LanParties.CreateLanParty;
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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LanPlanner.Application.Features.LanParties.GetLanPartyRanking;

namespace LanPlanner.Api.Controllers;

[ApiController]
[Produces("application/json")]
[Authorize]
[Route("api/lan-parties")]
public class LanPartiesController(
    CreateLanPartyHandler createLanPartyHandler,
    ChangeLanPartyDetailsHandler changeLanPartyDetailsHandler,
    GetLanPartyHandler getLanPartyHandler,
    GetLanPartyListHandler getLanPartyListHandler,
    JoinLanPartyHandler joinLanPartyHandler,
    LeaveLanPartyHandler leaveLanPartyHandler,
    AppointLanPartyModeratorHandler appointLanPartyModeratorHandler,
    DismissLanPartyModeratorHandler dismissLanPartyModeratorHandler,
    OpenLanPartyVotingHandler openLanPartyVotingHandler,
    CloseLanPartyVotingHandler closeLanPartyVotingHandler,
    EndLanPartyHandler endLanPartyHandler,
    ProposeGameModeHandler proposeGameModeHandler,
    RemoveLanPartyProposalHandler removeLanPartyProposalHandler,
    CastLanPartyVoteHandler castLanPartyVoteHandler,
    ChangeLanPartyVoteHandler changeLanPartyVoteHandler,
    RemoveLanPartyVoteHandler removeLanPartyVoteHandler,
    CastLanPartyVetoHandler castLanPartyVetoHandler,
    RemoveLanPartyVetoHandler removeLanPartyVetoHandler,
    GetLanPartyRankingHandler getLanPartyRankingHandler
    ) : ControllerBase
{
    [HttpPost(Name = "CreateLanParty")]
    [ProducesResponseType<CreateLanPartyCommandResult>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateLanPartyRequest request, CancellationToken ct)
    {
        var result = await createLanPartyHandler.Handle(
            new CreateLanPartyCommand(request.Name!, request.Start, request.End), ct);
        return result.ToCreatedAtAction(this, nameof(GetById), r => new { id = r.LanPartyId });
    }

    [HttpPut("{id:guid}", Name = "ChangeLanPartyDetails")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeLanPartyDetails(Guid id, [FromBody] ChangeLanPartyDetailsRequest request, CancellationToken ct)
    {
        var result = await changeLanPartyDetailsHandler.Handle(
            new ChangeLanPartyDetailsCommand(id, request.Name!, request.Start, request.End), ct);
        return result.ToNoContent(this);
    }

    [HttpGet("{id:guid}", Name = "GetLanParty")]
    [ProducesResponseType<GetLanPartyQueryResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await getLanPartyHandler.Handle(new GetLanPartyQuery(id), ct);
        return result.ToOk(this);
    }

    [HttpGet(Name = "GetLanParties")]
    [ProducesResponseType<GetLanPartyListQueryResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLanParties(CancellationToken ct)
    {
        var result = await getLanPartyListHandler.Handle(new GetLanPartyListQuery(), ct);
        return result.ToOk(this);
    }

    [HttpGet("{id:guid}/ranking", Name = "GetLanPartyRanking")]
    [ProducesResponseType<GetLanPartyRankingQueryResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRanking(Guid id, CancellationToken ct)
    {
        var result = await getLanPartyRankingHandler.Handle(new GetLanPartyRankingQuery(id), ct);
        return result.ToOk(this);
    }

    [HttpPut("{id:guid}/my-participation", Name = "JoinLanParty")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Join(Guid id, CancellationToken ct)
    {
        var result = await joinLanPartyHandler.Handle(new JoinLanPartyCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/my-participation", Name = "LeaveLanParty")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Leave(Guid id, CancellationToken ct)
    {
        var result = await leaveLanPartyHandler.Handle(new LeaveLanPartyCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpPut("{id:guid}/moderators/{userId:guid}", Name = "AppointLanPartyModerator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AppointModerator(Guid id, Guid userId, CancellationToken ct)
    {
        var result = await appointLanPartyModeratorHandler.Handle(new AppointLanPartyModeratorCommand(id, userId), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/moderators/{userId:guid}", Name = "DismissLanPartyModerator")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DismissModerator(Guid id, Guid userId, CancellationToken ct)
    {
        var result = await dismissLanPartyModeratorHandler.Handle(new DismissLanPartyModeratorCommand(id, userId), ct);
        return result.ToNoContent(this);
    }

    [HttpPost("{id:guid}/voting/open", Name = "OpenLanPartyVoting")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> OpenVoting(Guid id, CancellationToken ct)
    {
        var result = await openLanPartyVotingHandler.Handle(new OpenLanPartyVotingCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpPost("{id:guid}/voting/close", Name = "CloseLanPartyVoting")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CloseVoting(Guid id, CancellationToken ct)
    {
        var result = await closeLanPartyVotingHandler.Handle(new CloseLanPartyVotingCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpPost("{id:guid}/end", Name = "EndLanParty")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> End(Guid id, CancellationToken ct)
    {
        var result = await endLanPartyHandler.Handle(new EndLanPartyCommand(id), ct);
        return result.ToNoContent(this);
    }

    [HttpPut("{id:guid}/proposals/{gameModeId:guid}", Name = "ProposeGameMode")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ProposeGameMode(Guid id, Guid gameModeId, CancellationToken ct)
    {
        var result = await proposeGameModeHandler.Handle(new ProposeGameModeCommand(id, gameModeId), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/proposals/{gameModeId:guid}", Name = "RemoveLanPartyProposal")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveProposal(Guid id, Guid gameModeId, CancellationToken ct)
    {
        var result = await removeLanPartyProposalHandler.Handle(new RemoveLanPartyProposalCommand(id, gameModeId), ct);
        return result.ToNoContent(this);
    }

    [HttpPost("{id:guid}/proposals/{gameModeId:guid}/my-vote", Name = "CastLanPartyVote")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CastVote(Guid id, Guid gameModeId, [FromBody] CastLanPartyVoteRequest request, CancellationToken ct)
    {
        var result = await castLanPartyVoteHandler.Handle(
            new CastLanPartyVoteCommand(id, gameModeId, request.VoteDirection), ct);
        return result.ToNoContent(this);
    }

    [HttpPut("{id:guid}/proposals/{gameModeId:guid}/my-vote", Name = "ChangeLanPartyVote")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeVote(Guid id, Guid gameModeId, CancellationToken ct)
    {
        var result = await changeLanPartyVoteHandler.Handle(new ChangeLanPartyVoteCommand(id, gameModeId), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/proposals/{gameModeId:guid}/my-vote", Name = "RemoveLanPartyVote")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveVote(Guid id, Guid gameModeId, CancellationToken ct)
    {
        var result = await removeLanPartyVoteHandler.Handle(new RemoveLanPartyVoteCommand(id, gameModeId), ct);
        return result.ToNoContent(this);
    }

    [HttpPut("{id:guid}/my-veto", Name = "CastLanPartyVeto")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> CastVeto(Guid id, [FromBody] CastLanPartyVetoRequest request, CancellationToken ct)
    {
        var result = await castLanPartyVetoHandler.Handle(new CastLanPartyVetoCommand(id, request.GameModeId), ct);
        return result.ToNoContent(this);
    }

    [HttpDelete("{id:guid}/my-veto", Name = "RemoveLanPartyVeto")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveVeto(Guid id, CancellationToken ct)
    {
        var result = await removeLanPartyVetoHandler.Handle(new RemoveLanPartyVetoCommand(id), ct);
        return result.ToNoContent(this);
    }
}
