using System.Windows;
using System.Windows.Media;

namespace MyWpfApp;

public partial class MainWindow : Window
{
    private bool _isUpgraded = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void UpgradeButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_isUpgraded)
        {
            // Update UI to Pro Plan state
            PlanTitleText.Text = "Account Summary (Pro)";
            ProjectsCountText.Text = "Unlimited";
            StorageText.Text = "68.4 / 500 GB";
            BillingCycleText.Text = "Pro plan active • Renews Jan 1, 2027";

            // Change button appearance to show confirmation
            UpgradeButton.Content = "Workspace Upgraded ✓";
            UpgradeButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#10B981"));
            UpgradeButton.IsEnabled = false;

            _isUpgraded = true;
        }
    }
}
