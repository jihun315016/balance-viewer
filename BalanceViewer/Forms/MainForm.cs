using BalanceViewer.Clients;
using BalanceViewer.Models;
using BalanceViewer.Services;
using BalanceViewer.UI;
using System.Globalization;

namespace BalanceViewer.Forms;

public partial class MainForm : AntdUI.Window
{
    private readonly HttpClient _httpClient = new();
    private readonly CancellationTokenSource _closing = new();
    private AssetService? _service;

    public MainForm()
    {
        InitializeComponent();

        Font = AppFonts.Default;
        BackColor = AppColors.Background;
        ForeColor = AppColors.TextPrimary;
        heading.Font = krwTotal.Font = usdTotal.Font = pensionTotal.Font = isaTotal.Font = converted.Font = AppFonts.Title;
        totalTitle.Font = krwTitle.Font = usdTitle.Font = pensionTitle.Font = isaTitle.Font = convertedLabel.Font =
            krwPrincipal.Font = usdPrincipal.Font = pensionPrincipal.Font = isaPrincipal.Font = AppFonts.SectionTitle;
        rate.Font = AppFonts.Caption;
        var totalFont = new Font(AppFonts.Title.FontFamily, 28, FontStyle.Bold);
        totalValue.Font = totalFont;
        foreach (var label in new[] { source, date, totalTitle, totalUnit, krwPrincipalLabel, krwTotalLabel,
                                      usdPrincipalLabel, usdTotalLabel, pensionPrincipalLabel, pensionTotalLabel,
                                      isaPrincipalLabel, isaTotalLabel, rate })
        {
            label.ForeColor = AppColors.TextSecondary;
        }

        foreach (var panel in new[] { summary, krw, usd, pension, isa })
        {
            panel.Back = AppColors.Surface;
            panel.BorderColor = AppColors.Border;
        }

        summary.BackExtend = "90, #FFFFFF, #E6F4FF";
        coins.BackColor = Color.Transparent;
        coins.ImageSvg = CoinsSvg;
        krwDivider.BackColor = usdDivider.BackColor = pensionDivider.BackColor = isaDivider.BackColor = AppColors.Border;
        krwIcon.Font = usdIcon.Font = pensionIcon.Font = isaIcon.Font = AppFonts.SectionTitle;
        krwIcon.BackColor = pensionIcon.BackColor = isaIcon.BackColor = AppColors.SelectedRow;
        krwIcon.ForeColor = pensionIcon.ForeColor = isaIcon.ForeColor = AppColors.Primary;
        exchange.Back = AppColors.SelectedRow;
        converted.ForeColor = AppColors.Primary;
        usdIcon.BackColor = Color.FromArgb(222, 245, 237);
        usdIcon.ForeColor = Color.FromArgb(9, 117, 99);
        date.PrefixSvg = "CalendarOutlined";
        refreshButton.Font = AppFonts.Button;
        refreshButton.Radius = AppLayout.Radius;
        refreshButton.IconSvg = AppIcons.Reset;

        Shown += RefreshAssets;
        refreshButton.Click += RefreshAssets;
        FormClosed += (_, _) => _closing.Cancel();
        Disposed += (_, _) =>
        {
            _httpClient.Dispose();
            _closing.Dispose();
            totalFont.Dispose();
        };
    }

    private async void RefreshAssets(object? sender, EventArgs e)
    {
        if (refreshButton.Loading) return;

        CancellationToken ct = _closing.Token;
        refreshButton.Loading = true;
        refreshButton.Enabled = false;
        try
        {
            if (_service is null)
            {
                var (toss, kis) = ApiSettings.Load();
                _service = new AssetService(new TossApiClient(_httpClient, toss), new KisApiClient(_httpClient, kis));
            }
            AssetSummary result = await _service.GetAssetSummaryAsync(ct);
            if (!ct.IsCancellationRequested && !IsDisposed)
            {
                DisplaySummary(result);
            }
        }
        catch (Exception) when (ct.IsCancellationRequested || IsDisposed)
        {
            // 창을 닫으면서 중단된 조회는 안내하지 않는다.
        }
        catch (Exception)
        {
            if (_service is null)
            {
                date.Text = "연동 설정 필요";
                UiMessage.Warning(this, "실행 파일과 같은 폴더의 appsettings.json과 secrets.json을 확인해 주세요.");
            }
            else
            {
                UiMessage.Error(this, "자산을 조회하지 못했습니다. 인증 정보와 네트워크를 확인한 뒤 다시 시도해 주세요.");
            }
        }
        finally
        {
            if (!ct.IsCancellationRequested && !IsDisposed)
            {
                refreshButton.Loading = false;
                refreshButton.Enabled = true;
            }
        }
    }

