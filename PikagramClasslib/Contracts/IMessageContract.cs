namespace PikagramClasslib.Contracts;

public interface IMessageContract
{
    public record GetMessagesRequest(Guid SenderId);

    public record SendMessageRequest(Guid SenderId, string Content);
}