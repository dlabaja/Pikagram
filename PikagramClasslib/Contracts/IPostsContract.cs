using PikagramClasslib.Enums;

namespace PikagramClasslib.Contracts;

public interface IPostsContract
{
    public record GetPostRequest(Guid PostId);

    public record AddPostRequest(Guid UserId, string Description, string Tags, MediaType MediaType, string MediaSrc);
    
    public record EditPostRequest(Guid PostId, string? Description, string? Tags, MediaType? MediaType, string? MediaSrc);
    
    public record DeletePostRequest(Guid PostId);

    public record GetNewestPostsRequest();

    public record GetUserPostsRequest(Guid UserId);

    public record GetLikedPostsRequest(Guid UserId);

    public record GetFollowedUserPostsRequest(Guid UserId);

    public record CreateCommentRequest(Guid PostId, Guid UserId, string Content);
    
    
}