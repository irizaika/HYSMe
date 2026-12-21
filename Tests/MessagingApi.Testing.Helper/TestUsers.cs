using Contracts.Models;

namespace MessagingApi.Testing.Helper;

public static class TestUsers
{
    public const string CurrentUserId = "current-user";
    public const string OtherUserId = "other-user";
    public const string AliceId = "alice";
    public const string BobId = "bob";

    public static IReadOnlyDictionary<string, UserSummaryDto> CreateUserSummaries()
    {
        return new Dictionary<string, UserSummaryDto>
        {
            [CurrentUserId] = new() { ID = CurrentUserId, Name = "Current User" },
            [OtherUserId] = new() { ID = OtherUserId, Name = "Other User" },
            [AliceId] = new() { ID = AliceId, Name = "Alice" },
            [BobId] = new() { ID = BobId, Name = "Bob" }
        };
    }
}
