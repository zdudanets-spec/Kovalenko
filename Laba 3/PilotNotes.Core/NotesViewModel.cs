using System.ComponentModel;
using System.Collections.ObjectModel;
using System.IO;

namespace PilotNotes.Core;

public class NotesViewModel : INotifyPropertyChanged
{
    private readonly INoteStore store;
    private List<Note> allNotes = new();

    private string draft = "";
    private string query = "";
    private Note? selectedNote;
    private string status = "";
    private bool isDirty = false;

    public ObservableCollection<Note> VisibleNotes { get; } = new();

    public string Draft
    {
        get => draft;
        set { draft = value ?? ""; OnPropertyChanged(nameof(Draft)); AddCommand.Refresh(); }
    }

    public string Query
    {
        get => query;
        set { query = value ?? ""; OnPropertyChanged(nameof(Query)); }
    }

    public Note? SelectedNote
    {
        get => selectedNote;
        set { selectedNote = value; OnPropertyChanged(nameof(SelectedNote)); DeleteCommand.Refresh(); }
    }

    public string Status
    {
        get => status;
        set { status = value; OnPropertyChanged(nameof(Status)); }
    }

    public bool IsDirty
    {
        get => isDirty;
        set { isDirty = value; OnPropertyChanged(nameof(SaveState)); LoadCommand.Refresh(); }
    }

    public string CountText => $"Показано: {VisibleNotes.Count}. Всего: {allNotes.Count}";
    public string SaveState => IsDirty ? "Есть изменения" : "Сохранено";

    public RelayCommand AddCommand { get; }
    public RelayCommand DeleteCommand { get; }
    public RelayCommand SearchCommand { get; }
    public RelayCommand ResetSearchCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand LoadCommand { get; }

    public NotesViewModel(INoteStore store)
    {
        this.store = store;

        AddCommand = new RelayCommand(Add, () => !string.IsNullOrWhiteSpace(Draft));
        DeleteCommand = new RelayCommand(Delete, () => SelectedNote != null);
        SearchCommand = new RelayCommand(Search);
        ResetSearchCommand = new RelayCommand(ResetSearch);
        SaveCommand = new RelayCommand(Save);
        LoadCommand = new RelayCommand(Load, () => !IsDirty);

        Load();
    }

    private void Add()
    {
        try
        {
            string text = NoteRules.CleanText(Draft);
            allNotes.Add(new Note { Id = NoteRules.NextId(allNotes), Text = text });
            IsDirty = true;
            Draft = "";
            RebuildVisible();
            Status = "Добавлено";
        }
        catch (Exception ex) { Status = ex.Message; }
    }

    private void Delete()
    {
        if (SelectedNote == null) return;
        allNotes.RemoveAll(n => n.Id == SelectedNote.Id);
        IsDirty = true;
        RebuildVisible();
        Status = "Удалено";
    }

    private void Search() => RebuildVisible();
    private void ResetSearch() { Query = ""; RebuildVisible(); }

    private void Save()
    {
        try
        {
            store.Save(allNotes);
            IsDirty = false;
            Status = "Сохранено";
        }
        catch (Exception ex) { Status = "Ошибка: " + ex.Message; }
    }

    private void Load()
    {
        if (IsDirty) return;
        try
        {
            allNotes = store.Load();
            RebuildVisible();
            Status = "Загружено";
        }
        catch (Exception ex) { Status = "Ошибка: " + ex.Message; }
    }

    private void RebuildVisible()
    {
        SelectedNote = null;
        VisibleNotes.Clear();
        foreach (var note in NoteRules.Find(allNotes, Query))
            VisibleNotes.Add(note);
        OnPropertyChanged(nameof(CountText));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}