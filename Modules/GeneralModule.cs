using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using System.Diagnostics.CodeAnalysis;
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

            if (target is SocketGuildUser guildUser)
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

        [SlashCommand("serverinfo", "Display server information")]
        [RequireContext(ContextType.Guild)]
        public async Task ServerInfoAsync()
        {
            EmbedBuilder embedBuilder = new();

            SocketGuild guild = Context.Guild;

            int memnersInGuild = guild.Users.Count;
            int botsInGuild = guild.Users.Count(user => user.IsBot);

            embedBuilder
                .WithTitle("Server Information")
                .WithDescription($"Information about {guild.Name}")
                .AddField("Server ID", guild.Id, true)
                .AddField("Owner", guild.Owner?.DisplayName ?? "None", true)
                .AddField("Created at", guild.CreatedAt.ToString("dd.MM.yyyy"), true)
                .AddField("Members", guild.MemberCount, true)
                .AddField("Humans", memnersInGuild - botsInGuild, true)
                .AddField("Bots", botsInGuild, true)
                .AddField("Test channels", guild.TextChannels.Count, true)
                .AddField("Voice channels", guild.VoiceChannels.Count, true)
                .AddField("Roles", guild.Roles.Count(role => role.Id != guild.EveryoneRole.Id), true)
                .AddField("Boosts", guild.PremiumSubscriptionCount, true)
                .WithThumbnailUrl(guild.IconUrl)
                .WithColor(Color.Blue);

            Embed embed = embedBuilder.Build();

            await RespondAsync(embed: embed, ephemeral: true);
        }
    }
}
