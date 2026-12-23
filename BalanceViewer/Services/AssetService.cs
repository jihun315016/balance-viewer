using BalanceViewer.Clients;
using BalanceViewer.Models;

namespace BalanceViewer.Services;

public sealed class AssetService(TossApiClient client, KisApiClient kis)
{
    public async Task<AssetSummary> GetAssetSummaryAsync(CancellationToken ct = default)
    {
        var toss = GetTossAssetsAsync(ct);
        var pension = await GetKisAccountAsync("22", ct);
        var isa = await GetKisAccountAsync("01", ct);
        return new AssetSummary(DateOnly.FromDateTime(DateTime.Now), await toss, pension, isa);
    }

    private async Task<KisAccountResult> GetKisAccountAsync(string productCode, CancellationToken ct)
    {
        try
        {
            return new KisAccountResult(await kis.GetBalanceAsync(productCode, ct));
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return new KisAccountResult(null, Failed: true);
        }
    }

    private async Task<TossAssets?> GetTossAssetsAsync(CancellationToken ct)
    {
        try
        {
            return await QueryTossAsync(ct);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            return null;
        }
    }

    private async Task<TossAssets> QueryTossAsync(CancellationToken ct)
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
        return new TossAssets(krwPrincipal, krwTotal, usdPrincipal, usdTotal, rate, usdInKrw);
    }
}
