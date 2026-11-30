using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace BadNews.Repositories.Comments
{
    public class CommentsRepository
    {
        private readonly ConcurrentDictionary<Guid, List<Comment>> commentsByNews = new();

        public CommentsRepository()
        {
            // Seed initial comments for any news
            var initial = new List<Comment>
            {
                new Comment("Вася", "Здесь был Вася!"),
                new Comment("Воробушек", "ЧИК-ЧИРИК"),
            };
            commentsByNews[Guid.Empty] = initial; // fallback
        }

        public IReadOnlyCollection<Comment> GetComments(Guid newsId)
        {
            if (commentsByNews.TryGetValue(newsId, out var list))
                return list.AsReadOnly();

            // Return seed comments for unknown newsId
            return commentsByNews[Guid.Empty].AsReadOnly();
        }

        public void AddComment(Guid newsId, Comment comment)
        {
            var list = commentsByNews.GetOrAdd(newsId, _ => new List<Comment>(commentsByNews[Guid.Empty]));
            lock (list)
            {
                list.Add(comment);
            }
        }
    }
}