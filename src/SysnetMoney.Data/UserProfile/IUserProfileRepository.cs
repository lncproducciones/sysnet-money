using SysnetMoney.Types.UserProfile;

namespace SysnetMoney.Data.UserProfile;

public interface IUserProfileRepository
{
    Task<UserProfileDto?> GetAsync(CancellationToken cancellationToken = default);
    Task<UserProfileDto> SaveAsync(UserProfileDto profile, CancellationToken cancellationToken = default);
}