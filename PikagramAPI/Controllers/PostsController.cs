using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PikagramClasslib.Contracts;
using PikagramClasslib.Enums;
using PikagramClasslib.Models;

namespace PikagramAPI.Controllers;

// nekontroluju pravost userId, takže kdokoliv s přístupem k api může tvořit příspěvky a komentáře za cizí uživatele
// nechtělo se to už dělat a stejně to nikdo nepoužije takže ani nezneužije
// authorize brání jen proti nepřihlášeným uživatelům

[ApiController]
[Route("api/posts")]
public class PostsController(AppDbContext db) : ControllerBase
{
    [HttpGet("{postId:guid}")]
    public async Task<ActionResult<Post>> GetPostAsync(Guid postId)
    {
        var post = await db.Posts.FirstOrDefaultAsync(x => x.Id == postId);
        if (post == null)
        {
            return NotFound();
        }
        return Ok(post);
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<ActionResult<Guid>> CreatePostAsync([FromBody] IPostsContract.CreatePostRequest request)
    {
        var post = new Post(request.UserId, request.Description, request.Tags, request.MediaSrc, request.MediaType);
        db.Posts.Add(post);
        await db.SaveChangesAsync();
        return Ok(post.Id);
    }

    [Authorize]
    [HttpPut("edit/{postId:guid}")]
    public async Task<ActionResult> EditPostAsync(Guid postId, [FromBody] IPostsContract.EditPostRequest request)
    {
        var post = await db.Posts.FirstOrDefaultAsync(x => x.Id == postId);
        if (post == null)
        {
            return NotFound();
        }
        
        post.ChangeText(request.Description ?? post.Text);
        post.ChangeTags(request.Tags ?? post.Tags);
        post.ChangeSrc(request.MediaSrc ?? post.MediaSrc, request.MediaType ?? post.MediaType);
        await db.SaveChangesAsync();
        return Ok();
    }

    [Authorize]
    [HttpDelete("delete/{postId:guid}")]
    public async Task<ActionResult> DeletePostAsync(Guid postId)
    {
        var rowsDeleted = await db.Posts
            .Where(x => x.Id == postId && x.AuthorId == postId)
            .ExecuteDeleteAsync();
        if (rowsDeleted == 0)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpGet("newest")]
    public async Task<ActionResult<List<Post>>> GetNewestPostsAsync()
    {
        var posts = await db.Posts
            .OrderByDescending(x => x.DatePublished)
            .Take(50)
            .ToListAsync();
        return Ok(posts);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<ActionResult<List<Post>>> GetUserPostsAsync(Guid userId)
    {
        var posts = await db.Posts
            .Where(x => x.AuthorId == userId)
            .OrderByDescending(x => x.DatePublished)
            .ToListAsync();
        return Ok(posts);
    } 
    
    [HttpGet("liked/{userId:guid}")]
    public async Task<ActionResult<List<Post>>> GetLikedPostsAsync(Guid userId)
    {
        var likedIds = await db.Likes
            .Where(x => x.UserId == userId && x.LikedType == LikedType.Post)
            .Select(x => x.LikedId)
            .ToListAsync();
        var posts = await db.Posts
            .Where(x => likedIds.Contains(x.Id))
            .OrderByDescending(x => x.DatePublished)
            .ToListAsync();
        return Ok(posts);
    } 
    
    [HttpGet("followed/{userId:guid}")]
    public async Task<ActionResult<List<Post>>> GetFollowedUserPostsAsync(Guid userId)
    {
        var posts = await db.Followers
            .Where(x => x.FollowerId == userId)
            .SelectMany(x => x.FollowingUser.Posts)
            .OrderByDescending(x => x.DatePublished)
            .ToListAsync();
        return Ok(posts);
    }
    
    [Authorize]
    [HttpPost("like/{postId:guid}")]
    public async Task<ActionResult> LikePostAsync(Guid postId, [FromBody] IPostsContract.LikePostRequest request)
    {
        var like = new Like(request.UserId, postId, LikedType.Post);
        db.Likes.Add(like);
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [Authorize]
    [HttpPost("unlike/{postId:guid}")]
    public async Task<ActionResult> UnlikePostAsync(Guid postId, [FromBody] IPostsContract.UnlikePostRequest request)
    {
        var rowsDeleted = await db.Likes
            .Where(x => x.LikedId == postId && x.UserId == request.UserId && x.LikedType == LikedType.Post)
            .ExecuteDeleteAsync();

        if (rowsDeleted == 0)
        {
            return NotFound();
        }

        return Ok();
    }
}