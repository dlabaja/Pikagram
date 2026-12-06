using PikagramClasslib.Contracts;
using PikagramClasslib.Models;
using Refit;

namespace PikagramClasslib.Services.Api;

public interface IMessageApi
{
    [Get("/api/message/{receiverId}")]
    Task<List<Message>> GetMessagesAsync(Guid receiverId, [Query] IMessageContract.GetMessagesRequest request);

    [Post("/api/message/{receiverId}/send")]
    Task SendMessageAsync(Guid receiverId, [Body] IMessageContract.SendMessageRequest request);
}