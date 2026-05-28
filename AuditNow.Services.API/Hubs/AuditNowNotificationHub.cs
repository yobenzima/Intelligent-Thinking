using Microsoft.AspNetCore.SignalR;

namespace AuditNow.Services.API.Hubs;

public class AuditNowNotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("ReceiveMessage", "Welcome to the AuditNow. You are now connected to the API");
        // You can add any logic here that you want to execute when a client connects to the hub
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await Clients.Caller.SendAsync("ReceiveMessage", "You have been disconnected from the AuditNow API.");
        // You can add any logic here that you want to execute when a client disconnects from the hub
        await base.OnDisconnectedAsync(exception);
    }
}
