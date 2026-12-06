using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using Refit;

namespace PikagramClasslib.Services.Api;

public interface IUserApi
{
    [Put("/api/user/change-background")]
    Task ChangeBackgroundAsync([Body] IUsersContract.ChangeBackgroundRequest request);

    [Put("/api/user/change-avatar")]
    Task ChangeAvatarAsync([Body] IUsersContract.ChangeAvatarRequest request);

    [Put("/api/user/change-bio")]
    Task ChangeBioAsync([Body] IUsersContract.ChangeBioRequest request);

    [Get("/api/user/{userId}")]
    Task<User> GetUserAsync(Guid userId);

    [Get("/api/user/{username}")]
    Task<User> GetUserByUsernameAsync(string username);

    [Get("/api/user/{userId}/followers")]
    Task<List<User>> GetFollowersAsync(Guid userId);

    [Get("/api/user/{userId}/following")]
    Task<List<User>> GetFollowingAsync(Guid userId);

    [Get("/api/user/{userId}/posts")]
    Task<List<Post>> GetPostsAsync(Guid userId);

    [Get("/api/user/{userId}/comments")]
    Task<List<Comment>> GetCommentsAsync(Guid userId);

    [Get("/api/user/{userId}/likes")]
    Task<List<Like>> GetLikesAsync(Guid userId);

    [Get("/api/user/{usernameStart}/search")]
    Task<List<User>> GetUsersByUsernameStartAsync(string usernameStart);

    [Post("/api/user/{followedUserId}/follow")]
    Task FollowAsync(Guid followedUserId, [Body] IUsersContract.FollowRequest request);

    [Post("/api/user/{unfollowedUserId}/unfollow")]
    Task UnfollowAsync(Guid unfollowedUserId, [Body] IUsersContract.UnfollowRequest request);
}