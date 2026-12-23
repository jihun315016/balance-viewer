namespace BalanceViewer.Models;

public sealed record AssetSummary(
    DateOnly BaseDate,
    TossAssets? Toss,
    KisAccountResult Pension,
    KisAccountResult Isa)
{
    public bool HasFailure => Toss is null || Pension.Failed || Isa.Failed;

    public decimal? TotalAsset
    {
        get
        {
            if (Toss is null && Pension.Balance is null && Isa.Balance is null) return null;

            return (Toss?.TotalAsset ?? 0) + (Pension.Balance?.TotalAsset ?? 0) + (Isa.Balance?.TotalAsset ?? 0);
        }
    }
}

public sealed record KisAccountResult(KisBalance? Balance, bool Failed = false);

public sealed record TossAssets(
    decimal KrwPrincipal,
    decimal KrwTotalAsset,
    decimal UsdPrincipal,
    decimal UsdTotalAsset,
    decimal ExchangeRate,
    decimal UsdAssetInKrw)
{
    public decimal TotalAsset => KrwTotalAsset + UsdAssetInKrw;
}
