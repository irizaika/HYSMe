using Contracts.Models.Message;

namespace MessagingApi.Services.Interfaces
{
    public interface IMessagingService
    {
        Task<List<MessageDto>?> GetMessagesAsync(
            Guid conversationId,
            string currentUserId,
            int page,
            int pageSize);

        Task<bool> MarkAsReadAsync(
            Guid conversationId,
            string currentUserId);
    }
}
