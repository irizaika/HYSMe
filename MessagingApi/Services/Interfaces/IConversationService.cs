using Contracts.Models.Message;

namespace MessagingApi.Services.Interfaces
{
    public interface IConversationService
    {
        Task<ConversationDto?> CreateAsync(
            string currentUserId,
            CreateConversationRequestDto request);

        Task<List<ConversationDto>> GetMyConversationsAsync(
            string currentUserId);

        Task<ConversationDto?> GetByIdAsync(
            Guid conversationId,
            string currentUserId);
    }
}
