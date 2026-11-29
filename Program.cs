using Discord;
using Discord.WebSocket;
using Microsoft.Extensions.Configuration;

namespace DiscordBot
{
    internal class Program
    {
        public static async Task Main()
        {
            IConfigurationBuilder builder = new ConfigurationBuilder()
                .AddUserSecrets<Program>();

            IConfigurationRoot root = builder.Build();

            string? botToken = root["Discord:Token"];

            if (string.IsNullOrWhiteSpace(botToken))
            {
                Console.WriteLine("Token not found");
                return;
            }

            DiscordSocketClient client = new();

            client.Ready += OnReady;
            client.Log += OnLogMsg;

            await client.LoginAsync(TokenType.Bot, botToken);
            await client.StartAsync();

            await Task.Delay(-1);
        }

        private static Task OnReady()
        {
            Console.WriteLine("Работаем...");

            return Task.CompletedTask;
        }

        private static Task OnLogMsg(LogMessage msg)
        {
            Console.WriteLine(msg.ToString());

            return Task.CompletedTask;
        }
    }
}
