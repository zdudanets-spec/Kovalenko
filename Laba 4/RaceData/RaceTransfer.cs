using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace RaceData;

public record WorkProgress(string Stage, int Done, int Total)
{
    public int Percent => Total <= 0 ? 0 : (int)Math.Clamp(100L * Done / Total, 0, 100);
}

public class RaceTransfer
{
    public Task<List<RaceResult>> LoadAsync(string sourcePath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
        => Task.Run(() => ReadAsync(sourcePath, slowMode, progress, token), token);

    private static async Task<List<RaceResult>> ReadAsync(string path, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!File.Exists(path)) throw new FileNotFoundException("Файл базы не найден.", path);
        var settings = new SqliteConnectionStringBuilder
        {
            DataSource = path, Mode = SqliteOpenMode.ReadOnly, Pooling = false
        };
        using var db = new SqliteConnection(settings.ToString());
        db.Open();
        // Оба запроса видят одну версию журнала.
        using var transaction = db.BeginTransaction(deferred: true);
        using var count = db.CreateCommand();
        count.Transaction = transaction;
        count.CommandText = "SELECT COUNT(*) FROM RaceResults";
        int total = Convert.ToInt32(count.ExecuteScalar());
        using var query = db.CreateCommand();
        query.Transaction = transaction;
        query.CommandText = "SELECT Id, Driver, Car, Track, LapSeconds FROM RaceResults ORDER BY Id";
        using var reader = query.ExecuteReader();
        var rows = new List<RaceResult>();
        while (reader.Read())
        {
            token.ThrowIfCancellationRequested();
            if (slowMode) await Task.Delay(50, token);
            var row = new RaceResult
            {
                Id = reader.GetInt64(0), Driver = reader.GetString(1),
                Car = reader.GetString(2), Track = reader.GetString(3),
                LapSeconds = reader.GetInt32(4)
            };
            if (row.Id <= 0 || (rows.Count > 0 && rows[^1].Id == row.Id))
                throw new InvalidDataException("Недопустимый или повторный Id.");
            RaceRules.Validate(row);
            rows.Add(row);
            progress.Report(new WorkProgress("Чтение", rows.Count, total));
        }
        token.ThrowIfCancellationRequested();
        return rows;
    }

    public async Task<int> ExportAsync(string sourcePath, string targetPath, bool slowMode,
        IProgress<WorkProgress> progress, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        string source = Path.GetFullPath(sourcePath);
        string target = Path.GetFullPath(targetPath);
        if (string.Equals(source, target, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Нельзя заменить исходную базу копией.");
        if (Directory.Exists(target)) throw new IOException("Укажите имя файла, а не каталог.");
        var rows = await LoadAsync(source, slowMode, progress, token).ConfigureAwait(false);
        string temporary = Path.Combine(Path.GetDirectoryName(target)!, Path.GetRandomFileName());
        bool created = false;
        try
        {
            progress.Report(new WorkProgress("Запись копии", 0, 0));
            await using (var stream = new FileStream(temporary, FileMode.CreateNew,
                FileAccess.Write, FileShare.None, 4096, FileOptions.Asynchronous))
            {
                created = true;
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
                };
                await JsonSerializer.SerializeAsync(stream, rows, options, token);
                await stream.FlushAsync(token);
            }
            token.ThrowIfCancellationRequested();
            File.Move(temporary, target, overwrite: true);
            created = false;
            // После замены отмена уже не может вернуть старую копию.
            return rows.Count;
        }
        finally
        {
            if (created)
            {
                try { File.Delete(temporary); }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
