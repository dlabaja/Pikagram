using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pikagram.ViewModels.ProfileViewModel;
using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using PikagramClasslib.Services.Api;

namespace Pikagram.Controllers;

[Authorize]
[Route("user")]
public class UserController(UserManager<User> userManager, IUserApi userApi) : Controller
{
    [HttpPost("change-background")]
    public async Task<IActionResult> ChangeBackground(
        [FromForm, Bind(Prefix = nameof(ProfileViewModel.BackgroundForm))]
        ChangeBackgroundViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return LocalRedirect(GetProfileUrl());
        }

        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        using var ms = new MemoryStream();
        await model.Media.CopyToAsync(ms);
        
        await userApi.ChangeBackgroundAsync(
            new IUsersContract.ChangeBackgroundRequest(user.Id, ms.ToArray()));
        return LocalRedirect(GetProfileUrl());
    }

    [HttpPost("change-avatar")]
    public async Task<IActionResult> ChangeAvatar(
        [FromForm, Bind(Prefix = nameof(ProfileViewModel.AvatarForm))]
        ChangeAvatarViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return LocalRedirect(GetProfileUrl());
        }

        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        using var ms = new MemoryStream();
        await model.Media.CopyToAsync(ms);

        await userApi.ChangeAvatarAsync(
            new IUsersContract.ChangeAvatarRequest(user.Id, ms.ToArray()));
        return LocalRedirect(GetProfileUrl());
    }

    [HttpPost("change-bio")]
    public async Task<IActionResult> ChangeBio(
        [FromForm, Bind(Prefix = nameof(ProfileViewModel.BioForm))]
        ChangeBioViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return LocalRedirect(GetProfileUrl());
        }

        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return Unauthorized();
        }

        await userApi.ChangeBioAsync(
            new IUsersContract.ChangeBioRequest(user.Id, model.Bio));
        return LocalRedirect(GetProfileUrl());
    }

    private string GetProfileUrl()
    {
        return $"/profile/{User.Identity?.Name ?? ""}";
    }
}