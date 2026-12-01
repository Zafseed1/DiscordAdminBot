using Discord;
using Discord.WebSocket;
using DiscordBot.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace DiscordBot.Core
{
    internal class BotService : IHostedService
    {
        private readonly DiscordSocketClient _client;
        private readonly IHostApplicationLifetime _lifetime;

        private readonly DiscordOptions _options;

        public BotService(DiscordSocketClient client,
            IHostApplicationLifetime lifetime, 
            IOptions<DiscordOptions> options)
        {
            _client = client;
            _lifetime = lifetime;
            _options = options.Value;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _client.Log += OnLogMessаge;

            Console.WriteLine(_options.GuildId);

            if (string.IsNullOrWhiteSpace(_options.Token))
            {
                Console.WriteLine("Bot Token not found...");

                _lifetime.StopApplication();
                return;
            }

            await _client.LoginAsync(TokenType.Bot, _options.Token);
            await _client.StartAsync();
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _client.Log -= OnLogMessаge;
            await _client.LogoutAsync();
        }

        private static Task OnLogMessаge(LogMessage msg)
        {
            Console.WriteLine(msg.ToString());

            return Task.CompletedTask;
        }
    }
}
