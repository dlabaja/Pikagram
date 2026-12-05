namespace PikagramClasslib.Contracts;

public interface IUsersContract
{
    public record ChangeBackgroundRequest(string Src);

    public record ChangeAvatarRequest(string Src);

    public record ChangeBioRequest(string Bio);

    public record GetFollowersRequest(Guid UserId);
    
    public record GetFollowingRequest(Guid UserId);

    public record GetLikesRequest(Guid UserId);
}