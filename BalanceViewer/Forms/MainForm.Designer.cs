namespace BalanceViewer.Forms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pageHeader = new AntdUI.PageHeader();
            content = new TableLayoutPanel();
            toolbar = new TableLayoutPanel();
            heading = new AntdUI.Label();
            source = new AntdUI.Label();
            date = new AntdUI.Label();
            refreshButton = new AntdUI.Button();
            summary = new AntdUI.Panel();
            summaryGrid = new TableLayoutPanel();
            totalTitle = new AntdUI.Label();
            totalValue = new Label();
            totalUnit = new AntdUI.Label();
            coins = new AntdUI.Avatar();
            krw = new AntdUI.Panel();
            krwGrid = new TableLayoutPanel();
            krwIcon = new AntdUI.Avatar();
            krwTitle = new AntdUI.Label();
            krwDivider = new Panel();
            krwPrincipalLabel = new AntdUI.Label();
            krwPrincipal = new AntdUI.Label();
            krwTotalLabel = new AntdUI.Label();
            krwTotal = new AntdUI.Label();
            usd = new AntdUI.Panel();
            usdGrid = new TableLayoutPanel();
            usdIcon = new AntdUI.Avatar();
            usdTitle = new AntdUI.Label();
            usdDivider = new Panel();
            usdPrincipalLabel = new AntdUI.Label();
            usdPrincipal = new AntdUI.Label();
            usdTotalLabel = new AntdUI.Label();
            usdTotal = new AntdUI.Label();
            pension = new AntdUI.Panel();
            pensionGrid = new TableLayoutPanel();
            pensionIcon = new AntdUI.Avatar();
            pensionTitle = new AntdUI.Label();
            pensionDivider = new Panel();
            pensionPrincipalLabel = new AntdUI.Label();
            pensionPrincipal = new AntdUI.Label();
            pensionTotalLabel = new AntdUI.Label();
            pensionTotal = new AntdUI.Label();
            isa = new AntdUI.Panel();
            isaGrid = new TableLayoutPanel();
            isaIcon = new AntdUI.Avatar();
            isaTitle = new AntdUI.Label();
            isaDivider = new Panel();
            isaPrincipalLabel = new AntdUI.Label();
            isaPrincipal = new AntdUI.Label();
            isaTotalLabel = new AntdUI.Label();
            isaTotal = new AntdUI.Label();
            exchange = new AntdUI.Panel();
            exchangeGrid = new TableLayoutPanel();
            rate = new AntdUI.Label();
            convertedLabel = new AntdUI.Label();
            converted = new AntdUI.Label();
            content.SuspendLayout();
            toolbar.SuspendLayout();
            summary.SuspendLayout();
            summaryGrid.SuspendLayout();
            krw.SuspendLayout();
            krwGrid.SuspendLayout();
            usd.SuspendLayout();
            usdGrid.SuspendLayout();
            pension.SuspendLayout();
            pensionGrid.SuspendLayout();
            isa.SuspendLayout();
            isaGrid.SuspendLayout();
            exchange.SuspendLayout();
            exchangeGrid.SuspendLayout();
            SuspendLayout();
            // pageHeader
            pageHeader.DividerShow = true;
            pageHeader.Dock = DockStyle.Top;
            pageHeader.EnableButtonTooltip = true;
            pageHeader.Location = new Point(0, 0);
            pageHeader.ShowButton = true;
            pageHeader.Size = new Size(1280, 40);
            pageHeader.TabIndex = 0;
            pageHeader.Text = "BalanceViewer";
            pageHeader.UseTitleFont = true;
            pageHeader.Name = "pageHeader";
            // content
            content.Dock = DockStyle.Fill;
            content.Margin = new Padding(0);
            content.Padding = new Padding(24);
            content.TabIndex = 1;
            content.ColumnCount = 2;
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            content.RowCount = 4;
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 29F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 37F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            content.Controls.Add(toolbar, 0, 0);
            content.SetColumnSpan(toolbar, 2);
            content.Controls.Add(summary, 0, 1);
            content.SetColumnSpan(summary, 2);
            content.Controls.Add(krw, 0, 2);
            content.Controls.Add(usd, 1, 2);
            content.Controls.Add(pension, 0, 3);
            content.Controls.Add(isa, 1, 3);
            content.Name = "content";
            // toolbar
            toolbar.Dock = DockStyle.Fill;
            toolbar.Margin = new Padding(0, 0, 0, 20);
            toolbar.ColumnCount = 4;
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 214F));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
            toolbar.RowCount = 1;
            toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            toolbar.Controls.Add(heading, 0, 0);
            toolbar.Controls.Add(source, 1, 0);
            toolbar.Controls.Add(date, 2, 0);
            toolbar.Controls.Add(refreshButton, 3, 0);
            toolbar.Name = "toolbar";
            // heading
            heading.Dock = DockStyle.Fill;
            heading.Margin = new Padding(0);
            heading.TabStop = false;
            heading.TextAlign = ContentAlignment.MiddleLeft;
            heading.Text = "자산 현황";
            heading.Name = "heading";
            // source
            source.Dock = DockStyle.Fill;
            source.Margin = new Padding(0);
            source.TabStop = false;
            source.TextAlign = ContentAlignment.MiddleLeft;
            source.Text = "│   토스증권  ·  한국투자증권";
            source.Name = "source";
            // date
            date.Dock = DockStyle.Fill;
            date.Margin = new Padding(0, 0, 16, 0);
            date.TabStop = false;
            date.TextAlign = ContentAlignment.MiddleRight;
            date.Text = "기준일  -";
            date.Name = "date";
            // refreshButton
            refreshButton.Dock = DockStyle.Fill;
            refreshButton.Margin = new Padding(0);
            refreshButton.TabIndex = 0;
            refreshButton.Text = "새로고침";
            refreshButton.Type = AntdUI.TTypeMini.Primary;
            refreshButton.Name = "refreshButton";
            // summary
            summary.Controls.Add(summaryGrid);
            summary.Dock = DockStyle.Fill;
            summary.Margin = new Padding(0, 0, 0, 16);
            summary.Padding = new Padding(30, 4, 30, 4);
            summary.Radius = 8;
            summary.BorderWidth = 1F;
            summary.Name = "summary";
            // summaryGrid
            summaryGrid.Dock = DockStyle.Fill;
            summaryGrid.Margin = new Padding(0);
            summaryGrid.BackColor = Color.Transparent;
            summaryGrid.ColumnCount = 3;
            summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            summaryGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            summaryGrid.RowCount = 2;
            summaryGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            summaryGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            summaryGrid.Controls.Add(totalTitle, 0, 0);
            summaryGrid.SetColumnSpan(totalTitle, 2);
            summaryGrid.Controls.Add(totalValue, 0, 1);
            summaryGrid.Controls.Add(totalUnit, 1, 1);
            summaryGrid.Controls.Add(coins, 2, 0);
            summaryGrid.SetRowSpan(coins, 2);
            summaryGrid.Name = "summaryGrid";
            // totalTitle
            totalTitle.Dock = DockStyle.Fill;
            totalTitle.Margin = new Padding(0);
            totalTitle.TabStop = false;
            totalTitle.TextAlign = ContentAlignment.BottomLeft;
            totalTitle.Text = "총자산";
            totalTitle.Name = "totalTitle";
            // totalValue
            totalValue.AutoSize = true;
            totalValue.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            totalValue.Margin = new Padding(0, 6, 0, 0);
            totalValue.TabStop = false;
            totalValue.TextAlign = ContentAlignment.TopLeft;
            totalValue.Text = "-";
            totalValue.Name = "totalValue";
            // totalUnit
            totalUnit.Dock = DockStyle.Fill;
            totalUnit.Margin = new Padding(2, 28, 0, 0);
            totalUnit.TabStop = false;
            totalUnit.TextAlign = ContentAlignment.TopLeft;
            totalUnit.Text = "";
            totalUnit.Name = "totalUnit";
            // coins
            coins.Dock = DockStyle.Fill;
            coins.Margin = new Padding(0);
            coins.ImageFit = AntdUI.TFit.Contain;
            coins.TabStop = false;
            coins.Text = "";
            coins.Name = "coins";
            // krw
            krw.Controls.Add(krwGrid);
            krw.Dock = DockStyle.Fill;
            krw.Margin = new Padding(0, 0, 10, 0);
            krw.Padding = new Padding(24, 8, 24, 8);
            krw.Radius = 8;
            krw.BorderWidth = 1F;
            krw.Name = "krw";
            // krwGrid
            krwGrid.Dock = DockStyle.Fill;
            krwGrid.BackColor = Color.Transparent;
            krwGrid.Margin = new Padding(0);
            krwGrid.ColumnCount = 3;
            krwGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            krwGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            krwGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            krwGrid.RowCount = 4;
            krwGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 27F));
            krwGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            krwGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            krwGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 37F));
            krwGrid.Controls.Add(krwIcon, 0, 0);
            krwGrid.Controls.Add(krwTitle, 1, 0);
            krwGrid.SetColumnSpan(krwTitle, 2);
            krwGrid.Controls.Add(krwDivider, 0, 1);
            krwGrid.SetColumnSpan(krwDivider, 3);
            krwGrid.Controls.Add(krwPrincipalLabel, 0, 2);
            krwGrid.SetColumnSpan(krwPrincipalLabel, 2);
            krwGrid.Controls.Add(krwPrincipal, 2, 2);
            krwGrid.Controls.Add(krwTotalLabel, 0, 3);
            krwGrid.SetColumnSpan(krwTotalLabel, 2);
            krwGrid.Controls.Add(krwTotal, 2, 3);
            krwGrid.Name = "krwGrid";
            // krwIcon
            krwIcon.Anchor = AnchorStyles.Left;
            krwIcon.Margin = new Padding(0);
            krwIcon.Round = true;
            krwIcon.Size = new Size(32, 32);
            krwIcon.TabStop = false;
            krwIcon.Text = "₩";
            krwIcon.Name = "krwIcon";
            // krwTitle
            krwTitle.Dock = DockStyle.Fill;
            krwTitle.Margin = new Padding(0);
            krwTitle.TabStop = false;
            krwTitle.TextAlign = ContentAlignment.MiddleLeft;
            krwTitle.Text = "토스증권   ·   원화 KRW";
            krwTitle.Name = "krwTitle";
            // krwDivider
            krwDivider.Dock = DockStyle.Fill;
            krwDivider.Margin = new Padding(0);
            krwDivider.Name = "krwDivider";
            // krwPrincipalLabel
            krwPrincipalLabel.Dock = DockStyle.Fill;
            krwPrincipalLabel.Margin = new Padding(0);
            krwPrincipalLabel.TabStop = false;
            krwPrincipalLabel.TextAlign = ContentAlignment.MiddleLeft;
            krwPrincipalLabel.Text = "투자원금";
            krwPrincipalLabel.Name = "krwPrincipalLabel";
            // krwPrincipal
            krwPrincipal.Dock = DockStyle.Fill;
            krwPrincipal.Margin = new Padding(0);
            krwPrincipal.TabStop = false;
            krwPrincipal.TextAlign = ContentAlignment.MiddleRight;
            krwPrincipal.Text = "-";
            krwPrincipal.Name = "krwPrincipal";
            // krwTotalLabel
            krwTotalLabel.Dock = DockStyle.Fill;
            krwTotalLabel.Margin = new Padding(0);
            krwTotalLabel.TabStop = false;
            krwTotalLabel.TextAlign = ContentAlignment.MiddleLeft;
            krwTotalLabel.Text = "총 평가자산";
            krwTotalLabel.Name = "krwTotalLabel";
            // krwTotal
            krwTotal.Dock = DockStyle.Fill;
            krwTotal.Margin = new Padding(0);
            krwTotal.TabStop = false;
            krwTotal.TextAlign = ContentAlignment.MiddleRight;
            krwTotal.Text = "-";
            krwTotal.Name = "krwTotal";
            // usd
            usd.Controls.Add(usdGrid);
            usd.Dock = DockStyle.Fill;
            usd.Margin = new Padding(10, 0, 0, 0);
            usd.Padding = new Padding(24, 8, 24, 8);
            usd.Radius = 8;
            usd.BorderWidth = 1F;
            usd.Name = "usd";
            // usdGrid
            usdGrid.Dock = DockStyle.Fill;
            usdGrid.BackColor = Color.Transparent;
            usdGrid.Margin = new Padding(0);
            usdGrid.ColumnCount = 3;
            usdGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            usdGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            usdGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            usdGrid.RowCount = 5;
            usdGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 27F));
            usdGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            usdGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            usdGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            usdGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            usdGrid.Controls.Add(usdIcon, 0, 0);
            usdGrid.Controls.Add(usdTitle, 1, 0);
            usdGrid.SetColumnSpan(usdTitle, 2);
            usdGrid.Controls.Add(usdDivider, 0, 1);
            usdGrid.SetColumnSpan(usdDivider, 3);
            usdGrid.Controls.Add(usdPrincipalLabel, 0, 2);
            usdGrid.SetColumnSpan(usdPrincipalLabel, 2);
            usdGrid.Controls.Add(usdPrincipal, 2, 2);
            usdGrid.Controls.Add(usdTotalLabel, 0, 3);
            usdGrid.SetColumnSpan(usdTotalLabel, 2);
            usdGrid.Controls.Add(usdTotal, 2, 3);
            usdGrid.Controls.Add(exchange, 0, 4);
            usdGrid.SetColumnSpan(exchange, 3);
            usdGrid.Name = "usdGrid";
            // usdIcon
            usdIcon.Anchor = AnchorStyles.Left;
            usdIcon.Margin = new Padding(0);
            usdIcon.Round = true;
            usdIcon.Size = new Size(32, 32);
            usdIcon.TabStop = false;
            usdIcon.Text = "$";
            usdIcon.Name = "usdIcon";
            // usdTitle
            usdTitle.Dock = DockStyle.Fill;
            usdTitle.Margin = new Padding(0);
            usdTitle.TabStop = false;
            usdTitle.TextAlign = ContentAlignment.MiddleLeft;
            usdTitle.Text = "토스증권   ·   달러 USD";
            usdTitle.Name = "usdTitle";
            // usdDivider
            usdDivider.Dock = DockStyle.Fill;
            usdDivider.Margin = new Padding(0);
            usdDivider.Name = "usdDivider";
            // usdPrincipalLabel
            usdPrincipalLabel.Dock = DockStyle.Fill;
            usdPrincipalLabel.Margin = new Padding(0);
            usdPrincipalLabel.TabStop = false;
            usdPrincipalLabel.TextAlign = ContentAlignment.MiddleLeft;
            usdPrincipalLabel.Text = "투자원금";
            usdPrincipalLabel.Name = "usdPrincipalLabel";
            // usdPrincipal
            usdPrincipal.Dock = DockStyle.Fill;
            usdPrincipal.Margin = new Padding(0);
            usdPrincipal.TabStop = false;
            usdPrincipal.TextAlign = ContentAlignment.MiddleRight;
            usdPrincipal.Text = "-";
            usdPrincipal.Name = "usdPrincipal";
            // usdTotalLabel
            usdTotalLabel.Dock = DockStyle.Fill;
            usdTotalLabel.Margin = new Padding(0);
            usdTotalLabel.TabStop = false;
            usdTotalLabel.TextAlign = ContentAlignment.MiddleLeft;
            usdTotalLabel.Text = "총 평가자산";
            usdTotalLabel.Name = "usdTotalLabel";
            // usdTotal
            usdTotal.Dock = DockStyle.Fill;
            usdTotal.Margin = new Padding(0);
            usdTotal.TabStop = false;
            usdTotal.TextAlign = ContentAlignment.MiddleRight;
            usdTotal.Text = "-";
            usdTotal.Name = "usdTotal";
            // pension
            pension.Controls.Add(pensionGrid);
            pension.Dock = DockStyle.Fill;
            pension.Margin = new Padding(0, 16, 10, 0);
            pension.Padding = new Padding(24, 8, 24, 8);
            pension.Radius = 8;
            pension.BorderWidth = 1F;
            pension.Name = "pension";
            // pensionGrid
            pensionGrid.Dock = DockStyle.Fill;
            pensionGrid.BackColor = Color.Transparent;
            pensionGrid.Margin = new Padding(0);
            pensionGrid.ColumnCount = 3;
            pensionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            pensionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            pensionGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pensionGrid.RowCount = 4;
            pensionGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            pensionGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            pensionGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            pensionGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            pensionGrid.Controls.Add(pensionIcon, 0, 0);
            pensionGrid.Controls.Add(pensionTitle, 1, 0);
            pensionGrid.SetColumnSpan(pensionTitle, 2);
            pensionGrid.Controls.Add(pensionDivider, 0, 1);
            pensionGrid.SetColumnSpan(pensionDivider, 3);
            pensionGrid.Controls.Add(pensionPrincipalLabel, 0, 2);
            pensionGrid.SetColumnSpan(pensionPrincipalLabel, 2);
            pensionGrid.Controls.Add(pensionPrincipal, 2, 2);
            pensionGrid.Controls.Add(pensionTotalLabel, 0, 3);
            pensionGrid.SetColumnSpan(pensionTotalLabel, 2);
            pensionGrid.Controls.Add(pensionTotal, 2, 3);
            pensionGrid.Name = "pensionGrid";
            // pensionIcon
            pensionIcon.Anchor = AnchorStyles.Left;
            pensionIcon.Margin = new Padding(0);
            pensionIcon.Round = true;
            pensionIcon.Size = new Size(32, 32);
            pensionIcon.TabStop = false;
            pensionIcon.Text = "₩";
            pensionIcon.Name = "pensionIcon";
            // pensionTitle
            pensionTitle.Dock = DockStyle.Fill;
            pensionTitle.Margin = new Padding(0);
            pensionTitle.TabStop = false;
            pensionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pensionTitle.Text = "한국투자증권   ·   연금저축";
            pensionTitle.Name = "pensionTitle";
            // pensionDivider
            pensionDivider.Dock = DockStyle.Fill;
            pensionDivider.Margin = new Padding(0);
            pensionDivider.Name = "pensionDivider";
            // pensionPrincipalLabel
            pensionPrincipalLabel.Dock = DockStyle.Fill;
            pensionPrincipalLabel.Margin = new Padding(0);
            pensionPrincipalLabel.TabStop = false;
            pensionPrincipalLabel.TextAlign = ContentAlignment.MiddleLeft;
            pensionPrincipalLabel.Text = "투자원금";
            pensionPrincipalLabel.Name = "pensionPrincipalLabel";
            // pensionPrincipal
            pensionPrincipal.Dock = DockStyle.Fill;
            pensionPrincipal.Margin = new Padding(0);
            pensionPrincipal.TabStop = false;
            pensionPrincipal.TextAlign = ContentAlignment.MiddleRight;
            pensionPrincipal.Text = "-";
            pensionPrincipal.Name = "pensionPrincipal";
            // pensionTotalLabel
            pensionTotalLabel.Dock = DockStyle.Fill;
            pensionTotalLabel.Margin = new Padding(0);
            pensionTotalLabel.TabStop = false;
            pensionTotalLabel.TextAlign = ContentAlignment.MiddleLeft;
            pensionTotalLabel.Text = "총 평가자산";
            pensionTotalLabel.Name = "pensionTotalLabel";
            // pensionTotal
            pensionTotal.Dock = DockStyle.Fill;
            pensionTotal.Margin = new Padding(0);
            pensionTotal.TabStop = false;
            pensionTotal.TextAlign = ContentAlignment.MiddleRight;
            pensionTotal.Text = "-";
            pensionTotal.Name = "pensionTotal";
            // isa
            isa.Controls.Add(isaGrid);
            isa.Dock = DockStyle.Fill;
            isa.Margin = new Padding(10, 16, 0, 0);
            isa.Padding = new Padding(24, 8, 24, 8);
            isa.Radius = 8;
            isa.BorderWidth = 1F;
            isa.Name = "isa";
            // isaGrid
            isaGrid.Dock = DockStyle.Fill;
            isaGrid.BackColor = Color.Transparent;
            isaGrid.Margin = new Padding(0);
            isaGrid.ColumnCount = 3;
            isaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            isaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            isaGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            isaGrid.RowCount = 4;
            isaGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            isaGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            isaGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            isaGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 33F));
            isaGrid.Controls.Add(isaIcon, 0, 0);
            isaGrid.Controls.Add(isaTitle, 1, 0);
            isaGrid.SetColumnSpan(isaTitle, 2);
            isaGrid.Controls.Add(isaDivider, 0, 1);
            isaGrid.SetColumnSpan(isaDivider, 3);
            isaGrid.Controls.Add(isaPrincipalLabel, 0, 2);
            isaGrid.SetColumnSpan(isaPrincipalLabel, 2);
            isaGrid.Controls.Add(isaPrincipal, 2, 2);
            isaGrid.Controls.Add(isaTotalLabel, 0, 3);
            isaGrid.SetColumnSpan(isaTotalLabel, 2);
            isaGrid.Controls.Add(isaTotal, 2, 3);
            isaGrid.Name = "isaGrid";
            // isaIcon
            isaIcon.Anchor = AnchorStyles.Left;
            isaIcon.Margin = new Padding(0);
            isaIcon.Round = true;
            isaIcon.Size = new Size(32, 32);
            isaIcon.TabStop = false;
            isaIcon.Text = "₩";
            isaIcon.Name = "isaIcon";
            // isaTitle
            isaTitle.Dock = DockStyle.Fill;
            isaTitle.Margin = new Padding(0);
            isaTitle.TabStop = false;
            isaTitle.TextAlign = ContentAlignment.MiddleLeft;
            isaTitle.Text = "한국투자증권   ·   중개형 ISA";
            isaTitle.Name = "isaTitle";
            // isaDivider
            isaDivider.Dock = DockStyle.Fill;
            isaDivider.Margin = new Padding(0);
            isaDivider.Name = "isaDivider";
            // isaPrincipalLabel
            isaPrincipalLabel.Dock = DockStyle.Fill;
            isaPrincipalLabel.Margin = new Padding(0);
            isaPrincipalLabel.TabStop = false;
            isaPrincipalLabel.TextAlign = ContentAlignment.MiddleLeft;
            isaPrincipalLabel.Text = "투자원금";
            isaPrincipalLabel.Name = "isaPrincipalLabel";
            // isaPrincipal
            isaPrincipal.Dock = DockStyle.Fill;
            isaPrincipal.Margin = new Padding(0);
            isaPrincipal.TabStop = false;
            isaPrincipal.TextAlign = ContentAlignment.MiddleRight;
            isaPrincipal.Text = "-";
            isaPrincipal.Name = "isaPrincipal";
            // isaTotalLabel
            isaTotalLabel.Dock = DockStyle.Fill;
            isaTotalLabel.Margin = new Padding(0);
            isaTotalLabel.TabStop = false;
            isaTotalLabel.TextAlign = ContentAlignment.MiddleLeft;
            isaTotalLabel.Text = "총 평가자산";
            isaTotalLabel.Name = "isaTotalLabel";
            // isaTotal
            isaTotal.Dock = DockStyle.Fill;
            isaTotal.Margin = new Padding(0);
            isaTotal.TabStop = false;
            isaTotal.TextAlign = ContentAlignment.MiddleRight;
            isaTotal.Text = "-";
            isaTotal.Name = "isaTotal";
            // exchange
            exchange.Controls.Add(exchangeGrid);
            exchange.Dock = DockStyle.Fill;
            exchange.Margin = new Padding(0, 2, 0, 4);
            exchange.Padding = new Padding(12, 0, 12, 0);
            exchange.Radius = 8;
            exchange.Name = "exchange";
            // exchangeGrid
            exchangeGrid.Dock = DockStyle.Fill;
            exchangeGrid.BackColor = Color.Transparent;
            exchangeGrid.Margin = new Padding(0);
            exchangeGrid.ColumnCount = 3;
            exchangeGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 78F));
            exchangeGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
            exchangeGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            exchangeGrid.RowCount = 1;
            exchangeGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            exchangeGrid.Controls.Add(convertedLabel, 0, 0);
            exchangeGrid.Controls.Add(rate, 1, 0);
            exchangeGrid.Controls.Add(converted, 2, 0);
            exchangeGrid.Name = "exchangeGrid";
            // rate
            rate.Dock = DockStyle.Fill;
            rate.Margin = new Padding(0);
            rate.TabStop = false;
            rate.TextAlign = ContentAlignment.MiddleLeft;
            rate.Text = "-";
            rate.Name = "rate";
            // convertedLabel
            convertedLabel.Dock = DockStyle.Fill;
            convertedLabel.Margin = new Padding(0);
            convertedLabel.TabStop = false;
            convertedLabel.TextAlign = ContentAlignment.MiddleLeft;
            convertedLabel.Text = "원화 환산";
            convertedLabel.Name = "convertedLabel";
            // converted
            converted.Dock = DockStyle.Fill;
            converted.Margin = new Padding(0);
            converted.TabStop = false;
            converted.TextAlign = ContentAlignment.MiddleRight;
            converted.Text = "-";
            converted.Name = "converted";
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1280, 800);
            Controls.Add(content);
            Controls.Add(pageHeader);
            MinimumSize = new Size(1024, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BalanceViewer";
            exchangeGrid.ResumeLayout(false);
            exchange.ResumeLayout(false);
            isaGrid.ResumeLayout(false);
            isa.ResumeLayout(false);
            pensionGrid.ResumeLayout(false);
            pension.ResumeLayout(false);
            usdGrid.ResumeLayout(false);
            usd.ResumeLayout(false);
            krwGrid.ResumeLayout(false);
            krw.ResumeLayout(false);
            summaryGrid.ResumeLayout(false);
            summary.ResumeLayout(false);
            toolbar.ResumeLayout(false);
            content.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private TableLayoutPanel content;
        private TableLayoutPanel toolbar;
        private AntdUI.Label heading;
        private AntdUI.Label source;
        private AntdUI.Label date;
        private AntdUI.Button refreshButton;
        private AntdUI.Panel summary;
        private TableLayoutPanel summaryGrid;
        private AntdUI.Label totalTitle;
        private Label totalValue;
        private AntdUI.Label totalUnit;
        private AntdUI.Avatar coins;
        private AntdUI.Panel krw;
        private TableLayoutPanel krwGrid;
        private AntdUI.Avatar krwIcon;
        private AntdUI.Label krwTitle;
        private Panel krwDivider;
        private AntdUI.Label krwPrincipalLabel;
        private AntdUI.Label krwPrincipal;
        private AntdUI.Label krwTotalLabel;
        private AntdUI.Label krwTotal;
        private AntdUI.Panel usd;
        private TableLayoutPanel usdGrid;
        private AntdUI.Avatar usdIcon;
        private AntdUI.Label usdTitle;
        private Panel usdDivider;
        private AntdUI.Label usdPrincipalLabel;
        private AntdUI.Label usdPrincipal;
        private AntdUI.Label usdTotalLabel;
        private AntdUI.Label usdTotal;
        private AntdUI.Panel pension;
        private TableLayoutPanel pensionGrid;
        private AntdUI.Avatar pensionIcon;
        private AntdUI.Label pensionTitle;
        private Panel pensionDivider;
        private AntdUI.Label pensionPrincipalLabel;
        private AntdUI.Label pensionPrincipal;
        private AntdUI.Label pensionTotalLabel;
        private AntdUI.Label pensionTotal;
        private AntdUI.Panel isa;
        private TableLayoutPanel isaGrid;
        private AntdUI.Avatar isaIcon;
        private AntdUI.Label isaTitle;
        private Panel isaDivider;
        private AntdUI.Label isaPrincipalLabel;
        private AntdUI.Label isaPrincipal;
        private AntdUI.Label isaTotalLabel;
        private AntdUI.Label isaTotal;
        private AntdUI.Panel exchange;
        private TableLayoutPanel exchangeGrid;
        private AntdUI.Label rate;
        private AntdUI.Label convertedLabel;
        private AntdUI.Label converted;
    }
}
