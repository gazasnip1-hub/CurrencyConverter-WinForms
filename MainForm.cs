using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter;

public sealed class MainForm : Form
{
    private readonly IRateRepository _repository = new JsonRateRepository();
    private readonly IConverter _converter = new CurrencyConverterService();
    private readonly List<(string From, string To)> _favorites = new();
    private readonly Panel _content = new();
    private readonly Panel _nav = new();
    private bool _collapsed;

    public MainForm()
    {
        Text = "Currency Converter Application";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(900, 600);
        BackColor = Ui.Pale;
        RightToLeft = RightToLeft.Yes;
        _repository.LoadAll();

        var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 78));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(20);
        _nav.Dock = DockStyle.Fill;
        _nav.BackColor = Ui.Navy;
        shell.Controls.Add(_content, 0, 0);
        shell.Controls.Add(_nav, 1, 0);
        Controls.Add(shell);
        BuildNavigation();
        ShowHome();
    }

    private void BuildNavigation()
    {
        _nav.Controls.Clear();
        var menu = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(8), BackColor = Ui.Navy };
        AddNav(menu, "☰ القائمة", () => { _collapsed = !_collapsed; foreach (Control c in menu.Controls) if (c is Button b && b.Tag?.ToString() != "toggle") b.Visible = !_collapsed; });
        menu.Controls[0].Tag = "toggle";
        AddNav(menu, "الرئيسية", ShowHome);
        AddNav(menu, "أسعار العملات", ShowRates);
        AddNav(menu, "تحويل العملات", () => ShowConverter());
        AddNav(menu, "المفضلة", ShowFavorites);
        AddNav(menu, "التحليل التاريخي", ShowAnalysis);
        AddNav(menu, "تسجيل الخروج", () => { _favorites.Clear(); Close(); });
        _nav.Controls.Add(menu);
    }

    private static void AddNav(FlowLayoutPanel menu, string text, Action action)
    {
        var b = new Button { Text = text, Width = 205, Height = 44, BackColor = Ui.Navy, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 10, FontStyle.Bold), Margin = new Padding(2) };
        b.Click += (_, _) => action();
        menu.Controls.Add(b);
    }

    private void SetPage(string title, Control page)
    {
        _content.Controls.Clear();
        var heading = Ui.Label(title, 20, true);
        heading.Dock = DockStyle.Top;
        heading.Height = 48;
        page.Dock = DockStyle.Fill;
        _content.Controls.Add(page);
        _content.Controls.Add(heading);
    }

    private void ShowHome()
    {
        var p = new Panel { BackColor = Color.White, Padding = new Padding(25) };
        var l = Ui.Label("مرحباً بك في نظام تحويل العملات\n\nإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً.\n\nاختر إحدى الوظائف من القائمة الجانبية.", 16);
        l.Dock = DockStyle.Top;
        p.Controls.Add(l);
        SetPage("الرئيسية", p);
    }

    private void ShowRates()
    {
        var p = new Panel();
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, FlowDirection = FlowDirection.RightToLeft };
        var dates = Ui.Combo();
        dates.Width = 180;
        foreach (var item in _repository.GetAll()) dates.Items.Add(item.Date);
        if (dates.Items.Count > 0) dates.SelectedIndex = dates.Items.Count - 1;
        var import = Ui.Button("استيراد JSON");
        var count = Ui.Label("", 10);
        var grid = Ui.Grid();
        void RefreshGrid()
        {
            grid.Columns.Clear();
            grid.Rows.Clear();
            var item = dates.SelectedItem == null ? null : _repository.GetByDate(dates.SelectedItem.ToString()!);
            if (item == null) { count.Text = "لا توجد بيانات لهذا التاريخ."; return; }
            grid.Columns.Add("Code", "الرمز");
            grid.Columns.Add("Name", "العملة");
            grid.Columns.Add("Rate", "لكل دولار");
            foreach (var r in item.Rates.OrderBy(x => x.Key))
                grid.Rows.Add(r.Key, CurrencyName(r.Key), r.Value.ToString("0.0000"));
            count.Text = $"عدد العملات: {item.Rates.Count}    تاريخ البيانات: {item.Date}";
        }
        dates.SelectedIndexChanged += (_, _) => RefreshGrid();
        import.Click += (_, _) =>
        {
            using var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json", Multiselect = true };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try { _repository.ImportFiles(dialog.FileNames); dates.Items.Clear(); foreach (var x in _repository.GetAll()) dates.Items.Add(x.Date); if (dates.Items.Count > 0) dates.SelectedIndex = dates.Items.Count - 1; RefreshGrid(); }
                catch (Exception ex) { MessageBox.Show("تعذر استيراد الملف: " + ex.Message); }
            }
        };
        top.Controls.Add(import); top.Controls.Add(dates); top.Controls.Add(count);
        p.Controls.Add(grid); p.Controls.Add(top); RefreshGrid();
        SetPage("أسعار العملات", p);
    }

    private void ShowConverter(string? presetFrom = null, string? presetTo = null)
    {
        var p = new Panel { BackColor = Color.White, Padding = new Padding(15) };
        var latest = _repository.GetLatest();
        if (latest == null) { p.Controls.Add(Ui.Label("لا توجد ملفات أسعار صالحة داخل مجلد Data.")); SetPage("تحويل العملات", p); return; }
        var from = Ui.Combo(); var to = Ui.Combo();
        foreach (var code in latest.Rates.Keys.OrderBy(x => x)) { from.Items.Add(code); to.Items.Add(code); }
        from.SelectedItem = presetFrom != null && latest.Rates.ContainsKey(presetFrom) ? presetFrom : "USD";
        to.SelectedItem = presetTo != null && latest.Rates.ContainsKey(presetTo) ? presetTo : "ILS";
        var amount = Ui.TextBox(); amount.Text = "100";
        var result = Ui.Label("الناتج: -", 14, true);
        var rate = Ui.Label("", 11);
        var swap = Ui.Button("تبديل العملات");
        var convert = Ui.Button("تحويل");
        var favorite = Ui.Button("إضافة للمفضلة");
        var rows = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 310, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        rows.Controls.Add(Ui.Label("أحدث تاريخ للأسعار: " + latest.Date));
        rows.Controls.Add(Ui.Label("من عملة")); rows.Controls.Add(from);
        rows.Controls.Add(Ui.Label("المبلغ")); rows.Controls.Add(amount);
        rows.Controls.Add(swap);
        rows.Controls.Add(Ui.Label("إلى عملة")); rows.Controls.Add(to);
        rows.Controls.Add(result); rows.Controls.Add(rate);
        var doConvert = () =>
        {
            if (!decimal.TryParse(amount.Text, out var value) || value < 0) { MessageBox.Show("أدخل مبلغاً رقمياً غير سالب."); return; }
            try
            {
                var converted = _converter.Convert(value, from.Text, to.Text, latest);
                result.Text = $"الناتج: {converted:0.0000} {to.Text}";
                rate.Text = $"1 {from.Text} = {_converter.Convert(1, from.Text, to.Text, latest):0.000000} {to.Text}";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        };
        convert.Click += (_, _) => doConvert();
        amount.TextChanged += (_, _) => { if (decimal.TryParse(amount.Text, out _)) doConvert(); };
        from.SelectedIndexChanged += (_, _) => { if (decimal.TryParse(amount.Text, out _)) doConvert(); };
        to.SelectedIndexChanged += (_, _) => { if (decimal.TryParse(amount.Text, out _)) doConvert(); };
        swap.Click += (_, _) => { var a = from.SelectedItem; from.SelectedItem = to.SelectedItem; to.SelectedItem = a; doConvert(); };
        favorite.Click += (_, _) =>
        {
            var pair = (from.Text, to.Text);
            if (!_favorites.Contains(pair)) _favorites.Add(pair);
            MessageBox.Show("تم حفظ زوج العملات في المفضلة لهذه الجلسة.");
        };
        rows.Controls.Add(convert); rows.Controls.Add(favorite);
        p.Controls.Add(rows);
        SetPage("تحويل العملات", p);
        doConvert();
    }

    private void ShowFavorites()
    {
        var p = new Panel();
        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 55, FlowDirection = FlowDirection.RightToLeft };
        var use = Ui.Button("استخدام الزوج"); var delete = Ui.Button("حذف المحدد");
        var grid = Ui.Grid();
        grid.Columns.Add("From", "من عملة"); grid.Columns.Add("To", "إلى عملة");
        void Refresh() { grid.Rows.Clear(); foreach (var f in _favorites) grid.Rows.Add(f.From, f.To); }
        Action usePair = () => { if (grid.CurrentRow != null) ShowConverter(grid.CurrentRow.Cells[0].Value?.ToString(), grid.CurrentRow.Cells[1].Value?.ToString()); };
        use.Click += (_, _) => usePair();
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) usePair(); };
        delete.Click += (_, _) => { if (grid.CurrentRow != null && grid.CurrentRow.Index < _favorites.Count) _favorites.RemoveAt(grid.CurrentRow.Index); Refresh(); };
        actions.Controls.Add(use); actions.Controls.Add(delete);
        p.Controls.Add(grid); p.Controls.Add(actions); Refresh();
        SetPage("التحويلات المفضلة", p);
    }

    private void ShowAnalysis()
    {
        var p = new Panel { BackColor = Color.White };
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 100, FlowDirection = FlowDirection.RightToLeft };
        var currency = Ui.Combo(); currency.Width = 100;
        foreach (var code in (_repository.GetLatest()?.Rates.Keys.AsEnumerable() ?? Enumerable.Empty<string>()).Where(x => x != "USD")) currency.Items.Add(code);
        if (currency.Items.Count > 0) currency.SelectedIndex = 0;
        var start = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 130, Value = new DateTime(2026, 12, 1) };
        var end = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 130, Value = new DateTime(2026, 12, 5) };
        var draw = Ui.Button("عرض الرسم");
        var stats = Ui.Label("", 10);
        var chart = new SimpleChart { Dock = DockStyle.Fill };
        draw.Click += (_, _) =>
        {
            if (start.Value.Date > end.Value.Date) { MessageBox.Show("تاريخ البداية يجب أن يسبق تاريخ النهاية."); return; }
            var points = _repository.GetAll()
                .Where(x => DateTime.Parse(x.Date) >= start.Value.Date && DateTime.Parse(x.Date) <= end.Value.Date && x.Rates.ContainsKey(currency.Text))
                .OrderBy(x => x.Date).Select(x => (Date: x.Date, Value: x.Rates[currency.Text])).ToList();
            chart.Points = points;
            if (points.Count == 0) { stats.Text = "لا توجد بيانات ضمن الفترة المحددة."; return; }
            var vals = points.Select(x => x.Value).ToList();
            stats.Text = $"عدد الأيام: {points.Count}    أدنى سعر: {vals.Min():0.0000}    أعلى سعر: {vals.Max():0.0000}    المتوسط: {vals.Average():0.0000}";
            chart.Invalidate();
        };
        top.Controls.Add(Ui.Label("العملة")); top.Controls.Add(currency);
        top.Controls.Add(Ui.Label("من تاريخ")); top.Controls.Add(start);
        top.Controls.Add(Ui.Label("إلى تاريخ")); top.Controls.Add(end);
        top.Controls.Add(draw); top.Controls.Add(stats);
        p.Controls.Add(chart); p.Controls.Add(top);
        SetPage("التحليل التاريخي", p);
        draw.PerformClick();
    }

    private static string CurrencyName(string code) => code switch
    {
        "USD" => "دولار أمريكي", "ILS" => "شيكل", "JOD" => "دينار أردني", "EGP" => "جنيه مصري",
        "SAR" => "ريال سعودي", "AED" => "درهم إماراتي", "KWD" => "دينار كويتي", "QAR" => "ريال قطري",
        "BHD" => "دينار بحريني", "OMR" => "ريال عماني", "TRY" => "ليرة تركية", _ => code
    };
}

