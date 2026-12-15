using RaceData;
using System.Diagnostics;

namespace RaceLog;

public partial class MainForm : Form
{
    private readonly RaceTransfer transfer = new();
    private CancellationTokenSource? active;
    private List<RaceResult> allRows = new();
    private int clicks;
    private bool closeRequested;
    private readonly string dataFolder = Path.Combine(AppContext.BaseDirectory, "Данные");

    public MainForm()
    {
        InitializeComponent();
        gridResults.AutoGenerateColumns = false;
        AddColumn("Id", "ID", 9);
        AddColumn("Driver", "Пилот", 20);
        AddColumn("Car", "Автомобиль", 22);
        AddColumn("Track", "Трасса", 31);
        AddColumn("LapSeconds", "Время, с", 18);
        gridResults.DataSource = source;
        gridResults.EnableHeadersVisualStyles = false;
        gridResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(29, 52, 75);
        gridResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        gridResults.DefaultCellStyle.Padding = new Padding(5, 0, 0, 0);
        gridResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 245, 246);
        gridResults.DefaultCellStyle.SelectionBackColor = Color.Teal;
        gridResults.GridColor = Color.FromArgb(218, 228, 235);
        cmbTrack.Items.Add("Все трассы");
        cmbTrack.Items.AddRange(RaceRules.Tracks);
        cmbTrack.SelectedIndex = 0;
        txtSource.Text = Path.Combine(dataFolder, "Заезды.db");
        btnCancel.Enabled = false;
    }

    private void AddColumn(string property, string title, int width) =>
        gridResults.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = title, FillWeight = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

    private void ChooseClicked(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            InitialDirectory = dataFolder, Title = "Выберите журнал заездов",
            Filter = "Базы SQLite|*.db;*.sqlite;*.sqlite3|Все файлы|*.*"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK) txtSource.Text = dialog.FileName;
    }

    private void ShowClicked(object? sender, EventArgs e) => ApplyFilter();
    private void PingClicked(object? sender, EventArgs e) => lblPing.Text = $"Нажатий: {++clicks}";

    private void ApplyFilter()
    {
        var visible = allRows.Where(r => cmbTrack.SelectedIndex == 0 || r.Track == cmbTrack.Text).ToList();
        source.DataSource = visible;
        gridResults.ClearSelection();
        lblCount.Text = $"Показано: {visible.Count}     Всего: {allRows.Count}";
    }

    private void SetBusy(bool busy)
    {
        btnLoad.Enabled = btnExport.Enabled = btnChoose.Enabled = !busy;
        txtSource.Enabled = chkSlow.Enabled = !busy;
        btnCancel.Enabled = busy;
    }

    private CancellationTokenSource BeginOperation()
    {
        active = new CancellationTokenSource();
        closeRequested = false;
        SetBusy(true);
        bar.Value = 0;
        lblStatus.Text = "Открываем журнал…";
        lblTime.Text = "Выполняется…";
        return active;
    }

    private Progress<WorkProgress> CreateProgress(CancellationTokenSource run) =>
        new(p =>
        {
            // Отложенное сообщение предыдущей операции больше не актуально.
            if (active != run || run.IsCancellationRequested) return;
            bar.Style = p.Total == 0 ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
            if (p.Total > 0) bar.Value = p.Percent;
            lblStatus.Text = p.Total == 0 ? p.Stage :
                $"{p.Stage}: {p.Done} из {p.Total}   •   {p.Percent}%";
        });

    private void Finish(Stopwatch timer, bool slow, bool success)
    {
        var run = active;
        active = null;
        run?.Dispose();
        timer.Stop();
        bar.Style = ProgressBarStyle.Continuous;
        bar.Value = success ? 100 : 0;
        lblTime.Text = $"Время: {timer.Elapsed.TotalMilliseconds:N0} мс   •   Задержка: {(slow ? "50 мс" : "нет")}";
        if (closeRequested) lblStatus.Text += " Закройте окно ещё раз.";
        SetBusy(false);
    }

    private async void LoadClicked(object? sender, EventArgs e)
    {
        if (active != null) return;
        string path = txtSource.Text.Trim();
        bool slow = chkSlow.Checked, success = false;
        var run = BeginOperation();
        var progress = CreateProgress(run);
        var timer = Stopwatch.StartNew();
        try
        {
            var loaded = await transfer.LoadAsync(path, slow, progress, run.Token);
            run.Token.ThrowIfCancellationRequested();
            allRows = loaded;
            ApplyFilter();
            lblStatus.Text = $"Загружено записей: {loaded.Count}";
            success = true;
        }
        catch (OperationCanceledException) { lblStatus.Text = "Загрузка отменена."; }
        catch (Exception ex) { lblStatus.Text = "Ошибка загрузки. " + ex.Message; }
        finally { Finish(timer, slow, success); }
    }

    private async void ExportClicked(object? sender, EventArgs e)
    {
        if (active != null) return;
        using var dialog = new SaveFileDialog
        {
            FileName = "Заезды.json", Filter = "Копия JSON|*.json|Все файлы|*.*",
            DefaultExt = "json", Title = "Сохранить весь журнал"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        await ExportToAsync(dialog.FileName);
    }

    private async Task ExportToAsync(string target)
    {
        if (active != null) return;
        string path = txtSource.Text.Trim();
        bool slow = chkSlow.Checked, success = false;
        var run = BeginOperation();
        var progress = CreateProgress(run);
        var timer = Stopwatch.StartNew();
        try
        {
            int count = await transfer.ExportAsync(path, target, slow, progress, run.Token);
            lblStatus.Text = $"Экспорт завершён. Записей в копии: {count}";
            success = true;
        }
        catch (OperationCanceledException) { lblStatus.Text = "Экспорт отменён."; }
        catch (Exception ex) { lblStatus.Text = "Ошибка экспорта. " + ex.Message; }
        finally { Finish(timer, slow, success); }
    }

    private void CancelClicked(object? sender, EventArgs e)
    {
        active?.Cancel();
        btnCancel.Enabled = false;
        lblStatus.Text = "Ожидаем завершения отмены…";
    }

    private void ClosingRequested(object? sender, FormClosingEventArgs e)
    {
        if (active == null) return;
        e.Cancel = true;
        closeRequested = true;
        CancelClicked(sender, e);
        lblStatus.Text = "Дождитесь отмены и закройте окно ещё раз.";
    }
}
