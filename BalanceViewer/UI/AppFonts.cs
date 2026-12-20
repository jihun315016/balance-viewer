namespace BalanceViewer.UI
{
    // 앱에서 공유하는 글꼴이므로 개별 폼이나 컨트롤에서 Dispose하지 않는다.
    internal static class AppFonts
    {
        public static Font Default { get; } = TryCreate("Pretendard", 10)
            ?? TryCreate("Malgun Gothic", 10)
            ?? new Font(SystemFonts.DefaultFont.FontFamily, 10);

        public static Font Title { get; } = new Font(Default.FontFamily, 14, FontStyle.Bold);
        public static Font SectionTitle { get; } = TryCreate("Pretendard SemiBold", 11)
            ?? new Font(Default.FontFamily, 11, FontStyle.Bold);
        public static Font Button { get; } = TryCreate("Pretendard Medium", 10) ?? Default;
        public static Font Table => Default;
        public static Font Caption { get; } = new Font(Default.FontFamily, 9);
        public static Font Monospace { get; } = TryCreate("D2Coding", 10)
            ?? TryCreate("Consolas", 10)
            ?? new Font(FontFamily.GenericMonospace, 10);

        static AppFonts()
        {
            Application.ApplicationExit += (_, _) =>
            {
                Title.Dispose();
                SectionTitle.Dispose();
                if (!ReferenceEquals(Button, Default))
                    Button.Dispose();
                Caption.Dispose();
                Monospace.Dispose();
                Default.Dispose();
            };
        }

        private static Font? TryCreate(string name, float size)
        {
            try
            {
                using var family = new FontFamily(name);
                return new Font(family, size);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
