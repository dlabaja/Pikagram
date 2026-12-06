using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PikagramClasslib.Contracts;
using PikagramClasslib.Models;

namespace PikagramAPI.Controllers;

[Route("api/message")]
public class MessageController(AppDbContext db) : ControllerBase
{
    [HttpGet("{receiverId:guid}")]
    public async Task<ActionResult<List<Message>>> GetMessagesAsync(Guid receiverId, [FromQuery] IMessageContract.GetMessagesRequest request)
    {
        var messages = await db.Messages
            .Include(x => x.Receiver)
            .Include(x => x.Sender)
            .Where(x =>
                (x.SenderId == request.SenderId && x.ReceiverId == receiverId) ||
                (x.SenderId == receiverId && x.ReceiverId == request.SenderId))
            .OrderByDescending(x => x.DateSent)
            .ToListAsync();
        return Ok(messages);
    }
    
    [HttpPost("{receiverId:guid}/send")]
    public async Task<ActionResult> SendMessageAsync(Guid receiverId, [FromBody] IMessageContract.SendMessageRequest request)
    {
        var message = new Message(request.SenderId, receiverId, request.Content);
        db.Messages.Add(message);
        await db.SaveChangesAsync();
        return Ok();
    }
}