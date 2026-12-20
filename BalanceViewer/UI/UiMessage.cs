using AntdUI;

namespace BalanceViewer.UI
{
    // 소유 폼의 UI 스레드에서 호출한다. 문구에는 사용자에게 보여 줄 값만 전달한다.
    internal static class UiMessage
    {
        public static void Success(Form owner, string text) => Notify(owner, text, TType.Success);
        public static void Info(Form owner, string text) => Notify(owner, text, TType.Info);
        public static void Warning(Form owner, string text) => Notify(owner, text, TType.Warn);
        public static void Error(Form owner, string text) => Notify(owner, text, TType.Error);

        public static void ShowSuccess(Form owner, string text, string title = "완료") =>
            ShowDialog(owner, title, text, TType.Success);

        public static void ShowInfo(Form owner, string text, string title = "안내") =>
            ShowDialog(owner, title, text, TType.Info);

        public static void ShowWarning(Form owner, string text, string title = "주의") =>
            ShowDialog(owner, title, text, TType.Warn);

        public static void ShowError(Form owner, string text, string title = "오류") =>
            ShowDialog(owner, title, text, TType.Error);

        public static bool Confirm(Form owner, string text, string title = "확인", string action = "확인") =>
            ShowDialog(owner, title, text, TType.Info, action);

        public static bool ConfirmDelete(Form owner, string text) =>
            ShowDialog(owner, "삭제 확인", text, TType.Warn, "삭제", TTypeMini.Error);

        private static void Notify(Form owner, string text, TType icon)
        {
            if (owner.IsDisposed || owner.Disposing) return;

            AntdUI.Message.open(new AntdUI.Message.Config(owner, text, icon)
            {
                Font = owner.Font,
                Radius = AppLayout.Radius,
                Align = TAlignFrom.Top,
                ShowInWindow = true,
                AutoClose = 3
            });
        }

        private static bool ShowDialog(Form owner, string title, string text, TType icon,
            string? action = null, TTypeMini actionType = TTypeMini.Primary)
        {
            if (owner.IsDisposed || owner.Disposing) return false;

            var dialog = new Modal.Config(owner, title, text, icon)
            {
                Font = owner.Font,
                OkFont = AppFonts.Button,
                CancelFont = AppFonts.Button,
                BtnHeight = AppLayout.ButtonHeight,
                OkText = action ?? "확인",
                OkType = actionType,
                CancelText = action is null ? null : "취소",
                CloseIcon = true,
                Keyboard = true,
                MaskClosable = false,
                DefaultAcceptButton = action is null
            };

            // AntdUI 2.4.24는 팝업 치수에 전역 배율을 적용한다. 소유 창과의 배율 차이만 보정한다.
            float scale = owner.DeviceDpi / (96F * Config.Dpi);
            int Adjust(int value) => (int)Math.Round(value * scale);
            if (dialog.Width is int width) dialog.Width = Adjust(width);
            dialog.BtnHeight = Adjust(dialog.BtnHeight);
            dialog.Padding = new Size(Adjust(dialog.Padding.Width), Adjust(dialog.Padding.Height));

            // 기본 실행을 꺼도 첫 번째 버튼에 포커스가 가므로 취소를 먼저 배치한다.
            if (action is not null)
                dialog.OnButtonStyle = (id, button) => button.TabIndex = id == "Cancel" ? 0 : 1;

            return Modal.open(dialog) == DialogResult.OK;
        }
    }
}
