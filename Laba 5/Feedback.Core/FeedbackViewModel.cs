using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Input;

namespace Feedback.Core;

public sealed class ActionCommand(Action execute, Func<bool> enabled) : ICommand
{
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => enabled();
    public void Execute(object? parameter) { if (enabled()) execute(); }
    public void Update() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public sealed class FeedbackViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly AnalysisService service;
    private readonly HistoryStore store;
    private readonly string samplesPath;
    private CancellationTokenSource? active;
    private bool closing;
    private int pings;
    public event PropertyChangedEventHandler? PropertyChanged;
    public ObservableCollection<PredictionRecord> History { get; } = new();
    public string[] Engines { get; } = [ModelSchema.Ort, ModelSchema.Ml];
    public string InputText { get; set; } = "Управление удобное и понятное";
    public string Engine { get; set; } = ModelSchema.Ort;
    public bool ObservationMode { get; set; }
    public string Status { get; private set; } = "Готово";
    public string Result { get; private set; } = "Введите отзыв и запустите анализ";
    public string DebugText { get; private set; } = "Модель получает 79 бинарных признаков.";
    public bool IsBusy => active != null;
    public bool Available => !IsBusy && !closing;
    public bool IsDirty { get; private set; }
    public int Progress { get; private set; }
    public double ProgressFraction => Progress / 100d;
    public string CountText => $"История · {History.Count}";
    public string SaveState => IsDirty ? "Есть несохранённые записи" : "Нет несохранённых записей";
    public string PingText => $"Проверить отклик · {pings}";
    public double Median { get; private set; }
    public double TotalMs { get; private set; }
    public int Correct { get; private set; }

    public ActionCommand AnalyzeCommand { get; }
    public ActionCommand BatchCommand { get; }
    public ActionCommand CancelCommand { get; }
    public ActionCommand SaveCommand { get; }
    public ActionCommand LoadCommand { get; }
    public ActionCommand PingCommand { get; }

    public FeedbackViewModel(string platform, string? historyPath = null, string? assets = null)
    {
        assets ??= ModelSchema.Assets;
        service = new(assets);
        samplesPath = Path.Combine(assets, "Checks.json");
        store = new(historyPath ?? Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "RaceFeedback", platform, "history.json"));
        AnalyzeCommand = new(async () => await AnalyzeAsync([InputText]), () => Available);
        BatchCommand = new(async () => await AnalyzeAsync(), () => Available);
        CancelCommand = new(Cancel, () => active is { IsCancellationRequested: false });
        SaveCommand = new(async () => await HistoryAsync(true), () => Available && IsDirty);
        LoadCommand = new(async () => await HistoryAsync(false), () => Available && !IsDirty);
        PingCommand = new(() => { pings++; Refresh(); }, () => !closing);
    }

    private void Refresh()
    {
        if (closing) return;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(null));
        foreach (var command in new[]{AnalyzeCommand,BatchCommand,CancelCommand,SaveCommand,LoadCommand,PingCommand})
            command.Update();
    }

    private CancellationTokenSource Begin(string message)
    {
        active = new();
        Progress = 0;
        Status = message;
        Refresh();
        return active;
    }

    private void Finish(CancellationTokenSource run)
    {
        active = null;
        run.Dispose();
        if (closing) service.Dispose();
        else Refresh();
    }

    public void Cancel()
    {
        if (active == null) return;
        Status = "Ожидаем отмены…";
        active.Cancel();
        Refresh();
    }

    public async Task AnalyzeAsync(string[]? texts = null)
    {
        if (!Available) return;
        var timer = Stopwatch.StartNew();
        var engine = Engine;
        bool observe = ObservationMode;
        var run = Begin("Подготовка модели…");
        var progress = new Progress<WorkProgress>(p =>
        {
            if (active != run || run.IsCancellationRequested || closing) return;
            Progress = p.Done * 100 / p.Total;
            Status = $"Обработано {p.Done} из {p.Total} · {Progress}%";
            Refresh();
        });
        try
        {
            Sample[]? samples = null;
            if (texts == null)
            {
                var json = await File.ReadAllTextAsync(samplesPath, run.Token);
                samples = JsonSerializer.Deserialize<Sample[]>(json) ?? [];
                texts = samples.Select(x => x.Text).ToArray();
            }
            var rows = await service.AnalyzeAsync(texts, engine, observe, progress, run.Token);
            run.Token.ThrowIfCancellationRequested();
            if (closing) return;
            var last = rows[^1];
            var times = rows.Select(r => r.InferenceMilliseconds).OrderBy(x => x).ToArray();
            Median = (times[(times.Length-1)/2] + times[times.Length/2]) / 2;
            Correct = samples == null ? 0 : rows.Zip(samples).Count(x => x.First.Label == x.Second.Expected);
            foreach (var row in rows) History.Add(row);
            IsDirty = true;
            Progress = 100;
            Result = samples == null ? last.Summary :
                $"Верно {Correct} из {rows.Count}   ·   Медиана Predict {Median:F4} мс";
            DebugText = $"Текст: {last.Normalized}    •    Вход 1 × 79\nЗнакомые слова: {string.Join(", ",last.KnownWords)}";
            Refresh();
            TotalMs = timer.Elapsed.TotalMilliseconds;
            Status = $"Готово · {rows.Count} отз. · команда {TotalMs:F2} мс";
        }
        catch (OperationCanceledException) { Status = "Анализ отменён. История не изменилась."; Progress = 0; }
        catch (Exception ex) { Status = "Ошибка анализа. " + ex.Message; Progress = 0; }
        finally { Finish(run); }
    }

    public async Task HistoryAsync(bool save)
    {
        if (!Available || (!save && IsDirty)) return;
        var run = Begin(save ? "Сохранение…" : "Чтение истории…");
        try
        {
            if (save) await store.SaveAsync(History, run.Token);
            else
            {
                var rows = await store.LoadAsync(run.Token);
                run.Token.ThrowIfCancellationRequested();
                if (closing) return;
                History.Clear();
                foreach (var row in rows) History.Add(row);
            }
            IsDirty = false;
            Status = save ? "История сохранена" : $"Загружено записей: {History.Count}";
        }
        catch (OperationCanceledException) { Status = "Операция отменена."; }
        catch (Exception ex) { Status = "Ошибка истории. " + ex.Message; }
        finally { Finish(run); }
    }

    public void Dispose()
    {
        if (closing) return;
        closing = true;
        if (active != null) active.Cancel();
        else service.Dispose();
    }
}
