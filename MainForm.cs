using System.Windows.Forms.DataVisualization.Charting;

namespace SAI_2
{
    partial class MainForm : Form
    {
        private readonly Chart _chart = new Chart();
        private readonly TextBox _log = new TextBox();
        private readonly Button _runBtn = new Button();
        private readonly NumericUpDown _iters = new NumericUpDown();
        private Genetic _ga;
        private readonly Random _rng = new Random(42);
        private readonly int[] _masks = { 0b101010, 0b010101, 0b100000, 0b111100, 0b111011 };

        public MainForm()
        {
            Text = "Генетический алгоритм (вариант 22) — максимум f(x)";
            Width = 1200; Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            _chart.Parent = this;
            _chart.Dock = DockStyle.Fill;

            var area = new ChartArea("area")
            {
                AxisX = { Title = "x", MajorGrid = { Enabled = true }, Interval = 5 },
                AxisY = { Title = "f(x)", MajorGrid = { Enabled = true } }
            };
            _chart.ChartAreas.Add(area);

            var sCurve = new Series("f(x)")
            {
                ChartType = SeriesChartType.Line,
                ChartArea = "area",
                BorderWidth = 2
            };
            _chart.Series.Add(sCurve);

            var sPts = new Series("Особии")
            {
                ChartType = SeriesChartType.Point,
                ChartArea = "area",
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 7
            };
            _chart.Series.Add(sPts);

            var panel = new Panel
            {
                Parent = this,
                Dock = DockStyle.Right,
                Width = 450,
                Padding = new Padding(8)
            };

            _log.Multiline = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.Font = new Font("Consolas", 9f);
            _log.WordWrap = false;
            _log.Dock = DockStyle.Fill;

            _runBtn.Text = "Запустить итераций";
            _runBtn.Height = 40;
            _runBtn.Dock = DockStyle.Top;
            _runBtn.Click += async (_, __) => await RunAsync();

            var lbl = new Label
            {
                Text = "Итераций:",
                Dock = DockStyle.Top,
                Height = 24
            };

            _iters.Dock = DockStyle.Top;
            _iters.Minimum = 1;
            _iters.Maximum = 2000;
            _iters.Value = 30;

            panel.Controls.Add(_log);
            panel.Controls.Add(_iters);
            panel.Controls.Add(lbl);
            panel.Controls.Add(_runBtn);

            PlotFunction();
            _ga = new Genetic(_rng, _masks, populationSize: 4);
            PlotIndividuals();
            LogDf("Начальная популяция", _ga.Df);
        }

        private void PlotFunction()
        {
            var s = _chart.Series["f(x)"];
            s.Points.Clear();

            for (double x = Objective.MinX; x <= Objective.MaxX; x += 0.05)
                s.Points.AddXY(x, Objective.F(x));
        }

        private void PlotIndividuals()
        {
            var p = _chart.Series["Особии"];
            p.Points.Clear();
            foreach (var r in _ga.Df.OrderByDescending(r => r.Fitness))
                p.Points.AddXY(r.IntegerValue, r.Fitness);
        }

        private async Task RunAsync()
        {
            _runBtn.Enabled = false;

            int iterations = (int)_iters.Value;
            for (int it = 1; it <= iterations; it++)
            {
                bool changed = _ga.DoOneIteration();
                if (changed)
                {
                    LogDf($"Итерация {it}: популяция изменилась", _ga.Df);
                    PlotIndividuals();
                    await Task.Delay(50);
                }
            }

            var best = _ga.Best();
            Log($"\r\n=== РЕЗУЛЬТАТ ===\r\nx* = {best.IntegerValue}, f(x*) = {best.Fitness}\r\n");

            _runBtn.Enabled = true;
        }

        private void Log(string text) => _log.AppendText(text + Environment.NewLine);

        private void LogDf(string title, List<Row> df)
        {
            Log(title);
            Log(string.Format("{0,5} | {1,6} | {2,-10} | {3,16}",
                "Номер", "Целое", "двоичное", "Приспособленность"));

            foreach (var r in df.OrderBy(r => r.Number))
                Log(string.Format("{0,5} | {1,6} | {2,-10} | {3,16:0.####}",
                    r.Number, r.IntegerValue, r.BinaryString, r.Fitness));
            Log("");
        }

        private void MainForm_Load(object? sender, EventArgs e) { }
    }
}