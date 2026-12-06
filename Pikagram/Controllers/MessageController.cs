using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Pikagram.Utils;
using Pikagram.ViewModels;
using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using PikagramClasslib.Services.Api;

namespace Pikagram.Controllers;

[Authorize]
[Route("message")]
public class MessageController(UserManager<User> userManager, IMessageApi messageApi, IUserApi userApi) : Controller
{
    [HttpGet("{receiverId:guid}")]
    public async Task<IActionResult> MessagePage(Guid receiverId)
    {
        var senderId = userManager.GetUserGuid(User);
        if (!senderId.HasValue)
        {
            return Unauthorized();
        }

        var receiver = await userApi.GetUserAsync(receiverId);

        var messages = await messageApi.GetMessagesAsync(receiverId,
            new IMessageContract.GetMessagesRequest(senderId.Value));

        ViewBag.Receiver = receiver;
        ViewBag.Messages = messages;
        return View("MessagePage");
    }
    
    [HttpPost("{receiverId:guid}/send")]
    public async Task<IActionResult> Send(Guid receiverId, SendMessageViewModel model)
    {
        var senderId = userManager.GetUserGuid(User);
        if (!senderId.HasValue)
        {
            return Unauthorized();
        }

        await messageApi.SendMessageAsync(receiverId,
            new IMessageContract.SendMessageRequest(senderId.Value, model.Message));
        return LocalRedirect(GetMessageUrl(receiverId));
    }
    
    private string GetMessageUrl(Guid receiverId)
    {
        return $"/message/{receiverId}";
    }
}