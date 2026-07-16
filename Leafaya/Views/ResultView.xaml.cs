using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using Leafaya.Models;
using Leafaya.Services;
using System;
using System.Collections.Generic;
using System.IO;

namespace Leafaya.Views
{
    public sealed partial class ResultView : UserControl
    {
        private static readonly Dictionary<string, (string Subtitle, string Symptoms, string Transmission)> DiseaseInfo = new()
        {
            ["Anthracnose"] = ("Anthracnose", "Bercak nekrotik gelap dapat muncul pada daun, sering melebar saat kelembapan tinggi.", "Umumnya menyebar melalui percikan air, alat tanam, dan sisa tanaman yang terinfeksi."),
            ["BacterialSpot"] = ("Bacterial Spot", "Daun menunjukkan bercak kecil gelap atau basah yang dapat menguning di sekitarnya.", "Dapat menyebar lewat air, kontak daun, dan material tanaman yang terkontaminasi."),
            ["Curl"] = ("Leaf Curl", "Daun tampak menggulung, mengeriting, atau mengalami deformasi pada permukaan daun.", "Sering berkaitan dengan vektor serangga dan tekanan lingkungan."),
            ["Healthy"] = ("Tanaman Sehat", "Model tidak menemukan pola visual penyakit dominan pada gambar ini.", "Tidak ada indikasi transmisi penyakit dari hasil inferensi ini."),
            ["Mealybug"] = ("Mealybug", "Infestasi dapat terlihat sebagai area putih seperti kapas dan melemahkan jaringan daun.", "Menyebar melalui perpindahan serangga, bibit, atau kontak tanaman."),
            ["Mite disease"] = ("Mite Disease", "Daun dapat memperlihatkan bercak halus, perubahan warna, atau kerusakan jaringan akibat tungau.", "Menyebar melalui pergerakan tungau dan kontak antar tanaman."),
            ["Mosaic"] = ("Mosaic", "Tampak pola mosaik hijau-kuning, belang, atau perubahan warna tidak merata pada daun.", "Sering ditularkan oleh vektor serangga atau material tanaman terinfeksi."),
            ["Ringspot"] = ("Papaya Ringspot Virus (PRSV)", "Ditandai mottling, distorsi daun, dan pola cincin atau belang pada jaringan tanaman.", "Umumnya ditularkan oleh kutu daun secara non-persistent. Tidak terbawa benih.")
        };

        public ResultView()
        {
            InitializeComponent();
            Loaded += (_, _) => Refresh();
            ScanHistoryStore.Instance.RecordsChanged += (_, _) => Refresh();
        }

        private void Refresh()
        {
            ScanRecord? record = ScanHistoryStore.Instance.LatestRecord;
            if (record is null)
            {
                return;
            }

            float confidencePercent = record.Confidence * 100f;
            DiseaseNameText.Text = record.PredictedLabel;
            DiseaseStatusText.Text = record.PredictedLabel == "Healthy" ? "Healthy" : "Detected";
            ConfidenceText.Text = $"{confidencePercent:0.##}%";
            ConfidenceProgress.Value = confidencePercent;
            ResultImageInfo.Text = record.FileName;
            ResultScanTime.Text = record.ScannedAt.ToString("dd MMM yyyy HH:mm");

            if (DiseaseInfo.TryGetValue(record.PredictedLabel, out (string Subtitle, string Symptoms, string Transmission) info))
            {
                DiseaseSubtitleText.Text = info.Subtitle;
                SymptomsText.Text = info.Symptoms;
                TransmissionText.Text = info.Transmission;
            }

            if (File.Exists(record.ImagePath))
            {
                ResultImage.Source = new BitmapImage(new Uri(record.ImagePath));
                ResultImage.Visibility = Visibility.Visible;
                ResultPlaceholderCircle.Visibility = Visibility.Collapsed;
                ResultPlaceholderLeaf.Visibility = Visibility.Collapsed;
            }
        }
    }
}
