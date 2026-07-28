using MediatR;

public class EmailNotificationHandler : INotificationHandler<UserRegisteredEvent>
{
    public async Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[EmailBus] Sending welcome email to {notification.Email}...");
        await Task.Delay(300);
        Console.WriteLine($"[EmailBus] Welcome email sent to {notification.Name}.");
    }
}
