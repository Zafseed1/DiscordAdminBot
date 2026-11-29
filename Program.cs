using Discord.WebSocket;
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

            builder.Configuration.AddUserSecrets<Program>();

            builder.Services.AddSingleton<DiscordSocketClient>();
            builder.Services.AddHostedService<BotService>();


            IHost host = builder.Build();

            await host.RunAsync();
        }

    }
}
