using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pikagram.Utils;
using PikagramClasslib.Contracts;
using PikagramClasslib.Models;

namespace PikagramAPI.Controllers;

[ApiController]
[Route("api/user")]
public class UserController(AppDbContext db) : ControllerBase
{
    [Authorize]
    [HttpPut("change-background")]
    public async Task<ActionResult> ChangeBackgroundAsync([FromBody] IUsersContract.ChangeBackgroundRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == request.UserId);
        if (user == null)
        {
            return NotFound();
        }
        
        user.ChangeBackgroundSrc(UrlUtils.WithRandomQueryParam(request.Src));
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [Authorize]
    [HttpPut("change-avatar")]
    public async Task<ActionResult> ChangeAvatarAsync([FromBody] IUsersContract.ChangeAvatarRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == request.UserId);
        if (user == null)
        {
            return NotFound();
        }
        
        user.ChangeAvatarSrc(UrlUtils.WithRandomQueryParam(request.Src));
        await db.SaveChangesAsync();
        return Ok();
    }
    
    [Authorize]
    [HttpPut("change-bio")]
    public async Task<ActionResult> ChangeBioAsync([FromBody] IUsersContract.ChangeBioRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == request.UserId);
        if (user == null)
        {
            return NotFound();
        }
        
        user.ChangeBio(UrlUtils.WithRandomQueryParam(request.Bio));
        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("followers/{userId:guid}")]
    public async Task<ActionResult<List<User>>> GetFollowersAsync(Guid userId)
    {
        var followers = await db.Followers
            .Where(x => x.FollowingId == userId)
            .ToListAsync();
        return Ok(followers);
    }
    
    [HttpGet("following/{userId:guid}")]
    public async Task<ActionResult<List<User>>> GetFollowingAsync(Guid userId)
    {
        var followers = await db.Followers
            .Where(x => x.FollowerId == userId)
            .ToListAsync();
        return Ok(followers);
    }
    
    [HttpGet("likes/{userId:guid}")]
    public async Task<ActionResult<List<Like>>> GetLikesAsync(Guid userId)
    {
        var likes = await db.Likes
            .Where(x => x.UserId == userId)
            .ToListAsync();
        return Ok(likes);
    }

    [HttpGet("user/{username}")]
    public async Task<ActionResult<User>> GetUserDataAsync(string username)
    {
        var user = await db.Users
            .Include(user => user.Posts)
            .Include(user => user.Likes)
            .Include(user => user.Comments)
            .Include(user => user.Followers)
            .Include(user => user.Following)
            .FirstOrDefaultAsync(x => x.UserName == username.ToLower());
        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpGet("search/{usernameStart}")]
    public async Task<ActionResult<List<User>>> GetUsersAsync(string usernameStart)
    {
        var users = await db.Users
            .Where(x => x.UserName != null && x.UserName.StartsWith(usernameStart))
            .ToListAsync();
        return Ok(users);
    }
    
    [Authorize]
    [HttpPost("follow/{followedUserId:guid}")]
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
    
    [Authorize]
    [HttpPost("unfollow/{unfollowedUserId:guid}")]
    public async Task<IActionResult> UnfollowAsync(Guid unfollowedUserId, [FromBody] IUsersContract.FollowRequest request)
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