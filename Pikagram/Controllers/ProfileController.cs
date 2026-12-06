using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pikagram.Utils;
using Pikagram.ViewModels.ProfileViewModel;
using PikagramClasslib.Models;
using PikagramClasslib.Services.Api;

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
        
        var user = await userApi.GetUserByUsernameAsync(username);
        var followers = await userApi.GetFollowersAsync(user.Id);
        var following = await userApi.GetFollowingAsync(user.Id);
        var me = await userManager.GetUserAsync(User);

        var userId = userManager.GetUserGuid(User);
        ViewBag.FollowerCount = followers.Count;
        ViewBag.FollowingCount = following.Count;
        
        tab = Math.Clamp(tab, 1, 4);

        switch (tab)
        {
            case 1:
                ViewBag.Posts = await userApi.GetPostsAsync(user.Id);
                break;
            case 2:
                ViewBag.LikedPosts = await postsApi.GetLikedPostsAsync(user.Id);
                break;
            case 3:
                ViewBag.Comments = await userApi.GetCommentsAsync(user.Id);
                break;
            case 4:
                ViewBag.LikedComments = await commentsApi.GetLikedCommentsAsync(user.Id);
                break;
        }

        ViewBag.IsFollowing = userId.HasValue && following.Select(x => x.Id).Contains(userId.Value);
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
        var profileUser = await userApi.GetUserByUsernameAsync(username);
        ViewBag.Followers = await userApi.GetFollowersAsync(profileUser.Id);
        
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return View("Followers");
        }
        
        ViewBag.Username = username;
        ViewBag.UserFollowing = user.Following.Select(x => x.FollowingId).ToList();
        ViewBag.Me = user;
        return View("Followers");
    }
    
    [HttpGet("{username}/following")]
    public async Task<IActionResult> Following(string username)
    {
        ViewBag.UserFollowing = new List<Guid>();
        var profileUser = await userApi.GetUserByUsernameAsync(username);
        ViewBag.Following = await userApi.GetFollowingAsync(profileUser.Id);
        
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