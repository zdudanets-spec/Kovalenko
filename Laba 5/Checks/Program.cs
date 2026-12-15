using Feedback.Core;
using System.Text.Json;

var dir = ModelSchema.Assets;
string Asset(string file) => Path.Combine(dir,file);
int n = 0;
void Check(bool ok,string name)
{
    if(!ok) throw new Exception(name);
    Console.WriteLine($"{++n:00}  OK  {name}");
}
async Task<bool> Reject(Func<Task> test)
{
    try { await test(); return false; }
    catch (Exception) { return true; }
}
var samples=JsonSerializer.Deserialize<Sample[]>(File.ReadAllText(Asset("Checks.json")))!;
var texts=samples.Select(x=>x.Text).ToArray();
var prepare=new TextFeatures(Asset("Vocabulary.json"));
float[] F(string s)=>prepare.Prepare(s).Features;
Check(texts.Length==24 && F(texts[0]).Length==79,"24 отзыва, 79 признаков");
Check(F(texts[0]).SequenceEqual(F(texts[0].ToUpperInvariant()+"!")),"Регистр и знаки");
Check(F(texts[0]).SequenceEqual(F(texts[0]+" удобное")),"Повтор слова");
Check(F("заезд прошёл отлично").SequenceEqual(F("заезд прошел отлично")),"Замена ё");
using var svc=new AnalysisService(dir);
var progress=new Sink();
Task<List<PredictionRecord>> Run(string[] inputs,string engine=ModelSchema.Ort)=>
    svc.AnalyzeAsync(inputs,engine,false,progress,default);
Check(await Reject(()=>Run([" "])),"Пробелы");
Check(await Reject(()=>Run(["абракадабра"])),"Незнакомый текст");
Check(await Reject(()=>Run([])),"Пустой набор");
var ort=await Run(texts);
Check(progress.Done.SequenceEqual(Enumerable.Range(1,24)),"Ход анализа");
var ml=await Run(texts,ModelSchema.Ml);
Console.WriteLine($"p = {ort[0].Probability:F6}, {ort[1].Probability:F6}");
Check(ort.All(r=>r.InferenceMilliseconds>=0) && Math.Abs(ort[1].Confidence-.739333)<1e-5,"Время и уверенность");
Check(ort.Zip(samples).All(z=>z.First.Label==z.Second.Expected && Math.Abs(z.First.Probability-z.Second.Probability)<1e-5),"ONNX Runtime 24/24");
Check(ml.Zip(ort).All(z=>z.First.Label==z.Second.Label && Math.Abs(z.First.Probability-z.Second.Probability)<1e-5),"ML.NET 24/24, допуск 0,00001");
Check((await Run(["Не понравилось управление машиной"]))[0].Label=="Позитив","Ограничение модели при отрицании");
Check(await Reject(()=>Task.Run(()=>{using var broken=new OnnxScorer(Asset("BrokenModel.onnx"));})),"Испорченная модель");
var folder=Directory.CreateTempSubdirectory("FeedbackTest").FullName;
try
{
    var file=Path.Combine(folder,"records.json");
    var store=new HistoryStore(file);
    Check((await store.LoadAsync()).Count==0,"Первый запуск");
    await store.SaveAsync(ort);
    Check((await store.LoadAsync()).Count==24,"Восстановление истории");
    Check(await Reject(()=>store.SaveAsync([ort[0] with { Label="Негатив" }])),"Несогласованный класс");
    Check(await Reject(()=>store.SaveAsync([ort[0] with { Probability=float.NaN }])),"Проверка вероятности");
    Check(await Reject(()=>store.SaveAsync(ml,new(true))) && (await store.LoadAsync())[0].Engine==ModelSchema.Ort,"Отмена записи");
    Check((await new HistoryStore(Asset("EmptyHistory.json")).LoadAsync()).Count==0,"Пустой массив");
    using var vm=new FeedbackViewModel("Test",file);
    await vm.HistoryAsync(false);
    File.Copy(Asset("BrokenHistory.json"),file,true);
    await vm.HistoryAsync(false);
    Check(vm.Status.StartsWith("Ошибка") && vm.History.Count==24,"Отказ чтения сохраняет список");
    await vm.AnalyzeAsync([texts[0],"абракадабра"]);
    Check(vm.History.Count==24,"Нет частичного набора");
    vm.ObservationMode=true;
    var batch=vm.AnalyzeAsync();
    await vm.AnalyzeAsync([texts[1]]);
    Check(vm.IsBusy&&!vm.BatchCommand.CanExecute(null),"Повторный запуск заблокирован");
    await Task.Delay(180);
    vm.Cancel();
    await batch;
    Check(vm.History.Count==24&&!vm.IsBusy,"Отмена пакета");
    vm.ObservationMode=false;
    await vm.AnalyzeAsync();
    Check(vm.History.Count==48&&vm.Correct==24&&vm.IsDirty&&!vm.LoadCommand.CanExecute(null),"Повтор и запрет загрузки");
    await vm.HistoryAsync(true);
    Check(!vm.IsDirty&&(await store.LoadAsync()).Count==48,"Снимок полной истории");
    using var failed=new FeedbackViewModel("Test",folder);
    await failed.AnalyzeAsync([texts[0]]);
    await failed.HistoryAsync(true);
    Check(failed.IsDirty&&failed.Status.StartsWith("Ошибка"),"Ошибка записи не сбрасывает IsDirty");
    vm.ObservationMode=true;
    var last=vm.AnalyzeAsync();
    vm.Dispose();
    await last;
    Check(vm.History.Count==48,"Закрытие во время работы");
}
finally { Directory.Delete(folder,true); }
Console.WriteLine($"Пройдено проверок: {n}.");

class Sink:IProgress<WorkProgress>
{
    public List<int> Done {get;}=new();
    public void Report(WorkProgress p)=>Done.Add(p.Done);
}
