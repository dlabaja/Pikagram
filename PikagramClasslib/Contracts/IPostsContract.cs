namespace PikagramClasslib.Contracts;

public interface IPostsContract
{
    public record CreatePostRequest(Guid UserId, string Description, string Tags, byte[] Content);
    
    public record EditPostRequest(string? Description, string? Tags, byte[]? Content);

    public record LikePostRequest(Guid UserId);
    
    public record UnlikePostRequest(Guid UserId);
}