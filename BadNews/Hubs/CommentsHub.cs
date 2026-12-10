using System;
using System.Threading.Tasks;
using BadNews.Repositories.Comments;
using Microsoft.AspNetCore.SignalR;

namespace BadNews.Hubs
{
    public class CommentsHub : Hub
    {
        private readonly CommentsRepository commentsRepository;

        public CommentsHub(CommentsRepository commentsRepository)
        {
            this.commentsRepository = commentsRepository;
        }

        public async Task SendComment(Guid articleId, string user, string message)
        {
            var comment = commentsRepository.AddComment(articleId, user, message);
            await Clients.All.SendAsync("ReceiveComment", comment).ConfigureAwait(false);
        }
    }
}