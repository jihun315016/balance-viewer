using System.Data;
using BalanceViewer.UI;
using TType = AntdUI.TType;
using TTypeMini = AntdUI.TTypeMini;

namespace BalanceViewer.Forms
{
    public partial class UiPreviewForm : AntdUI.Window
    {
        private readonly AntdUI.TooltipComponent tooltips = new();
        private int processedRows;

        public UiPreviewForm()
        {
            InitializeComponent();
            components!.Add(tooltips);
            Font = AppFonts.Default;
            ForeColor = AppColors.TextPrimary;
            BackColor = AppColors.Surface;

            foreach (var title in new[] { paletteTitle, fontsTitle, metricsTitle, actionsTitle,
                iconButtonsTitle, loadingTitle, modeTitle, sourceTitle, summaryTitle, tableTitle,
                toastTitle, dialogTitle, resultTitle, iconsTitle, tagsTitle, progressTitle })
                title.Font = AppFonts.SectionTitle;

            foreach (var hint in new[] { actionHint, loadingHint, tableHint, resultHint, iconsHint, runHint })
            {
                hint.Font = AppFonts.Caption;
                hint.ForeColor = AppColors.TextSecondary;
            }

            BuildDesignSamples();
            ConfigureButtons();
            ConfigureInputs();
            BuildIconGallery();
            ConfigureTable();
        }

        private void BuildDesignSamples()
        {
            (string Name, Color Color)[] colors =
            [
                ("기본", AppColors.Primary), ("마우스 오버", AppColors.PrimaryHover),
                ("성공", AppColors.Success), ("경고", AppColors.Warning), ("오류", AppColors.Error),
                ("선택 행", AppColors.SelectedRow), ("화면 배경", AppColors.Background),
                ("콘텐츠 배경", AppColors.Surface), ("테두리", AppColors.Border),
                ("기본 글자", AppColors.TextPrimary), ("보조 글자", AppColors.TextSecondary)
            ];
            foreach (var (name, color) in colors)
            {
                var hex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
                var swatch = new AntdUI.Button
                {
                    Text = $"{name}\n{hex}", TextMultiLine = true, AccessibleName = $"{name} {hex}",
                    BackColor = color, DefaultBack = color,
                    ForeColor = color.GetBrightness() < 0.4f ? AppColors.Surface : AppColors.TextPrimary,
                    BorderWidth = color == AppColors.Surface ? 1 : 0,
                    Radius = AppLayout.Radius, Size = new Size(144, AppLayout.TableRowHeight * 2),
                    Margin = SampleMargin, Tag = hex
                };
                tooltips.SetTip(swatch, "색상 코드 복사");
                swatch.Click += SwatchClicked;
                palette.Controls.Add(swatch);
                if (color == AppColors.SelectedRow) palette.SetFlowBreak(swatch, true);
            }

            AddFontRow("제목", "BalanceViewer", AppFonts.Title);
            AddFontRow("영역 제목", "데이터 미리보기", AppFonts.SectionTitle);
            AddFontRow("본문", "작업 이름을 입력하세요.", AppFonts.Default);
            AddFontRow("버튼", "작업 실행", AppFonts.Button);
            AddFontRow("테이블", "영업팀  ·  12,500건", AppFonts.Table);
            AddFontRow("보조 설명", "처음 100행까지 표시합니다.", AppFonts.Caption);
            AddFontRow("고정폭", "item-001  10:30:00", AppFonts.Monospace);

            AddMetric("화면 외곽 여백", AppLayout.PagePadding);
            AddMetric("영역 간격", AppLayout.SectionSpacing);
            AddMetric("컨트롤 간격", AppLayout.ControlSpacing);
            AddMetric("라벨 간격", AppLayout.LabelSpacing);
            AddMetric("입력창 높이", AppLayout.InputHeight);
            AddMetric("버튼 높이", AppLayout.ButtonHeight);
            AddMetric("표 헤더 높이", AppLayout.TableHeaderHeight);
            AddMetric("표 행 높이", AppLayout.TableRowHeight);
            AddMetric("일반 아이콘", AppLayout.IconSize);
            AddMetric("주요 아이콘", AppLayout.LargeIconSize);
            AddMetric("모서리 반경", AppLayout.Radius);
        }

