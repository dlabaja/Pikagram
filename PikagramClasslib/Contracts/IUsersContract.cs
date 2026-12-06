namespace PikagramClasslib.Contracts;

public interface IUsersContract
{
    public record ChangeBackgroundRequest(Guid UserId, byte[] Content);

    public record ChangeAvatarRequest(Guid UserId, byte[] Content);

    public record ChangeBioRequest(Guid UserId, string Bio);

    public record FollowRequest(Guid UserId);
    
    public record UnfollowRequest(Guid UserId);
}