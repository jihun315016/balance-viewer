namespace BalanceViewer.UI
{
    internal static class AppIcons
    {
        public const string FolderOpen = "FolderOpenOutlined";
        public const string File = "FileTextOutlined";
        public const string Run = "PlayCircleOutlined";
        public const string Schedule = "ClockCircleOutlined";
        public const string Copy = "CopyOutlined";
        public const string Save = "SaveOutlined";
        public const string Reset = "ReloadOutlined";
        public const string Link = "LinkOutlined";
        public const string Search = "SearchOutlined";
        public const string Settings = "SettingOutlined";
        public const string Add = "PlusOutlined";
        public const string Edit = "EditOutlined";
        public const string Delete = "DeleteOutlined";

        // 폼에서 관리하는 TooltipComponent 하나를 여러 버튼에 공유한다.
        public static void SetIconButton(AntdUI.Button button, AntdUI.TooltipComponent tooltips,
            string icon, string label, bool large = false)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(label);
            int size = large ? AppLayout.LargeIconSize : AppLayout.IconSize;
            button.IconSvg = icon;
            button.IconSize = new Size(size, size);
            button.AccessibleName = label;
            tooltips.SetTip(button, label);
        }
    }
}
