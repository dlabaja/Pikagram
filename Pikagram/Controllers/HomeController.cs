using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PikagramClasslib.Models;
using PikagramClasslib.Services.Api;

namespace Pikagram.Controllers;

public class HomeController(UserManager<User> userManager, IPostsApi postsApi) : Controller
{
    public async Task<IActionResult> Index(int tab = 1)
    {
        tab = Math.Clamp(tab, 1, 4);
        ViewBag.Posts = new List<Post>();
        ViewBag.Likes = new List<Like>();
        
        var user = await userManager.GetUserAsync(User);
        ViewBag.Likes = user?.Likes ?? [];
        
        if (tab == 1 || user == null)
        {
            ViewBag.Posts = await postsApi.GetNewestPostsAsync();
            return View();
        }
        
        switch (tab)
        {
            case 2:
                ViewBag.Posts = await postsApi.GetUserPostsAsync(user.Id);
                break;
            case 3:
                ViewBag.Posts = await postsApi.GetLikedPostsAsync(user.Id);
                break;
            case 4:
                ViewBag.Posts = await postsApi.GetFollowedUserPostsAsync(user.Id);
                break;
        }

        return View();
    }
}
