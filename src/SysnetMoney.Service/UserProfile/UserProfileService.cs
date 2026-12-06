using SysnetMoney.Data.Repositories;
using SysnetMoney.Data.UserProfile;
using SysnetMoney.Types.UserProfile;

namespace SysnetMoney.Service.UserProfile;

public sealed class UserProfileService(
    IUserProfileRepository profileRepository,
    IAccountRepository accountRepository) : IUserProfileService
{
    public Task<UserProfileDto?> GetAsync(CancellationToken cancellationToken = default)
        => profileRepository.GetAsync(cancellationToken);

    public async Task<UserProfileDto> SaveAsync(SaveUserProfileRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            throw new ArgumentException("El nombre del usuario es obligatorio.", nameof(request.FullName));

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
            throw new ArgumentException("Ingresa un correo electrónico válido.", nameof(request.Email));

        var existing = await profileRepository.GetAsync(cancellationToken);
        var dto = new UserProfileDto(
            Id: existing?.Id ?? Guid.NewGuid(),
            FullName: request.FullName.Trim(),
            Email: request.Email.Trim(),
            DefaultCurrency: string.IsNullOrWhiteSpace(request.DefaultCurrency) ? "USD" : request.DefaultCurrency.Trim().ToUpperInvariant(),
            CreatedAtUtc: existing?.CreatedAtUtc ?? DateTime.UtcNow
        );

        return await profileRepository.SaveAsync(dto, cancellationToken);
    }

    public async Task<bool> IsSetupCompletedAsync(CancellationToken cancellationToken = default)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        if (profile is null)
            return false;

        var accounts = await accountRepository.GetAllAsync(cancellationToken);
        return accounts.Any();
    }
}