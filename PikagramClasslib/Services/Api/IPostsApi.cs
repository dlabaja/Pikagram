using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using Refit;

namespace PikagramClasslib.Services.Api;

public interface IPostsApi
{
    [Get("/api/posts/{postId}")]
    Task<Post> GetPostAsync(Guid postId);

    [Post("/api/posts/create")]
    Task<Guid> CreatePostAsync([Body] IPostsContract.CreatePostRequest request);

    [Put("/api/posts/{postId}/edit")]
    Task EditPostAsync(Guid postId, [Body] IPostsContract.EditPostRequest request);

    [Delete("/api/posts/{postId}/delete")]
    Task DeletePostAsync(Guid postId);

    [Get("/api/posts/newest")]
    Task<List<Post>> GetNewestPostsAsync();

    [Get("/api/posts/{userId}/user")]
    Task<List<Post>> GetUserPostsAsync(Guid userId);

    [Get("/api/posts/{userId}/liked")]
    Task<List<Post>> GetLikedPostsAsync(Guid userId);

    [Get("/api/posts/{userId}/followed")]
    Task<List<Post>> GetFollowedUserPostsAsync(Guid userId);

    [Post("/api/posts/{postId}/like")]
    Task LikePostAsync(Guid postId, [Body] IPostsContract.LikePostRequest request);

    [Post("/api/posts/{postId}/unlike")]
    Task UnlikePostAsync(Guid postId, [Body] IPostsContract.UnlikePostRequest request);
}