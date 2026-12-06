using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using Refit;

namespace Pikagram.Services.Api;

public interface ICommentsApi
{
    [Post("/api/comments/create/{postId}")]
    Task<Guid> CreateCommentAsync(Guid postId, [Body] ICommentContract.CreateCommentRequest request);

    [Post("/api/comments/like/{commentId}")]
    Task LikeCommentAsync(Guid commentId, [Body] ICommentContract.LikeCommentRequest request);

    [Post("/api/comments/unlike/{commentId}")]
    Task UnlikeCommentAsync(Guid commentId, [Body] ICommentContract.UnlikeCommentRequest request);

    [Delete("/api/comments/delete/{commentId}")]
    Task DeleteCommentAsync(Guid commentId, [Body] ICommentContract.DeleteCommentRequest request);

    [Get("/api/comments/liked/{userId}")]
    Task<List<Comment>> GetLikedCommentsAsync(Guid userId);
}