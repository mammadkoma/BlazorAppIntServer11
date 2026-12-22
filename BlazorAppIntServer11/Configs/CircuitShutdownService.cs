namespace BlazorAppIntServer11.Configs;

public class CircuitShutdownService
{
    private readonly ConcurrentDictionary<string, Circuit> _circuits = new();
    private readonly ShutdownCircuitOptions _options;
    private bool _isShuttingDown;
    private readonly TaskCompletionSource _shutdownTcs = new();

    public CircuitShutdownService(IHostApplicationLifetime appLifetime, IOptions<ShutdownCircuitOptions> options)
    {
        _options = options.Value;
        appLifetime.ApplicationStopping.Register(OnApplicationStopping);
    }

    private void OnApplicationStopping()
    {
        _isShuttingDown = true;
        if (_circuits.IsEmpty)
            return;
        var pauseTasks = _circuits.Values.Select(c => c.RequestCircuitPauseAsync()).Append(_shutdownTcs.Task);
        Task.WhenAll(pauseTasks).Wait(_options.ShutdownTimeout);
        _shutdownTcs.Task.Wait(_options.ShutdownTimeout);
    }

    public void Register(string circuitId, Circuit circuit)
    {
        _circuits.TryAdd(circuitId, circuit);
    }

    public void Unregister(string circuitId)
    {
        _circuits.TryRemove(circuitId, out _);
        if (_isShuttingDown && _circuits.IsEmpty)
            _shutdownTcs.TrySetResult();
    }
}