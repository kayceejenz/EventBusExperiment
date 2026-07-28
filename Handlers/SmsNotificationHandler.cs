using MediatR;

public class SmsNotificationHandler : INotificationHandler<UserRegisteredEvent>
{
    public async Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine($"[SmsBus] Sending SMS verification to user {notification.UserId}...");
        await Task.Delay(200);
        Console.WriteLine($"[SmsBus] SMS verification sent to {notification.Name}.");
    }
}
