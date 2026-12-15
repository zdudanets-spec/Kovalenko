namespace лаба1;

public static class RaceRules
{
    public const int MinLapSeconds = 30;
    public const int MaxLapSeconds = 600;

    public static readonly string[] Cars = { "Street", "Sport", "Prototype" };
    public static readonly string[] Tracks = { "Учебный овал", "Городское кольцо", "Спринт" };

    public static void Validate(RaceResult row)
    {
        if (row == null) throw new ArgumentException("Запись отсутствует.");

        row.Driver = (row.Driver ?? "").Trim();
        if (row.Driver.Length == 0) throw new ArgumentException("Имя пилота не может быть пустым.");

        if (!Cars.Contains(row.Car)) throw new ArgumentException("Неизвестный автомобиль: " + row.Car);
        if (!Tracks.Contains(row.Track)) throw new ArgumentException("Неизвестная трасса: " + row.Track);

        if (row.LapSeconds < MinLapSeconds || row.LapSeconds > MaxLapSeconds)
            throw new ArgumentException($"Время должно быть от {MinLapSeconds} до {MaxLapSeconds} секунд.");
    }

    public static void ValidateImport(List<RaceResult> rows)
    {
        if (rows == null) throw new ArgumentException("Копия пуста.");

        HashSet<long> seenIds = new();
        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            try
            {
                Validate(row);
                if (row.Id <= 0) throw new ArgumentException("Id должен быть положительным.");
                if (!seenIds.Add(row.Id)) throw new ArgumentException($"Повтор Id {row.Id}.");
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException($"Строка {i + 1}: {ex.Message}", ex);
            }
        }
    }
}