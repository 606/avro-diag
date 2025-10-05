using Microsoft.AspNetCore.SignalR;

namespace Avro.Diagrams.Infrastructure.Hubs;

public class DiagramHub : Hub
{
    public async Task UpdateDiagram(string diagramId, string content)
    {
        // For testing purposes, broadcast to all clients
        // In production, this should be restricted to group members
        await Clients.All.SendAsync("DiagramUpdated", content);
    }

    public async Task MoveCursor(string userId, int x, int y)
    {
        await Clients.Others.SendAsync("CursorMoved", userId, x, y);
    }

    public async Task JoinDiagram(string diagramId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, diagramId);
        await Clients.OthersInGroup(diagramId).SendAsync("UserJoined", Context.ConnectionId);
    }

    public async Task LeaveDiagram(string diagramId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, diagramId);
        await Clients.OthersInGroup(diagramId).SendAsync("UserLeft", Context.ConnectionId);
    }

    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
