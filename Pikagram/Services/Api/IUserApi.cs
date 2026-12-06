using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using Refit;

namespace Pikagram.Services.Api;

public interface IUserApi
{
    [Put("/api/user/change-background")]
    Task ChangeBackgroundAsync([Body] IUsersContract.ChangeBackgroundRequest request);

    [Put("/api/user/change-avatar")]
    Task ChangeAvatarAsync([Body] IUsersContract.ChangeAvatarRequest request);

    [Put("/api/user/change-bio")]
    Task ChangeBioAsync([Body] IUsersContract.ChangeBioRequest request);

    [Get("/api/user/likes/{userId}")]
    Task<List<Like>> GetLikesAsync(Guid userId);

    [Get("/api/user/data/{userId}")]
    Task<User> GetUserDataAsync(Guid userId);

    [Get("/api/user/data/{username}")]
    Task<User> GetUserDataByUsernameAsync(string username);

    [Get("/api/user/search/{usernameStart}")]
    Task<List<User>> GetUsersByUsernameStartAsync(string usernameStart);

    [Post("/api/user/follow/{followedUserId}")]
    Task FollowAsync(Guid followedUserId, [Body] IUsersContract.FollowRequest request);

    [Post("/api/user/unfollow/{unfollowedUserId}")]
    Task UnfollowAsync(Guid unfollowedUserId, [Body] IUsersContract.UnfollowRequest request);
}