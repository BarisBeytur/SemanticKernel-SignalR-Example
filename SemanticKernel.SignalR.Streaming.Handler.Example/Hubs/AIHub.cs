using Microsoft.AspNetCore.SignalR;
using SemanticKernel.SignalR.Streaming.Handler.Example.Services;

namespace SemanticKernel.SignalR.Streaming.Handler.Example.Hubs
{
    public class AIHub : Hub
    {
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            HistoryService.RemoveHistory(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }
    }
}