public sealed class SimpleChart : Panel
{
    public List<(string Date, decimal Value)> Points { get; set; } = new();
    public SimpleChart() { DoubleBuffered = true; BackColor = Color.White; }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Points.Count == 0) { e.Graphics.DrawString("لا توجد نقاط لعرضها", Font, Brushes.Gray, 20, 20); return; }
        var values = Points.Select(x => (double)x.Value).ToArray();
        double min = values.Min(), max = values.Max();
        if (Math.Abs(max - min) < 0.000001) { min -= 1; max += 1; }
        float left = 55, right = Width - 25, top = 25, bottom = Height - 45;
        e.Graphics.DrawLine(Pens.Gray, left, top, left, bottom);
        e.Graphics.DrawLine(Pens.Gray, left, bottom, right, bottom);
        using var pen = new Pen(Color.FromArgb(35, 112, 165), 3);
        var coords = values.Select((v, i) => new PointF(left + (Points.Count == 1 ? 0 : i * (right-left)/(Points.Count-1)), bottom - (float)((v-min)/(max-min))*(bottom-top))).ToArray();
        if (coords.Length > 1) e.Graphics.DrawLines(pen, coords);
        foreach (var c in coords) e.Graphics.FillEllipse(Brushes.DarkOrange, c.X-4, c.Y-4, 8, 8);
        for (int i = 0; i < Points.Count; i++)
            e.Graphics.DrawString(DateTime.Parse(Points[i].Date).ToString("dd-MM"), Font, Brushes.Black, coords[i].X-18, bottom+8);
        e.Graphics.DrawString($"أعلى: {max:0.0000}   أدنى: {min:0.0000}", Font, Brushes.DarkSlateGray, left, 5);
    }
}
