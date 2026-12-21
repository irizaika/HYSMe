using MessagingApi.Models;

namespace MessagingApi.Testing.Helper;

public static class ConversationTestData
{
    public static Conversation CreateConversation(
        string firstUserId = TestUsers.CurrentUserId,
        string secondUserId = TestUsers.OtherUserId,
        int petReportId = 42)
    {
        var sortedUserIds = new[] { firstUserId, secondUserId }
            .OrderBy(userId => userId, StringComparer.Ordinal)
            .ToArray();
        var createdAt = DateTime.UtcNow;

        return new Conversation
        {
            Id = Guid.NewGuid(),
            PetReportId = petReportId,
            User1Id = sortedUserIds[0],
            User2Id = sortedUserIds[1],
            CreatedAt = createdAt,
            Participants =
            [
                new ConversationParticipant { UserId = firstUserId, JoinedAt = createdAt },
                new ConversationParticipant { UserId = secondUserId, JoinedAt = createdAt }
            ]
        };
    }

    public static Message CreateMessage(
        Guid conversationId,
        string senderUserId,
        string text,
        DateTime? createdAt = null)
    {
        return new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversationId,
            SenderUserId = senderUserId,
            Text = text,
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
    }
}
