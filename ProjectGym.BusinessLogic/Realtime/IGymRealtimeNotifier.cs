namespace ProjectGym.BusinessLogic.Realtime;

/// <summary>
/// Publishes lightweight notifications after gym data has been committed.
/// Realtime delivery is best effort; it must not change the outcome of a saved operation.
/// </summary>
public interface IGymRealtimeNotifier
{
    Task ScheduleChangedAsync(CancellationToken cancellationToken = default);
    Task DashboardChangedAsync(CancellationToken cancellationToken = default);
}
