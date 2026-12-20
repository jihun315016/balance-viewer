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
            pageHeader.TabIndex = 0;
            pageHeader.Text = "BalanceViewer";
            pageHeader.UseTitleFont = true;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1280, 800);
            Controls.Add(pageHeader);
            MinimumSize = new Size(1024, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BalanceViewer";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
    }
}
