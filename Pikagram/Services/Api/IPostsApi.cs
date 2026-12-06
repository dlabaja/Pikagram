using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using Refit;

namespace Pikagram.Services.Api;

public interface IPostsApi
{
    [Get("/api/posts/{postId}")]
    Task<Post> GetPostAsync(Guid postId);

    [Post("/api/posts/create")]
    Task<Guid> CreatePostAsync([Body] IPostsContract.CreatePostRequest request);

    [Put("/api/posts/edit/{postId}")]
    Task EditPostAsync(Guid postId, [Body] IPostsContract.EditPostRequest request);

    [Delete("/api/posts/delete/{postId}")]
    Task DeletePostAsync(Guid postId);

    [Get("/api/posts/newest")]
    Task<List<Post>> GetNewestPostsAsync();

    [Get("/api/posts/user/{userId}")]
    Task<List<Post>> GetUserPostsAsync(Guid userId);

    [Get("/api/posts/liked/{userId}")]
    Task<List<Post>> GetLikedPostsAsync(Guid userId);

    [Get("/api/posts/followed/{userId}")]
    Task<List<Post>> GetFollowedUserPostsAsync(Guid userId);

    [Post("/api/posts/like/{postId}")]
    Task LikePostAsync(Guid postId, [Body] IPostsContract.LikePostRequest request);

    [Post("/api/posts/unlike/{postId}")]
    Task UnlikePostAsync(Guid postId, [Body] IPostsContract.UnlikePostRequest request);
}