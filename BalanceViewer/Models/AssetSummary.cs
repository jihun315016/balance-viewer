namespace BalanceViewer.Models;

public sealed record AssetSummary(
    DateOnly BaseDate,
    decimal KrwPrincipal,
    decimal KrwTotalAsset,
    decimal UsdPrincipal,
    decimal UsdTotalAsset,
    decimal ExchangeRate,
    decimal UsdAssetInKrw,
    decimal TotalAsset);
