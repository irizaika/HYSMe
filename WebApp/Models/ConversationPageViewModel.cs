using Contracts.Models.Message;

namespace WebApp.Models;

public class ConversationPageViewModel
{
    public List<ConversationDto> Conversations { get; set; } = [];

    public ConversationDto? SelectedConversation { get; set; }

    public List<MessageDto> Messages { get; set; } = [];

    public string CurrentUserId { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }
}
