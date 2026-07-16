using Leafaya.Models;
using Leafaya.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Linq;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Leafaya.Views
{
    public sealed partial class ScanView : UserControl
    {
        private readonly PapayaDiseaseInferenceService _inferenceService = new();
        private StorageFile? _selectedImageFile;

        public ScanView()
        {
            InitializeComponent();
            AnalyzeButton.IsEnabled = false;
        }

        private async void ChooseImageButton_Click(object sender, RoutedEventArgs e)
        {
            FileOpenPicker picker = new();
            picker.FileTypeFilter.Add(".jpg");
            picker.FileTypeFilter.Add(".jpeg");
            picker.FileTypeFilter.Add(".png");

            if (App.MainWindow is not null)
            {
                InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(App.MainWindow));
            }

            StorageFile? file = await picker.PickSingleFileAsync();
            if (file is null)
            {
                return;
            }

            _selectedImageFile = file;
            await ShowPreviewAsync(file);

            AnalyzeButton.IsEnabled = true;
            ResultCard.Visibility = Visibility.Collapsed;
            StatusText.Text = $"Gambar siap dianalisis: {file.Name}";
        }

        private async void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedImageFile is null)
            {
                StatusText.Text = "Pilih gambar daun pepaya terlebih dahulu.";
                return;
            }

            try
            {
                AnalyzeButton.IsEnabled = false;
                AnalyzeButtonText.Text = "Analyzing...";
                StatusText.Text = "Menjalankan inferensi sesuai konfigurasi MobileNetV2 dari notebook...";

                InferenceResult result = await _inferenceService.PredictAsync(_selectedImageFile);
                if (!result.IsAccepted)
                {
                    ResultCard.Visibility = Visibility.Collapsed;
                    StatusText.Text = result.RejectionReason ?? "Gambar tidak dapat dianalisis.";
                    return;
                }

                ScanHistoryStore.Instance.Add(new ScanRecord(
                    Guid.NewGuid().ToString("N"),
                    _selectedImageFile.Path,
                    _selectedImageFile.Name,
                    result.PredictedLabel,
                    result.Confidence,
                    DateTimeOffset.Now,
                    result.Probabilities));

                ShowResult(result);

                StatusText.Text = "Inferensi selesai.";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Inferensi gagal: {ex.Message}";
            }
            finally
            {
                AnalyzeButtonText.Text = "Analyze Scan";
                AnalyzeButton.IsEnabled = true;
            }
        }

        private async System.Threading.Tasks.Task ShowPreviewAsync(StorageFile file)
        {
            using Windows.Storage.Streams.IRandomAccessStream stream = await file.OpenReadAsync();
            BitmapImage bitmap = new();
            await bitmap.SetSourceAsync(stream);

            PreviewImage.Source = bitmap;
            PreviewImage.Visibility = Visibility.Visible;
            UploadPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void ShowResult(InferenceResult result)
        {
            float confidencePercent = result.Confidence * 100f;

            PredictionLabel.Text = result.PredictedLabel;
            PredictionConfidence.Text = $"Keyakinan model: {confidencePercent:0.00}%";
            ConfidenceBar.Value = confidencePercent;

            ProbabilityList.ItemsSource = result.Probabilities
                .Take(5)
                .Select(item => new
                {
                    item.Label,
                    ProbabilityText = $"{item.Probability * 100f:0.00}%"
                })
                .ToArray();

            ResultCard.Visibility = Visibility.Visible;
        }
    }
}
