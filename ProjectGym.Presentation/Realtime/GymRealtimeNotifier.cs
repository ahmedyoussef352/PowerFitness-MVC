using Microsoft.AspNetCore.SignalR;
using ProjectGym.BusinessLogic.Realtime;
using ProjectGym.Presentation.Hubs;

namespace ProjectGym.Presentation.Realtime;

public sealed class GymRealtimeNotifier(
    IHubContext<GymHub> hubContext,
    ILogger<GymRealtimeNotifier> logger) : IGymRealtimeNotifier
{
    public Task ScheduleChangedAsync(CancellationToken cancellationToken = default) =>
        SendSafelyAsync("ScheduleChanged", cancellationToken);

    public Task DashboardChangedAsync(CancellationToken cancellationToken = default) =>
        SendSafelyAsync("DashboardChanged", cancellationToken);

    private async Task SendSafelyAsync(string eventName, CancellationToken cancellationToken)
    {
        try
        {
            if (eventName == "DashboardChanged")
            {
                await hubContext.Clients.Group("gym-staff")
                    .SendAsync(eventName, cancellationToken);
                return;
            }

            await hubContext.Clients.All.SendAsync(eventName, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "Could not deliver SignalR event {EventName}", eventName);
        }
    }
}
