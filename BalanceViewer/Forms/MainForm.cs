using BalanceViewer.UI;

namespace BalanceViewer.Forms;

public partial class MainForm : AntdUI.Window
{
    public MainForm()
    {
        InitializeComponent();

        Font = AppFonts.Default;
        BackColor = AppColors.Background;
    }
}
