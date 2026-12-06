using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pikagram.Services;
using Pikagram.Services.Api;
using Pikagram.Utils;
using Pikagram.ViewModels;
using PikagramClasslib.Contracts;
using PikagramClasslib.Enums;
using PikagramClasslib.Models;
using static Pikagram.Utils.UrlUtils;

namespace Pikagram.Controllers;

[Route("posts")]
public class PostsController(
    UserManager<User> userManager,
    MediaService mediaService,
    IPostsApi postsApi,
    IUserApi userApi,
    ICommentsApi commentsApi) : Controller
{
    public record CreateCommentRequest(string Content);

    [HttpGet("{postId:guid}")]
    public async Task<IActionResult> PostPage(Guid postId)
    {
        var userId = userManager.GetUserGuid(User);
        var post = await postsApi.GetPostAsync(postId);

        var likes = userId.HasValue
            ? await userApi.GetLikesAsync(userId.Value)
            : [];
        ViewBag.Post = post;
        ViewBag.Likes = likes;
        return View("PostPage");
    }

    [Authorize]
    [HttpPost("{postId:guid}/comment")]
    public async Task<IActionResult> Comment(Guid postId, [FromForm] CreateCommentRequest request)
    {
        var userId = userManager.GetUserGuid(User);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        await commentsApi.CreateCommentAsync(postId,
            new ICommentContract.CreateCommentRequest(userId.Value, request.Content));

        return LocalRedirect($"/posts/{postId}");
    }

    [Authorize]
    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new CreatePostViewModel());
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromForm] CreatePostViewModel model)
    {
        var userId = userManager.GetUserGuid(User);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var postId = await postsApi.CreatePostAsync(
            new IPostsContract.CreatePostRequest(userId.Value, model.Text, model.Tags ?? "", MediaType.Image, ""));

        var saveResult = await mediaService.SaveMedia(model.Media, "posts", postId.ToString());
        if (!saveResult.HasValue)
        {
            return BadRequest("Soubor není ani obrázek, ani video");
        }

        await postsApi.EditPostAsync(postId,
            new IPostsContract.EditPostRequest(null, null, saveResult.Value.type, saveResult.Value.relpath));

        return LocalRedirect($"/posts/{postId}");
    }

    [Authorize]
    [HttpGet("{postId:guid}/edit")]
    public async Task<IActionResult> Edit(Guid postId)
    {
        var userId = userManager.GetUserGuid(User);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var post = await postsApi.GetPostAsync(postId);

        if (post.AuthorId != userId)
        {
            return Forbid();
        }

        var model = new EditPostViewModel
        {
            Text = post.Text,
            Tags = post.Tags
        };

        ViewBag.Post = post;
        return View(model);
    }

    [Authorize]
    [HttpPost("{postId:guid}/edit")]
    public async Task<IActionResult> Edit(Guid postId, [FromForm] EditPostViewModel model)
    {
        var userId = userManager.GetUserGuid(User);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? src = null;
        MediaType? type = null;
        if (model.Media != null)
        {
            var saveResult = await mediaService.SaveMedia(model.Media, "posts", postId.ToString());
            if (!saveResult.HasValue)
            {
                return BadRequest("Soubor není ani obrázek, ani video");
            }

            // kvůli invalidaci cache v browseru, aby tam nezůstal původní obrázek
            src = WithRandomQueryParam(saveResult.Value.relpath);
            type = saveResult.Value.type;
        }

        await postsApi.EditPostAsync(postId,
            new IPostsContract.EditPostRequest(
                model.Text, model.Tags, type, src));

        return LocalRedirect($"/posts/{postId}");
    }

    [Authorize]
    [HttpPost("{postId:guid}/delete")]
    public async Task<IActionResult> Delete(Guid postId)
    {
        var userId = userManager.GetUserGuid(User);
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        await postsApi.DeletePostAsync(postId);

        return LocalRedirect("/");
    }
}