using Microsoft.AspNetCore.SignalR;
using BusinessObjects.Models;

namespace StudentNameRazorPages.Hubs
{
    public class AccountHub : Hub
    {
        public async Task NotifyAccountCreated(SystemAccount account)
        {
            await Clients.All.SendAsync("ReceiveAccountCreated", account);
        }

        public async Task NotifyAccountUpdated(SystemAccount account)
        {
            await Clients.All.SendAsync("ReceiveAccountUpdated", account);
        }

        public async Task NotifyAccountDeleted(short id)
        {
            await Clients.All.SendAsync("ReceiveAccountDeleted", id);
        }
    }
}
