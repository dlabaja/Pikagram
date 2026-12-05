namespace PikagramClasslib.Contracts;

public interface IMessageContract
{
    public record GetMessagesRequest(Guid SenderId, Guid ReceiverId);

    public record SendMessageRequest(Guid SenderId, Guid ReceiverId, string Content);
}