        private static Padding SampleMargin => new(0, 0, AppLayout.ControlSpacing, AppLayout.ControlSpacing);

        private static Label SampleLabel(string text, Font font) => new()
        {
            Text = text, Font = font, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true, Margin = Padding.Empty
        };

        private void AddFontRow(string role, string sample, Font font)
        {
            int row = fontsGrid.RowCount++;
            fontsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 1));
            fontsGrid.Controls.Add(SampleLabel(role, AppFonts.Caption), 0, row);
            fontsGrid.Controls.Add(SampleLabel(sample, font), 1, row);
            fontsGrid.Controls.Add(SampleLabel($"{font.Name} {font.SizeInPoints:0.#}pt", AppFonts.Caption), 2, row);
        }

        private void AddMetric(string name, int value)
        {
            int index = metricsGrid.Controls.Count;
            if (index % 2 == 0)
            {
                metricsGrid.RowCount++;
                metricsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 1));
            }
            metricsGrid.Controls.Add(SampleLabel($"{name}   {value}px", AppFonts.Default), index % 2, index / 2);
        }

        private void SwatchClicked(object? sender, EventArgs e)
        {
            if (sender is not Control { Tag: string hex }) return;
            try
            {
                Clipboard.SetText(hex);
                UiMessage.Success(this, $"{hex} 색상 코드를 복사했습니다.");
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
                UiMessage.Error(this, "클립보드를 사용할 수 없습니다. 잠시 후 다시 시도해 주세요.");
            }
        }

        private void ConfigureButtons()
        {
            foreach (var row in new[] { actionButtons, iconButtons, loadingButtons, inputActions,
                toastRow, dialogRow, resultRow, runRow })
            {
                foreach (var button in row.Controls.OfType<AntdUI.Button>())
                {
                    button.Font = AppFonts.Button;
                    button.Radius = AppLayout.Radius;
                    if (button.Type == TTypeMini.Default && !button.Ghost)
                        button.BorderWidth = 1;
                }
            }
            browseButton.IconSvg = AppIcons.FolderOpen;
            copyButton.IconSvg = AppIcons.Copy;
            saveButton.IconSvg = AppIcons.Save;
            AppIcons.SetIconButton(settingsButton, tooltips, AppIcons.Settings, "환경설정");
        }

        private void PrimaryClicked(object? sender, EventArgs e) => UiMessage.Success(this, "기본 동작을 실행했습니다.");
        private void ResetClicked(object? sender, EventArgs e)
        {
            if (UiMessage.Confirm(this, "버튼 예제를 초기화하시겠습니까?", action: "초기화"))
            {
                validationTimer.Stop();
                validateButton.Loading = false;
                enableAction.Enabled = true;
                enableAction.Checked = false;
            }
        }
        private void DeleteClicked(object? sender, EventArgs e) => ConfirmDeletion();
        private void HelpClicked(object? sender, EventArgs e) => UiMessage.ShowInfo(this, actionHint.Text!, "버튼 도움말");
        private void BrowseClicked(object? sender, EventArgs e) => UiMessage.Info(this, "파일 찾기 버튼 예제입니다.");
        private void CopyClicked(object? sender, EventArgs e) => UiMessage.Info(this, "복사 버튼 예제입니다.");
        private void SaveClicked(object? sender, EventArgs e) => UiMessage.Info(this, "저장 버튼 예제입니다.");
        private void SettingsClicked(object? sender, EventArgs e) => UiMessage.Info(this, "환경설정 버튼 예제입니다.");

        private void EnableActionChanged(object? sender, AntdUI.BoolEventArgs e) =>
            validateButton.Enabled = enableAction.Checked;

        private void ValidateClicked(object? sender, EventArgs e)
        {
            if (validationTimer.Enabled) return;
            enableAction.Enabled = false;
            validateButton.Loading = true;
            validationTimer.Start();
        }

        private void ValidationTick(object? sender, EventArgs e)
        {
            validationTimer.Stop();
            validateButton.Loading = false;
            enableAction.Enabled = true;
            UiMessage.Success(this, "예제 데이터 검증을 마쳤습니다.");
        }

        private bool IsScheduled => modeSwitch.SelectIndex == 1;

        private void ConfigureInputs()
        {
            modeSwitch.Items.Add(new AntdUI.SegmentedItem { Text = "즉시 실행", IconSvg = AppIcons.Run });
            modeSwitch.Items.Add(new AntdUI.SegmentedItem { Text = "예약 실행", IconSvg = AppIcons.Schedule });
            categorySelect.Items.AddRange(new object[] { "개인", "팀", "프로젝트" });
            scheduleSelect.Items.AddRange(new object[] { "매일 오전 9시", "매주 월요일 오전 10시", "매월 1일 오후 2시" });
            ResetInputs();

            modeSwitch.SelectIndexChanged += (_, _) => RefreshInputs();
            categorySelect.SelectedIndexChanged += (_, _) => RefreshInputs();
            scheduleSelect.SelectedIndexChanged += (_, _) => RefreshInputs();
            repeatNumber.ValueChanged += (_, _) => RefreshInputs();
            nameInput.TextChanged += (_, _) => RefreshInputs();
            notifyOnFinish.CheckedChanged += (_, _) => RefreshInputs();
            keepHistory.CheckedChanged += (_, _) => RefreshInputs();
        }

        private void ResetInputs()
        {
            modeSwitch.SelectIndex = 0;
            categorySelect.SelectedIndex = 0;
            repeatNumber.Value = 1;
            nameInput.Text = "주간 보고서";
            scheduleSelect.SelectedIndex = 0;
            notifyOnFinish.Checked = true;
            keepHistory.Checked = false;
            RefreshInputs();
        }

        private void RefreshInputs()
        {
            scheduleRow.Visible = IsScheduled;
            applyButton.Text = IsScheduled ? "작업 예약" : "작업 실행";
            bool valid = !string.IsNullOrWhiteSpace(nameInput.Text);
            applyButton.Enabled = valid;
            nameInput.Status = valid ? TType.None : TType.Error;
            summary.Text = valid
                ? $"{categorySelect.Text}  ·  {repeatNumber.Value:0}회  ·  {nameInput.Text.Trim()}  ·  " +
                  (notifyOnFinish.Checked ? "완료 알림" : "알림 없음") + "  ·  " +
                  (keepHistory.Checked ? "기록 보관" : "기록 안 함") +
                  (IsScheduled ? $"  ·  {scheduleSelect.Text}" : "")
                : "작업 이름을 입력해 주세요.";
        }

        private void ClearInputsClicked(object? sender, EventArgs e) => ResetInputs();

        private void ApplyClicked(object? sender, EventArgs e) =>
            UiMessage.ShowInfo(this, summary.Text!, $"{applyButton.Text} 예제");

        private void ConfigureTable()
        {
            dataTable.Font = AppFonts.Table;
            dataTable.RowHeight = AppLayout.TableRowHeight;
            dataTable.RowHeightHeader = AppLayout.TableHeaderHeight;
            dataTable.RowSelectedBg = AppColors.SelectedRow;
            dataTable.RowSelectedFore = AppColors.TextPrimary;
            dataTable.CellFocusedBorder = AppColors.Primary;
            dataTable.Columns.Add(new AntdUI.Column("행", "원본 행") { Width = "88", Fixed = true });
            dataTable.Columns.Add(new AntdUI.Column("검증", "검증 결과")
            {
                Fixed = true,
                Width = "164",
                Render = (value, _, _) => new AntdUI.CellTag(value as string ?? "",
                    value is "정상" ? TTypeMini.Success : TTypeMini.Error)
            });
            dataTable.Columns.Add(new AntdUI.Column("사번", "사번") { Width = "104" });
            dataTable.Columns.Add(new AntdUI.Column("이름", "이름") { Width = "120" });
            dataTable.Columns.Add(new AntdUI.Column("부서", "부서") { Width = "144" });
            dataTable.Columns.Add(new AntdUI.Column("입사일", "입사일") { Width = "144" });
            dataTable.Columns.Add(new AntdUI.Column("비고", "비고") { Width = "256", Ellipsis = true });
            for (int n = 8; n <= 100; n++)
            {
                string name = $"항목 {n:00}";
                dataTable.Columns.Add(new AntdUI.Column(name, name) { Width = "112" });
            }
            BindRows();
        }

        private void FilterChanged(object? sender, AntdUI.BoolEventArgs e) => BindRows();

        private void BindRows()
        {
            errorsOnly.Enabled = !emptyTable.Checked;
            var rows = new DataTable();
            foreach (var column in dataTable.Columns)
                rows.Columns.Add(column.Key);

            string[] departments = ["영업팀", "개발팀", "운영팀", "기획팀"];
            for (int i = 1; !emptyTable.Checked && i <= 100; i++)
            {
                bool invalid = i % 10 == 4;
                if (errorsOnly.Checked && !invalid) continue;
                var row = rows.NewRow();
                row["행"] = i + 1;
                row["검증"] = invalid ? "입사일 형식 오류" : "정상";
                row["사번"] = $"E{i:0000}";
                row["이름"] = $"직원 {i:000}";
                row["부서"] = departments[(i - 1) % departments.Length];
                row["입사일"] = invalid ? "2026-02-30" : new DateTime(2026, 1, 1).AddDays(i - 1).ToString("yyyy-MM-dd");
                row["비고"] = invalid ? "입사일을 확인해 주세요." :
                    i % 3 == 0 ? "긴 문자열 표시 및 셀 복사 확인용 합성 데이터입니다." : "신규 등록";
                for (int n = 8; n <= rows.Columns.Count; n++)
                    row[n - 1] = $"{i + 1}행 {n}열";
                rows.Rows.Add(row);
            }
            dataTable.SelectedIndex = -1;
            dataTable.DataSource = rows;
            rowCount.Text = $"전체 {(emptyTable.Checked ? 0 : 100)}행  ·  표시 {rows.Rows.Count}행  ·  {rows.Columns.Count}열";
        }

        private void ConfirmDeletion()
        {
            if (UiMessage.ConfirmDelete(this, "선택한 항목을 삭제하시겠습니까?"))
                UiMessage.Info(this, "삭제를 선택했습니다. 실제 항목은 변경되지 않습니다.");
        }

        private void MessageClicked(object? sender, EventArgs e)
        {
            if (sender == successButton) UiMessage.Success(this, "설정을 저장했습니다.");
            else if (sender == infoButton) UiMessage.Info(this, "예제 파일을 열었습니다.");
            else if (sender == warningButton) UiMessage.Warning(this, "표시할 항목이 없습니다.");
            else if (sender == errorButton) UiMessage.Error(this, "파일을 저장할 수 없습니다.");
            else if (sender == showInfoButton) UiMessage.ShowInfo(this, "100건 중 10건에 오류가 있습니다.", "검증 결과");
            else if (sender == showWarningButton) UiMessage.ShowWarning(this, "작업 이름을 입력해 주세요.");
            else if (sender == showErrorButton) UiMessage.ShowError(this, "파일이 열려 있는지 확인한 후 다시 시도하세요.", "파일 저장 실패");
            else if (sender == confirmButton)
            {
                bool accepted = UiMessage.Confirm(this, "입력값을 초기화하시겠습니까?", action: "초기화");
                UiMessage.Info(this, accepted ? "초기화를 선택했습니다." : "취소했습니다.");
            }
            else if (sender == confirmDeleteButton) ConfirmDeletion();
            else if (sender == completedButton) UiMessage.ShowSuccess(this, "100건을 모두 처리했습니다.", "작업 완료");
            else if (sender == cancelledButton) UiMessage.ShowInfo(this, "100건 중 35건을 처리한 뒤 중단했습니다.", "작업 취소");
            else if (sender == retryButton)
            {
                if (UiMessage.Confirm(this, "작업을 마치지 못했습니다. 다시 시도하시겠습니까?", "작업 실패", "다시 시도"))
                    UiMessage.Success(this, "재시도 예제를 완료했습니다.");
            }
            else if (sender == runExampleButton && UiMessage.Confirm(this, "예제 항목 100건을 처리하시겠습니까?", "작업 실행", "실행"))
                UiMessage.Info(this, "실행을 선택했습니다.");
        }

        private void BuildIconGallery()
        {
            (string Label, string Icon)[] icons =
            [
                ("파일 찾기", AppIcons.FolderOpen), ("문서", AppIcons.File), ("실행", AppIcons.Run),
                ("예약", AppIcons.Schedule), ("복사", AppIcons.Copy), ("저장", AppIcons.Save),
                ("초기화", AppIcons.Reset), ("링크", AppIcons.Link),
                ("검색", AppIcons.Search), ("환경설정", AppIcons.Settings),
                ("추가", AppIcons.Add), ("수정", AppIcons.Edit), ("삭제", AppIcons.Delete)
            ];
            foreach (var (label, icon) in icons)
            {
                var group = new FlowLayoutPanel
                {
                    Margin = SampleMargin, Size = new Size(160, 124), BackColor = AppColors.Background,
                    Padding = new Padding(AppLayout.ControlSpacing), WrapContents = true
                };
                var caption = SampleLabel(label, AppFonts.Button);
                caption.Dock = DockStyle.None;
                caption.Size = new Size(136, 32);
                caption.TextAlign = ContentAlignment.MiddleCenter;
                group.Controls.Add(caption);
                foreach (int size in new[] { AppLayout.IconSize, AppLayout.LargeIconSize })
                {
                    var button = new AntdUI.Button
                    {
                        Size = new Size(68, 48), Margin = Padding.Empty, Tag = icon
                    };
                    AppIcons.SetIconButton(button, tooltips, icon, $"{label} {size}px", size == AppLayout.LargeIconSize);
                    button.Click += IconClicked;
                    group.Controls.Add(button);
                }
                iconGallery.Controls.Add(group);
            }
            iconsHint.Text = $"왼쪽 {AppLayout.IconSize}px  ·  오른쪽 {AppLayout.LargeIconSize}px    |    {iconsHint.Text}";
        }

        private void IconClicked(object? sender, EventArgs e)
        {
            if (sender is Control { Tag: string key } button)
                UiMessage.Info(this, $"{button.AccessibleName}  ·  {key}");
        }

        private void StartProgressClicked(object? sender, EventArgs e)
        {
            if (progressTimer.Enabled) return;
            processedRows = 0;
            progress.Value = 0;
            progress.State = TType.None;
            progressText.Text = "예제 데이터 처리 중…";
            startProgress.Enabled = resetProgress.Enabled = simulateError.Enabled = false;
            cancelProgress.Enabled = spinner.Visible = true;
            progressTimer.Start();
        }

        private void ProgressTick(object? sender, EventArgs e)
        {
            processedRows += 2;
            progress.Value = processedRows / 100F;
            progressText.Text = $"100건 중 {processedRows}건 처리 중";
            if (simulateError.Checked && processedRows == 60)
                FinishProgress(TType.Error, "처리 실패  ·  60건에서 오류가 발생했습니다. 다시 시도해 주세요.");
            else if (processedRows == 100)
                FinishProgress(TType.Success, "처리 완료  ·  예제 데이터 100건을 처리했습니다.");
        }

        private void CancelProgressClicked(object? sender, EventArgs e) =>
            FinishProgress(TType.Warn, $"취소  ·  100건 중 {processedRows}건을 처리했습니다.");

        private void ResetProgressClicked(object? sender, EventArgs e)
        {
            progress.Value = 0;
            simulateError.Checked = false;
            FinishProgress(TType.None, "데이터가 없습니다. 시작을 누르면 예제 데이터 100건을 처리합니다.");
        }

        private void FinishProgress(TType state, string message)
        {
            progressTimer.Stop();
            progress.State = state;
            progressText.Text = message;
            cancelProgress.Enabled = spinner.Visible = false;
            startProgress.Enabled = resetProgress.Enabled = simulateError.Enabled = true;
            startProgress.Text = state == TType.Error ? "다시 시도" : "시작";
        }
    }
}
