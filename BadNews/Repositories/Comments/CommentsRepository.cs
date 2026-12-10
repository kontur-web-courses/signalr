using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace BadNews.Repositories.Comments
{
    public class CommentsRepository
    {
        private readonly ConcurrentDictionary<Guid, List<Comment>> commentsByNewsId = new();

        public CommentsRepository()
        {
        }

        public IReadOnlyCollection<Comment> GetComments(Guid newsId)
        {
            if (commentsByNewsId.TryGetValue(newsId, out var comments))
            {
                lock (comments)
                {
                    return comments.ToArray();
                }
            }

            var initialComments = new List<Comment>
            {
                new Comment("Вася", "Здесь был Вася!"),
                new Comment("Воробушек", "ЧИК-ЧИРИК"),
            };

            var stored = commentsByNewsId.GetOrAdd(newsId, initialComments);
            lock (stored)
            {
                return stored.ToArray();
            }
        }

        public Comment AddComment(Guid newsId, string user, string value)
        {
            var comment = new Comment(user, value);
            var stored = commentsByNewsId.GetOrAdd(newsId, _ => new List<Comment>
            {
                new Comment("Вася", "Здесь был Вася!"),
                new Comment("Воробушек", "ЧИК-ЧИРИК"),
            });

            lock (stored)
            {
                stored.Add(comment);
            }

            return comment;
        }
    }
}