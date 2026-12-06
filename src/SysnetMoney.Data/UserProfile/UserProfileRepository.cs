using SysnetMoney.Data.IndexedDb;
using SysnetMoney.Types.UserProfile;

namespace SysnetMoney.Data.UserProfile;

public sealed class UserProfileRepository(IndexedDbClient db) : IUserProfileRepository
{
    private const string StoreName = IndexedDbStoreNames.UserProfile;

    public async Task<UserProfileDto?> GetAsync(CancellationToken cancellationToken = default)
    {
        var all = await db.GetAllAsync<UserProfileDto>(StoreName, cancellationToken);
        return all.FirstOrDefault();
    }

    public async Task<UserProfileDto> SaveAsync(UserProfileDto profile, CancellationToken cancellationToken = default)
    {
        await db.UpsertAsync(StoreName, profile, cancellationToken);
        return profile;
    }
}