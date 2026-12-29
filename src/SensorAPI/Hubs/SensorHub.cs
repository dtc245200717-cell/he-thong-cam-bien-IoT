using Microsoft.AspNetCore.SignalR;

namespace SensorAPI.Hubs;

public class SensorHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"[SignalR] Client da ket noi: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"[SignalR] Client da ngat ket noi: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }
}