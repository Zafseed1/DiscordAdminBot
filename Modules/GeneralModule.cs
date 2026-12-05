using Discord.Interactions;

namespace DiscordBot.Modules
{

	public class GeneralModule : InteractionModuleBase<SocketInteractionContext>
    {
		public GeneralModule()
		{



		}

        [SlashCommand("ping", "Check bot responsiveness")]
        public async Task PingAsync()
        {
            await RespondAsync("Pong!");
        }
    }
}
