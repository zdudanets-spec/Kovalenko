using PilotNotes.Core;

namespace NotesMaui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        // Путь для сохранения файла в системе (для телефона или ПК)
        string folder = FileSystem.Current.AppDataDirectory;
        string filePath = Path.Combine(folder, "notes.json");
        var store = new JsonNoteStore(filePath);

        // Связываем наш «мозг» (ViewModel) с интерфейсом
        BindingContext = new NotesViewModel(store);
    }
}