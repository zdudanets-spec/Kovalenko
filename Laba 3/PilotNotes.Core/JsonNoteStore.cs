using System.Text.Json;
using System.IO;

namespace PilotNotes.Core;

public class JsonNoteStore : INoteStore
{
    private readonly string filePath;

    public JsonNoteStore(string filePath)
    {
        this.filePath = filePath;
    }

    public List<Note> Load()
    {
        if (!File.Exists(filePath)) return new List<Note>();
        string json = File.ReadAllText(filePath);
        var list = JsonSerializer.Deserialize<List<Note>>(json);
        return NoteRules.ValidateCopy(list);
    }

    public void Save(List<Note> notes)
    {
        NoteRules.ValidateCopy(notes);
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(notes, options);
        File.WriteAllText(filePath, json);
    }
}