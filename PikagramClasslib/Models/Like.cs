using PikagramClasslib.Enums;

namespace PikagramClasslib.Models;

public class Like
{
    public Guid UserId { get; set; }
    public Guid LikedId { get; set; }
    public LikedType LikedType { get; set; }
    public virtual User User { get; set; }

    public Like()
    {
    }

    public Like(Guid userId, Guid likedId, LikedType likedType)
    {
        UserId = userId;
        LikedId = likedId;
        LikedType = likedType;
    }
}