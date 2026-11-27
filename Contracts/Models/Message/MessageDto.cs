namespace Contracts.Models.Message
{
    public class MessageDto
    {
        public Guid Id { get; set; }

        public Guid ConversationId { get; set; }

        public string SenderUserId { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}