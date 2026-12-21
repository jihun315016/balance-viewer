using BalanceViewer.Models;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace BalanceViewer.Clients;

public sealed class TossApiClient(HttpClient httpClient, TossConfig config)
{
    public async Task<string> ConnectAsync(CancellationToken ct = default)
    {
        using var content = new FormUrlEncodedContent(new Dictionary<string, string?>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = config.ClientId,
            ["client_secret"] = config.ClientSecret
        });

        using var response = await httpClient.PostAsync(new Uri(config.BaseUrl, "/oauth2/token"), content, ct);
        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<OAuthTokenResponse>(ct);
        if (string.IsNullOrWhiteSpace(token?.AccessToken)
            || !string.Equals(token.TokenType, "Bearer", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("토스증권 인증 응답을 확인할 수 없습니다.");
        }

        return token.AccessToken;
    }

    public async Task<long[]> GetAccountSequencesAsync(string accessToken, CancellationToken ct = default)
    {
        var accounts = await GetAsync<AccountResponse[]>("/api/v1/accounts", accessToken, ct);
        return accounts.Select(account => account.AccountSeq).ToArray();
    }

    public async Task<TossHoldingsSummary> GetHoldingsSummaryAsync(
        string accessToken, long accountSequence, CancellationToken ct = default)
    {
        var holdings = await GetAsync<HoldingsResponse>("/api/v1/holdings", accessToken, ct, accountSequence);
        var principal = holdings.TotalPurchaseAmount.GetAmounts();
        var market = holdings.MarketValue.Amount.GetAmounts();
        return new TossHoldingsSummary(principal.Krw, principal.Usd, market.Krw, market.Usd);
    }

    public async Task<decimal> GetUsdKrwMidRateAsync(string accessToken, CancellationToken ct = default)
    {
        const string path = "/api/v1/exchange-rate?baseCurrency=USD&quoteCurrency=KRW";
        var rate = await GetAsync<ExchangeRateResponse>(path, accessToken, ct);
        return ParseAmount(rate.MidRate);
    }

    public async Task<TossCashBuyingPower> GetCashBuyingPowerAsync(
        string accessToken, long accountSequence, CancellationToken ct = default)
    {
        const string path = "/api/v1/buying-power?currency=";
        var krw = await GetAsync<BuyingPowerResponse>(path + "KRW", accessToken, ct, accountSequence);
        var usd = await GetAsync<BuyingPowerResponse>(path + "USD", accessToken, ct, accountSequence);
        return new TossCashBuyingPower(ParseAmount(krw.CashBuyingPower), ParseAmount(usd.CashBuyingPower));
    }

    private async Task<T> GetAsync<T>(
        string path, string accessToken, CancellationToken ct, long? accountSequence = null) where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(config.BaseUrl, path));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        if (accountSequence.HasValue)
        {
            request.Headers.Add("X-Tossinvest-Account", accountSequence.Value.ToString(CultureInfo.InvariantCulture));
        }

        using var response = await httpClient.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<T>>(ct);
        return body?.Result ?? throw new InvalidDataException("토스증권 조회 결과가 없습니다.");
    }

    private static decimal ParseAmount(string value) =>
        decimal.Parse(value, NumberStyles.Number, CultureInfo.InvariantCulture);

    private sealed record OAuthTokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("token_type")] string TokenType);

    private sealed record ApiResponse<T>(T Result);
    private sealed record AccountResponse(long AccountSeq);
    private sealed record HoldingsResponse(PriceResponse TotalPurchaseAmount, MarketValueResponse MarketValue);
    private sealed record MarketValueResponse(PriceResponse Amount);
    // 한 통화에만 보유 주식이 있으면 다른 통화의 금액은 비어 있을 수 있다.
    private sealed record PriceResponse(string? Krw, string? Usd)
    {
        public (decimal Krw, decimal Usd) GetAmounts()
        {
            if (string.IsNullOrWhiteSpace(Krw) && string.IsNullOrWhiteSpace(Usd))
            {
                throw new InvalidDataException("통화별 평가 금액이 없습니다.");
            }

            return (string.IsNullOrWhiteSpace(Krw) ? 0m : ParseAmount(Krw),
                    string.IsNullOrWhiteSpace(Usd) ? 0m : ParseAmount(Usd));
        }
    }

    private sealed record ExchangeRateResponse(string MidRate);
    private sealed record BuyingPowerResponse(string CashBuyingPower);
}
