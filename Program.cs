using Discord;
using Discord.WebSocket;
using DiscordBot.Configuration;
using DiscordBot.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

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

            builder.Configuration.AddUserSecrets<Program>();

            builder.Services.AddSingleton<DiscordSocketClient>(
                    _ => new DiscordSocketClient(config)
                );

            builder.Services.AddHostedService<BotService>();
            builder.Services.Configure<DiscordOptions>(
                builder.Configuration.GetSection("Discord")
                );


            IHost host = builder.Build();

            await host.RunAsync();
        }

    }
}
