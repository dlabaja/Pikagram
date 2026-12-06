using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using Refit;

namespace PikagramClasslib.Services.Api;

public interface ICommentsApi
{
    [Post("/api/comments/create/")]
    Task<Guid> CreateCommentAsync([Body] ICommentContract.CreateCommentRequest request);

    [Post("/api/comments/{commentId}/like")]
    Task LikeCommentAsync(Guid commentId, [Body] ICommentContract.LikeCommentRequest request);

    [Post("/api/comments/{commentId}/unlike")]
    Task UnlikeCommentAsync(Guid commentId, [Body] ICommentContract.UnlikeCommentRequest request);

    [Delete("/api/comments/{commentId}/delete")]
    Task DeleteCommentAsync(Guid commentId, [Body] ICommentContract.DeleteCommentRequest request);

    [Get("/api/comments/{userId}/liked")]
    Task<List<Comment>> GetLikedCommentsAsync(Guid userId);
}