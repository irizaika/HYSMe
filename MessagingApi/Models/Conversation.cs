using MessagingApi.Models;

public class Conversation
{
    public Guid Id { get; set; }

    public int PetReportId { get; set; }

    // Canonical participant pair
    public string User1Id { get; set; } = "";
    public string User2Id { get; set; } = "";

    public DateTime CreatedAt { get; set; }

    public ICollection<ConversationParticipant> Participants { get; set; }
        = new List<ConversationParticipant>();

    public ICollection<Message> Messages { get; set; }
        = new List<Message>();
}