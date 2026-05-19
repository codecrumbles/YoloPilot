using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YoloPilot.Services.AgentFramework;
using YoloPilot.Services.Agents;
using YoloPilot.Services.Assistant;
using YoloPilot.Services.Copilot;
using YoloPilot.Services.Fleets;
using YoloPilot.Services.Memory;
using YoloPilot.Services.Options;
using YoloPilot.Services.Persistence;
using YoloPilot.Services.Profile;
using YoloPilot.Services.Settings;
using YoloPilot.Services.Tunnel;

namespace YoloPilot.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddYoloPilotServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CopilotOptions>(configuration.GetSection(CopilotOptions.SectionName));
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.Configure<DevTunnelOptions>(configuration.GetSection(DevTunnelOptions.SectionName));

        services.AddSingleton<ISqliteConnectionFactory, SqliteConnectionFactory>();
        services.AddSingleton<IDatabaseInitializer, SqliteDatabaseInitializer>();
        services.AddSingleton<IEmbeddingService, SimpleEmbeddingService>();
        services.AddScoped<IMemoryService, MemoryService>();
        services.AddScoped<ICopilotSessionService, CopilotSessionService>();
        services.AddScoped<ICustomAgentService, CustomAgentService>();
        services.AddScoped<ICustomFleetService, CustomFleetService>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IDevTunnelService, DevTunnelService>();
        services.AddScoped<IAgentFrameworkService, AgentFrameworkService>();
        services.AddScoped<IAssistantOrchestratorService, AssistantOrchestratorService>();

        return services;
    }
}
