using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.OnnxRuntime;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Feedback.Core;

public static class ModelSchema
{
    public const int FeatureCount = 79;
    public const string InputName = "features", OutputName = "probability";
    public const string Ort = "ONNX Runtime", Ml = "ML.NET";
    public static string Assets => Path.Combine(AppContext.BaseDirectory, "Assets");
}

public record PreparedText(string Normalized, string[] Words, string[] KnownWords, float[] Features);
public sealed class TextFeatures
{
    private readonly string[] vocabulary;
    public TextFeatures(string path)
    {
        vocabulary = JsonSerializer.Deserialize<string[]>(File.ReadAllText(path)) ?? [];
        if (vocabulary.Length != ModelSchema.FeatureCount || vocabulary.Any(string.IsNullOrWhiteSpace)
            || vocabulary.Distinct().Count() != vocabulary.Length)
            throw new InvalidDataException("Словарь должен содержать 79 разных слов.");
    }

    public PreparedText Prepare(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Введите отзыв.");
        var words = Regex.Matches(text.ToLowerInvariant().Replace('ё','е'), "[a-zа-я]+")
            .Select(m => m.Value).ToArray();
        var known = vocabulary.Where(words.Contains).ToArray();
        if (known.Length == 0) throw new ArgumentException("В отзыве нет знакомых модели слов.");
        var features = vocabulary.Select(s => words.Contains(s) ? 1f : 0f).ToArray();
        return new(string.Join(" ", words), words, known, features);
    }
}

public interface IScorer : IDisposable
{
    float Predict(float[] features);
}

public sealed class OnnxScorer : IScorer
{
    private readonly InferenceSession session;
    public OnnxScorer(string path)
    {
        session = new InferenceSession(path);
        if (!session.InputMetadata.TryGetValue("features", out var input) ||
            !input.Dimensions.SequenceEqual(new[]{1,79}) || input.ElementType != typeof(float) ||
            !session.OutputMetadata.TryGetValue("probability", out var output) ||
            !output.Dimensions.SequenceEqual(new[]{1,1}))
        {
            session.Dispose();
            throw new InvalidDataException("Неверная схема ONNX.");
        }
    }

    public float Predict(float[] features)
    {
        if (features.Length != 79) throw new ArgumentException("Нужно 79 признаков.");
        using var value = OrtValue.CreateTensorValueFromMemory(features, new long[]{1,79});
        using var options = new RunOptions();
        using var results = session.Run(options, new[]{"features"}, new[]{value}, new[]{"probability"});
        return results.First().GetTensorDataAsSpan<float>()[0];
    }
    public void Dispose() => session.Dispose();
}

public class ModelInput
{
    [ColumnName("features"), VectorType(79)]
    public float[] Features { get; set; } = new float[79];
}
public class ModelOutput
{
    [ColumnName("probability"), VectorType(1)]
    public float[] Probability { get; set; } = [];
}

public sealed class MlNetScorer : IScorer
{
    private readonly PredictionEngine<ModelInput,ModelOutput> predictor;
    public MlNetScorer(string path)
    {
        var ml = new MLContext();
        var schema = ml.Data.LoadFromEnumerable(Array.Empty<ModelInput>());
        var model = ml.Transforms.ApplyOnnxModel(new[]{"probability"}, new[]{"features"}, path).Fit(schema);
        predictor = ml.Model.CreatePredictionEngine<ModelInput,ModelOutput>(model);
    }
    public float Predict(float[] features)
    {
        if (features.Length != 79) throw new ArgumentException("Нужно 79 признаков.");
        var result = predictor.Predict(new ModelInput { Features = features });
        if (result.Probability.Length != 1) throw new InvalidDataException("Неверный выход ML.NET.");
        return result.Probability[0];
    }
    public void Dispose() => predictor.Dispose();
}
