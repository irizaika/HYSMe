namespace Contracts.Models.Message
{
    public class ConversationDto
    {
        public Guid Id { get; set; }

        public string OtherUserId { get; set; } = string.Empty;

        public string OtherUserName { get; set; } = string.Empty;

        public string? PetReportId { get; set; }

        public string? LastMessage { get; set; }

        public DateTime CreatedAt { get; set; }

        public int UnreadCount { get; set; }
    }
}