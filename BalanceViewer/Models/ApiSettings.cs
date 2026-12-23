using System.Text.Json;

namespace BalanceViewer.Models;

internal static class ApiSettings
{
    public static (TossConfig Toss, KisConfig Kis) Load()
    {
        string settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        string secretsPath = Path.Combine(AppContext.BaseDirectory, "secrets.json");
        using var settings = JsonDocument.Parse(File.ReadAllText(settingsPath));
        using var secrets = JsonDocument.Parse(File.ReadAllText(secretsPath));

        var toss = secrets.RootElement.GetProperty("TossApi");
        string? clientId = toss.GetProperty("ClientId").GetString();
        string? clientSecret = toss.GetProperty("ClientSecret").GetString();
        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
        {
            throw new InvalidDataException("토스증권 연결 설정이 필요합니다.");
        }

        var tossConfig = new TossConfig
        {
            BaseUrl = GetBaseUrl(settings.RootElement, "TossApi"),
            ClientId = clientId,
            ClientSecret = clientSecret
        };
        var kisConfig = new KisConfig
        {
            BaseUrl = GetBaseUrl(settings.RootElement, "KisApi"),
            Accounts = secrets.RootElement.TryGetProperty("KisApi", out var kis)
                && kis.TryGetProperty("Accounts", out var accounts)
                ? accounts.Deserialize<KisAccount[]>() ?? []
                : []
        };
        return (tossConfig, kisConfig);
    }

    private static Uri GetBaseUrl(JsonElement settings, string broker)
    {
        string? value = settings.GetProperty(broker).GetProperty("BaseUrl").GetString();
        if (!Uri.TryCreate(value, UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidDataException("증권사 API 주소를 확인해 주세요.");
        }
        return url;
    }
}
