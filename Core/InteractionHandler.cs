using Discord;
using Discord.Interactions;
using Discord.WebSocket;
using DiscordBot.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace DiscordBot.Core
{
    public class InteractionHandler
    {
        private bool _commandsRegistered;
        private readonly DiscordSocketClient _client;
        private readonly IServiceProvider _services;
        private readonly DiscordOptions _options;
        private readonly ILogger<InteractionHandler> _logger;
        private readonly InteractionService _interactionService;

        public InteractionHandler(ILogger<InteractionHandler> logger, InteractionService interactionService, DiscordSocketClient client, IOptions<DiscordOptions> options, IServiceProvider services)
        {
            _interactionService = interactionService;
            _client = client;
            _services = services;
            _options = options.Value;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            await _interactionService.AddModulesAsync(Assembly.GetExecutingAssembly(), _services);

            _client.Ready += OnReadyAsync;
            _client.InteractionCreated += OnInteractionCreatedAsync;
            _interactionService.InteractionExecuted += OnInteractionExecutedAsync;
        }

        private Task OnInteractionExecutedAsync(ICommandInfo command, IInteractionContext context, IResult result)
        {
            if (!result.IsSuccess)
            {
                _logger.LogError("{Error}: {ErrorReason}", result.Error, result?.ErrorReason);
            }
            else if (!context.Interaction.HasResponded)
            {
                _logger.LogWarning("Command {CommandName} executed without responding to the interaction", command?.Name);
            }
            else
            {
                _logger.LogInformation("Command {CommandName} executed by user {UserId}", command?.Name, context.User.Id);
            }

            return Task.CompletedTask;
        }

        private async Task OnInteractionCreatedAsync(SocketInteraction interaction)
        {
            SocketInteractionContext context = new(_client, interaction);

            IResult _ = await _interactionService.ExecuteCommandAsync(context, _services);
        }

        private async Task OnReadyAsync()
        {
            if (_commandsRegistered) return;

            await _interactionService.RegisterCommandsToGuildAsync(_options.GuildId, true);
            _commandsRegistered = true;
        }

        public void Unsubscribe()
        {
            _client.Ready -= OnReadyAsync;
            _client.InteractionCreated -= OnInteractionCreatedAsync;
            _interactionService.InteractionExecuted -= OnInteractionExecutedAsync;
        }

    }
}