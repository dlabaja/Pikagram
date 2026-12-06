using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;

namespace PikagramClasslib.Models;

public class User : IdentityUser<Guid>
{
    private static readonly string DefaultAvatarSrc = "/media/avatars/default-avatar.webp";
    private static readonly string DefaultBackgroundSrc = "/media/backgrounds/default-background.webp";
    
    [MaxLength(50)]
    public string FirstName { get; init; }  = string.Empty;
    [MaxLength(50)]
    public string LastName { get; init; }  = string.Empty;
    [MaxLength(250)]
    public string Bio { get; set; } = string.Empty;
    [MaxLength(250)]
    public string AvatarSrc { get; set; } = DefaultAvatarSrc;
    [MaxLength(250)]
    public string BackgroundSrc { get; set; } = DefaultBackgroundSrc;
    public virtual List<Like> Likes { get; set; } = [];
    public virtual List<Post> Posts { get; set; } = [];
    public virtual List<Follower> Followers { get; set; } = [];
    public virtual List<Follower> Following { get; set; } = [];
    public virtual List<Comment> Comments { get; set; } = [];

    public User()
    {
    }

    public void ChangeBio(string newBio)
    {
        Bio = newBio;
    }

    public void ChangeAvatarSrc(string src)
    {
        AvatarSrc = src;
    }
    
    public void ChangeBackgroundSrc(string src)
    {
        BackgroundSrc = src;
    }
}