using System.ComponentModel.DataAnnotations;

namespace PikagramClasslib.Models;

public class Comment
{
    public Guid Id { get; set; } = Guid.CreateVersion7(); // obsahuje čas
    public Guid? AuthorId { get; set; }
    public Guid PostId { get; set; }
    [MaxLength(250)] 
    public string Text { get; set; } = string.Empty;
    public DateTime DatePublished { get; set; } = DateTime.UtcNow; // nebude bordel v časových zónách
    public virtual User? Author { get; set; }
    public virtual Post Post { get; set; }

    public Comment()
    {
    }

    public Comment(Guid? authorId, Guid postId, string text, DateTime datePublished)
    {
        AuthorId = authorId;
        PostId = postId;
        Text = text;
        DatePublished = datePublished;
    }
}