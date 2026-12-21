using System.Text.Json;

namespace BalanceViewer.Models;

public sealed class TossConfig
{
    public required Uri BaseUrl { get; init; }
    public required string ClientId { get; init; }
    public required string ClientSecret { get; init; }

    public static TossConfig Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using JsonDocument settings = JsonDocument.Parse(File.ReadAllText(path));
        TossConfig? config = settings.RootElement.GetProperty("TossApi").Deserialize<TossConfig>();
        if (config?.BaseUrl is not { IsAbsoluteUri: true, Scheme: "https" }
            || string.IsNullOrWhiteSpace(config.ClientId)
            || string.IsNullOrWhiteSpace(config.ClientSecret))
        {
            throw new InvalidDataException("토스증권 연결 설정이 필요합니다.");
        }

        return config;
    }
}

// 계좌의 원화·달러 투자원금과 현재 주식 평가금액을 나타낸다.
public sealed record TossHoldingsSummary(
    decimal KrwPrincipal,
    decimal UsdPrincipal,
    decimal KrwMarketValue,
    decimal UsdMarketValue);

// 계좌에서 주식 매수에 사용할 수 있는 원화·달러 현금을 나타낸다.
public sealed record TossCashBuyingPower(decimal Krw, decimal Usd);

