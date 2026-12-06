namespace SysnetMoney.Entities.Currencies;

public sealed class Currency
{
    public Guid Id { get; set; }
    public string Code { get; set; } = "USD";
    public string Name { get; set; } = "US Dollar";
    public string Symbol { get; set; } = "$";
    /// <summary>
    /// Unidades de esta moneda equivalentes a 1 USD (por ejemplo: 1.0 para USD, 0.92 para EUR, etc.).
    /// </summary>
    public decimal RateToUsd { get; set; } = 1m;
    public bool IsDefault { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}