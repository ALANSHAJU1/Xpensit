using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace XpensitAPI.Hubs
{
    public class ExpenseHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            Console.WriteLine($"User Connected: {userId}");

            await base.OnConnectedAsync();
        }

        public async Task JoinGroup(string groupId)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                groupId
            );
        }

        public async Task LeaveGroup(string groupId)
        {
            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                groupId
            );
        }
    }
}