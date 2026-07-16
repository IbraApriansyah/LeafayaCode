using System;
using System.Collections.Generic;

namespace Leafaya.Models
{
    public sealed record ScanRecord(
        string Id,
        string ImagePath,
        string FileName,
        string PredictedLabel,
        float Confidence,
        DateTimeOffset ScannedAt,
        IReadOnlyList<ClassProbability> Probabilities);
}
