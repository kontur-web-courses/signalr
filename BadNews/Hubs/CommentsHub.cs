using System;
using System.Threading.Tasks;
using BadNews.Repositories.Comments;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace BadNews.Hubs
{
    public class CommentsHub : Hub
    {
        private readonly CommentsRepository commentsRepository;
        private readonly ILogger<CommentsHub> logger;

        public CommentsHub(CommentsRepository commentsRepository, ILogger<CommentsHub> logger)
        {
            this.commentsRepository = commentsRepository;
            this.logger = logger;
        }

        public async Task SendComment(string user, string message)
        {
            logger.LogInformation("SendComment received: user={User}, message={Message}", user, message);
            
            var comment = new Comment(user, message);
            commentsRepository.AddComment(GetNewsIdFromContext(), comment);
            
            logger.LogInformation("Broadcasting ReceiveComment to all clients");
            await Clients.All.SendAsync("ReceiveComment", user, message).ConfigureAwait(false);
        }

        private Guid GetNewsIdFromContext()
        {
            // Try to get newsId from query string or context
            var httpContext = Context.GetHttpContext();
            if (httpContext?.Request.Query.TryGetValue("newsId", out var newsIdStr) == true
                && Guid.TryParse(newsIdStr, out var newsId))
            {
                return newsId;
            }
            return Guid.Empty; // fallback
        }
    }
}