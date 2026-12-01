namespace DiscordBot.Configuration
{
    public class DiscordOptions
    {
        public string? Token { get; set; }
        public ulong? GuildId { get; set; }
        public ulong? LogChannelId { get; set; }
        public ulong[] ModeratorRoleIds { get; set; } = [];

    }
}