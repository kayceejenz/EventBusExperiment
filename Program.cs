using MediatR;
using Microsoft.Extensions.DependencyInjection;

// Use Microsoft dependency contain: in this case a service collection module
var services = new ServiceCollection();

// Add Logger
services.AddLogging();

// Add the MediatR configuration
services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(PingCommand).Assembly);
});


// Build our services into our DI container
var provider = services.BuildServiceProvider();

// Get Mediator instance
var _mediator = provider.GetRequiredService<IMediator>();
// Send Ping
Console.WriteLine(await _mediator.Send(new PingCommand("Pong!")));

// Send notification command
Console.WriteLine(await _mediator.Send(new SendNotificationCommand(
    Guid.NewGuid().ToString(),
    "Hello Sam",
    "Welcome Notification"
)));

var _eventBus = provider.GetRequiredService<IPublisher>();
// Publish event to all subscribers
await _eventBus.Publish(new UserRegisteredEvent(
    Guid.NewGuid().ToString(),
    "sam@example.com",
    "Sam"
));

// Use event to fire an Event
var button = new Button();
button.Clicked += (sender, args) => {
    Console.WriteLine("Button Clicked Event Recieved");
};
button.Click();

