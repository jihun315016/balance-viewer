using BalanceViewer.Clients;
using BalanceViewer.Models;

namespace BalanceViewer.Services;

public sealed class AssetService(TossApiClient client)
{
    public async Task<AssetSummary> GetAssetSummaryAsync(CancellationToken ct = default)
    {
        string token = await client.ConnectAsync(ct);
        long[] accounts = await client.GetAccountSequencesAsync(token, ct);
        if (accounts.Length == 0)
        {
            throw new InvalidDataException("조회 가능한 계좌가 없습니다.");
        }

        decimal krwPrincipal = 0, usdPrincipal = 0;
        decimal krwTotal = 0, usdTotal = 0;
        foreach (long account in accounts)
        {
            var holdings = await client.GetHoldingsSummaryAsync(token, account, ct);
            var cash = await client.GetCashBuyingPowerAsync(token, account, ct);
            krwPrincipal += holdings.KrwPrincipal;
            usdPrincipal += holdings.UsdPrincipal;
            krwTotal += holdings.KrwMarketValue + cash.Krw;
            usdTotal += holdings.UsdMarketValue + cash.Usd;
        }

        decimal rate = await client.GetUsdKrwMidRateAsync(token, ct);
        if (rate <= 0)
        {
            throw new InvalidDataException("환율을 확인할 수 없습니다.");
        }

        decimal usdInKrw = Math.Round(usdTotal * rate, 0, MidpointRounding.AwayFromZero);
        return new AssetSummary(
            DateOnly.FromDateTime(DateTime.Now),
            krwPrincipal, krwTotal, usdPrincipal, usdTotal,
            rate, usdInKrw, krwTotal + usdInKrw);
    }
}
