using Leafaya.Models;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Windows.Graphics.Imaging;
using Windows.Storage;

namespace Leafaya.Services
{
    public sealed class PapayaDiseaseInferenceService : IDisposable
    {
        private const int ImageWidth = 224;
        private const int ImageHeight = 224;
        private const float MinimumAcceptedConfidence = 0.50f;
        private const float MinimumTopTwoMargin = 0.12f;

        private static readonly string[] Classes =
        [
            "Anthracnose",
            "BacterialSpot",
            "Curl",
            "Healthy",
            "Mealybug",
            "Mite disease",
            "Mosaic",
            "Ringspot"
        ];

        private readonly InferenceSession _session;
        private readonly string _inputName;
        private readonly string _outputName;

        public PapayaDiseaseInferenceService()
        {
            string modelPath = Path.Combine(AppContext.BaseDirectory, "Assets", "best_papaya_model_gpu.onnx");
            _session = new InferenceSession(modelPath);
            _inputName = _session.InputMetadata.Keys.First();
            _outputName = _session.OutputMetadata.Keys.First();
        }

        public async Task<InferenceResult> PredictAsync(StorageFile imageFile)
        {
            DenseTensor<float> inputTensor = await LoadImageTensorAsync(imageFile);

            using IDisposableReadOnlyCollection<DisposableNamedOnnxValue> outputs = _session.Run(
                [NamedOnnxValue.CreateFromTensor(_inputName, inputTensor)]);

            float[] rawScores = outputs
                .First(output => output.Name == _outputName)
                .AsEnumerable<float>()
                .ToArray();

            float[] probabilities = LooksLikeProbabilities(rawScores)
                ? rawScores
                : Softmax(rawScores);
            int bestIndex = Array.IndexOf(probabilities, probabilities.Max());

            IReadOnlyList<ClassProbability> rankedProbabilities = Classes
                .Select((label, index) => new ClassProbability(label, probabilities[index]))
                .OrderByDescending(item => item.Probability)
                .ToArray();

            bool isAccepted = IsAcceptedPapayaLeaf(rankedProbabilities);
            string? rejectionReason = isAccepted
                ? null
                : "Gambar tidak dikenali sebagai daun pepaya. Silakan masukkan foto daun pepaya yang jelas.";

            return new InferenceResult(
                Classes[bestIndex],
                probabilities[bestIndex],
                rankedProbabilities,
                isAccepted,
                rejectionReason);
        }

        public void Dispose()
        {
            _session.Dispose();
        }

        private static async Task<DenseTensor<float>> LoadImageTensorAsync(StorageFile imageFile)
        {
            using Windows.Storage.Streams.IRandomAccessStream stream = await imageFile.OpenReadAsync();
            BitmapDecoder decoder = await BitmapDecoder.CreateAsync(stream);

            BitmapTransform transform = new()
            {
                ScaledWidth = ImageWidth,
                ScaledHeight = ImageHeight,
                InterpolationMode = BitmapInterpolationMode.Fant
            };

            PixelDataProvider pixels = await decoder.GetPixelDataAsync(
                BitmapPixelFormat.Rgba8,
                BitmapAlphaMode.Ignore,
                transform,
                ExifOrientationMode.IgnoreExifOrientation,
                ColorManagementMode.DoNotColorManage);

            byte[] pixelBytes = pixels.DetachPixelData();
            DenseTensor<float> tensor = new([1, ImageHeight, ImageWidth, 3]);

            for (int y = 0; y < ImageHeight; y++)
            {
                for (int x = 0; x < ImageWidth; x++)
                {
                    int sourceIndex = (y * ImageWidth + x) * 4;

                    tensor[0, y, x, 0] = pixelBytes[sourceIndex];
                    tensor[0, y, x, 1] = pixelBytes[sourceIndex + 1];
                    tensor[0, y, x, 2] = pixelBytes[sourceIndex + 2];
                }
            }

            return tensor;
        }

        private static float[] Softmax(float[] scores)
        {
            float maxScore = scores.Max();
            float[] exponentials = scores.Select(score => MathF.Exp(score - maxScore)).ToArray();
            float sum = exponentials.Sum();
            return exponentials.Select(value => value / sum).ToArray();
        }

        private static bool LooksLikeProbabilities(float[] scores)
        {
            float sum = scores.Sum();
            return scores.All(score => score >= 0f && score <= 1f)
                && MathF.Abs(sum - 1f) < 0.01f;
        }

        private static bool IsAcceptedPapayaLeaf(IReadOnlyList<ClassProbability> rankedProbabilities)
        {
            if (rankedProbabilities.Count < 2)
            {
                return false;
            }

            float topConfidence = rankedProbabilities[0].Probability;
            float secondConfidence = rankedProbabilities[1].Probability;
            float margin = topConfidence - secondConfidence;

            return topConfidence >= MinimumAcceptedConfidence
                && margin >= MinimumTopTwoMargin;
        }
    }
}
