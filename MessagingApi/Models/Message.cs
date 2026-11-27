namespace MessagingApi.Models
{
    public class Message
    {
        public Guid Id { get; set; }

        public Guid ConversationId { get; set; }

        public string SenderUserId { get; set; } = "";

        public string Text { get; set; } = "";

        public DateTime CreatedAt { get; set; }
    }
}
