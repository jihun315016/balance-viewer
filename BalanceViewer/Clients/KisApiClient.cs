using BalanceViewer.Models;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace BalanceViewer.Clients;

public sealed class KisApiClient(HttpClient httpClient, KisConfig config)
{
    private readonly Dictionary<string, (string Token, DateTimeOffset ExpiresAt)> _tokens = new();

    public async Task<KisBalance?> GetBalanceAsync(string productCode, CancellationToken ct)
    {
        var account = config.Accounts.FirstOrDefault(a => a.ProductCode == productCode);
        if (account is null || (string.IsNullOrWhiteSpace(account.AccountNumber)
            && string.IsNullOrWhiteSpace(account.AppKey) && string.IsNullOrWhiteSpace(account.AppSecret)))
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(account.AccountNumber)
            || string.IsNullOrWhiteSpace(account.AppKey) || string.IsNullOrWhiteSpace(account.AppSecret))
        {
            throw new InvalidDataException("한국투자증권 연결 설정이 필요합니다.");
        }

        string token = await GetTokenAsync(account, ct);
        string path = "/uapi/domestic-stock/v1/trading/inquire-balance"
            + $"?CANO={Uri.EscapeDataString(account.AccountNumber)}&ACNT_PRDT_CD={productCode}"
            + "&AFHR_FLPR_YN=N&OFL_YN=&INQR_DVSN=02&UNPR_DVSN=01&FUND_STTL_ICLD_YN=N"
            + "&FNCG_AMT_AUTO_RDPT_YN=N&PRCS_DVSN=00&CTX_AREA_FK100=&CTX_AREA_NK100=";
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(config.BaseUrl, path));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("appkey", account.AppKey);
        request.Headers.Add("appsecret", account.AppSecret);
        request.Headers.Add("tr_id", "TTTC8434R");
        request.Headers.Add("custtype", "P");

        using var response = await httpClient.SendAsync(request, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            _tokens.Remove(account.AppKey);
        }
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<BalanceResponse>(ct);
        if (body?.ResultCode != "0" || body.Output2 is not [var totals, ..])
        {
            throw new InvalidDataException("한국투자증권 잔고를 확인할 수 없습니다.");
        }

        // output2는 계좌 전체 합계다. 종목별 잔고나 예수금을 다시 더하지 않는다.
        return new KisBalance(
            decimal.Parse(totals.Principal, NumberStyles.Number, CultureInfo.InvariantCulture),
            decimal.Parse(totals.TotalAsset, NumberStyles.Number, CultureInfo.InvariantCulture));
    }

    private async Task<string> GetTokenAsync(KisAccount account, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        if (_tokens.TryGetValue(account.AppKey, out var cached) && cached.ExpiresAt > now.AddMinutes(1))
        {
            return cached.Token;
        }

        var credentials = new
        {
            grant_type = "client_credentials",
            appkey = account.AppKey,
            appsecret = account.AppSecret
        };
        using var response = await httpClient.PostAsJsonAsync(new Uri(config.BaseUrl, "/oauth2/tokenP"), credentials, ct);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<TokenResponse>(ct);
        if (string.IsNullOrWhiteSpace(body?.AccessToken))
        {
            throw new InvalidDataException("한국투자증권 인증 응답을 확인할 수 없습니다.");
        }

        _tokens[account.AppKey] = (body.AccessToken, now.AddSeconds(body.ExpiresIn));
        return body.AccessToken;
    }

    private sealed record TokenResponse(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);

    private sealed record BalanceResponse(
        [property: JsonPropertyName("rt_cd")] string ResultCode,
        BalanceTotals[] Output2);

    private sealed record BalanceTotals(
        [property: JsonPropertyName("pchs_amt_smtl_amt")] string Principal,
        [property: JsonPropertyName("tot_evlu_amt")] string TotalAsset);
}
