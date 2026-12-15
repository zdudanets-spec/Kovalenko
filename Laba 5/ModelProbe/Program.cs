using Feedback.Core;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var form = new Form { Text="Проверка ONNX", ClientSize=new Size(490,180) };
        var run = new Button { Text="Выполнить пример", Bounds=new Rectangle(18,57,210,42) };
        var label = new Label { Text="Управление удобное и понятное", Bounds=new Rectangle(18,12,450,40) };
        var result = new Label { Bounds=new Rectangle(18,110,455,65) };
        run.Click+=async (_,_)=>{
            run.Enabled=false;
            try {
                using var service = new AnalysisService(ModelSchema.Assets);
                var rows = await service.AnalyzeAsync([label.Text],ModelSchema.Ort,false,new Progress<WorkProgress>(),default);
                if (!form.IsDisposed) result.Text=rows[0].Summary;
            }
            catch(Exception ex){if (!form.IsDisposed) result.Text=ex.Message;}
            finally {if (!form.IsDisposed) run.Enabled=true;}
        };
        form.Controls.AddRange(new Control[]{label,run,result});
        Application.Run(form);
    }
}
