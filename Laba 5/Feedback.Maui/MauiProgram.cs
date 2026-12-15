using Feedback.Core;
namespace Feedback.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>().Build();
}
public class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var vm = new FeedbackViewModel("Maui");
        var page = new MainPage { BindingContext = vm };
        var window = new Window(page) { Title = "Лаба 5 • Отзывы о заездах • MAUI",
            Width = 1040, Height = 720, MinimumWidth = 900, MinimumHeight = 600 };
        window.Destroying += (_,_) => vm.Dispose();
        page.Loaded += async (_,_) =>
        {
            if (Comparison.Enabled)
            {
                await Comparison.RunAsync(vm,"Maui");
                Quit();
            }
            else await vm.HistoryAsync(false);
        };
        return window;
    }
}
