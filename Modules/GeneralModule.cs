using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using System.Linq;

namespace DiscordBot.Modules
{

    public class GeneralModule : InteractionModuleBase<SocketInteractionContext>
    {
        public GeneralModule() { }

        [SlashCommand("ping", "Check bot responsiveness")]
        public async Task PingAsync()
        {
            await RespondAsync("Pong!");
        }

        [SlashCommand("userinfo", "Display user information")]
        public async Task UserInfoAsync([Summary("user", "Select a user")] SocketUser? user = null)
        {
            EmbedBuilder embedBuilder = new();
            SocketUser target = user ?? Context.User;

            embedBuilder
                .WithTitle("User Information")
                .WithDescription($"Information about @{target.Username}")
                .AddField("Username", target.Username, true)
                .AddField("User ID", target.Id, true)
                .AddField("Account created", target.CreatedAt.ToString("dd.MM.yyyy"), true)
                .WithThumbnailUrl(target.GetDisplayAvatarUrl())
                .WithFooter($"Requested by {Context.User.Username}")
                .WithColor(Color.Blue);

            if(target is SocketGuildUser guildUser) 
            {
                var roleNames = guildUser.Roles
                    .Where(role => role.Id != guildUser.Guild.EveryoneRole.Id)
                    .OrderByDescending(role => role.Id)
                    .Select(role => role.Name);

                string rolesText = string.Join(", ", roleNames);

                embedBuilder
                    .AddField("Joined server", guildUser.JoinedAt?.ToString("dd.MM.yyyy") ?? "Unknown", true)
                    .AddField("Is bot", target.IsBot ? "Yes" : "No", true)
                    .AddField("Roles", string.IsNullOrWhiteSpace(rolesText) ? "No roles" : rolesText, true);

            }

            Embed embed = embedBuilder.Build();

            await RespondAsync(embed: embed, ephemeral: true);
        }
    }
}
