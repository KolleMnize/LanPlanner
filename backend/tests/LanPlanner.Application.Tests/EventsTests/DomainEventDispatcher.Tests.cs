
using LanPlanner.Application.Events;
using LanPlanner.Application.Interfaces;
using LanPlanner.Domain.SharedKernel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using static LanPlanner.Application.Tests.EventsTests.TestEvents;

namespace LanPlanner.Application.Tests.EventsTests;

[TestClass]
public class DomainEventDispatcherTests
{
    [TestMethod]
    public void Dispatch_EventWithOneHandler_CallsHandler()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        services.AddScoped<IDomainEventHandler<TestEventA>, RecordingHandlerA>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [new TestEventA(1)];

        //Act
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);

        //Assert
        var eventLog = serviceProvider.GetRequiredService<EventLog>();
        Assert.HasCount(1, eventLog.Entries);
        Assert.AreEqual("A1", eventLog.Entries[0]);
    }

    [TestMethod]
    public void Dispatch_EventWithTwoHandlers_CallsBoth()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        services.AddScoped<IDomainEventHandler<TestEventA>, RecordingHandlerA>();
        services.AddScoped<IDomainEventHandler<TestEventB>, RecordingHandlerB>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [new TestEventA(1), new TestEventB()];

        //Act
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);

        //Assert
        var eventLog = serviceProvider.GetRequiredService<EventLog>();
        Assert.HasCount(2, eventLog.Entries);
        Assert.AreEqual("A1", eventLog.Entries[0]);
        Assert.AreEqual("B", eventLog.Entries[1]);
    }

    [TestMethod]
    public void Dispatch_EventWithoutHandler_DoesNothing()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [new TestEventA(1)];

        //Act
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);

        //Assert
        var eventLog = serviceProvider.GetRequiredService<EventLog>();
        Assert.HasCount(0, eventLog.Entries);
    }

    [TestMethod]
    public void Dispatch_HandlerForOtherEvent_IsNotCalled()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        services.AddScoped<IDomainEventHandler<TestEventB>, RecordingHandlerB>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [new TestEventA(1)];

        //Act
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);

        //Assert
        var eventLog = serviceProvider.GetRequiredService<EventLog>();
        Assert.HasCount(0, eventLog.Entries);
    }

    [TestMethod]
    public void Dispatch_MultipleEvents_KeepsOrder()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        services.AddScoped<IDomainEventHandler<TestEventA>, RecordingHandlerA>();
        services.AddScoped<IDomainEventHandler<TestEventB>, RecordingHandlerB>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [new TestEventA(1), new TestEventB(), new TestEventA(2)];

        //Act
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);

        //Assert
        var eventLog = serviceProvider.GetRequiredService<EventLog>();
        Assert.HasCount(3, eventLog.Entries);
        Assert.AreEqual("A1", eventLog.Entries[0]);
        Assert.AreEqual("B", eventLog.Entries[1]);
        Assert.AreEqual("A2", eventLog.Entries[2]);
    }

    [TestMethod]
    public void Dispatch_HandlerThrows_ContinuesWithNextHandler()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        services.AddScoped<IDomainEventHandler<TestEventA>, ThrowingHandlerA>();
        services.AddScoped<IDomainEventHandler<TestEventB>, RecordingHandlerB>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [new TestEventA(1), new TestEventB()];

        //Act
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);

        //Assert
        var eventLog = serviceProvider.GetRequiredService<EventLog>();
        Assert.HasCount(1, eventLog.Entries);
        Assert.AreEqual("B", eventLog.Entries[0]);
    }

    [TestMethod]
    public void Dispatch_HandlerThrows_DoesNotThrow()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        services.AddScoped<IDomainEventHandler<TestEventA>, ThrowingHandlerA>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [new TestEventA(1)];

        //Act & Assert
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);
    }

    [TestMethod]
    public void Dispatch_EmptyList_DoesNothing()
    {
        //Arrange
        var services = new ServiceCollection();
        services.AddSingleton<EventLog>();
        var serviceProvider = services.BuildServiceProvider();
        var dispatcher = new DomainEventDispatcher(serviceProvider, NullLogger<DomainEventDispatcher>.Instance);

        List<IDomainEvent> eventsToHandle = [];

        //Act
        dispatcher.Dispatch(eventsToHandle, CancellationToken.None);

        //Assert
        var eventLog = serviceProvider.GetRequiredService<EventLog>();
        Assert.HasCount(0, eventLog.Entries);
    }

}