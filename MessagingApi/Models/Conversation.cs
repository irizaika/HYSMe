namespace MessagingApi.Models
{   
    public class Conversation
    {
        public Guid Id { get; set; }

        public Guid? PetReportId { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<ConversationParticipant> Participants { get; set; }
            = new List<ConversationParticipant>();

        public ICollection<Message> Messages { get; set; }
            = new List<Message>();
    }
}
