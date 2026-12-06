using SysnetMoney.Types.UserProfile;

namespace SysnetMoney.Service.UserProfile;

public interface IUserProfileService
{
    Task<UserProfileDto?> GetAsync(CancellationToken cancellationToken = default);
    Task<UserProfileDto> SaveAsync(SaveUserProfileRequest request, CancellationToken cancellationToken = default);
    Task<bool> IsSetupCompletedAsync(CancellationToken cancellationToken = default);
}