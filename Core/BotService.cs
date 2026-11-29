using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace DiscordBot.Core
{
    internal class BotService : IHostedService
    {
        private readonly DiscordSocketClient _client;
        private readonly IConfiguration _configuration;
        private readonly IHostApplicationLifetime _lifetime;

        public BotService(DiscordSocketClient client, IConfiguration configuration, IHostApplicationLifetime lifetime)
        {
            _client = client;
            _configuration = configuration;
            _lifetime = lifetime;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            string? botToken = _configuration["Discord:Token"];

            _client.Log += OnLogMessаge;

            if (string.IsNullOrWhiteSpace(botToken))
            {
                Console.WriteLine("Bot Token not found...");

                _lifetime.StopApplication();
                return;
            }

            await _client.LoginAsync(TokenType.Bot, botToken);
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
