using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pikagram.Utils;
using Pikagram.ViewModels;
using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using PikagramClasslib.Services.Api;

namespace Pikagram.Controllers;

[Route("posts")]
public class PostsController(
    UserManager<User> userManager,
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

        await commentsApi.CreateCommentAsync(new ICommentContract.CreateCommentRequest(postId, userId.Value, request.Content));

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

        using var ms = new MemoryStream();
        await model.Media.CopyToAsync(ms);
        
        var postId = await postsApi.CreatePostAsync(
            new IPostsContract.CreatePostRequest(userId.Value, model.Text, model.Tags ?? "", ms.ToArray()));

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

        using var ms = new MemoryStream();
        if (model.Media != null)
        {
            await model.Media.CopyToAsync(ms);
        }

        await postsApi.EditPostAsync(postId,
            new IPostsContract.EditPostRequest(model.Text, model.Tags, ms.ToArray()));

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