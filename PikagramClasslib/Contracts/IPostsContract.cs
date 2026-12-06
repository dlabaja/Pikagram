using PikagramClasslib.Enums;

namespace PikagramClasslib.Contracts;

public interface IPostsContract
{
    public record CreatePostRequest(Guid UserId, string Description, string Tags, MediaType MediaType, string MediaSrc);
    
    public record EditPostRequest(string? Description, string? Tags, MediaType? MediaType, string? MediaSrc);

    public record LikePostRequest(Guid UserId);
    
    public record UnlikePostRequest(Guid UserId);
}