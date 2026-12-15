using System.Text;
namespace Feedback.Core;

// Режим --compare запускает измерения в настоящем окне без чтения и записи личной истории.
public static class Comparison
{
    public static bool Enabled => Environment.GetCommandLineArgs().Contains("--compare");
    public static async Task RunAsync(FeedbackViewModel vm, string platform)
    {
        string file = Path.Combine(Environment.CurrentDirectory, platform + ".tsv");
        var log = new StringBuilder("Интерфейс\tСредство\tСерия\tБыло записей\tВерно\tМедиана Predict, мс\tКоманда, мс\n");
        try
        {
            foreach (var engine in vm.Engines)
            {
                vm.Engine = engine;
                vm.ObservationMode = false;
                for (int i=0; i<=3; i++)
                {
                    int before = vm.History.Count;
                    await vm.AnalyzeAsync();
                    if (vm.History.Count != before+24) throw new Exception(vm.Status);
                    log.AppendLine($"{platform}\t{engine}\t{i}\t{before}\t{vm.Correct}\t{vm.Median:F5}\t{vm.TotalMs:F3}");
                    await Task.Delay(250);
                }
            }
            vm.ObservationMode = true;
            var batch = vm.AnalyzeAsync();
            await Task.Delay(350);
            vm.PingCommand.Execute(null);
            vm.Cancel();
            await batch;
            await Task.Delay(200);
            log.AppendLine($"{vm.Status} {vm.CountText} {vm.PingText}");
        }
        catch (Exception ex) { log.AppendLine(ex.ToString()); }
        await File.WriteAllTextAsync(file,log.ToString());
    }
}
