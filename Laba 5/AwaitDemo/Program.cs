internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var form = new Form { Text="Демонстрация await", ClientSize=new Size(410,130) };
        var wait = new Button { Text="Ждать 3 секунды", Bounds=new Rectangle(16,16,180,44) };
        var ping = new Button { Text="Проверить отклик", Bounds=new Rectangle(210,16,180,44) };
        var status = new Label { Text="Нажмите кнопку ожидания.", Bounds=new Rectangle(16,78,370,36) };
        int n=0;
        ping.Click+=(_,_)=>ping.Text=$"Нажатий: {++n}";
        wait.Click+=async (_,_)=>{
            wait.Enabled=false;
            status.Text="Идёт ожидание. Проверьте отклик.";
            await Task.Delay(3000);
            if(form.IsDisposed)return;
            wait.Enabled=true;
            status.Text="Ожидание завершено.";
        };
        form.Controls.AddRange(new Control[]{wait,ping,status});
        Application.Run(form);
    }
}
