using Leafaya.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using Windows.Storage;

namespace Leafaya.Services
{
    public sealed class ScanHistoryStore
    {
        private const string FileName = "scan-history.json";
        private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
        private readonly string _historyPath;

        public static ScanHistoryStore Instance { get; } = new();

        public ObservableCollection<ScanRecord> Records { get; } = [];
        public ScanRecord? LatestRecord => Records.OrderByDescending(record => record.ScannedAt).FirstOrDefault();

        public event EventHandler? RecordsChanged;

        private ScanHistoryStore()
        {
            _historyPath = Path.Combine(ApplicationData.Current.LocalFolder.Path, FileName);
            Load();
        }

        public void Add(ScanRecord record)
        {
            Records.Insert(0, record);
            Save();
            RecordsChanged?.Invoke(this, EventArgs.Empty);
        }

        public void Delete(string id)
        {
            ScanRecord? record = Records.FirstOrDefault(item => item.Id == id);
            if (record is null)
            {
                return;
            }

            Records.Remove(record);
            Save();
            RecordsChanged?.Invoke(this, EventArgs.Empty);
        }

        public int TotalScans => Records.Count;
        public int HealthyScans => Records.Count(record => record.PredictedLabel == "Healthy");
        public int DetectedIssues => Records.Count(record => record.PredictedLabel != "Healthy");
        public int ActiveAreas => Records.Select(record => Path.GetDirectoryName(record.ImagePath) ?? string.Empty).Distinct().Count(path => path.Length > 0);
        public double HealthyPercentage => TotalScans == 0 ? 0 : HealthyScans * 100.0 / TotalScans;

        private void Load()
        {
            if (!File.Exists(_historyPath))
            {
                return;
            }

            string json = File.ReadAllText(_historyPath);
            ScanRecord[]? records = JsonSerializer.Deserialize<ScanRecord[]>(json, _jsonOptions);
            if (records is null)
            {
                return;
            }

            foreach (ScanRecord record in records.OrderByDescending(record => record.ScannedAt))
            {
                Records.Add(record);
            }
        }

        private void Save()
        {
            string json = JsonSerializer.Serialize(Records, _jsonOptions);
            File.WriteAllText(_historyPath, json);
        }
    }
}
