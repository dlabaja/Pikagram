namespace PikagramClasslib.Contracts;

public interface IUsersContract
{
    public record ChangeBackgroundRequest(Guid UserId, string Src);

    public record ChangeAvatarRequest(Guid UserId, string Src);

    public record ChangeBioRequest(Guid UserId, string Bio);

    public record FollowRequest(Guid UserId);
    
    public record UnfollowRequest(Guid UserId);
}