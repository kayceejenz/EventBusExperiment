using MediatR;

public record UserRegisteredEvent(string UserId, string Email, string Name) : INotification;
