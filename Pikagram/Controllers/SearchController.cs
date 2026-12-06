using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pikagram.Services.Api;
using Pikagram.ViewModels;
using PikagramClasslib.Models;

namespace Pikagram.Controllers;

public class SearchController(UserManager<User> userManager, IUserApi userApi) : Controller
{
    public IActionResult Index()
    {
        return View(new SearchViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Index(SearchViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var users = await userApi.GetUsersByUsernameStartAsync(model.Text.Trim().ToLower());

        ViewBag.Users = users;
        ViewBag.Following = new List<Guid>();
        
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return View(model);
        }

        ViewBag.Following = user.Following.Select(x => x.FollowingId).ToList();
        return View(model);
    }
}