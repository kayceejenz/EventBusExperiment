using MediatR;

public record PingCommand(string Message): IRequest<string>;