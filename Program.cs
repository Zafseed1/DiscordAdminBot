using Discord;
using Discord.WebSocket;
using DiscordBot.Configuration;
using DiscordBot.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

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

            builder.Services.AddSingleton<DiscordSocketClient>(
                    _ => new DiscordSocketClient(config)
                );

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
