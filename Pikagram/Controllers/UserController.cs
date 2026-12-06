using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Pikagram.ViewModels.ProfileViewModel;
using PikagramAPI.Services;
using PikagramClasslib.Contracts;
using PikagramClasslib.Enums;
using PikagramClasslib.Models;
using PikagramClasslib.Services.Api;
using static Pikagram.Utils.UrlUtils;

namespace Pikagram.Controllers;

[Authorize]
[Route("user")]
public class UserController(UserManager<User> userManager, MediaService mediaService, IUserApi userApi) : Controller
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

        var saveResult = await mediaService.SaveMedia(model.Media, "backgrounds", user.Id.ToString());
        if (!saveResult.HasValue)
        {
            ModelState.AddModelError(string.Empty, "Neplatné pozadí");
            return LocalRedirect(GetProfileUrl());
        }

        if (saveResult.Value.type != MediaType.Image)
        {
            mediaService.RemoveMedia(saveResult.Value.relpath);
            ModelState.AddModelError(string.Empty, "Neplatný formát obrázku");
            return LocalRedirect(GetProfileUrl());
        }

        await userApi.ChangeBackgroundAsync(
            new IUsersContract.ChangeBackgroundRequest(user.Id, WithRandomQueryParam(saveResult.Value.relpath)));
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

        var saveResult = await mediaService.SaveMedia(model.Media, "avatars", user.Id.ToString());
        if (!saveResult.HasValue)
        {
            ModelState.AddModelError(string.Empty, "Neplatná profilovka");
            return LocalRedirect(GetProfileUrl());
        }

        if (saveResult.Value.type != MediaType.Image)
        {
            mediaService.RemoveMedia(saveResult.Value.relpath);
            ModelState.AddModelError(string.Empty, "Neplatný formát obrázku");
            return LocalRedirect(GetProfileUrl());
        }

        await userApi.ChangeAvatarAsync(
            new IUsersContract.ChangeAvatarRequest(user.Id, WithRandomQueryParam(saveResult.Value.relpath)));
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