using LanPlanner.Domain.SharedKernel;
using LanPlanner.Domain.Users.Events;
using Microsoft.Extensions.Logging;

namespace LanPlanner.Application.Features.Users;

internal sealed class LogUserCreatedHandler(ILogger<LogUserCreatedHandler> logger) : IDomainEventHandler<UserCreated>
{
    public Task Handle(UserCreated domainEvent, CancellationToken ct)
    {
        logger.LogInformation("User created: {UserId}", domainEvent.UserId);
        return Task.CompletedTask;
    }
}
