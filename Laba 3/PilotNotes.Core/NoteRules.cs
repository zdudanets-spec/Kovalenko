namespace PilotNotes.Core;

public static class NoteRules
{
    public static string CleanText(string input) // убирает пробелы
    {
        string text = (input ?? "").Trim();
        if (text.Length == 0)
            throw new ArgumentException("Введите текст заметки.");
        return text;
    }

    public static long NextId(List<Note> notes) // прибовляет 1 для уникального номера
    {
        if (notes == null || notes.Count == 0) return 1;
        return notes.Max(n => n.Id) + 1;
    }

    public static List<Note> Find(List<Note> notes, string query) // поиск нужных слов
    {
        string text = (query ?? "").Trim();
        if (text.Length == 0) return notes.ToList();
        return notes.Where(n => n.Text.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public static List<Note> ValidateCopy(List<Note>? notes)
    {
        if (notes == null) throw new ArgumentException("Копия пуста.");
        List<long> ids = new();
        foreach (var n in notes)
        {
            if (n.Id <= 0) throw new ArgumentException("Id должен быть > 0.");
            if (ids.Contains(n.Id)) throw new ArgumentException($"Повтор Id: {n.Id}");
            if (string.IsNullOrWhiteSpace(n.Text)) throw new ArgumentException("Пустой текст.");
            ids.Add(n.Id);
        }
        return notes;
    }
}