using AntdUI;

namespace BalanceViewer.UI
{
    internal static class AppTheme
    {
        public static void Initialize()
        {
            Config.Mode = TMode.Light;
            Style.SetPrimary(AppColors.Primary);
            Style.SetSuccess(AppColors.Success);
            Style.SetWarning(AppColors.Warning);
            Style.SetError(AppColors.Error);
            Style.Set(Colour.PrimaryHover, AppColors.PrimaryHover);
            Style.Set(Colour.BgLayout, AppColors.Background);
            Style.Set(Colour.BgContainer, AppColors.Surface);
            Style.Set(Colour.BorderColor, AppColors.Border);
            Style.Set(Colour.Text, AppColors.TextPrimary);
            Style.Set(Colour.TextSecondary, AppColors.TextSecondary);
        }
    }
}
