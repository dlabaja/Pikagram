using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pikagram.Services.Api;
using Pikagram.Utils;
using Pikagram.ViewModels.ProfileViewModel;
using PikagramClasslib.Models;

namespace Pikagram.Controllers;

[Route("profile")]
public class ProfileController(UserManager<User> userManager, IUserApi userApi, IPostsApi postsApi, ICommentsApi commentsApi) : Controller
{
    [HttpGet("{username}")]
    public async Task<IActionResult> ProfilePage(string? username, int tab = 1)
    {
        if (username == null)
        {
            return LocalRedirect("/");
        }
        
        var user = await userApi.GetUserDataByUsernameAsync(username);
        var me = await userManager.GetUserAsync(User);

        var userId = userManager.GetUserGuid(User);
        ViewBag.FollowerCount = user.Followers.Count;
        ViewBag.FollowingCount = user.Following.Count;
        
        tab = Math.Clamp(tab, 1, 4);

        switch (tab)
        {
            case 1:
                ViewBag.Posts = user.Posts
                    .OrderByDescending(x => x.DatePublished)
                    .ToList();
                break;
            case 2:
                ViewBag.LikedPosts = await postsApi.GetLikedPostsAsync(user.Id);
                break;
            case 3:
                ViewBag.Comments = user.Comments
                        .OrderByDescending(x => x.DatePublished)
                        .ToList();
                break;
            case 4:
                ViewBag.LikedComments = await commentsApi.GetLikedCommentsAsync(user.Id);
                break;
        }

        ViewBag.IsFollowing = user.Followers.Select(x => x.FollowerId).Any(x => x == userId);
        ViewBag.Likes = me?.Likes ?? [];
        ViewBag.User = user;

        var model = new ProfileViewModel();
        model.BioForm.Bio = user.Bio;
        
        return View("ProfilePage", model);
    }

    [HttpGet("{username}/followers")]
    public async Task<IActionResult> Followers(string username)
    {
        ViewBag.UserFollowing = new List<Guid>();
        var profileUser = await userApi.GetUserDataByUsernameAsync(username);
        ViewBag.Followers = profileUser.Followers;
        
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return View("Followers");
        }
        
        ViewBag.Username = username;
        ViewBag.UserFollowing = user.Following.Select(x => x.FollowingId).ToList(); 
        return View("Followers");
    }
    
    [HttpGet("{username}/following")]
    public async Task<IActionResult> Following(string username)
    {
        ViewBag.UserFollowing = new List<Guid>();
        var profileUser = await userApi.GetUserDataByUsernameAsync(username);
        ViewBag.Following = profileUser.Following;
        
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return View("Following");
        }

        ViewBag.Username = username;
        ViewBag.UserFollowing = user.Following.Select(x => x.FollowingId).ToList(); 
        return View("Following");
    }
}