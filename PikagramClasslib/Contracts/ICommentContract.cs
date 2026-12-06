namespace PikagramClasslib.Contracts;

public interface ICommentContract
{
    public record CreateCommentRequest(Guid PostId, Guid? UserId, string Content);

    public record LikeCommentRequest(Guid UserId);
    
    public record UnlikeCommentRequest(Guid UserId);
    
    public record DeleteCommentRequest(Guid UserId);
}