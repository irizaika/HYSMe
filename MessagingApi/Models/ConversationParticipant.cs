namespace MessagingApi.Models
{
    public class ConversationParticipant
    {
        public Guid ConversationId { get; set; }

        public string UserId { get; set; } = "";

        public DateTime JoinedAt { get; set; }

        public Guid? LastReadMessageId { get; set; }
    }
}
