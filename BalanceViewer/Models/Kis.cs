namespace BalanceViewer.Models;

public sealed class KisConfig
{
    public required Uri BaseUrl { get; init; }
    public KisAccount[] Accounts { get; init; } = [];
}

public sealed class KisAccount
{
    public string ProductCode { get; init; } = "";
    public string AccountNumber { get; init; } = "";
    public string AppKey { get; init; } = "";
    public string AppSecret { get; init; } = "";
}

public sealed record KisBalance(decimal Principal, decimal TotalAsset);
