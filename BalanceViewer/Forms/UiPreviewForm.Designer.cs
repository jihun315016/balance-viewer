namespace BalanceViewer.Forms
{
    partial class UiPreviewForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            AntdUI.Tabs.StyleLine styleLine1 = new AntdUI.Tabs.StyleLine();
            pageHeader = new AntdUI.PageHeader();
            paletteTitle = new AntdUI.Label();
            palette = new FlowLayoutPanel();
            fontsTitle = new AntdUI.Label();
            fontsGrid = new TableLayoutPanel();
            fontPanel = new Panel();
            metricsTitle = new AntdUI.Label();
            metricsGrid = new TableLayoutPanel();
            metricsPanel = new Panel();
            specimens = new TableLayoutPanel();
            designPage = new AntdUI.TabPage();
            actionsTitle = new AntdUI.Label();
            deleteButton = new AntdUI.Button();
            textButton = new AntdUI.Button();
            defaultButton = new AntdUI.Button();
            primaryButton = new AntdUI.Button();
            actionButtons = new FlowLayoutPanel();
            actionHint = new AntdUI.Label();
            iconButtonsTitle = new AntdUI.Label();
            browseButton = new AntdUI.Button();
            copyButton = new AntdUI.Button();
            saveButton = new AntdUI.Button();
            settingsButton = new AntdUI.Button();
            iconButtons = new FlowLayoutPanel();
            loadingTitle = new AntdUI.Label();
            enableAction = new AntdUI.Checkbox();
            validateButton = new AntdUI.Button();
            loadingButtons = new FlowLayoutPanel();
            loadingHint = new AntdUI.Label();
            buttonsPage = new AntdUI.TabPage();
            modeTitle = new AntdUI.Label();
            modeSwitch = new AntdUI.Segmented();
            modeRow = new FlowLayoutPanel();
            sourceTitle = new AntdUI.Label();
            categorySelect = new AntdUI.Select();
            categoryFieldLabel = new Label();
            categoryField = new Panel();
            repeatNumber = new AntdUI.InputNumber();
            repeatFieldLabel = new Label();
            repeatField = new Panel();
            nameInput = new AntdUI.Input();
            nameFieldLabel = new Label();
            nameField = new Panel();
            sourceRow = new FlowLayoutPanel();
            scheduleSelect = new AntdUI.Select();
            scheduleFieldLabel = new Label();
            scheduleField = new Panel();
            scheduleRow = new FlowLayoutPanel();
            notifyOnFinish = new AntdUI.Checkbox();
            keepHistory = new AntdUI.Checkbox();
            optionRow = new FlowLayoutPanel();
            summaryTitle = new AntdUI.Label();
            summary = new AntdUI.Label();
            clearButton = new AntdUI.Button();
            applyButton = new AntdUI.Button();
            inputActions = new FlowLayoutPanel();
            inputPage = new AntdUI.TabPage();
            tableTitle = new AntdUI.Label();
            errorsOnly = new AntdUI.Checkbox();
            emptyTable = new AntdUI.Checkbox();
            rowCount = new AntdUI.Label();
            filterRow = new FlowLayoutPanel();
            tableHint = new AntdUI.Label();
            dataTable = new AntdUI.Table();
            tablePage = new AntdUI.TabPage();
            toastTitle = new AntdUI.Label();
            successButton = new AntdUI.Button();
            infoButton = new AntdUI.Button();
            warningButton = new AntdUI.Button();
            errorButton = new AntdUI.Button();
            toastRow = new FlowLayoutPanel();
            dialogTitle = new AntdUI.Label();
            showInfoButton = new AntdUI.Button();
            showWarningButton = new AntdUI.Button();
            showErrorButton = new AntdUI.Button();
            confirmButton = new AntdUI.Button();
            confirmDeleteButton = new AntdUI.Button();
            dialogRow = new FlowLayoutPanel();
            resultTitle = new AntdUI.Label();
            completedButton = new AntdUI.Button();
            cancelledButton = new AntdUI.Button();
            retryButton = new AntdUI.Button();
            runExampleButton = new AntdUI.Button();
            resultRow = new FlowLayoutPanel();
            resultHint = new AntdUI.Label();
            messagesPage = new AntdUI.TabPage();
            iconsTitle = new AntdUI.Label();
            iconsHint = new AntdUI.Label();
            iconGallery = new FlowLayoutPanel();
            iconsPage = new AntdUI.TabPage();
            tagsTitle = new AntdUI.Label();
            emptyTag = new AntdUI.Tag();
            processingTag = new AntdUI.Tag();
            completeTag = new AntdUI.Tag();
            cancelTag = new AntdUI.Tag();
            failureTag = new AntdUI.Tag();
            tagRow = new FlowLayoutPanel();
            progressTitle = new AntdUI.Label();
            progress = new AntdUI.Progress();
            spinner = new AntdUI.Spin();
            progressRow = new FlowLayoutPanel();
            progressText = new AntdUI.Label();
            simulateError = new AntdUI.Checkbox();
            resetProgress = new AntdUI.Button();
            cancelProgress = new AntdUI.Button();
            startProgress = new AntdUI.Button();
            runRow = new FlowLayoutPanel();
            runHint = new AntdUI.Label();
            statusPage = new AntdUI.TabPage();
            previewTabs = new AntdUI.Tabs();
            validationTimer = new System.Windows.Forms.Timer(components);
            progressTimer = new System.Windows.Forms.Timer(components);
            fontPanel.SuspendLayout();
            metricsPanel.SuspendLayout();
            specimens.SuspendLayout();
            designPage.SuspendLayout();
            actionButtons.SuspendLayout();
            iconButtons.SuspendLayout();
            loadingButtons.SuspendLayout();
            buttonsPage.SuspendLayout();
            modeRow.SuspendLayout();
            categoryField.SuspendLayout();
            repeatField.SuspendLayout();
            nameField.SuspendLayout();
            sourceRow.SuspendLayout();
            scheduleField.SuspendLayout();
            scheduleRow.SuspendLayout();
            optionRow.SuspendLayout();
            inputActions.SuspendLayout();
            inputPage.SuspendLayout();
            filterRow.SuspendLayout();
            tablePage.SuspendLayout();
            toastRow.SuspendLayout();
            dialogRow.SuspendLayout();
            resultRow.SuspendLayout();
            messagesPage.SuspendLayout();
            iconsPage.SuspendLayout();
            tagRow.SuspendLayout();
            progressRow.SuspendLayout();
            runRow.SuspendLayout();
            statusPage.SuspendLayout();
            previewTabs.SuspendLayout();
            SuspendLayout();
            // 
            // pageHeader
            // 
            pageHeader.DividerShow = true;
            pageHeader.Dock = DockStyle.Top;
            pageHeader.EnableButtonTooltip = true;
            pageHeader.Location = new Point(0, 0);
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.Size = new Size(1280, 40);
            pageHeader.SubText = "UI Preview";
            pageHeader.TabIndex = 1;
            pageHeader.Text = "BalanceViewer";
            pageHeader.UseTitleFont = true;
            // 
            // paletteTitle
            // 
            paletteTitle.Dock = DockStyle.Top;
            paletteTitle.Location = new Point(24, 12);
            paletteTitle.Name = "paletteTitle";
            paletteTitle.Size = new Size(1232, 52);
            paletteTitle.TabIndex = 0;
            paletteTitle.TabStop = false;
            paletteTitle.Text = "색상 팔레트  ·  클릭하면 HEX 코드가 복사됩니다";
            // 
            // palette
            // 
            palette.AutoSize = true;
            palette.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            palette.Dock = DockStyle.Top;
            palette.Location = new Point(24, 64);
            palette.Name = "palette";
            palette.Size = new Size(1232, 0);
            palette.TabIndex = 1;
            // 
            // fontsTitle
            // 
            fontsTitle.Dock = DockStyle.Top;
            fontsTitle.Location = new Point(0, 0);
            fontsTitle.Name = "fontsTitle";
            fontsTitle.Size = new Size(677, 52);
            fontsTitle.TabIndex = 0;
            fontsTitle.TabStop = false;
            fontsTitle.Text = "글꼴";
            // 
            // fontsGrid
            // 
            fontsGrid.ColumnCount = 3;
            fontsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            fontsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53F));
            fontsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            fontsGrid.Dock = DockStyle.Fill;
            fontsGrid.Location = new Point(0, 52);
            fontsGrid.Name = "fontsGrid";
            fontsGrid.Size = new Size(677, 252);
            fontsGrid.TabIndex = 1;
            // 
            // fontPanel
            // 
            fontPanel.Controls.Add(fontsGrid);
            fontPanel.Controls.Add(fontsTitle);
            fontPanel.Dock = DockStyle.Fill;
            fontPanel.Location = new Point(0, 0);
            fontPanel.Margin = new Padding(0);
            fontPanel.Name = "fontPanel";
            fontPanel.Size = new Size(677, 304);
            fontPanel.TabIndex = 0;
            // 
            // metricsTitle
            // 
            metricsTitle.Dock = DockStyle.Top;
            metricsTitle.Location = new Point(0, 0);
            metricsTitle.Name = "metricsTitle";
            metricsTitle.Size = new Size(535, 52);
            metricsTitle.TabIndex = 0;
            metricsTitle.TabStop = false;
            metricsTitle.Text = "크기와 여백  ·  100% 기준";
            // 
            // metricsGrid
            // 
            metricsGrid.ColumnCount = 2;
            metricsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            metricsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            metricsGrid.Dock = DockStyle.Fill;
            metricsGrid.Location = new Point(0, 52);
            metricsGrid.Name = "metricsGrid";
            metricsGrid.Size = new Size(535, 252);
            metricsGrid.TabIndex = 1;
            // 
            // metricsPanel
            // 
            metricsPanel.Controls.Add(metricsGrid);
            metricsPanel.Controls.Add(metricsTitle);
            metricsPanel.Dock = DockStyle.Fill;
            metricsPanel.Location = new Point(697, 0);
            metricsPanel.Margin = new Padding(20, 0, 0, 0);
            metricsPanel.Name = "metricsPanel";
            metricsPanel.Size = new Size(535, 304);
            metricsPanel.TabIndex = 1;
            // 
            // specimens
            // 
            specimens.ColumnCount = 2;
            specimens.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            specimens.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            specimens.Controls.Add(fontPanel, 0, 0);
            specimens.Controls.Add(metricsPanel, 1, 0);
            specimens.Dock = DockStyle.Top;
            specimens.Location = new Point(24, 64);
            specimens.Name = "specimens";
            specimens.RowCount = 1;
            specimens.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            specimens.Size = new Size(1232, 304);
            specimens.TabIndex = 2;
            // 
            // designPage
            // 
            designPage.AutoScroll = true;
            designPage.Controls.Add(specimens);
            designPage.Controls.Add(palette);
            designPage.Controls.Add(paletteTitle);
            designPage.Location = new Point(0, 34);
            designPage.Name = "designPage";
            designPage.Padding = new Padding(24, 12, 24, 24);
            designPage.Size = new Size(1280, 726);
            designPage.TabIndex = 0;
            designPage.Text = "디자인";
            // 
            // actionsTitle
            // 
            actionsTitle.Dock = DockStyle.Top;
            actionsTitle.Location = new Point(24, 12);
            actionsTitle.Name = "actionsTitle";
            actionsTitle.Size = new Size(0, 52);
            actionsTitle.TabIndex = 0;
            actionsTitle.TabStop = false;
            actionsTitle.Text = "동작별 버튼";
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(0, 0);
            deleteButton.Margin = new Padding(0, 0, 12, 12);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(120, 40);
            deleteButton.TabIndex = 0;
            deleteButton.Text = "삭제";
            deleteButton.Type = AntdUI.TTypeMini.Error;
            deleteButton.Click += DeleteClicked;
            // 
            // textButton
            // 
            textButton.Ghost = true;
            textButton.Location = new Point(0, 52);
            textButton.Margin = new Padding(0, 0, 12, 12);
            textButton.Name = "textButton";
            textButton.Size = new Size(120, 40);
            textButton.TabIndex = 1;
            textButton.Text = "도움말";
            textButton.Click += HelpClicked;
            // 
            // defaultButton
            // 
            defaultButton.Location = new Point(0, 104);
            defaultButton.Margin = new Padding(0, 0, 12, 12);
            defaultButton.Name = "defaultButton";
            defaultButton.Size = new Size(120, 40);
            defaultButton.TabIndex = 2;
            defaultButton.Text = "초기화";
            defaultButton.Click += ResetClicked;
            // 
            // primaryButton
            // 
            primaryButton.Location = new Point(0, 156);
            primaryButton.Margin = new Padding(0, 0, 12, 12);
            primaryButton.Name = "primaryButton";
            primaryButton.Size = new Size(172, 40);
            primaryButton.TabIndex = 3;
            primaryButton.Text = "작업 실행";
            primaryButton.Type = AntdUI.TTypeMini.Primary;
            primaryButton.Click += PrimaryClicked;
            // 
            // actionButtons
            // 
            actionButtons.AutoSize = true;
            actionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            actionButtons.Controls.Add(deleteButton);
            actionButtons.Controls.Add(textButton);
            actionButtons.Controls.Add(defaultButton);
            actionButtons.Controls.Add(primaryButton);
            actionButtons.Dock = DockStyle.Top;
            actionButtons.Location = new Point(24, 64);
            actionButtons.Name = "actionButtons";
            actionButtons.Size = new Size(0, 208);
            actionButtons.TabIndex = 1;
            // 
            // actionHint
            // 
            actionHint.Dock = DockStyle.Top;
            actionHint.Location = new Point(24, 272);
            actionHint.Name = "actionHint";
            actionHint.Size = new Size(0, 36);
            actionHint.TabIndex = 2;
            actionHint.TabStop = false;
            actionHint.Text = "버튼을 눌러 알림과 확인 창을 확인하세요. 실제 데이터는 변경되지 않습니다.";
            // 
            // iconButtonsTitle
            // 
            iconButtonsTitle.Dock = DockStyle.Top;
            iconButtonsTitle.Location = new Point(24, 308);
            iconButtonsTitle.Name = "iconButtonsTitle";
            iconButtonsTitle.Size = new Size(0, 52);
            iconButtonsTitle.TabIndex = 3;
            iconButtonsTitle.TabStop = false;
            iconButtonsTitle.Text = "아이콘과 텍스트";
            // 
            // browseButton
            // 
            browseButton.Location = new Point(0, 0);
            browseButton.Margin = new Padding(0, 0, 12, 12);
            browseButton.Name = "browseButton";
            browseButton.Size = new Size(144, 40);
            browseButton.TabIndex = 0;
            browseButton.Text = "파일 찾기";
            browseButton.Click += BrowseClicked;
            // 
            // copyButton
            // 
            copyButton.Location = new Point(0, 52);
            copyButton.Margin = new Padding(0, 0, 12, 12);
            copyButton.Name = "copyButton";
            copyButton.Size = new Size(120, 40);
            copyButton.TabIndex = 1;
            copyButton.Text = "복사";
            copyButton.Click += CopyClicked;
            // 
            // saveButton
            // 
            saveButton.Location = new Point(0, 104);
            saveButton.Margin = new Padding(0, 0, 12, 12);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(120, 40);
            saveButton.TabIndex = 2;
            saveButton.Text = "저장";
            saveButton.Click += SaveClicked;
            // 
            // settingsButton
            // 
            settingsButton.Location = new Point(0, 156);
            settingsButton.Margin = new Padding(0, 0, 12, 12);
            settingsButton.Name = "settingsButton";
            settingsButton.Size = new Size(40, 40);
            settingsButton.TabIndex = 3;
            settingsButton.Click += SettingsClicked;
            // 
            // iconButtons
            // 
            iconButtons.AutoSize = true;
            iconButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            iconButtons.Controls.Add(browseButton);
            iconButtons.Controls.Add(copyButton);
            iconButtons.Controls.Add(saveButton);
            iconButtons.Controls.Add(settingsButton);
            iconButtons.Dock = DockStyle.Top;
            iconButtons.Location = new Point(24, 360);
            iconButtons.Name = "iconButtons";
            iconButtons.Size = new Size(0, 208);
            iconButtons.TabIndex = 4;
            // 
            // loadingTitle
            // 
            loadingTitle.Dock = DockStyle.Top;
            loadingTitle.Location = new Point(24, 568);
            loadingTitle.Name = "loadingTitle";
            loadingTitle.Size = new Size(0, 52);
            loadingTitle.TabIndex = 5;
            loadingTitle.TabStop = false;
            loadingTitle.Text = "활성화와 로딩";
            // 
            // enableAction
            // 
            enableAction.Location = new Point(0, 0);
            enableAction.Margin = new Padding(0, 0, 12, 12);
            enableAction.Name = "enableAction";
            enableAction.Size = new Size(160, 40);
            enableAction.TabIndex = 0;
            enableAction.Text = "검증 버튼 활성화";
            enableAction.CheckedChanged += EnableActionChanged;
            // 
            // validateButton
            // 
            validateButton.Enabled = false;
            validateButton.Location = new Point(0, 52);
            validateButton.Margin = new Padding(0, 0, 12, 12);
            validateButton.Name = "validateButton";
            validateButton.Size = new Size(156, 40);
            validateButton.TabIndex = 1;
            validateButton.Text = "데이터 검증";
            validateButton.Type = AntdUI.TTypeMini.Primary;
            validateButton.Click += ValidateClicked;
            // 
            // loadingButtons
            // 
            loadingButtons.AutoSize = true;
            loadingButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            loadingButtons.Controls.Add(enableAction);
            loadingButtons.Controls.Add(validateButton);
            loadingButtons.Dock = DockStyle.Top;
            loadingButtons.Location = new Point(24, 620);
            loadingButtons.Name = "loadingButtons";
            loadingButtons.Size = new Size(0, 104);
            loadingButtons.TabIndex = 6;
            // 
            // loadingHint
            // 
            loadingHint.Dock = DockStyle.Top;
            loadingHint.Location = new Point(24, 724);
            loadingHint.Name = "loadingHint";
            loadingHint.Size = new Size(0, 36);
            loadingHint.TabIndex = 7;
            loadingHint.TabStop = false;
            loadingHint.Text = "버튼을 활성화하고 데이터 검증을 누르면 잠시 로딩 상태가 표시됩니다.";
            // 
            // buttonsPage
            // 
            buttonsPage.AutoScroll = true;
            buttonsPage.Controls.Add(loadingHint);
            buttonsPage.Controls.Add(loadingButtons);
            buttonsPage.Controls.Add(loadingTitle);
            buttonsPage.Controls.Add(iconButtons);
            buttonsPage.Controls.Add(iconButtonsTitle);
            buttonsPage.Controls.Add(actionHint);
            buttonsPage.Controls.Add(actionButtons);
            buttonsPage.Controls.Add(actionsTitle);
            buttonsPage.Location = new Point(0, 0);
            buttonsPage.Name = "buttonsPage";
            buttonsPage.Padding = new Padding(24, 12, 24, 24);
            buttonsPage.Size = new Size(0, 0);
            buttonsPage.TabIndex = 1;
            buttonsPage.Text = "버튼";
            // 
            // modeTitle
            // 
            modeTitle.Dock = DockStyle.Top;
            modeTitle.Location = new Point(24, 12);
            modeTitle.Name = "modeTitle";
            modeTitle.Size = new Size(0, 52);
            modeTitle.TabIndex = 0;
            modeTitle.TabStop = false;
            modeTitle.Text = "작업 방식";
            // 
            // modeSwitch
            // 
            modeSwitch.Full = true;
            modeSwitch.IconAlign = AntdUI.TAlignMini.Left;
            modeSwitch.Location = new Point(0, 0);
            modeSwitch.Margin = new Padding(0, 0, 12, 12);
            modeSwitch.Name = "modeSwitch";
            modeSwitch.Size = new Size(396, 44);
            modeSwitch.TabIndex = 0;
            // 
            // modeRow
            // 
            modeRow.AutoSize = true;
            modeRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            modeRow.Controls.Add(modeSwitch);
            modeRow.Dock = DockStyle.Top;
            modeRow.Location = new Point(24, 64);
            modeRow.Name = "modeRow";
            modeRow.Size = new Size(0, 56);
            modeRow.TabIndex = 1;
            // 
            // sourceTitle
            // 
            sourceTitle.Dock = DockStyle.Top;
            sourceTitle.Location = new Point(24, 120);
            sourceTitle.Name = "sourceTitle";
            sourceTitle.Size = new Size(0, 52);
            sourceTitle.TabIndex = 2;
            sourceTitle.TabStop = false;
            sourceTitle.Text = "작업 정보";
            // 
            // categorySelect
            // 
            categorySelect.Dock = DockStyle.Bottom;
            categorySelect.List = true;
            categorySelect.Location = new Point(0, 32);
            categorySelect.Name = "categorySelect";
            categorySelect.Size = new Size(216, 40);
            categorySelect.TabIndex = 1;
            // 
            // categoryFieldLabel
            // 
            categoryFieldLabel.Dock = DockStyle.Top;
            categoryFieldLabel.Location = new Point(0, 0);
            categoryFieldLabel.Name = "categoryFieldLabel";
            categoryFieldLabel.Size = new Size(216, 26);
            categoryFieldLabel.TabIndex = 0;
            categoryFieldLabel.Text = "분류";
            categoryFieldLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // categoryField
            // 
            categoryField.Controls.Add(categorySelect);
            categoryField.Controls.Add(categoryFieldLabel);
            categoryField.Location = new Point(0, 0);
            categoryField.Margin = new Padding(0, 0, 12, 12);
            categoryField.Name = "categoryField";
            categoryField.Size = new Size(216, 72);
            categoryField.TabIndex = 0;
            // 
            // repeatNumber
            // 
            repeatNumber.Dock = DockStyle.Bottom;
            repeatNumber.Location = new Point(0, 32);
            repeatNumber.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            repeatNumber.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            repeatNumber.Name = "repeatNumber";
            repeatNumber.Size = new Size(144, 40);
            repeatNumber.TabIndex = 1;
            repeatNumber.Text = "1";
            repeatNumber.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // repeatFieldLabel
            // 
            repeatFieldLabel.Dock = DockStyle.Top;
            repeatFieldLabel.Location = new Point(0, 0);
            repeatFieldLabel.Name = "repeatFieldLabel";
            repeatFieldLabel.Size = new Size(144, 26);
            repeatFieldLabel.TabIndex = 0;
            repeatFieldLabel.Text = "반복 횟수";
            repeatFieldLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // repeatField
            // 
            repeatField.Controls.Add(repeatNumber);
            repeatField.Controls.Add(repeatFieldLabel);
            repeatField.Location = new Point(0, 84);
            repeatField.Margin = new Padding(0, 0, 12, 12);
            repeatField.Name = "repeatField";
            repeatField.Size = new Size(144, 72);
            repeatField.TabIndex = 1;
            // 
            // nameInput
            // 
            nameInput.AllowClear = true;
            nameInput.Dock = DockStyle.Bottom;
            nameInput.Location = new Point(0, 32);
            nameInput.Name = "nameInput";
            nameInput.PlaceholderText = "예: 주간 보고서";
            nameInput.Size = new Size(312, 40);
            nameInput.TabIndex = 1;
            nameInput.Text = "주간 보고서";
            // 
            // nameFieldLabel
            // 
            nameFieldLabel.Dock = DockStyle.Top;
            nameFieldLabel.Location = new Point(0, 0);
            nameFieldLabel.Name = "nameFieldLabel";
            nameFieldLabel.Size = new Size(312, 26);
            nameFieldLabel.TabIndex = 0;
            nameFieldLabel.Text = "작업 이름";
            nameFieldLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // nameField
            // 
            nameField.Controls.Add(nameInput);
            nameField.Controls.Add(nameFieldLabel);
            nameField.Location = new Point(0, 168);
            nameField.Margin = new Padding(0, 0, 12, 12);
            nameField.Name = "nameField";
            nameField.Size = new Size(312, 72);
            nameField.TabIndex = 2;
            // 
            // sourceRow
            // 
            sourceRow.AutoSize = true;
            sourceRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            sourceRow.Controls.Add(categoryField);
            sourceRow.Controls.Add(repeatField);
            sourceRow.Controls.Add(nameField);
            sourceRow.Dock = DockStyle.Top;
            sourceRow.Location = new Point(24, 172);
            sourceRow.Name = "sourceRow";
            sourceRow.Size = new Size(0, 252);
            sourceRow.TabIndex = 3;
            // 
            // scheduleSelect
            // 
            scheduleSelect.Dock = DockStyle.Bottom;
            scheduleSelect.List = true;
            scheduleSelect.Location = new Point(0, 32);
            scheduleSelect.Name = "scheduleSelect";
            scheduleSelect.Size = new Size(384, 40);
            scheduleSelect.TabIndex = 1;
            // 
            // scheduleFieldLabel
            // 
            scheduleFieldLabel.Dock = DockStyle.Top;
            scheduleFieldLabel.Location = new Point(0, 0);
            scheduleFieldLabel.Name = "scheduleFieldLabel";
            scheduleFieldLabel.Size = new Size(384, 26);
            scheduleFieldLabel.TabIndex = 0;
            scheduleFieldLabel.Text = "예약 시간";
            scheduleFieldLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // scheduleField
            // 
            scheduleField.Controls.Add(scheduleSelect);
            scheduleField.Controls.Add(scheduleFieldLabel);
            scheduleField.Location = new Point(0, 0);
            scheduleField.Margin = new Padding(0, 0, 12, 12);
            scheduleField.Name = "scheduleField";
            scheduleField.Size = new Size(384, 72);
            scheduleField.TabIndex = 0;
            // 
            // scheduleRow
            // 
            scheduleRow.AutoSize = true;
            scheduleRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            scheduleRow.Controls.Add(scheduleField);
            scheduleRow.Dock = DockStyle.Top;
            scheduleRow.Location = new Point(24, 424);
            scheduleRow.Name = "scheduleRow";
            scheduleRow.Size = new Size(0, 84);
            scheduleRow.TabIndex = 4;
            // 
            // notifyOnFinish
            // 
            notifyOnFinish.Checked = true;
            notifyOnFinish.CheckState = CheckState.Checked;
            notifyOnFinish.Location = new Point(0, 0);
            notifyOnFinish.Margin = new Padding(0, 0, 12, 12);
            notifyOnFinish.Name = "notifyOnFinish";
            notifyOnFinish.Size = new Size(132, 40);
            notifyOnFinish.TabIndex = 0;
            notifyOnFinish.Text = "완료 알림";
            // 
            // keepHistory
            // 
            keepHistory.Location = new Point(0, 52);
            keepHistory.Margin = new Padding(0, 0, 12, 12);
            keepHistory.Name = "keepHistory";
            keepHistory.Size = new Size(212, 40);
            keepHistory.TabIndex = 1;
            keepHistory.Text = "작업 기록 보관";
            // 
            // optionRow
            // 
            optionRow.AutoSize = true;
            optionRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            optionRow.Controls.Add(notifyOnFinish);
            optionRow.Controls.Add(keepHistory);
            optionRow.Dock = DockStyle.Top;
            optionRow.Location = new Point(24, 508);
            optionRow.Name = "optionRow";
            optionRow.Size = new Size(0, 104);
            optionRow.TabIndex = 5;
            // 
            // summaryTitle
            // 
            summaryTitle.Dock = DockStyle.Top;
            summaryTitle.Location = new Point(24, 612);
            summaryTitle.Name = "summaryTitle";
            summaryTitle.Size = new Size(0, 52);
            summaryTitle.TabIndex = 6;
            summaryTitle.TabStop = false;
            summaryTitle.Text = "입력값 확인";
            // 
            // summary
            // 
            summary.AutoEllipsis = true;
            summary.Dock = DockStyle.Top;
            summary.Location = new Point(24, 664);
            summary.Name = "summary";
            summary.Size = new Size(0, 36);
            summary.TabIndex = 7;
            summary.TabStop = false;
            // 
            // clearButton
            // 
            clearButton.Location = new Point(0, 0);
            clearButton.Margin = new Padding(0, 0, 12, 12);
            clearButton.Name = "clearButton";
            clearButton.Size = new Size(120, 40);
            clearButton.TabIndex = 0;
            clearButton.Text = "초기화";
            clearButton.Click += ClearInputsClicked;
            // 
            // applyButton
            // 
            applyButton.Location = new Point(0, 52);
            applyButton.Margin = new Padding(0, 0, 12, 12);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(188, 40);
            applyButton.TabIndex = 1;
            applyButton.Text = "작업 실행";
            applyButton.Type = AntdUI.TTypeMini.Primary;
            applyButton.Click += ApplyClicked;
            // 
            // inputActions
            // 
            inputActions.AutoSize = true;
            inputActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            inputActions.Controls.Add(clearButton);
            inputActions.Controls.Add(applyButton);
            inputActions.Dock = DockStyle.Top;
            inputActions.Location = new Point(24, 700);
            inputActions.Name = "inputActions";
            inputActions.Size = new Size(0, 104);
            inputActions.TabIndex = 8;
            // 
            // inputPage
            // 
            inputPage.AutoScroll = true;
            inputPage.Controls.Add(inputActions);
            inputPage.Controls.Add(summary);
            inputPage.Controls.Add(summaryTitle);
            inputPage.Controls.Add(optionRow);
            inputPage.Controls.Add(scheduleRow);
            inputPage.Controls.Add(sourceRow);
            inputPage.Controls.Add(sourceTitle);
            inputPage.Controls.Add(modeRow);
            inputPage.Controls.Add(modeTitle);
            inputPage.Location = new Point(0, 0);
            inputPage.Name = "inputPage";
            inputPage.Padding = new Padding(24, 12, 24, 24);
            inputPage.Size = new Size(0, 0);
            inputPage.TabIndex = 2;
            inputPage.Text = "입력 컨트롤";
            // 
            // tableTitle
            // 
            tableTitle.Dock = DockStyle.Top;
            tableTitle.Location = new Point(24, 12);
            tableTitle.Name = "tableTitle";
            tableTitle.Size = new Size(0, 52);
            tableTitle.TabIndex = 0;
            tableTitle.TabStop = false;
            tableTitle.Text = "데이터 미리보기";
            // 
            // errorsOnly
            // 
            errorsOnly.Location = new Point(0, 0);
            errorsOnly.Margin = new Padding(0, 0, 12, 12);
            errorsOnly.Name = "errorsOnly";
            errorsOnly.Size = new Size(164, 40);
            errorsOnly.TabIndex = 0;
            errorsOnly.Text = "오류 행만 보기";
            errorsOnly.CheckedChanged += FilterChanged;
            // 
            // emptyTable
            // 
            emptyTable.Location = new Point(0, 52);
            emptyTable.Margin = new Padding(0, 0, 12, 12);
            emptyTable.Name = "emptyTable";
            emptyTable.Size = new Size(164, 40);
            emptyTable.TabIndex = 1;
            emptyTable.Text = "빈 데이터 보기";
            emptyTable.CheckedChanged += FilterChanged;
            // 
            // rowCount
            // 
            rowCount.Location = new Point(0, 104);
            rowCount.Margin = new Padding(0, 0, 12, 12);
            rowCount.Name = "rowCount";
            rowCount.Size = new Size(460, 40);
            rowCount.TabIndex = 2;
            rowCount.TabStop = false;
            // 
            // filterRow
            // 
            filterRow.AutoSize = true;
            filterRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            filterRow.Controls.Add(errorsOnly);
            filterRow.Controls.Add(emptyTable);
            filterRow.Controls.Add(rowCount);
            filterRow.Dock = DockStyle.Top;
            filterRow.Location = new Point(24, 64);
            filterRow.Name = "filterRow";
            filterRow.Size = new Size(0, 104);
            filterRow.TabIndex = 1;
            // 
            // tableHint
            // 
            tableHint.Dock = DockStyle.Top;
            tableHint.Location = new Point(24, 168);
            tableHint.Name = "tableHint";
            tableHint.Size = new Size(0, 36);
            tableHint.TabIndex = 2;
            tableHint.TabStop = false;
            tableHint.Text = "열 경계를 끌어 너비를 조절하고 셀을 선택한 뒤 Ctrl+C로 복사하세요.";
            // 
            // dataTable
            // 
            dataTable.CellFocusedStyle = AntdUI.TableCellFocusedStyle.Solid;
            dataTable.ClipboardCopyFocusedCell = true;
            dataTable.Dock = DockStyle.Fill;
            dataTable.EmptyHeader = true;
            dataTable.EmptyText = "표시할 데이터가 없습니다.";
            dataTable.EnableFocusNavigation = true;
            dataTable.EnableHeaderResizing = true;
            dataTable.Gap = 12;
            dataTable.Location = new Point(24, 204);
            dataTable.Name = "dataTable";
            dataTable.Size = new Size(0, 0);
            dataTable.TabIndex = 3;
            // 
            // tablePage
            // 
            tablePage.AutoScroll = true;
            tablePage.Controls.Add(dataTable);
            tablePage.Controls.Add(tableHint);
            tablePage.Controls.Add(filterRow);
            tablePage.Controls.Add(tableTitle);
            tablePage.Location = new Point(0, 0);
            tablePage.Name = "tablePage";
            tablePage.Padding = new Padding(24, 12, 24, 24);
            tablePage.Size = new Size(0, 0);
            tablePage.TabIndex = 3;
            tablePage.Text = "테이블";
            // 
            // toastTitle
            // 
            toastTitle.Dock = DockStyle.Top;
            toastTitle.Location = new Point(24, 12);
            toastTitle.Name = "toastTitle";
            toastTitle.Size = new Size(0, 52);
            toastTitle.TabIndex = 0;
            toastTitle.TabStop = false;
            toastTitle.Text = "짧은 알림  ·  3초 후 닫힘";
            // 
            // successButton
            // 
            successButton.Location = new Point(0, 0);
            successButton.Margin = new Padding(0, 0, 12, 12);
            successButton.Name = "successButton";
            successButton.Size = new Size(148, 40);
            successButton.TabIndex = 0;
            successButton.Text = "성공";
            successButton.Click += MessageClicked;
            // 
            // infoButton
            // 
            infoButton.Location = new Point(0, 52);
            infoButton.Margin = new Padding(0, 0, 12, 12);
            infoButton.Name = "infoButton";
            infoButton.Size = new Size(148, 40);
            infoButton.TabIndex = 1;
            infoButton.Text = "안내";
            infoButton.Click += MessageClicked;
            // 
            // warningButton
            // 
            warningButton.Location = new Point(0, 104);
            warningButton.Margin = new Padding(0, 0, 12, 12);
            warningButton.Name = "warningButton";
            warningButton.Size = new Size(148, 40);
            warningButton.TabIndex = 2;
            warningButton.Text = "경고";
            warningButton.Click += MessageClicked;
            // 
            // errorButton
            // 
            errorButton.Location = new Point(0, 156);
            errorButton.Margin = new Padding(0, 0, 12, 12);
            errorButton.Name = "errorButton";
            errorButton.Size = new Size(148, 40);
            errorButton.TabIndex = 3;
            errorButton.Text = "오류";
            errorButton.Click += MessageClicked;
            // 
            // toastRow
            // 
            toastRow.AutoSize = true;
            toastRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            toastRow.Controls.Add(successButton);
            toastRow.Controls.Add(infoButton);
            toastRow.Controls.Add(warningButton);
            toastRow.Controls.Add(errorButton);
            toastRow.Dock = DockStyle.Top;
            toastRow.Location = new Point(24, 64);
            toastRow.Name = "toastRow";
            toastRow.Size = new Size(0, 208);
            toastRow.TabIndex = 1;
            // 
            // dialogTitle
            // 
            dialogTitle.Dock = DockStyle.Top;
            dialogTitle.Location = new Point(24, 272);
            dialogTitle.Name = "dialogTitle";
            dialogTitle.Size = new Size(0, 52);
            dialogTitle.TabIndex = 2;
            dialogTitle.TabStop = false;
            dialogTitle.Text = "안내와 확인 창";
            // 
            // showInfoButton
            // 
            showInfoButton.Location = new Point(0, 0);
            showInfoButton.Margin = new Padding(0, 0, 12, 12);
            showInfoButton.Name = "showInfoButton";
            showInfoButton.Size = new Size(148, 40);
            showInfoButton.TabIndex = 0;
            showInfoButton.Text = "검증 결과";
            showInfoButton.Click += MessageClicked;
            // 
            // showWarningButton
            // 
            showWarningButton.Location = new Point(0, 52);
            showWarningButton.Margin = new Padding(0, 0, 12, 12);
            showWarningButton.Name = "showWarningButton";
            showWarningButton.Size = new Size(148, 40);
            showWarningButton.TabIndex = 1;
            showWarningButton.Text = "입력 경고";
            showWarningButton.Click += MessageClicked;
            // 
            // showErrorButton
            // 
            showErrorButton.Location = new Point(0, 104);
            showErrorButton.Margin = new Padding(0, 0, 12, 12);
            showErrorButton.Name = "showErrorButton";
            showErrorButton.Size = new Size(148, 40);
            showErrorButton.TabIndex = 2;
            showErrorButton.Text = "파일 저장 실패";
            showErrorButton.Click += MessageClicked;
            // 
            // confirmButton
            // 
            confirmButton.Location = new Point(0, 156);
            confirmButton.Margin = new Padding(0, 0, 12, 12);
            confirmButton.Name = "confirmButton";
            confirmButton.Size = new Size(148, 40);
            confirmButton.TabIndex = 3;
            confirmButton.Text = "초기화 확인";
            confirmButton.Click += MessageClicked;
            // 
            // confirmDeleteButton
            // 
            confirmDeleteButton.Location = new Point(0, 208);
            confirmDeleteButton.Margin = new Padding(0, 0, 12, 12);
            confirmDeleteButton.Name = "confirmDeleteButton";
            confirmDeleteButton.Size = new Size(148, 40);
            confirmDeleteButton.TabIndex = 4;
            confirmDeleteButton.Text = "삭제 확인";
            confirmDeleteButton.Type = AntdUI.TTypeMini.Error;
            confirmDeleteButton.Click += MessageClicked;
            // 
            // dialogRow
            // 
            dialogRow.AutoSize = true;
            dialogRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            dialogRow.Controls.Add(showInfoButton);
            dialogRow.Controls.Add(showWarningButton);
            dialogRow.Controls.Add(showErrorButton);
            dialogRow.Controls.Add(confirmButton);
            dialogRow.Controls.Add(confirmDeleteButton);
            dialogRow.Dock = DockStyle.Top;
            dialogRow.Location = new Point(24, 324);
            dialogRow.Name = "dialogRow";
            dialogRow.Size = new Size(0, 260);
            dialogRow.TabIndex = 3;
            // 
            // resultTitle
            // 
            resultTitle.Dock = DockStyle.Top;
            resultTitle.Location = new Point(24, 584);
            resultTitle.Name = "resultTitle";
            resultTitle.Size = new Size(0, 52);
            resultTitle.TabIndex = 4;
            resultTitle.TabStop = false;
            resultTitle.Text = "작업 결과 예제";
            // 
            // completedButton
            // 
            completedButton.Location = new Point(0, 0);
            completedButton.Margin = new Padding(0, 0, 12, 12);
            completedButton.Name = "completedButton";
            completedButton.Size = new Size(148, 40);
            completedButton.TabIndex = 0;
            completedButton.Text = "작업 완료";
            completedButton.Click += MessageClicked;
            // 
            // cancelledButton
            // 
            cancelledButton.Location = new Point(0, 52);
            cancelledButton.Margin = new Padding(0, 0, 12, 12);
            cancelledButton.Name = "cancelledButton";
            cancelledButton.Size = new Size(148, 40);
            cancelledButton.TabIndex = 1;
            cancelledButton.Text = "작업 취소";
            cancelledButton.Click += MessageClicked;
            // 
            // retryButton
            // 
            retryButton.Location = new Point(0, 104);
            retryButton.Margin = new Padding(0, 0, 12, 12);
            retryButton.Name = "retryButton";
            retryButton.Size = new Size(184, 40);
            retryButton.TabIndex = 2;
            retryButton.Text = "다시 시도";
            retryButton.Click += MessageClicked;
            // 
            // runExampleButton
            // 
            runExampleButton.Location = new Point(0, 156);
            runExampleButton.Margin = new Padding(0, 0, 12, 12);
            runExampleButton.Name = "runExampleButton";
            runExampleButton.Size = new Size(148, 40);
            runExampleButton.TabIndex = 3;
            runExampleButton.Text = "실행 확인";
            runExampleButton.Type = AntdUI.TTypeMini.Primary;
            runExampleButton.Click += MessageClicked;
            // 
            // resultRow
            // 
            resultRow.AutoSize = true;
            resultRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            resultRow.Controls.Add(completedButton);
            resultRow.Controls.Add(cancelledButton);
            resultRow.Controls.Add(retryButton);
            resultRow.Controls.Add(runExampleButton);
            resultRow.Dock = DockStyle.Top;
            resultRow.Location = new Point(24, 636);
            resultRow.Name = "resultRow";
            resultRow.Size = new Size(0, 208);
            resultRow.TabIndex = 5;
            // 
            // resultHint
            // 
            resultHint.Dock = DockStyle.Top;
            resultHint.Location = new Point(24, 844);
            resultHint.Name = "resultHint";
            resultHint.Size = new Size(0, 36);
            resultHint.TabIndex = 6;
            resultHint.TabStop = false;
            resultHint.Text = "동작과 결과를 확인하는 예제입니다. 실제 작업을 실행하거나 일정을 등록하지 않습니다.";
            // 
            // messagesPage
            // 
            messagesPage.AutoScroll = true;
            messagesPage.Controls.Add(resultHint);
            messagesPage.Controls.Add(resultRow);
            messagesPage.Controls.Add(resultTitle);
            messagesPage.Controls.Add(dialogRow);
            messagesPage.Controls.Add(dialogTitle);
            messagesPage.Controls.Add(toastRow);
            messagesPage.Controls.Add(toastTitle);
            messagesPage.Location = new Point(0, 0);
            messagesPage.Name = "messagesPage";
            messagesPage.Padding = new Padding(24, 12, 24, 24);
            messagesPage.Size = new Size(0, 0);
            messagesPage.TabIndex = 4;
            messagesPage.Text = "메시지 및 팝업";
            // 
            // iconsTitle
            // 
            iconsTitle.Dock = DockStyle.Top;
            iconsTitle.Location = new Point(24, 12);
            iconsTitle.Name = "iconsTitle";
            iconsTitle.Size = new Size(0, 52);
            iconsTitle.TabIndex = 0;
            iconsTitle.TabStop = false;
            iconsTitle.Text = "공통 아이콘";
            // 
            // iconsHint
            // 
            iconsHint.Dock = DockStyle.Top;
            iconsHint.Location = new Point(24, 64);
            iconsHint.Name = "iconsHint";
            iconsHint.Size = new Size(0, 36);
            iconsHint.TabIndex = 1;
            iconsHint.TabStop = false;
            iconsHint.Text = "아이콘에 마우스를 올리면 기능 이름이 표시됩니다. 버튼을 누르면 SVG 이름을 확인할 수 있습니다.";
            // 
            // iconGallery
            // 
            iconGallery.AutoSize = true;
            iconGallery.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            iconGallery.Dock = DockStyle.Top;
            iconGallery.Location = new Point(24, 100);
            iconGallery.Name = "iconGallery";
            iconGallery.Size = new Size(0, 0);
            iconGallery.TabIndex = 2;
            // 
            // iconsPage
            // 
            iconsPage.AutoScroll = true;
            iconsPage.Controls.Add(iconGallery);
            iconsPage.Controls.Add(iconsHint);
            iconsPage.Controls.Add(iconsTitle);
            iconsPage.Location = new Point(0, 0);
            iconsPage.Name = "iconsPage";
            iconsPage.Padding = new Padding(24, 12, 24, 24);
            iconsPage.Size = new Size(0, 0);
            iconsPage.TabIndex = 5;
            iconsPage.Text = "아이콘";
            // 
            // tagsTitle
            // 
            tagsTitle.Dock = DockStyle.Top;
            tagsTitle.Location = new Point(24, 12);
            tagsTitle.Name = "tagsTitle";
            tagsTitle.Size = new Size(0, 52);
            tagsTitle.TabIndex = 0;
            tagsTitle.TabStop = false;
            tagsTitle.Text = "상태 태그";
            // 
            // emptyTag
            // 
            emptyTag.Location = new Point(0, 0);
            emptyTag.Margin = new Padding(0, 0, 12, 12);
            emptyTag.Name = "emptyTag";
            emptyTag.Size = new Size(104, 36);
            emptyTag.TabIndex = 0;
            emptyTag.TabStop = false;
            emptyTag.Text = "데이터 없음";
            // 
            // processingTag
            // 
            processingTag.Location = new Point(0, 48);
            processingTag.Margin = new Padding(0, 0, 12, 12);
            processingTag.Name = "processingTag";
            processingTag.Size = new Size(104, 36);
            processingTag.TabIndex = 1;
            processingTag.TabStop = false;
            processingTag.Text = "처리 중";
            processingTag.Type = AntdUI.TTypeMini.Primary;
            // 
            // completeTag
            // 
            completeTag.Location = new Point(0, 96);
            completeTag.Margin = new Padding(0, 0, 12, 12);
            completeTag.Name = "completeTag";
            completeTag.Size = new Size(104, 36);
            completeTag.TabIndex = 2;
            completeTag.TabStop = false;
            completeTag.Text = "완료";
            completeTag.Type = AntdUI.TTypeMini.Success;
            // 
            // cancelTag
            // 
            cancelTag.Location = new Point(0, 144);
            cancelTag.Margin = new Padding(0, 0, 12, 12);
            cancelTag.Name = "cancelTag";
            cancelTag.Size = new Size(104, 36);
            cancelTag.TabIndex = 3;
            cancelTag.TabStop = false;
            cancelTag.Text = "취소";
            cancelTag.Type = AntdUI.TTypeMini.Warn;
            // 
            // failureTag
            // 
            failureTag.Location = new Point(0, 192);
            failureTag.Margin = new Padding(0, 0, 12, 12);
            failureTag.Name = "failureTag";
            failureTag.Size = new Size(104, 36);
            failureTag.TabIndex = 4;
            failureTag.TabStop = false;
            failureTag.Text = "실패";
            failureTag.Type = AntdUI.TTypeMini.Error;
            // 
            // tagRow
            // 
            tagRow.AutoSize = true;
            tagRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tagRow.Controls.Add(emptyTag);
            tagRow.Controls.Add(processingTag);
            tagRow.Controls.Add(completeTag);
            tagRow.Controls.Add(cancelTag);
            tagRow.Controls.Add(failureTag);
            tagRow.Dock = DockStyle.Top;
            tagRow.Location = new Point(24, 64);
            tagRow.Name = "tagRow";
            tagRow.Size = new Size(0, 240);
            tagRow.TabIndex = 1;
            // 
            // progressTitle
            // 
            progressTitle.Dock = DockStyle.Top;
            progressTitle.Location = new Point(24, 304);
            progressTitle.Name = "progressTitle";
            progressTitle.Size = new Size(0, 52);
            progressTitle.TabIndex = 2;
            progressTitle.TabStop = false;
            progressTitle.Text = "작업 진행률";
            // 
            // progress
            // 
            progress.Location = new Point(0, 0);
            progress.Margin = new Padding(0, 0, 12, 12);
            progress.Name = "progress";
            progress.Size = new Size(612, 40);
            progress.TabIndex = 0;
            progress.TabStop = false;
            // 
            // spinner
            // 
            spinner.Location = new Point(0, 52);
            spinner.Margin = new Padding(0, 0, 12, 12);
            spinner.Name = "spinner";
            spinner.Size = new Size(40, 40);
            spinner.TabIndex = 1;
            spinner.TabStop = false;
            spinner.Visible = false;
            // 
            // progressRow
            // 
            progressRow.AutoSize = true;
            progressRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            progressRow.Controls.Add(progress);
            progressRow.Controls.Add(spinner);
            progressRow.Dock = DockStyle.Top;
            progressRow.Location = new Point(24, 356);
            progressRow.Name = "progressRow";
            progressRow.Size = new Size(0, 104);
            progressRow.TabIndex = 3;
            // 
            // progressText
            // 
            progressText.Dock = DockStyle.Top;
            progressText.Location = new Point(24, 460);
            progressText.Name = "progressText";
            progressText.Size = new Size(0, 36);
            progressText.TabIndex = 4;
            progressText.TabStop = false;
            progressText.Text = "데이터가 없습니다. 시작을 누르면 예제 데이터 100건을 처리합니다.";
            // 
            // simulateError
            // 
            simulateError.Location = new Point(0, 0);
            simulateError.Margin = new Padding(0, 0, 12, 12);
            simulateError.Name = "simulateError";
            simulateError.Size = new Size(188, 40);
            simulateError.TabIndex = 0;
            simulateError.Text = "처리 중 오류 발생";
            // 
            // resetProgress
            // 
            resetProgress.Location = new Point(0, 52);
            resetProgress.Margin = new Padding(0, 0, 12, 12);
            resetProgress.Name = "resetProgress";
            resetProgress.Size = new Size(116, 40);
            resetProgress.TabIndex = 1;
            resetProgress.Text = "초기화";
            resetProgress.Click += ResetProgressClicked;
            // 
            // cancelProgress
            // 
            cancelProgress.Enabled = false;
            cancelProgress.Location = new Point(0, 104);
            cancelProgress.Margin = new Padding(0, 0, 12, 12);
            cancelProgress.Name = "cancelProgress";
            cancelProgress.Size = new Size(116, 40);
            cancelProgress.TabIndex = 2;
            cancelProgress.Text = "취소";
            cancelProgress.Click += CancelProgressClicked;
            // 
            // startProgress
            // 
            startProgress.Location = new Point(0, 156);
            startProgress.Margin = new Padding(0, 0, 12, 12);
            startProgress.Name = "startProgress";
            startProgress.Size = new Size(136, 40);
            startProgress.TabIndex = 3;
            startProgress.Text = "시작";
            startProgress.Type = AntdUI.TTypeMini.Primary;
            startProgress.Click += StartProgressClicked;
            // 
            // runRow
            // 
            runRow.AutoSize = true;
            runRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            runRow.Controls.Add(simulateError);
            runRow.Controls.Add(resetProgress);
            runRow.Controls.Add(cancelProgress);
            runRow.Controls.Add(startProgress);
            runRow.Dock = DockStyle.Top;
            runRow.Location = new Point(24, 496);
            runRow.Name = "runRow";
            runRow.Size = new Size(0, 208);
            runRow.TabIndex = 5;
            // 
            // runHint
            // 
            runHint.Dock = DockStyle.Top;
            runHint.Location = new Point(24, 704);
            runHint.Name = "runHint";
            runHint.Size = new Size(0, 36);
            runHint.TabIndex = 6;
            runHint.TabStop = false;
            runHint.Text = "오류 발생을 선택하면 60건에서 중단됩니다. 선택을 해제하고 다시 시도할 수 있습니다.";
            // 
            // statusPage
            // 
            statusPage.AutoScroll = true;
            statusPage.Controls.Add(runHint);
            statusPage.Controls.Add(runRow);
            statusPage.Controls.Add(progressText);
            statusPage.Controls.Add(progressRow);
            statusPage.Controls.Add(progressTitle);
            statusPage.Controls.Add(tagRow);
            statusPage.Controls.Add(tagsTitle);
            statusPage.Location = new Point(0, 0);
            statusPage.Name = "statusPage";
            statusPage.Padding = new Padding(24, 12, 24, 24);
            statusPage.Size = new Size(0, 0);
            statusPage.TabIndex = 6;
            statusPage.Text = "상태 표시";
            // 
            // previewTabs
            // 
            previewTabs.Controls.Add(designPage);
            previewTabs.Controls.Add(buttonsPage);
            previewTabs.Controls.Add(inputPage);
            previewTabs.Controls.Add(tablePage);
            previewTabs.Controls.Add(messagesPage);
            previewTabs.Controls.Add(iconsPage);
            previewTabs.Controls.Add(statusPage);
            previewTabs.Dock = DockStyle.Fill;
            previewTabs.Gap = 12;
            previewTabs.Location = new Point(0, 40);
            previewTabs.Name = "previewTabs";
            previewTabs.Pages.Add(designPage);
            previewTabs.Pages.Add(buttonsPage);
            previewTabs.Pages.Add(inputPage);
            previewTabs.Pages.Add(tablePage);
            previewTabs.Pages.Add(messagesPage);
            previewTabs.Pages.Add(iconsPage);
            previewTabs.Pages.Add(statusPage);
            previewTabs.Size = new Size(1280, 760);
            previewTabs.Style = styleLine1;
            previewTabs.TabIndex = 0;
            // 
            // validationTimer
            // 
            validationTimer.Interval = 1600;
            validationTimer.Tick += ValidationTick;
            // 
            // progressTimer
            // 
            progressTimer.Tick += ProgressTick;
            // 
            // UiPreviewForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1280, 800);
            Controls.Add(previewTabs);
            Controls.Add(pageHeader);
            MinimumSize = new Size(1024, 650);
            Name = "UiPreviewForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BalanceViewer - UI Preview";
            fontPanel.ResumeLayout(false);
            metricsPanel.ResumeLayout(false);
            specimens.ResumeLayout(false);
            designPage.ResumeLayout(false);
            designPage.PerformLayout();
            actionButtons.ResumeLayout(false);
            iconButtons.ResumeLayout(false);
            loadingButtons.ResumeLayout(false);
            buttonsPage.ResumeLayout(false);
            buttonsPage.PerformLayout();
            modeRow.ResumeLayout(false);
            categoryField.ResumeLayout(false);
            repeatField.ResumeLayout(false);
            nameField.ResumeLayout(false);
            sourceRow.ResumeLayout(false);
            scheduleField.ResumeLayout(false);
            scheduleRow.ResumeLayout(false);
            optionRow.ResumeLayout(false);
            inputActions.ResumeLayout(false);
            inputPage.ResumeLayout(false);
            inputPage.PerformLayout();
            filterRow.ResumeLayout(false);
            tablePage.ResumeLayout(false);
            tablePage.PerformLayout();
            toastRow.ResumeLayout(false);
            dialogRow.ResumeLayout(false);
            resultRow.ResumeLayout(false);
            messagesPage.ResumeLayout(false);
            messagesPage.PerformLayout();
            iconsPage.ResumeLayout(false);
            iconsPage.PerformLayout();
            tagRow.ResumeLayout(false);
            progressRow.ResumeLayout(false);
            runRow.ResumeLayout(false);
            statusPage.ResumeLayout(false);
            statusPage.PerformLayout();
            previewTabs.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private AntdUI.Label paletteTitle;
        private FlowLayoutPanel palette;
        private AntdUI.Label fontsTitle;
        private TableLayoutPanel fontsGrid;
        private Panel fontPanel;
        private AntdUI.Label metricsTitle;
        private TableLayoutPanel metricsGrid;
        private Panel metricsPanel;
        private TableLayoutPanel specimens;
        private AntdUI.TabPage designPage;
        private AntdUI.Label actionsTitle;
        private AntdUI.Button deleteButton;
        private AntdUI.Button textButton;
        private AntdUI.Button defaultButton;
        private AntdUI.Button primaryButton;
        private FlowLayoutPanel actionButtons;
        private AntdUI.Label actionHint;
        private AntdUI.Label iconButtonsTitle;
        private AntdUI.Button browseButton;
        private AntdUI.Button copyButton;
        private AntdUI.Button saveButton;
        private AntdUI.Button settingsButton;
        private FlowLayoutPanel iconButtons;
        private AntdUI.Label loadingTitle;
        private AntdUI.Checkbox enableAction;
        private AntdUI.Button validateButton;
        private FlowLayoutPanel loadingButtons;
        private AntdUI.Label loadingHint;
        private AntdUI.TabPage buttonsPage;
        private AntdUI.Label modeTitle;
        private AntdUI.Segmented modeSwitch;
        private FlowLayoutPanel modeRow;
        private AntdUI.Label sourceTitle;
        private AntdUI.Select categorySelect;
        private Label categoryFieldLabel;
        private Panel categoryField;
        private AntdUI.InputNumber repeatNumber;
        private Label repeatFieldLabel;
        private Panel repeatField;
        private AntdUI.Input nameInput;
        private Label nameFieldLabel;
        private Panel nameField;
        private FlowLayoutPanel sourceRow;
        private AntdUI.Select scheduleSelect;
        private Label scheduleFieldLabel;
        private Panel scheduleField;
        private FlowLayoutPanel scheduleRow;
        private AntdUI.Checkbox notifyOnFinish;
        private AntdUI.Checkbox keepHistory;
        private FlowLayoutPanel optionRow;
        private AntdUI.Label summaryTitle;
        private AntdUI.Label summary;
        private AntdUI.Button clearButton;
        private AntdUI.Button applyButton;
        private FlowLayoutPanel inputActions;
        private AntdUI.TabPage inputPage;
        private AntdUI.Label tableTitle;
        private AntdUI.Checkbox errorsOnly;
        private AntdUI.Checkbox emptyTable;
        private AntdUI.Label rowCount;
        private FlowLayoutPanel filterRow;
        private AntdUI.Label tableHint;
        private AntdUI.Table dataTable;
        private AntdUI.TabPage tablePage;
        private AntdUI.Label toastTitle;
        private AntdUI.Button successButton;
        private AntdUI.Button infoButton;
        private AntdUI.Button warningButton;
        private AntdUI.Button errorButton;
        private FlowLayoutPanel toastRow;
        private AntdUI.Label dialogTitle;
        private AntdUI.Button showInfoButton;
        private AntdUI.Button showWarningButton;
        private AntdUI.Button showErrorButton;
        private AntdUI.Button confirmButton;
        private AntdUI.Button confirmDeleteButton;
        private FlowLayoutPanel dialogRow;
        private AntdUI.Label resultTitle;
        private AntdUI.Button completedButton;
        private AntdUI.Button cancelledButton;
        private AntdUI.Button retryButton;
        private AntdUI.Button runExampleButton;
        private FlowLayoutPanel resultRow;
        private AntdUI.Label resultHint;
        private AntdUI.TabPage messagesPage;
        private AntdUI.Label iconsTitle;
        private AntdUI.Label iconsHint;
        private FlowLayoutPanel iconGallery;
        private AntdUI.TabPage iconsPage;
        private AntdUI.Label tagsTitle;
        private AntdUI.Tag emptyTag;
        private AntdUI.Tag processingTag;
        private AntdUI.Tag completeTag;
        private AntdUI.Tag cancelTag;
        private AntdUI.Tag failureTag;
        private FlowLayoutPanel tagRow;
        private AntdUI.Label progressTitle;
        private AntdUI.Progress progress;
        private AntdUI.Spin spinner;
        private FlowLayoutPanel progressRow;
        private AntdUI.Label progressText;
        private AntdUI.Checkbox simulateError;
        private AntdUI.Button resetProgress;
        private AntdUI.Button cancelProgress;
        private AntdUI.Button startProgress;
        private FlowLayoutPanel runRow;
        private AntdUI.Label runHint;
        private AntdUI.TabPage statusPage;
        private AntdUI.Tabs previewTabs;
        private System.Windows.Forms.Timer validationTimer;
        private System.Windows.Forms.Timer progressTimer;
    }
}
