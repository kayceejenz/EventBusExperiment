using MediatR;

public class SendNotificationHandler : IRequestHandler<SendNotificationCommand, (bool Success, string Message)>{
    public async Task<(bool Success, string Message)> Handle(SendNotificationCommand command, CancellationToken token){
        Console.WriteLine($"[Notification Bus] Sending SMS verification to user {notification.UserId}...");

        // TODO: Connect to Notfication service and dispatch notification payload
        Console.WriteLine($"UseId: {command.UserId}");
        Console.WriteLine($"Title: {command.Title}");
        Console.WriteLine($"Body: {command.MessageBody}");
        await Task.Delay(500);

        return (Success: true, Message:"Message Acknowledged Successfully");
    }
}