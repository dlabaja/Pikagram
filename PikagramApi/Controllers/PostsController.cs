using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PikagramShared;
using PikagramShared.Enums;
using PikagramShared.Models;
using PikagramShared.Utils;

namespace PikagramApi.Controllers;

[Authorize]
[ApiController]
[Route("api/posts")]
public class PostsController(AppDbContext db, UserManager<User> userManager) : Controller
{
    [HttpPost("{postId:guid}/like")]
    public async Task<IActionResult> Like(Guid postId)
    {
        var userId = userManager.GetUserGuid(User);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        db.Likes.Add(new Like(userId.Value, postId, LikedType.Post));

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("Na příspěvku už like je");
        }

        return Ok();
    }
    
    [HttpPost("{postId:guid}/unlike")]
    public async Task<IActionResult> Unlike(Guid postId)
    {
        var userId = userManager.GetUserGuid(User);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var rowsDeleted = await db.Likes
            .Where(x => x.LikedId == postId && x.UserId == userId && x.LikedType == LikedType.Post)
            .ExecuteDeleteAsync();

        if (rowsDeleted == 0)
        {
            return NotFound("Příspěvek žádný tvůj like nemá");
        }

        return Ok();
    }
}