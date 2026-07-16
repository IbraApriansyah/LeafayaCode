using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Leafaya.Models;
using Leafaya.Services;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Windows.Storage;

namespace Leafaya.Views
{
    public sealed partial class HistoryView : UserControl
    {
        public HistoryView()
        {
            InitializeComponent();
            Loaded += (_, _) => Refresh();
            ScanHistoryStore.Instance.RecordsChanged += (_, _) => Refresh();
        }

        private void Refresh()
        {
            HistoryList.ItemsSource = ScanHistoryStore.Instance.Records.Select(ToHistoryItem).ToArray();
            EmptyHistoryText.Visibility = ScanHistoryStore.Instance.Records.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private object ToHistoryItem(ScanRecord record)
        {
            bool isHealthy = record.PredictedLabel == "Healthy";
            return new
            {
                record.Id,
                record.FileName,
                record.PredictedLabel,
                ImageSource = File.Exists(record.ImagePath) ? new BitmapImage(new Uri(record.ImagePath)) : null,
                StatusBackground = isHealthy ? ResourceBrush("SecondaryContainerBrush") : ResourceBrush("ErrorContainerBrush"),
                StatusForeground = isHealthy ? ResourceBrush("PrimaryBrush") : ResourceBrush("ErrorTextBrush"),
                Detail = $"Model MobileNetV2 - {record.PredictedLabel}",
                ConfidenceText = $"{record.Confidence * 100f:0.00}% Confidence",
                ScannedAtText = record.ScannedAt.ToString("dd MMM yyyy - HH:mm")
            };
        }

        private static Brush ResourceBrush(string key)
        {
            return (Brush)Application.Current.Resources[key];
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { CommandParameter: string id })
            {
                ScanHistoryStore.Instance.Delete(id);
            }
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            string json = JsonSerializer.Serialize(ScanHistoryStore.Instance.Records, new JsonSerializerOptions { WriteIndented = true });
            StorageFile file = await ApplicationData.Current.LocalFolder.CreateFileAsync("scan-history-export.json", CreationCollisionOption.ReplaceExisting);
            await FileIO.WriteTextAsync(file, json);
        }
    }
}
