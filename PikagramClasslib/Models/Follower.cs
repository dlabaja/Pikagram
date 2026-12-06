namespace PikagramClasslib.Models;

public class Follower
{
    // pk je (FollowerId, FollowingId)
    // já (follower) (sleduju) jeho (following)
    public Guid FollowerId { get; set; }
    public Guid FollowingId { get; set; }
    public virtual User FollowerUser { get; set; }
    public virtual User FollowingUser { get; set; }

    public Follower()
    {
        
    }

    public Follower(Guid followerId, Guid followingId)
    {
        FollowerId = followerId;
        FollowingId = followingId;
    }
}