    private void DisplaySummary(AssetSummary result)
    {
        var format = CultureInfo.InvariantCulture;
        date.Text = "기준일  " + result.BaseDate.ToString("yyyy-MM-dd", format);
        totalTitle.Text = (result.Toss, result.Pension.Balance, result.Isa.Balance) switch
        {
            (null, null, null) => "조회 실패",
            (_, null, null) => "토스증권 총자산",
            (not null, not null, not null) => "총자산",
            _ => "조회된 자산 합계"
        };
        totalValue.Text = result.TotalAsset?.ToString("N0", format) ?? "-";
        totalUnit.Text = result.TotalAsset.HasValue ? "KRW" : "";

        var toss = result.Toss;
        krwPrincipal.Text = toss is null ? "-" : FormatWon(toss.KrwPrincipal);
        krwTotal.Text = toss is null ? "조회 실패" : FormatWon(toss.KrwTotalAsset);
        usdPrincipal.Text = toss is null ? "-" : toss.UsdPrincipal.ToString("N2", format) + " USD";
        usdTotal.Text = toss is null ? "조회 실패" : toss.UsdTotalAsset.ToString("N2", format) + " USD";
        rate.Text = toss is null ? "-" : $"1 USD = {toss.ExchangeRate.ToString("N2", format)} KRW";
        converted.Text = toss is null ? "-" : FormatWon(toss.UsdAssetInKrw);
        DisplayKisAccount(result.Pension, pensionPrincipal, pensionTotal);
        DisplayKisAccount(result.Isa, isaPrincipal, isaTotal);

        if (result.HasFailure)
        {
            UiMessage.Warning(this, "조회에 실패한 계좌가 있습니다. 연동 설정과 네트워크를 확인한 뒤 새로고침해 주세요.");
        }
    }

    private static void DisplayKisAccount(KisAccountResult account, AntdUI.Label principal, AntdUI.Label total)
    {
        if (account.Balance is { } balance)
        {
            principal.Text = FormatWon(balance.Principal);
            total.Text = FormatWon(balance.TotalAsset);
            total.ForeColor = AppColors.TextPrimary;
        }
        else
        {
            principal.Text = "-";
            total.Text = account.Failed ? "조회 실패" : "설정 필요";
            total.ForeColor = AppColors.TextSecondary;
        }
    }

    private static string FormatWon(decimal value) => value.ToString("N0", CultureInfo.InvariantCulture) + " KRW";

    private const string CoinsSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="260" height="132" viewBox="0 0 260 132">
          <defs>
            <linearGradient id="edge"><stop stop-color="#1e64ed"/><stop offset=".3" stop-color="#619fff"/><stop offset="1" stop-color="#1251c5"/></linearGradient>
            <linearGradient id="top" x2="100%" y2="100%"><stop stop-color="#b2daff"/><stop offset="1" stop-color="#3987fc"/></linearGradient>
          </defs>
          <ellipse cx="144" cy="104" rx="88" ry="12" fill="#4594fa" opacity=".12"/>
          <path d="M116 34v54a48 19 0 0 0 96 0V34Z" fill="url(#edge)"/>
          <path d="M116 48a48 19 0 0 0 96 0M116 62a48 19 0 0 0 96 0M116 76a48 19 0 0 0 96 0" stroke="#99caff" fill="none"/>
          <ellipse cx="164" cy="34" rx="48" ry="19" fill="url(#top)" stroke="#bcdcfe"/>
          <ellipse cx="164" cy="34" rx="39" ry="14" stroke="#eaf7ff" fill="none"/>
          <path d="M178 30c-7-6-29-3-25 1 4 4 23 2 21 6-2 5-21 6-26 1m24-14-17 20" stroke="#fff" stroke-width="3.6" fill="none"/>
          <path d="M52 76v24a41 17 0 0 0 82 0V76Z" fill="#a3c6ec"/>
          <path d="M52 88a41 17 0 0 0 82 0" stroke="#eff8ff" fill="none"/>
          <ellipse cx="93" cy="76" rx="41" ry="17" fill="#daecff" stroke="#f5fbff"/>
          <path d="M81 70l2 12 12-11 6 11 9-12m-34 6h37" stroke="#6596cd" stroke-width="3" fill="none"/>
          <path d="M76 20q1 11 11 12-10 1-11 12-1-11-11-12 10-1 11-12M231 62q1 8 8 9-7 1-8 9-1-8-8-9 7-1 8-9" fill="#76adff"/>
        </svg>
        """;
}
