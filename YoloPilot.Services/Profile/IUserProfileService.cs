using YoloPilot.Models.Profile;

namespace YoloPilot.Services.Profile;

public interface IUserProfileService
{
    Task<UserPersonalityProfile> GetAsync(string userId = "default", CancellationToken cancellationToken = default);
    Task SaveAsync(UserPersonalityProfile profile, CancellationToken cancellationToken = default);
}
