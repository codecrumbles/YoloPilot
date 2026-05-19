using YoloPilot.Models.Assistant;
using YoloPilot.Models.Memory;
using YoloPilot.Services.AgentFramework;
using YoloPilot.Services.Agents;
using YoloPilot.Services.Copilot;
using YoloPilot.Services.Fleets;
using YoloPilot.Services.Memory;
using YoloPilot.Services.Profile;

namespace YoloPilot.Services.Assistant;

public sealed class AssistantOrchestratorService : IAssistantOrchestratorService
{
    private readonly ICopilotSessionService _copilotSessionService;
    private readonly ICustomAgentService _customAgentService;
    private readonly ICustomFleetService _customFleetService;
    private readonly IMemoryService _memoryService;
    private readonly IUserProfileService _userProfileService;
    private readonly IAgentFrameworkService _agentFrameworkService;

    public AssistantOrchestratorService(
        ICopilotSessionService copilotSessionService,
        ICustomAgentService customAgentService,
        ICustomFleetService customFleetService,
        IMemoryService memoryService,
        IUserProfileService userProfileService,
        IAgentFrameworkService agentFrameworkService)
    {
        _copilotSessionService = copilotSessionService;
        _customAgentService = customAgentService;
        _customFleetService = customFleetService;
        _memoryService = memoryService;
        _userProfileService = userProfileService;
        _agentFrameworkService = agentFrameworkService;
    }

    public async Task<AssistantResponse> ProcessAsync(AssistantRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BuildResponse(request, AssistantExecutionMode.Direct, null, null, "Please enter a request before running the assistant.");
        }

        var memory = await _memoryService.SearchAsync(request.Prompt, 3, cancellationToken);
        var profile = await _userProfileService.GetAsync("default", cancellationToken);

        var enrichedPrompt = BuildEnrichedPrompt(request.Prompt, memory, profile.PersonalitySummary);

        if (!string.IsNullOrWhiteSpace(request.RequestedAgentName))
        {
            var agent = await _customAgentService.GetByNameAsync(request.RequestedAgentName, cancellationToken);
            if (agent is null)
            {
                return BuildResponse(request, AssistantExecutionMode.Agent, null, null, $"I could not find a custom agent named '{request.RequestedAgentName}'.");
            }

            if (!agent.IsEnabled)
            {
                return BuildResponse(request, AssistantExecutionMode.Agent, null, null, $"The custom agent '{request.RequestedAgentName}' is disabled.");
            }

            try
            {
                var result = await _copilotSessionService.ExecuteWithAgentAsync(enrichedPrompt, agent, cancellationToken);
                return BuildResponse(request, AssistantExecutionMode.Agent, agent.Name, null, result);
            }
            catch
            {
                return BuildResponse(request, AssistantExecutionMode.Agent, agent.Name, null, "Agent execution failed. Check Copilot CLI authentication and custom agent configuration.");
            }
        }

        if (!string.IsNullOrWhiteSpace(request.RequestedFleetName))
        {
            var fleet = await _customFleetService.GetByNameAsync(request.RequestedFleetName, cancellationToken);
            if (fleet is null)
            {
                return BuildResponse(request, AssistantExecutionMode.Fleet, null, null, $"I could not find a custom fleet named '{request.RequestedFleetName}'.");
            }

            if (!fleet.IsEnabled)
            {
                return BuildResponse(request, AssistantExecutionMode.Fleet, null, null, $"The custom fleet '{request.RequestedFleetName}' is disabled.");
            }

            var fleetPrompt = string.IsNullOrWhiteSpace(fleet.InstructionsTemplate)
                ? enrichedPrompt
                : $"{fleet.InstructionsTemplate}\n\n{enrichedPrompt}";

            try
            {
                var result = await _copilotSessionService.ExecuteWithFleetAsync(fleetPrompt, fleet.Name, cancellationToken);
                return BuildResponse(request, AssistantExecutionMode.Fleet, null, fleet.Name, result);
            }
            catch
            {
                return BuildResponse(request, AssistantExecutionMode.Fleet, null, fleet.Name, "Fleet execution failed. Check Copilot CLI availability and fleet configuration.");
            }
        }

        if (NeedsClarification(request.Prompt) && request.RequireConfirmation)
        {
            return BuildResponse(
                request,
                AssistantExecutionMode.Fleet,
                null,
                null,
                "I can run this with the default Copilot fleet. Confirm, or tell me to use a specific custom agent/fleet.");
        }

        if (ShouldHandleDirectly(request.Prompt))
        {
            var directResult = await _agentFrameworkService.ExecuteDirectAsync(enrichedPrompt, cancellationToken);
            await _memoryService.SaveAsync(new MemoryEntry { Content = request.Prompt, Category = "conversation" }, cancellationToken);
            return BuildResponse(request, AssistantExecutionMode.Direct, null, null, directResult);
        }

        try
        {
            var defaultFleetResult = await _copilotSessionService.ExecuteWithFleetAsync(enrichedPrompt, null, cancellationToken);
            await _memoryService.SaveAsync(new MemoryEntry { Content = request.Prompt, Category = "conversation" }, cancellationToken);
            return BuildResponse(request, AssistantExecutionMode.Fleet, null, "default", defaultFleetResult);
        }
        catch
        {
            return BuildResponse(request, AssistantExecutionMode.Fleet, null, "default", "Default fleet execution failed. Confirm Copilot CLI is installed and signed in.");
        }
    }

    private static bool NeedsClarification(string prompt)
    {
        return !prompt.Contains("agent", StringComparison.OrdinalIgnoreCase)
               && !prompt.Contains("fleet", StringComparison.OrdinalIgnoreCase)
               && prompt.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length > 8;
    }

    private static bool ShouldHandleDirectly(string prompt)
    {
        var directKeywords = new[] { "what is", "explain", "summarize", "help me understand" };
        return directKeywords.Any(keyword => prompt.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }

    private static string BuildEnrichedPrompt(string prompt, IReadOnlyList<MemorySearchResult> memoryResults, string personalitySummary)
    {
        if (memoryResults.Count == 0)
        {
            return $"Personality: {personalitySummary}\n\n{prompt}";
        }

        var memoryText = string.Join("\n", memoryResults.Select(item => $"- {item.Entry.Content}"));
        return $"Personality: {personalitySummary}\nRelevant memory:\n{memoryText}\n\n{prompt}";
    }

    private static AssistantResponse BuildResponse(
        AssistantRequest request,
        AssistantExecutionMode mode,
        string? agentName,
        string? fleetName,
        string message)
    {
        return new AssistantResponse
        {
            ConversationId = string.IsNullOrWhiteSpace(request.ConversationId)
                ? Guid.NewGuid().ToString("N")
                : request.ConversationId,
            Message = message,
            Decision = new AssistantRoutingDecision
            {
                Mode = mode,
                SelectedAgentName = agentName,
                SelectedFleetName = fleetName,
                Reason = $"Routed using mode '{mode}'."
            },
            TimestampUtc = DateTimeOffset.UtcNow
        };
    }
}
