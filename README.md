# EventBusExperiment - Mediator vs Observer (Events) in C#

This project demonstrates three fundamental patterns used for communication between components: **Mediator** (via MediatR requests), **Event Bus** (via MediatR notifications/pub-sub), and **Observer** (via native C# events). All three promote loose coupling, but each solves a different problem.

---

## Mediator Pattern

### Concept

The **Mediator** pattern centralizes communication between components. Instead of objects talking directly to each other, they go through a mediator who routes requests to the appropriate handler. This reduces the "spaghetti" of direct dependencies.

- **Request/Response**: A command is sent, and a handler processes it, returning a result.
- **Decoupled**: The sender knows nothing about the handler(s) processing its request.
- **Pipeline behavior**: Middleware can be added (logging, validation, caching) without changing handlers.

### Code Example (MediatR)

**Command** (`Commands/PingCommand.cs`):

```csharp
public record PingCommand(string Message) : IRequest<string>;
```

**Handler** (`Handlers/PingHandler.cs`):

```csharp
public class PingHandler : IRequestHandler<PingCommand, string>
{
    public Task<string> Handle(PingCommand command, CancellationToken token)
    {
        return Task.FromResult(command.Message);
    }
}
```

**Usage** (`Program.cs`):

```csharp
var _mediator = provider.GetRequiredService<IMediator>();
Console.WriteLine(await _mediator.Send(new PingCommand("Pong!")));
```

The `ServiceCollection` registers MediatR, which scans the assembly for all `IRequestHandler` implementations. Sending `PingCommand` automatically invokes `PingHandler.Handle`.

The `SendNotificationCommand`/`SendNotificationHandler` pair follows the same pattern — a command containing `UserId`, `MessageBody`, and `Title` is dispatched to a handler that prints the details and returns a success acknowledgment.

### Applications

- **CQRS** (Command Query Responsibility Segregation) architectures
- **Microservices** where services communicate through a central message bus
- **Complex UI** flows where many components need coordinated updates
- **Request pipelines** requiring cross-cutting concerns (logging, validation, auth)
- **Decoupling** business logic from infrastructure concerns

---

## Event Bus Pattern (MediatR Notifications / Pub-Sub)

### Concept

An **Event Bus** is a publish-subscribe system where events are fired (published) and **all registered handlers receive them independently**. Unlike Mediator's request/response (one handler returns a result), the event bus is fire-and-forget and multiple handlers process the same event in parallel or sequentially, and no return value is expected.

- **Pub/Sub**: Publisher fires an event; zero or more subscribers react.
- **Decoupled**: Publisher never knows about subscribers; subscribers never know about each other.
- **In-process bus**: MediatR's `IPublisher` acts as an in-memory event bus.

### Code Example (MediatR INotification)

**Event** (`Events/UserRegisteredEvent.cs`):

```csharp
public record UserRegisteredEvent(string UserId, string Email, string Name) : INotification;
```

**Handler 1 : Email** (`Handlers/EmailNotificationHandler.cs`):

```csharp
public class EmailNotificationHandler : INotificationHandler<UserRegisteredEvent>
{
    public async Task Handle(UserRegisteredEvent notification, CancellationToken ct)
    {
        Console.WriteLine($"[EmailBus] Sending welcome email to {notification.Email}...");
        await Task.Delay(300);
        Console.WriteLine($"[EmailBus] Welcome email sent to {notification.Name}.");
    }
}
```

**Handler 2 : SMS** (`Handlers/SmsNotificationHandler.cs`):

```csharp
public class SmsNotificationHandler : INotificationHandler<UserRegisteredEvent>
{
    public async Task Handle(UserRegisteredEvent notification, CancellationToken ct)
    {
        Console.WriteLine($"[SmsBus] Sending SMS verification to user {notification.UserId}...");
        await Task.Delay(200);
        Console.WriteLine($"[SmsBus] SMS verification sent to {notification.Name}.");
    }
}
```

**Usage** (`Program.cs`):

```csharp
var _eventBus = provider.GetRequiredService<IPublisher>();
await _eventBus.Publish(new UserRegisteredEvent(
    Guid.NewGuid().ToString(),
    "sam@example.com",
    "Sam"
));
```

When `UserRegisteredEvent` is published, **both** `EmailNotificationHandler` and `SmsNotificationHandler` receive it and execute independently. This is the essence of an event bus — one event, multiple subscribers.

### Applications

- **Event-driven architectures** : domain events (e.g., "order placed" triggers email, inventory, analytics)
- **Microservice integration** : services publish events to a message broker (RabbitMQ, Azure Service Bus)
- **Audit logging** : every state change publishes an event consumed by an audit trail service
- **CQRS with event sourcing** : commands produce events that update read models
- **UI event aggregation** : a central bus coordinates between widgets on a dashboard

---

## Observer Pattern (C# Events)

### Concept

The **Observer** pattern defines a one-to-many dependency so that when one object changes state, all its dependents are notified automatically. In C#, this is implemented natively with the `event` keyword and `EventHandler` delegates.

- **Publish/Subscribe**: A publisher raises events; subscribers attach handler delegates.
- **Multicast**: Multiple subscribers can listen to the same event.
- **Built-in**: No external library required; it's part of the C# language.

### Code Example (C# Events)

**Event source** (`Events/ButtonEvent.cs`):

```csharp
public class Button
{
    public event EventHandler? Clicked;

    public void Click()
    {
        Console.WriteLine("Button Clicked");
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}
```

**Usage** (`Program.cs`):

```csharp
var button = new Button();
button.Clicked += (sender, args) =>
{
    Console.WriteLine("Button Clicked Event Received, Performing Action 1");
};
button.Clicked += (sender, args) =>
{
    Console.WriteLine("Button Clicked Event Received, Performing Action 2");
};
button.Click();
```

The `Button` class declares a `Clicked` event. External code subscribes with `+=` which is a lambda that runs whenever `Click()` is called and the event is invoked. Multiple subscribers can attach independently.

### Applications

- **UI frameworks** (WinForms, WPF, Blazor): button clicks, text changes, mouse events
- **Event-driven architectures**: message queues, service bus subscribers
- **Logging/monitoring** : hooking into system events without modifying the source
- **Property change notifications** (`INotifyPropertyChanged` in MVVM)
- **Game loops** : responding to player input, collisions, state changes

---

## Key Differences

| Aspect              | Mediator (MediatR Request)        | Event Bus (MediatR Notification)    | Observer (C# Events)               |
| ------------------- | --------------------------------- | ----------------------------------- | ---------------------------------- |
| Communication style | Request/Response                  | Publish/Subscribe (fire-and-forget) | Fire-and-forget                    |
| Coupling            | Fully decoupled via mediator      | Fully decoupled via event bus       | Publisher knows delegate signature |
| Return value        | Yes (result from handler)         | No (void)                           | No (void)                          |
| Routing             | Central dispatcher to one handler | Central bus to all handlers         | Direct delegate invocation         |
| Multiple handlers   | No (single handler)               | Yes (all handlers fire)             | Yes (multiple subscribers)         |
| Library             | Third-party (MediatR)             | Third-party (MediatR)               | Built-in (`event` keyword)         |
| Testability         | Easy (mock mediator)              | Easy (mock publisher)               | Easy (subscribe/unsubscribe)       |
| Complexity          | More setup (DI, registration)     | Same as mediator                    | Minimal boilerplate                |
#   E v e n t B u s E x p e r i m e n t  
 