using Discord;
using Discord.WebSocket;
using DiscordBot.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DiscordBot.Core
{
    internal class BotService : IHostedService
    {
        private readonly DiscordSocketClient _client;
        private readonly DiscordOptions _options;
        private readonly ILogger<BotService> _logger;

        public BotService(DiscordSocketClient client, IOptions<DiscordOptions> options, ILogger<BotService> logger)
        {
            _client = client;
            _options = options.Value;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _client.Log += OnLogMessаge;

            _logger.LogInformation("Bot is Starting...");

            await _client.LoginAsync(TokenType.Bot, _options.Token);
            await _client.StartAsync();
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Bot is Shuting down...");

            await _client.LogoutAsync();
            _client.Log -= OnLogMessаge;
        }

        private Task OnLogMessаge(LogMessage msg)
        {
            LogLevel logLevel = msg.Severity switch
            {
                LogSeverity.Error => LogLevel.Error,
                LogSeverity.Info => LogLevel.Information,
                LogSeverity.Critical => LogLevel.Critical,
                LogSeverity.Warning => LogLevel.Warning,
                LogSeverity.Verbose => LogLevel.Trace,
                LogSeverity.Debug => LogLevel.Debug,
                _ => LogLevel.Warning
            };

            _logger.Log(logLevel, msg.Exception, "[{Source}] {Message}", msg.Source, msg.Message);

            return Task.CompletedTask;
        }
    }
}
