using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PikagramClasslib.Contracts;
using PikagramClasslib.Enums;
using PikagramClasslib.Models;

namespace PikagramAPI.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentsController(AppDbContext db) : ControllerBase
{
    [Authorize]
    [HttpPost("create/{postId:guid}")]
    public async Task<ActionResult<Guid>> CreateCommentAsync(Guid postId, [FromBody] ICommentContract.CreateCommentRequest request)
    {
        var comment = new Comment(request.UserId, postId, request.Content, DateTime.UtcNow);
        db.Comments.Add(comment);
        await db.SaveChangesAsync();
        return Ok(comment.Id);
    }

    [Authorize]
    [HttpPost("like/{commentId:guid}")]
    public async Task<ActionResult> LikeCommentAsync(Guid commentId, [FromBody] ICommentContract.LikeCommentRequest request)
    {
        var like = new Like(request.UserId, commentId, LikedType.Comment);
        db.Likes.Add(like);
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [Authorize]
    [HttpPost("unlike/{commentId:guid}")]
    public async Task<ActionResult> UnlikeCommentAsync(Guid commentId, [FromBody] ICommentContract.UnlikeCommentRequest request)
    {
        var rowsDeleted = await db.Likes
            .Where(x => x.LikedId == commentId && x.UserId == request.UserId && x.LikedType == LikedType.Comment)
            .ExecuteDeleteAsync();

        if (rowsDeleted == 0)
        {
            return NotFound();
        }

        return Ok();
    }
    
    [Authorize]
    [HttpDelete("delete/{commentId:guid}")]
    public async Task<ActionResult> DeleteCommentAsync(Guid commentId, [FromBody] ICommentContract.DeleteCommentRequest request)
    {
        var rowsDeleted = await db.Comments
            .Where(x => x.Id == commentId && x.AuthorId == request.UserId)
            .ExecuteDeleteAsync();

        if (rowsDeleted == 0)
        {
            return NotFound("Komentář žádný tvůj like nemá");
        }

        return Ok();
    }
    
    [HttpGet("liked/{userId:guid}")]
    public async Task<ActionResult<List<Post>>> GetLikedCommentsAsync(Guid userId)
    {
        var likedIds = await db.Likes
            .Where(x => x.UserId == userId && x.LikedType == LikedType.Comment)
            .Select(x => x.LikedId)
            .ToListAsync();
        var posts = await db.Comments
            .Where(x => likedIds.Contains(x.Id))
            .OrderByDescending(x => x.DatePublished)
            .ToListAsync();
        return Ok(posts);
    } 
}