using Discord;
using Discord.WebSocket;
using DiscordBot.Options;
using DiscordBot.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Events;
using Discord.Interactions;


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
                               | GatewayIntents.GuildMembers,

                AlwaysDownloadUsers = true
            };

            builder.Services.AddSingleton<DiscordSocketClient>(_ => new DiscordSocketClient(config));
            builder.Services.AddSingleton<InteractionService>(services => 
                new InteractionService(services.GetRequiredService<DiscordSocketClient>().Rest));
            builder.Services.AddSingleton<InteractionHandler>();

            builder.Services.AddSerilog((_, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(builder.Configuration)
                    .Enrich.WithProperty(
                        "Environment",
                        builder.Environment.EnvironmentName
                    );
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
