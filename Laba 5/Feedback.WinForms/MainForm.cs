using Feedback.Core;

namespace Feedback.WinForms;

public sealed class MainForm : Form
{
    private readonly FeedbackViewModel vm = new("WinForms");
    private readonly TextBox input = new();
    private readonly ComboBox engine = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox observe = new() { Text = "Режим наблюдения" };
    private readonly ProgressBar bar = new();
    private readonly DataGridView table = new();
    private readonly Label result = new(), debug = new(), count = new(), state = new(), status = new();
    private readonly Button ping;
    private readonly Color ink = Color.FromArgb(25,53,76);
    private readonly Color accent = Color.FromArgb(0,105,104);
    private const AnchorStyles Wide = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
    private const AnchorStyles BottomLeft = AnchorStyles.Bottom | AnchorStyles.Left;

    public MainForm()
    {
        Text = "Лаба 5 • Отзывы о заездах • WinForms";
        Font = new Font("Segoe UI", 10);
        ForeColor = ink;
        BackColor = Color.FromArgb(242,246,250);
        AutoScaleDimensions = new SizeF(96,96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(990,650);
        MinimumSize = new Size(920,570);
        StartPosition = FormStartPosition.CenterScreen;
        Place(new Label { Text="Отзывы о заездах", Font=new Font(Font.FontFamily,18,FontStyle.Bold) },22,10,530,43);
        Place(new Label { Text="ЛР 05   /   WINFORMS", ForeColor=accent },790,14,180,35,AnchorStyles.Right|AnchorStyles.Top);
        Place(input,24,66,735,32,Wide);
        input.Text = vm.InputText;
        input.TextChanged += (_,_) => vm.InputText = input.Text;
        Place(engine,773,65,193,35,AnchorStyles.Top|AnchorStyles.Right);
        engine.Items.AddRange(vm.Engines);
        engine.SelectedIndex=0;
        engine.SelectedIndexChanged += (_,_) => vm.Engine=engine.Text;
        MakeButton("Анализировать",24,108,170,vm.AnalyzeCommand);
        MakeButton("Набор из 24",204,108,155,vm.BatchCommand);
        MakeButton("Отмена",369,108,114,vm.CancelCommand);
        Place(observe,502,107,250,39);
        observe.CheckedChanged += (_,_) => vm.ObservationMode=observe.Checked;
        Place(bar,24,158,942,9,Wide);
        Place(result,23,176,943,37,Wide);
        result.Font = new Font(Font.FontFamily,13,FontStyle.Bold);
        result.ForeColor = accent;
        Place(debug,24,215,942,50,Wide);
        Place(count,24,269,942,30,Wide);
        count.Font = new Font(Font,FontStyle.Bold);
        Place(table,24,305,942,228,Wide|AnchorStyles.Bottom);
        ConfigureGrid();
        MakeButton("Сохранить",24,550,137,vm.SaveCommand,true);
        MakeButton("Загрузить",170,550,137,vm.LoadCommand,true);
        ping=MakeButton("",316,550,230,vm.PingCommand,true);
        Place(state,565,550,401,38,BottomLeft|AnchorStyles.Right);
        Place(status,24,594,942,48,BottomLeft|AnchorStyles.Right);
        vm.PropertyChanged += (_,_) => Render();
        Shown += async (_,_) =>
        {
            if (Feedback.Core.Comparison.Enabled)
            {
                await Feedback.Core.Comparison.RunAsync(vm,"WinForms");
                Close();
            }
            else await vm.HistoryAsync(false);
        };
        FormClosing += (_,e) =>
        {
            if (vm.IsBusy) { e.Cancel = true; vm.Cancel(); }
            else if (vm.IsDirty && !Feedback.Core.Comparison.Enabled)
                e.Cancel = MessageBox.Show(this,"Выйти без сохранения истории?","Отзывы",MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes;
        };
        FormClosed += (_,_) => vm.Dispose();
        Render();
    }

    private void Place(Control c,int x,int y,int width,int height,AnchorStyles anchor=AnchorStyles.Left|AnchorStyles.Top)
    {
        c.SetBounds(x,y,width,height);
        c.Anchor=anchor;
        if(c is Label label) { label.TextAlign=ContentAlignment.MiddleLeft; label.AutoEllipsis=true; }
        Controls.Add(c);
    }

    private Button MakeButton(string title,int x,int y,int width,ActionCommand command,bool bottom=false)
    {
        var b=new Button { Text=title,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand };
        b.FlatAppearance.BorderSize=0;
        Place(b,x,y,width,38,bottom?BottomLeft:AnchorStyles.Top|AnchorStyles.Left);
        void UpdateButton()
        {
            b.Enabled=command.CanExecute(null);
            b.BackColor=b.Enabled?accent:Color.FromArgb(217,226,233);
            b.ForeColor=Color.White;
        }
        b.Click+=(_,_)=>command.Execute(null);
        command.CanExecuteChanged+=(_,_)=>UpdateButton();
        UpdateButton();
        return b;
    }

    private void ConfigureGrid()
    {
        table.ReadOnly=true;
        table.AllowUserToAddRows=table.AllowUserToDeleteRows=table.RowHeadersVisible=false;
        table.MultiSelect=false;
        table.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
        table.BackgroundColor=Color.White;
        table.BorderStyle=BorderStyle.None;
        table.EnableHeadersVisualStyles=false;
        table.ColumnHeadersDefaultCellStyle.BackColor=ink;
        table.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        table.ColumnHeadersHeight=37;
        table.RowTemplate.Height=32;
        table.GridColor=Color.FromArgb(215,228,235);
        table.DefaultCellStyle.SelectionBackColor=accent;
        table.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(236,245,247);
        table.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        foreach(var (name,width) in new[]{("Отзыв",34),("Средство",16),("Класс",12),("Уверенность",15),("P(+)",11),("Predict, мс",13)})
            table.Columns.Add(new DataGridViewTextBoxColumn { HeaderText=name,FillWeight=width,SortMode=DataGridViewColumnSortMode.NotSortable });
        vm.History.CollectionChanged+=(_,e)=>
        {
            if(e.NewItems==null) { table.Rows.Clear(); return; }
            foreach(PredictionRecord row in e.NewItems)
                table.Rows.Add(row.Text,row.Engine,row.Label,row.Confidence.ToString("P1"),row.Probability.ToString("F6"),row.InferenceMilliseconds.ToString("F4"));
        };
    }

    private void Render()
    {
        input.Enabled=engine.Enabled=observe.Enabled=vm.Available;
        if(engine.Text!=vm.Engine) engine.SelectedItem=vm.Engine;
        observe.Checked=vm.ObservationMode;
        bar.Value=vm.Progress;
        result.Text=vm.Result;
        debug.Text=vm.DebugText;
        count.Text=vm.CountText;
        state.Text=vm.SaveState;
        status.Text=vm.Status;
        ping.Text=vm.PingText;
        if(vm.Progress==100 && table.Rows.Count>0)
        {
            table.ClearSelection();
            table.FirstDisplayedScrollingRowIndex=table.Rows.Count-1;
        }
    }
}
