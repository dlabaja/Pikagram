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
}