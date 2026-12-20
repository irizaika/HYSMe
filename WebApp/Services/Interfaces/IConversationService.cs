using Contracts.Models.Message;

namespace WebApp.Services.Interfaces;

public interface IConversationService
{
    Task<List<ConversationDto>?> GetMyConversationsAsync();

    Task<List<MessageDto>?> GetMessagesAsync(Guid conversationId);

    Task<ConversationDto?> CreateConversationAsync(string otherUserId, int petId);

    Task<MessageDto?> SendMessageAsync(Guid conversationId, string text);

    Task<bool> MarkAsReadAsync(Guid conversationId);

}