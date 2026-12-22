namespace BlazorAppIntServer11.Configs;

public class ShutdownCircuitHandler(CircuitShutdownService shutdownService) : CircuitHandler
{
    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        shutdownService.Register(circuit.Id, circuit);
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        shutdownService.Unregister(circuit.Id);
        return Task.CompletedTask;
    }
}