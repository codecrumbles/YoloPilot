using YoloPilot.Models.Assistant;

namespace YoloPilot.Services.Assistant;

public interface IAssistantOrchestratorService
{
    Task<AssistantResponse> ProcessAsync(AssistantRequest request, CancellationToken cancellationToken = default);
}
