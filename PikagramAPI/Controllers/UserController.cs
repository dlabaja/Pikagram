using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PikagramAPI.Services;
using PikagramClasslib.Contracts;
using PikagramClasslib.Enums;
using PikagramClasslib.Models;
using static PikagramAPI.Utils.UrlUtils;

namespace PikagramAPI.Controllers;

[ApiController]
[Route("api/user")]
public class UserController(AppDbContext db, MediaService mediaService) : ControllerBase
{
    [HttpPut("change-background")]
    public async Task<ActionResult> ChangeBackgroundAsync([FromBody] IUsersContract.ChangeBackgroundRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == request.UserId);
        if (user == null)
        {
            return NotFound();
        }
        
        var saveResult = await mediaService.SaveMedia(new MemoryStream(request.Content), "backgrounds", user.Id.ToString());
        if (!saveResult.HasValue)
        {
            return BadRequest();
        }

        if (saveResult.Value.type != MediaType.Image)
        {
            mediaService.RemoveMedia(saveResult.Value.relpath);
            return BadRequest();
        }
        
        user.ChangeBackgroundSrc(WithRandomQueryParam(saveResult.Value.relpath));
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [HttpPut("change-avatar")]
    public async Task<ActionResult> ChangeAvatarAsync([FromBody] IUsersContract.ChangeAvatarRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == request.UserId);
        if (user == null)
        {
            return NotFound();
        }
        
        var saveResult = await mediaService.SaveMedia(new MemoryStream(request.Content), "avatars", user.Id.ToString());
        if (!saveResult.HasValue)
        {
            return BadRequest();
        }

        if (saveResult.Value.type != MediaType.Image)
        {
            mediaService.RemoveMedia(saveResult.Value.relpath);
            return BadRequest();
        }
        
        user.ChangeAvatarSrc(WithRandomQueryParam(saveResult.Value.relpath));
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [HttpPut("change-bio")]
    public async Task<ActionResult> ChangeBioAsync([FromBody] IUsersContract.ChangeBioRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == request.UserId);
        if (user == null)
        {
            return NotFound();
        }
        
        user.ChangeBio(request.Bio);
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [HttpGet("{userId:guid}")]
    public async Task<ActionResult<User>> GetUserAsync(Guid userId)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }
    
    [HttpGet("{username}")]
    public async Task<ActionResult<User>> GetUserByUsernameAsync(string username)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(x => x.UserName == username);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpGet("{userId:guid}/followers")]
    public async Task<ActionResult<List<User>>> GetFollowersAsync(Guid userId)
    {
        var followers = await db.Followers
            .Where(x => x.FollowingId == userId)
            .Select(x => x.FollowerUser)
            .ToListAsync();

        return Ok(followers);
    }

    [HttpGet("{userId:guid}/following")]
    public async Task<ActionResult<List<User>>> GetFollowingAsync(Guid userId)
    {
        var following = await db.Followers
            .Where(x => x.FollowerId == userId)
            .Select(x => x.FollowerUser)
            .ToListAsync();

        return Ok(following);
    }

    [HttpGet("{userId:guid}/posts")]
    public async Task<ActionResult<List<Post>>> GetPostsAsync(Guid userId)
    {
        var posts = await db.Posts
            .Where(x => x.AuthorId == userId)
            .OrderByDescending(x => x.DatePublished)
            .ToListAsync();

        return Ok(posts);
    }
    
    [HttpGet("{userId:guid}/comments")]
    public async Task<ActionResult<List<Comment>>> GetCommentsAsync(Guid userId)
    {
        var comments = await db.Comments
            .Where(x => x.AuthorId == userId)
            .OrderByDescending(x => x.DatePublished)
            .ToListAsync();

        return Ok(comments);
    }
    
    [HttpGet("{userId:guid}/likes")]
    public async Task<ActionResult<List<Like>>> GetLikesAsync(Guid userId)
    {
        var likes = await db.Likes
            .Where(x => x.UserId == userId)
            .ToListAsync();
        return Ok(likes);
    }

    [HttpGet("{usernameStart}/search")]
    public async Task<ActionResult<List<User>>> GetUsersByUsernameStartAsync(string usernameStart)
    {
        var users = await db.Users
            .Where(x => x.UserName != null && x.UserName.StartsWith(usernameStart))
            .ToListAsync();
        return Ok(users);
    }
    
    [HttpPost("{followedUserId:guid}/follow")]
    public async Task<IActionResult> FollowAsync(Guid followedUserId, [FromBody] IUsersContract.FollowRequest request)
    {
        if (followedUserId == request.UserId)
        {
            return BadRequest("Nemůžeš sledovat sám sebe");
        }
        
        db.Followers.Add(new Follower(request.UserId, followedUserId));
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [HttpPost("{unfollowedUserId:guid}/unfollow")]
    public async Task<IActionResult> UnfollowAsync(Guid unfollowedUserId, [FromBody] IUsersContract.UnfollowRequest request)
    {
        if (unfollowedUserId == request.UserId)
        {
            return BadRequest("Nemůžeš nesledovat sám sebe");
        }
        
        var rowsDeleted = await db.Followers
            .Where(x => x.FollowerId == request.UserId && x.FollowingId == unfollowedUserId)
            .ExecuteDeleteAsync();

        if (rowsDeleted == 0)
        {
            return NotFound();
        }
        
        return Ok();
    }
}