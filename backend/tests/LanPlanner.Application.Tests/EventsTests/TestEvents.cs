using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.SharedKernel;

namespace LanPlanner.Application.Tests.EventsTests;

public class TestEvents
{
    public sealed record TestEventA(int Number) : IDomainEvent;
    public sealed record TestEventB : IDomainEvent;

    public sealed class EventLog { public List<string> Entries { get; } = []; }
    public sealed class RecordingHandlerA(EventLog eventLog) : IDomainEventHandler<TestEventA>
    {
        public Task Handle(TestEventA domainEvent, CancellationToken ct)
        {
            //→ schreibt "A{Number}" ins EventLog
            eventLog.Entries.Add($"A{domainEvent.Number}");
            return Task.CompletedTask;
        }
    }
    public sealed class SecondRecordingHandlerA(EventLog eventLog) : IDomainEventHandler<TestEventA>
    {
        public Task Handle(TestEventA domainEvent, CancellationToken ct)
        {
            //→ schreibt "A{Number}-second"
            eventLog.Entries.Add($"A{domainEvent.Number}-second");
            return Task.CompletedTask;
        }
    }

    public sealed class AsyncRecordingHandlerA(EventLog eventLog) : IDomainEventHandler<TestEventA>
    {
        public async Task Handle(TestEventA domainEvent, CancellationToken ct)
        {
            //→ schreibt "A{Number}-async" ins EventLog
            await Task.Delay(1, ct); // Simulate async work
            eventLog.Entries.Add($"A{domainEvent.Number}-async");
        }
    }

    public sealed class RecordingHandlerB(EventLog eventLog) : IDomainEventHandler<TestEventB>
    {
        public Task Handle(TestEventB domainEvent, CancellationToken ct)
        {
            //→ schreibt "B"
            eventLog.Entries.Add("B");
            return Task.CompletedTask;
        }
    }
    public sealed class ThrowingHandlerA : IDomainEventHandler<TestEventA>
    {
        public Task Handle(TestEventA domainEvent, CancellationToken ct)
        {
            //→ wirft InvalidOperationException
            throw new InvalidOperationException();
        }
    }
}
