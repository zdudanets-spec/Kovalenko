using RaceData;
using System.Text.Json;
using Microsoft.Data.Sqlite;

var api = new RaceTransfer();
string Data(string name) => Path.Combine(AppContext.BaseDirectory, "Данные", name + ".db");
string big = Data("Заезды"), small = Data("Шесть заездов"), empty = Data("Пустой журнал");
string bad = Data("Нечитаемая база");
var log = new List<WorkProgress>();
var progress = new Reporter(log.Add);
string temp = Directory.CreateTempSubdirectory("RaceChecks").FullName;
string target = Path.Combine(temp, "copy.json");
int count = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
    Console.WriteLine($"{++count:00}  OK  {description}");
}
async Task<bool> Fails<T>(Func<Task> action) where T : Exception
{
    try { await action(); }
    catch (T) { return true; }
    return false;
}
Task<List<RaceResult>> Load(string file) => api.LoadAsync(file, false, progress, default);
Task<int> Export(string file) => api.ExportAsync(file, target, false, progress, default);
List<RaceResult> Copy() => JsonSerializer.Deserialize<List<RaceResult>>(File.ReadAllText(target))!;
try
{
    var original = File.ReadAllBytes(big);
    var rows = await Load(big);
    Check(rows.Count == 120, "Большой журнал");
    Check(rows.Select(r => r.Id).SequenceEqual(Enumerable.Range(1,120).Select(i => (long)i)), "Порядок Id");
    Check(rows.Count(r => r.Track == "Спринт") == 40, "Спринт");
    Check(rows.GroupBy(r => r.Track).All(g => g.Count() == 40), "По 40 на трассу");
    Check(log.Select(p => p.Done).SequenceEqual(Enumerable.Range(1,120)), "Непрерывный прогресс");
    Check(log.All(p => p.Total == 120) && log.Last().Percent == 100, "Итог чтения");
    Check(new WorkProgress("", 0, 0).Percent == 0, "Нулевой объём");
    var six = await Load(small);
    Check(six.Count == 6, "Малый журнал");
    Check(six[0].Driver == "Анна" && six[0].LapSeconds == 94, "Первая запись");
    Check((await Load(empty)).Count == 0, "Пустая таблица");
    Check(await Fails<SqliteException>(() => Load(bad)), "Повреждённая база");
    Check(await Fails<FileNotFoundException>(() => Load(target)) && !File.Exists(target), "Нет файла");
    Check(await Fails<OperationCanceledException>(() => api.LoadAsync(big,false,progress,new(true))), "Отмена до чтения");
    using var cts = new CancellationTokenSource();
    var stop = new Reporter(p => { if (p.Done == 3) cts.Cancel(); });
    Check(await Fails<OperationCanceledException>(() => api.LoadAsync(big,true,stop,cts.Token)), "Отмена во время чтения");
    Check((await Load(big)).Count == 120, "Повторная загрузка");
    Check(await Export(big) == 120 && Copy().Count == 120, "Полная копия");
    Check(log.Last().Stage == "Запись копии" && log.Last().Total == 0, "Стадия записи");
    Check(Copy()[0].Driver == "Анна" && Copy()[0].LapSeconds == 94, "Типы JSON и кириллица");
    Check(await Export(empty) == 0 && Copy().Count == 0, "Пустая копия");
    Check(await Export(small) == 6 && Copy().Count == 6, "Замена малой копией");
    var previous = File.ReadAllBytes(target);
    Check(await Fails<SqliteException>(() => Export(bad)) && previous.SequenceEqual(File.ReadAllBytes(target)), "Отказ чтения сохраняет копию");
    using var cancel = new CancellationTokenSource();
    var onWrite = new Reporter(p => { if (p.Total == 0) cancel.Cancel(); });
    Check(await Fails<OperationCanceledException>(() => api.ExportAsync(big,target,false,onWrite,cancel.Token)), "Отмена записи");
    Check(previous.SequenceEqual(File.ReadAllBytes(target)), "Прежняя копия цела");
    Check(Directory.GetFiles(temp).Length == 1, "Временный файл убран");
    Check(await Fails<IOException>(() => api.ExportAsync(big,big,false,progress,default)), "Запрет подмены базы");
    Check(await Fails<IOException>(() => api.ExportAsync(big,temp,false,progress,default)), "Каталог вместо файла");
    Check(await Fails<DirectoryNotFoundException>(() => api.ExportAsync(big,Path.Combine(temp,"нет","x.json"),false,progress,default)), "Нет папки");
    Check(original.SequenceEqual(File.ReadAllBytes(big)), "Источник не изменился");
    Console.WriteLine($"Пройдено {count} из 28.");
}
finally { Directory.Delete(temp, true); }

sealed class Reporter(Action<WorkProgress> report) : IProgress<WorkProgress>
{
    public void Report(WorkProgress value) => report(value);
}
