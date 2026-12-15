using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Feedback.Core;

public record Sample(string Text, string Expected, float Probability);
public record WorkProgress(int Done, int Total);
public record PredictionRecord(string Text, string Normalized, string[] KnownWords,
    string Engine, string Label, float Probability, double InferenceMilliseconds)
{
    [JsonIgnore] public float Confidence => Math.Max(Probability, 1 - Probability);
    [JsonIgnore] public string Summary => $"{Label} · {Confidence:P1}   |   {Engine}   |   p = {Probability:F6}   |   {InferenceMilliseconds:F4} мс";
}

public sealed class AnalysisService(string folder) : IDisposable
{
    private readonly SemaphoreSlim gate = new(1,1);
    private TextFeatures? encoder;
    private OnnxScorer? ort;
    private MlNetScorer? ml;
    private IScorer GetScorer(string engine)
    {
        var path = Path.Combine(folder, "Sentiment.onnx");
        return engine switch
        {
            ModelSchema.Ort => ort ??= new(path),
            ModelSchema.Ml => ml ??= new(path),
            _ => throw new ArgumentException("Выберите средство анализа.")
        };
    }

    public async Task<List<PredictionRecord>> AnalyzeAsync(string[] texts, string engine,
        bool observe, IProgress<WorkProgress> progress, CancellationToken token)
    {
        if (texts.Length == 0) throw new ArgumentException("Набор пуст.");
        await gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            return await Task.Run(async () =>
            {
                token.ThrowIfCancellationRequested();
                encoder ??= new TextFeatures(Path.Combine(folder, "Vocabulary.json"));
                var scorer = GetScorer(engine);
                var rows = new List<PredictionRecord>();
                foreach (var text in texts)
                {
                    token.ThrowIfCancellationRequested();
                    var input = encoder.Prepare(text);
                    var watch = Stopwatch.StartNew();
                    float p = scorer.Predict(input.Features);
                    watch.Stop();
                    token.ThrowIfCancellationRequested();
                    if (!float.IsFinite(p) || p < 0 || p > 1) throw new InvalidDataException("Ошибка вероятности.");
                    rows.Add(new(text, input.Normalized, input.KnownWords, engine,
                        p >= .5f ? "Позитив" : "Негатив", p, watch.Elapsed.TotalMilliseconds));
                    progress.Report(new(rows.Count, texts.Length));
                    if (observe) await Task.Delay(100, token);
                }
                token.ThrowIfCancellationRequested();
                return rows;
            }, token).ConfigureAwait(false);
        }
        finally { gate.Release(); }
    }

    public void Dispose()
    {
        ort?.Dispose();
        ml?.Dispose();
        gate.Dispose();
    }
}
