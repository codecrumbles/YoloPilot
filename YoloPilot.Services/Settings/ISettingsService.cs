using YoloPilot.Models.Settings;

namespace YoloPilot.Services.Settings;

public interface ISettingsService
{
    Task<AppSettingsModel> GetAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppSettingsModel settings, CancellationToken cancellationToken = default);
}
