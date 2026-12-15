using System.Text.Json;
using System.Xml.Serialization;

namespace лаба1;

public static class RaceTransfer
{
    public static void SaveJson(string path, List<RaceResult> rows)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(path, JsonSerializer.Serialize(rows, options));
    }

    public static void SaveXml(string path, List<RaceResult> rows)
    {
        var serializer = new XmlSerializer(typeof(List<RaceResult>));
        using var stream = File.Create(path);
        serializer.Serialize(stream, rows);
    }

    public static List<RaceResult> LoadJson(string path)
    {
        string json = File.ReadAllText(path);
        var rows = JsonSerializer.Deserialize<List<RaceResult>>(json);
        if (rows == null) throw new InvalidDataException("Файл JSON не содержит списка заездов.");
        return rows;
    }

    public static List<RaceResult> LoadXml(string path)
    {
        var serializer = new XmlSerializer(typeof(List<RaceResult>));
        using var stream = File.OpenRead(path);
        var rows = serializer.Deserialize(stream) as List<RaceResult>;
        if (rows == null) throw new InvalidDataException("Файл XML не содержит списка заездов.");
        return rows;
    }
}