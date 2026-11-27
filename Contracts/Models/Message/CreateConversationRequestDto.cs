namespace Contracts.Models.Message
{
    public class CreateConversationRequestDto
    {
        public string OtherUserId { get; set; } = string.Empty;

        // Optional: associate the conversation with a pet report
        public string? PetReportId { get; set; }
    }
}
