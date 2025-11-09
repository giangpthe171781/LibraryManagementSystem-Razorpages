using Microsoft.AspNetCore.SignalR;

namespace PhanTruongGiangRazorPages.Hubs // Updated Namespace
{
    public class NewsHub : Hub
    {
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task SendNewsUpdate(string message)
        {
            await Clients.All.SendAsync("ReceiveNewsUpdate", message);
        }

        public async Task NotifyNewsCreated(string newsTitle)
        {
            await Clients.All.SendAsync("NewsCreated", $"📰 New article: {newsTitle}");
        }

        public async Task NotifyNewsUpdated(string newsTitle)
        {
            await Clients.All.SendAsync("NewsUpdated", $"✏️ Updated: {newsTitle}");
        }

        public async Task NotifyNewsDeleted(string newsTitle)
        {
            await Clients.All.SendAsync("NewsDeleted", $"🗑️ Deleted: {newsTitle}");
        }

        public async Task NotifyCategoryCreated(string categoryName)
        {
            await Clients.All.SendAsync("CategoryCreated", $"🏷️ New category: {categoryName}");
        }

        public async Task NotifyCategoryUpdated(string categoryName)
        {
            await Clients.All.SendAsync("CategoryUpdated", $"🏷️ Updated category: {categoryName}");
        }

        public async Task NotifyCategoryDeleted(string categoryName)
        {
            await Clients.All.SendAsync("CategoryDeleted", $"🏷️ Deleted category: {categoryName}");
        }

        public async Task NotifyAccountCreated(string accountName)
        {
            await Clients.All.SendAsync("AccountCreated", $"👤 New account: {accountName}");
        }

        public async Task NotifyAccountUpdated(string accountName)
        {
            await Clients.All.SendAsync("AccountUpdated", $"👤 Updated account: {accountName}");
        }

        public async Task NotifyAccountDeleted(string accountName)
        {
            await Clients.All.SendAsync("AccountDeleted", $"👤 Deleted account: {accountName}");
        }
    }
}
