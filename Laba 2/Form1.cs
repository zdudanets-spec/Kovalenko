using System.Globalization;
using System.IO;

namespace лаба1;

public partial class Form1 : Form
{
    // Полный журнал из базы. Здесь НИКОГДА не хранится результат поиска.
    private List<RaceResult> allResults = new();

    private readonly RaceRepository repository;
    private readonly string dbPath;

    public Form1()
    {
        InitializeComponent();

        // 1. Путь к базе (прямо рядом с программой)
        dbPath = "racelog.db";
        lblStorage.Text = "База: " + Path.GetFullPath(dbPath);
        repository = new RaceRepository(dbPath);

        // 2. Списки выбора
        cmbCar.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCar.Items.Clear();
        cmbCar.Items.AddRange(RaceRules.Cars);

        cmbTrack.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrack.Items.Clear();
        cmbTrack.Items.AddRange(RaceRules.Tracks);

        cmbTrackFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrackFilter.Items.Clear();
        cmbTrackFilter.Items.Add(RaceQuery.AllTracks);
        cmbTrackFilter.Items.AddRange(RaceRules.Tracks);
        cmbTrackFilter.SelectedIndex = 0;

        // 3. Таблица и привязка (столбцы заданы вручную)
        gridResults.AutoGenerateColumns = false;
        gridResults.DataSource = source;

        // 4. Подключение событий
        btnFilter.Click += btnFilter_Click;
        btnResetFilter.Click += btnResetFilter_Click;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnClear.Click += btnClear_Click;
        btnReload.Click += btnReload_Click;
        btnSaveJson.Click += btnSaveJson_Click;
        btnSaveXml.Click += btnSaveXml_Click;
        btnLoadJson.Click += btnLoadJson_Click;
        btnLoadXml.Click += btnLoadXml_Click;
        gridResults.SelectionChanged += gridResults_SelectionChanged;

        // После показа формы снимаем автоматическое выделение первой строки
        Shown += (s, e) => gridResults.ClearSelection();

        // 5. Подготовка базы и первое чтение
        try
        {
            repository.Initialize();
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось открыть журнал: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Reload()
    {
        allResults = repository.GetAll();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string track = cmbTrackFilter.SelectedItem as string ?? RaceQuery.AllTracks;
        source.DataSource = RaceQuery.Apply(allResults, txtSearch.Text, track);
        gridResults.ClearSelection();
        lblStatus.Text = $"Показано: {source.Count}. Всего: {allResults.Count}";
    }

    private void ShowError(Exception ex)
    {
        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private RaceResult ReadInput(long id)
    {
        if (!int.TryParse(txtSeconds.Text.Trim(), NumberStyles.Integer,
                          CultureInfo.InvariantCulture, out int seconds))
            throw new ArgumentException("Время должно быть целым числом секунд.");

        RaceResult row = new RaceResult
        {
            Id = id,
            Driver = txtDriver.Text.Trim(),
            Car = cmbCar.SelectedItem as string ?? "",
            Track = cmbTrack.SelectedItem as string ?? "",
            LapSeconds = seconds
        };
        RaceRules.Validate(row);
        return row;
    }

    private RaceResult? GetSelected()
    {
        if (gridResults.SelectedRows.Count != 1) return null;
        return gridResults.SelectedRows[0].DataBoundItem as RaceResult;
    }

    private void ClearInput()
    {
        txtDriver.Clear();
        txtSeconds.Clear();
        cmbCar.SelectedIndex = -1;
        cmbTrack.SelectedIndex = -1;
        gridResults.ClearSelection();
    }

    private void btnFilter_Click(object? sender, EventArgs e) => ApplyFilter();

    private void btnResetFilter_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbTrackFilter.SelectedIndex = 0;
        ApplyFilter();
    }

    private void btnReload_Click(object? sender, EventArgs e)
    {
        try { Reload(); }
        catch (Exception ex) { ShowError(ex); }
    }

    private void gridResults_SelectionChanged(object? sender, EventArgs e)
    {
        if (gridResults.SelectedRows.Count != 1) return;
        if (gridResults.SelectedRows[0].DataBoundItem is not RaceResult row) return;

        txtDriver.Text = row.Driver;
        cmbCar.SelectedItem = row.Car;
        cmbTrack.SelectedItem = row.Track;
        txtSeconds.Text = row.LapSeconds.ToString();
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            RaceResult row = ReadInput(0);
            long newId = repository.Add(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Добавлено, Id {newId}. " + lblStatus.Text;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        RaceResult? selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Сначала выберите строку в таблице.", "Нет выбора",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        try
        {
            RaceResult row = ReadInput(selected.Id);
            repository.Update(row);
            Reload();
            ClearInput();
            lblStatus.Text = $"Изменено, Id {row.Id}. " + lblStatus.Text;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        RaceResult? selected = GetSelected();
        if (selected == null)
        {
            MessageBox.Show("Сначала выберите строку в таблице.", "Нет выбора",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        DialogResult answer = MessageBox.Show(
            $"Удалить запись Id {selected.Id} (пилот {selected.Driver})?",
            "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            repository.Delete(selected.Id);
            Reload();
            ClearInput();
            lblStatus.Text = $"Удалено, Id {selected.Id}. " + lblStatus.Text;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearInput();

    private void btnSaveJson_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog dialog = new SaveFileDialog
        {
            Title = "Сохранить копию журнала в JSON",
            Filter = "JSON (*.json)|*.json",
            DefaultExt = "json",
            FileName = "Заезды.json"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        SaveCopy(dialog.FileName, RaceTransfer.SaveJson);
    }

    private void btnSaveXml_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog dialog = new SaveFileDialog
        {
            Title = "Сохранить копию журнала в XML",
            Filter = "XML (*.xml)|*.xml",
            DefaultExt = "xml",
            FileName = "Заезды.xml"
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;
        SaveCopy(dialog.FileName, RaceTransfer.SaveXml);
    }

    private void SaveCopy(string path, Action<string, List<RaceResult>> saver)
    {
        try
        {
            if (string.Equals(Path.GetFullPath(path), Path.GetFullPath(dbPath),
                              StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Нельзя сохранять копию поверх рабочей базы. Выберите другой файл.",
                    "Отказ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            saver(path, repository.GetAll());
            lblStatus.Text = "Копия сохранена: " + path;
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void btnLoadJson_Click(object? sender, EventArgs e) =>
        LoadCopy("JSON (*.json)|*.json", RaceTransfer.LoadJson);

    private void btnLoadXml_Click(object? sender, EventArgs e) =>
        LoadCopy("XML (*.xml)|*.xml", RaceTransfer.LoadXml);

    private void LoadCopy(string filter, Func<string, List<RaceResult>> loader)
    {
        using OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Выберите копию журнала",
            Filter = filter
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            List<RaceResult> rows = loader(dialog.FileName);
            RaceRules.ValidateImport(rows);

            DialogResult answer = MessageBox.Show(
                "Весь текущий журнал будет заменён.\n" +
                $"Сейчас записей: {allResults.Count}\n" +
                $"В копии записей: {rows.Count}\n\nПродолжить?",
                "Восстановление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            repository.ReplaceAll(rows);

            txtSearch.Clear();
            cmbTrackFilter.SelectedIndex = 0;
            Reload();
            gridResults.ClearSelection();
            lblStatus.Text = $"Восстановлено записей: {rows.Count}. " + lblStatus.Text;
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }
}