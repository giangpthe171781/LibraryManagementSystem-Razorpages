using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using BusinessObjects.Models; // Ensure this namespace is included

namespace StudentNameRazorPages.Hubs
{
    public class NewsHub : Hub
    {
        // Methods that clients can call
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Methods that the server can call on clients for real-time updates
        public async Task SendNewsArticleAdded(NewsArticle newsArticle)
        {
            await Clients.All.SendAsync("ReceiveNewsArticleAdded", newsArticle);
        }

        public async Task SendNewsArticleUpdated(NewsArticle newsArticle)
        {
            await Clients.All.SendAsync("ReceiveNewsArticleUpdated", newsArticle);
        }

        public async Task SendNewsArticleDeleted(string newsArticleId)
        {
            await Clients.All.SendAsync("ReceiveNewsArticleDeleted", newsArticleId);
        }
    }
}
