using System;
using System.Linq;
using BadNews.Models.Comments;
using BadNews.Repositories.Comments;
using Microsoft.AspNetCore.Mvc;
namespace BadNews.Controllers;

[ApiController]
public class CommentsController : ControllerBase
{
    private readonly CommentsRepository _commentsRepository;
    
    public CommentsController(CommentsRepository commentsRepository)
    {
        _commentsRepository = commentsRepository;
    }

    [HttpGet("api/news/{newsId:guid}/comments")]
    public ActionResult<CommentsDto> GetCommentsForNews(Guid newsId)
    {
        var comments = _commentsRepository
            .GetComments(newsId)
            .Select(c => new CommentDto
            {
                User = c.User,
                Value = c.Value
            }).ToList();

        return new CommentsDto
        {
            NewsId = newsId,
            Comments = comments
        };
    }
}