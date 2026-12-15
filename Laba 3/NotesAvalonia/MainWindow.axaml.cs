using Avalonia.Controls;
using PilotNotes.Core;
using System.IO;
using System;

namespace NotesAvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Папка для сохранения
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PilotNotes.Avalonia");
        Directory.CreateDirectory(folder);
        string filePath = Path.Combine(folder, "notes.json");

        var store = new JsonNoteStore(filePath);

        // Связываем с "мозгом"
        DataContext = new NotesViewModel(store);
    }
}