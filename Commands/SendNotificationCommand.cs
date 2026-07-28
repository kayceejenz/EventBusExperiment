using MediatR;


public record SendNotificationCommand(string UserId, string MessageBody, string Title) : IRequest<(bool Success, string Message)>;