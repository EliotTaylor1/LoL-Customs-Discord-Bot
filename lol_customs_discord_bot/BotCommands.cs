using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;

namespace lol_customs_discord_bot;

public class BotCommands : ApplicationCommandModule<ApplicationCommandContext>
{
    [SlashCommand("start", "Starts a series")]
    public string CreateSeries(string seriesName, int numOfGames)
    {
        var owner = Context.User;
        var series = new Series(seriesName, owner, numOfGames);
        return $"New series created: \n{series.ToString()}";
    }
};