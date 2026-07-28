using MediatR;

public class PingHandler : IRequestHandler<PingCommand, string>{
    public Task<string> Handle(PingCommand command, CancellationToken token){
        return Task.FromResult(command.Message);
    }
}