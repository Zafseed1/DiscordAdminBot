using Discord;
using Discord.WebSocket;
using DiscordBot.Configuration;
using DiscordBot.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;

namespace DiscordBot
{
    internal class Program
    {
        public static async Task Main()
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder();

            DiscordSocketConfig config = new()
            {
                GatewayIntents = GatewayIntents.Guilds
                               | GatewayIntents.GuildMembers
            };

            builder.Services.AddSingleton<DiscordSocketClient>(_ => new DiscordSocketClient(config));

            builder.Services.AddSerilog((_, configuration) =>
            {
                configuration
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("DiscordBot", LogEventLevel.Debug);

                configuration
                    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} " +
                        "{Level:u4}] {SourceContext} " +
                        "{Message:lj} {NewLine}{Exception}",
                        restrictedToMinimumLevel: LogEventLevel.Information)
                    .WriteTo.File("logs/log-.txt",
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30,
                        fileSizeLimitBytes: 10 * 1024 * 1024,
                        rollOnFileSizeLimit: true,
                        restrictedToMinimumLevel: LogEventLevel.Debug,
                        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] " +
                                        "[{Level:u4}] {SourceContext} {Message:lj}" +
                                        "{NewLine}{Exception}");
            });

            builder.Services.AddHostedService<BotService>();

            builder.Configuration.AddUserSecrets<Program>();

            builder.Services
                .AddOptions<DiscordOptions>()
                .Bind(builder.Configuration.GetSection("Discord"))
                .Validate(options => !string.IsNullOrWhiteSpace(options.Token), "Bot Token not found.")
                .Validate(options => options.GuildId > 0, "Guild ID must be greater than zero.")
                .Validate(options => options.LogChannelId > 0, "Log channel ID must be greater than zero.")
                .ValidateOnStart();


            try
            {
                IHost host = builder.Build();

                _ = host.Services.GetRequiredService<IOptions<DiscordOptions>>().Value;

                await host.RunAsync();
            }
            catch (OptionsValidationException ex)
            {
                Environment.ExitCode = 1;

                Console.WriteLine($"Configuration validation failed: ");

                foreach (var failur in ex.Failures) Console.WriteLine(" * " + failur);
            }
        }

    }
}
