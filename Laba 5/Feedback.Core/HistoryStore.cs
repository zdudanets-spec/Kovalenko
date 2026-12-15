using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace Feedback.Core;

public sealed class HistoryStore(string path)
{
    static void Validate(List<PredictionRecord>? rows)
    {
        if (rows == null || rows.Any(r => r == null || string.IsNullOrWhiteSpace(r.Text)
            || string.IsNullOrWhiteSpace(r.Normalized) || r.KnownWords is not {Length: > 0}
            || r.KnownWords.Any(string.IsNullOrWhiteSpace)
            || r.Engine is not (ModelSchema.Ort or ModelSchema.Ml)
            || !float.IsFinite(r.Probability) || r.Probability is < 0 or > 1
            || r.Label != (r.Probability >= .5 ? "Позитив" : "Негатив")
            || !double.IsFinite(r.InferenceMilliseconds) || r.InferenceMilliseconds < 0))
            throw new InvalidDataException("Содержимое истории некорректно.");
    }

    public async Task<List<PredictionRecord>> LoadAsync(CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        try
        {
            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.Read, 4096, FileOptions.Asynchronous);
            var rows = await JsonSerializer.DeserializeAsync<List<PredictionRecord>>(stream, cancellationToken: token);
            Validate(rows);
            return rows!;
        }
        catch (FileNotFoundException) { return []; }
        catch (DirectoryNotFoundException) { return []; }
    }

    public async Task SaveAsync(IEnumerable<PredictionRecord> history, CancellationToken token = default)
    {
        var rows = history.ToList();
        Validate(rows);
        token.ThrowIfCancellationRequested();
        string dir = Path.GetDirectoryName(Path.GetFullPath(path))!;
        Directory.CreateDirectory(dir);
        string tmp = Path.Combine(dir, Path.GetRandomFileName());
        bool created = false;
        try
        {
            await using (var stream = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 4096, FileOptions.Asynchronous))
            {
                created = true;
                var options = new JsonSerializerOptions { WriteIndented = true,
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic) };
                await JsonSerializer.SerializeAsync(stream, rows, options, token);
                await stream.FlushAsync(token);
            }
            token.ThrowIfCancellationRequested();
            File.Move(tmp, path, true);
            created = false;
        }
        finally
        {
            if (created)
            {
                try { File.Delete(tmp); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
