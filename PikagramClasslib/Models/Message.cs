using System.ComponentModel.DataAnnotations;

namespace PikagramClasslib.Models;

public class Message
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid SenderId { get; set; }
    public Guid ReceiverId { get; set; }
    public DateTime DateSent { get; set; } = DateTime.UtcNow;
    [MaxLength(250)] 
    public string Text { get; set; } = string.Empty;
    public virtual User Sender { get; set; }
    public virtual User Receiver { get; set; }

    public Message()
    {
    }

    public Message(Guid senderId, Guid receiverId, string text)
    {
        SenderId = senderId;
        ReceiverId = receiverId;
        Text = text;
    }
}