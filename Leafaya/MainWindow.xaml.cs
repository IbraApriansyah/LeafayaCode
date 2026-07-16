using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
namespace Leafaya
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DashboardPage.ScanRequested += (_, _) => SelectNavigationItem("Scan");
        }

        private void RootNavigation_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem item && item.Tag is string pageName)
            {
                ShowPage(pageName);
            }
        }

        private void SelectNavigationItem(string pageName)
        {
            foreach (object menuItem in RootNavigation.MenuItems)
            {
                if (menuItem is NavigationViewItem item && item.Tag as string == pageName)
                {
                    RootNavigation.SelectedItem = item;
                    ShowPage(pageName);
                    break;
                }
            }
        }

        private void ShowPage(string pageName)
        {
            DashboardPage.Visibility = pageName == "Dashboard" ? Visibility.Visible : Visibility.Collapsed;
            ScanPage.Visibility = pageName == "Scan" ? Visibility.Visible : Visibility.Collapsed;
            ResultPage.Visibility = pageName == "Result" ? Visibility.Visible : Visibility.Collapsed;
            HistoryPage.Visibility = pageName == "History" ? Visibility.Visible : Visibility.Collapsed;
            InfoPage.Visibility = pageName == "Info" ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
