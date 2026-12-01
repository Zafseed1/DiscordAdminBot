using Discord;
using Discord.WebSocket;
using DiscordBot.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DiscordBot.Core
{
    internal class BotService : IHostedService
    {
        private readonly DiscordSocketClient _client;
        private readonly DiscordOptions _options;

        public BotService(DiscordSocketClient client, IOptions<DiscordOptions> options)
        {
            _client = client;
            _options = options.Value;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _client.Log += OnLogMessаge;

            await _client.LoginAsync(TokenType.Bot, _options.Token);
            await _client.StartAsync();
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await _client.LogoutAsync();
            _client.Log -= OnLogMessаge;
        }

        private static Task OnLogMessаge(LogMessage msg)
        {
            Console.WriteLine(msg.ToString());

            return Task.CompletedTask;
        }
    }
}
