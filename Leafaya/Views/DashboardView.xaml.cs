using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Leafaya.Models;
using Leafaya.Services;
using System;
using System.Linq;

namespace Leafaya.Views
{
    public sealed partial class DashboardView : UserControl
    {
        public event EventHandler? ScanRequested;

        public DashboardView()
        {
            InitializeComponent();
            Loaded += (_, _) => Refresh();
            ScanHistoryStore.Instance.RecordsChanged += (_, _) => Refresh();
        }

        private void ScanButton_Click(object sender, RoutedEventArgs e)
        {
            ScanRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Refresh()
        {
            ScanHistoryStore store = ScanHistoryStore.Instance;
            TotalScansText.Text = store.TotalScans.ToString("N0");
            HealthyScansText.Text = store.HealthyScans.ToString("N0");
            IssueScansText.Text = store.DetectedIssues.ToString("N0");
            ActiveAreasText.Text = store.ActiveAreas.ToString("N0");
            HealthyPercentText.Text = $"{store.HealthyPercentage:0.#}% dari total";
            SummaryPercentText.Text = $"{store.HealthyPercentage:0.#}%";
            LatestScanText.Text = store.LatestRecord is null
                ? "Belum ada scan"
                : $"Terakhir: {store.LatestRecord.ScannedAt:dd MMM yyyy HH:mm}";
            SummaryText.Text = store.TotalScans == 0
                ? "Belum ada data kebun. Hasil ringkasan akan muncul setelah inferensi pertama."
                : $"{store.HealthyScans} dari {store.TotalScans} scan diklasifikasikan Healthy oleh model.";

            ActivityList.ItemsSource = store.Records.Take(5).Select(ToActivityItem).ToArray();
            EmptyActivityText.Visibility = store.Records.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private object ToActivityItem(ScanRecord record)
        {
            bool isHealthy = record.PredictedLabel == "Healthy";
            return new
            {
                Title = record.PredictedLabel,
                Detail = $"{record.FileName} - {record.Confidence * 100f:0.00}% confidence",
                TimeText = record.ScannedAt.ToString("HH:mm"),
                Status = isHealthy ? "Healthy" : "Detected",
                BadgeIcon = isHealthy ? Symbol.Accept : Symbol.Important,
                BadgeBackground = isHealthy ? ResourceBrush("SecondaryContainerBrush") : ResourceBrush("ErrorContainerBrush"),
                BadgeForeground = isHealthy ? ResourceBrush("PrimaryBrush") : ResourceBrush("ErrorTextBrush")
            };
        }

        private static Brush ResourceBrush(string key)
        {
            return (Brush)Application.Current.Resources[key];
        }
    }
}
