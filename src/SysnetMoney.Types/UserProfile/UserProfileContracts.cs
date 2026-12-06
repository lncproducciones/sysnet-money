namespace SysnetMoney.Types.UserProfile;

public sealed record UserProfileDto(
    Guid Id,
    string FullName,
    string Email,
    string DefaultCurrency,
    DateTime CreatedAtUtc
);

public sealed record SaveUserProfileRequest(
    string FullName,
    string Email,
    string DefaultCurrency = "USD"
);