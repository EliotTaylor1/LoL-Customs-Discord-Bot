using NetCord;

namespace lol_customs_discord_bot;

public class Series(string name, User owner, int numOfGames)
{
    private string SeriesName { get; } = name;
    private int NumOfGames { get; } = numOfGames;
    private string OwnerName { get; } = owner.Username;
    private ulong OwnerId { get; } = owner.Id;
    private DateTime CreatedAt { get; } = DateTime.UtcNow;
    private DateTime UpdatedAt { get; } = DateTime.UtcNow;

    public override string ToString()
    {
        return $"""
                Series Name: {SeriesName}
                Number of games: Bo{NumOfGames}
                Owner: {OwnerName} {owner}
                Owner Id: {OwnerId}
                Created At: {CreatedAt}
                Last Updated At: {UpdatedAt}
                """;
    }
}