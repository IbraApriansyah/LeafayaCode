using System.Collections.Generic;

namespace Leafaya.Models
{
    public sealed record InferenceResult(
        string PredictedLabel,
        float Confidence,
        IReadOnlyList<ClassProbability> Probabilities,
        bool IsAccepted,
        string? RejectionReason);
}
