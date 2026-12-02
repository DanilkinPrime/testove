using System.Windows;
using System.Windows.Controls;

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
        // Runs only once: after the first click the texts stay updated
        if (_isUpgraded) return;
        _isUpgraded = true;

        // Update texts to Pro Plan state
        PlanTitleText.Text = "Account Summary (Pro)";
        ProjectsCountText.Text = "Unlimited";
        StorageText.Text = "68.4 / 500 GB";
        BillingCycleText.Text = "Pro plan active • Renews Jan 1, 2027";

        // Update text colors from the XAML theme resources (SetResourceReference keeps them theme-aware)
        ProjectsCountText.SetResourceReference(TextBlock.ForegroundProperty, "SuccessTextBrush");
        StorageText.SetResourceReference(TextBlock.ForegroundProperty, "SuccessTextBrush");
        BillingCycleText.SetResourceReference(TextBlock.ForegroundProperty, "SuccessTextBrush");

        // Button confirmation state
        UpgradeButton.Content = "Workspace Upgraded ✓";
        UpgradeButton.SetResourceReference(Control.BackgroundProperty, "SuccessBrush");
        UpgradeButton.SetResourceReference(Control.BorderBrushProperty, "SuccessBorderBrush");
        UpgradeButton.IsEnabled = false;
    }
}
