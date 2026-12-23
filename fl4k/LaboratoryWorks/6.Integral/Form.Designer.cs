using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace fl4k
{
    partial class Integral
    {
        private IContainer components = null!;
        private TextBox txtFunction = null!;
        private TextBox txtA = null!;
        private TextBox txtB = null!;
        private TextBox txtEps = null!;
        private NeonCheckBox checkRect = null!;
        private NeonCheckBox checkTrap = null!;
        private NeonCheckBox checkSimpson = null!;
        private NeonCheckBox checkShowPartitions = null!;
        private Panel graphPanel = null!;
        private Label lblResults = null!;
        private Label lblHistory = null!;
        private SmoothButton btnCalculate = null!;
        private SmoothButton btnClear = null!;
        private SmoothButton btnGenerate = null!;
        private SmoothButton btnBack = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            txtFunction = new TextBox(); txtA = new TextBox(); txtB = new TextBox(); txtEps = new TextBox();
            checkRect = new NeonCheckBox(); checkTrap = new NeonCheckBox(); checkSimpson = new NeonCheckBox(); checkShowPartitions = new NeonCheckBox();
            graphPanel = new Panel(); lblResults = new Label(); lblHistory = new Label();
            btnCalculate = new SmoothButton(); btnClear = new SmoothButton(); btnGenerate = new SmoothButton(); btnBack = new SmoothButton();
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Font; AutoScaleDimensions = new SizeF(7F, 15F);
            BackColor = Color.FromArgb(14, 14, 14); ForeColor = Color.FromArgb(245, 245, 245); Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Maximized; Bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
            KeyPreview = true; MinimumSize = new Size(1000, 700);
            Name = "Integral";

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 320, BackColor = Color.FromArgb(18, 18, 18), AutoScroll = true };
            sidebar.Paint += (_, e) => { using var pen = new Pen(Color.FromArgb(58, 58, 58)); e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height); };
            var brand = new Label { Text = "NEONIX", Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, 18), Size = new Size(320, 48) };
            var separator = new Panel { BackColor = Color.FromArgb(62, 62, 62), Location = new Point(32, 82), Size = new Size(256, 1) };
            var subBrand = new Label { Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.FromArgb(155, 155, 155), Location = new Point(32, 98), AutoSize = true };
            var actionsTitle = SectionLabel("ДЕЙСТВИЯ", 86);
            StyleButton(btnCalculate, "Рассчитать", 102, Calculate_Click, true);
            StyleButton(btnGenerate, "Сгенерировать", 152, Generate_Click, false);
            StyleButton(btnClear, "Очистить", 202, Clear_Click, false);
            StyleButton(btnBack, "Меню", 252, (_, _) => Close(), false);

            var parametersTitle = SectionLabel("ПАРАМЕТРЫ ФУНКЦИИ", 304);
            var paramsCard = new IntegralRoundedPanel { BackColor = Color.FromArgb(30, 30, 30), Location = new Point(24, 330), Size = new Size(272, 300), CornerRadius = 16, BorderColor = Color.FromArgb(48, 48, 48) };
            AddInput(paramsCard, "Функция f(x)", txtFunction, "sin(x)", 14);
            AddInput(paramsCard, "Левая граница a", txtA, "0", 78);
            AddInput(paramsCard, "Правая граница b", txtB, "3.141592653589793", 142);
            AddInput(paramsCard, "Точность ε", txtEps, "0.001", 206);
            var methodsTitle = SectionLabel("МЕТОДЫ И ОТОБРАЖЕНИЕ", 652);
            StyleCheck(checkRect, "Метод прямоугольников", 682, true);
            StyleCheck(checkTrap, "Метод трапеций", 714, true);
            StyleCheck(checkSimpson, "Метод Симпсона", 746, true);
            StyleCheck(checkShowPartitions, "Показывать разбиения", 778, true);
            sidebar.Controls.AddRange(new Control[] { brand, separator, subBrand, actionsTitle, btnCalculate, btnGenerate, btnClear, btnBack, parametersTitle, paramsCard, methodsTitle, checkRect, checkTrap, checkSimpson, checkShowPartitions });

            var main = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(14, 14, 14), Padding = new Padding(26, 20, 26, 24) };
            var header = new Panel { Dock = DockStyle.Top, Height = 108, BackColor = Color.FromArgb(22, 22, 22) };
            var title = new Label { Text = "ВЫЧИСЛЕНИЕ ОПРЕДЕЛЁННОГО ИНТЕГРАЛА", Font = new Font("Segoe UI", 21F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(24, 15), Size = new Size(900, 42), AutoEllipsis = true };
            header.Controls.Add(title);

            // The graph is the primary content of the main Integral form; results/history sit beneath it.
            var cardsArea = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, BackColor = Color.FromArgb(14, 14, 14),
                Padding = new Padding(0, 16, 0, 0), ColumnCount = 1, RowCount = 2
            };
            cardsArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            cardsArea.RowStyles.Add(new RowStyle(SizeType.Percent, 66F));
            cardsArea.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));

            var graphCard = new IntegralRoundedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 24), CornerRadius = 16, BorderColor = Color.FromArgb(48, 48, 48), Padding = new Padding(16), Margin = new Padding(0, 0, 0, 12) };
            var graphTitle = new Label { Text = "ГРАФИК ФУНКЦИИ И РАЗБИЕНИЕ", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(215, 215, 215) };
            graphPanel.Dock = DockStyle.Fill;
            graphPanel.BackColor = Color.FromArgb(24, 24, 24);
            graphPanel.Margin = new Padding(0);
            graphPanel.Paint += GraphPanel_Paint;
            graphPanel.Resize += (_, _) => graphPanel.Invalidate();
            graphCard.Controls.Add(graphPanel); graphCard.Controls.Add(graphTitle);

            var bottomCards = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(14, 14, 14), ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
            bottomCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            bottomCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            bottomCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var resultCard = new IntegralRoundedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 24), CornerRadius = 16, BorderColor = Color.FromArgb(48, 48, 48), Padding = new Padding(18), Margin = new Padding(0, 0, 12, 0) };
            var resultTitle = new Label { Text = "РЕЗУЛЬТАТЫ РАСЧЁТА", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(215, 215, 215) };
            lblResults.Text = "Выберите функцию и параметры слева, затем нажмите «Рассчитать».";
            lblResults.Dock = DockStyle.Fill; lblResults.ForeColor = Color.FromArgb(245, 245, 245); lblResults.Font = new Font("Segoe UI", 10.5F); lblResults.TextAlign = ContentAlignment.TopLeft; lblResults.Padding = new Padding(0, 6, 0, 0);
            resultCard.Controls.Add(lblResults); resultCard.Controls.Add(resultTitle);

            var historyCard = new IntegralRoundedPanel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(24, 24, 24), CornerRadius = 16, BorderColor = Color.FromArgb(48, 48, 48), Padding = new Padding(18), Margin = new Padding(0) };
            var historyTitle = new Label { Text = "ИСТОРИЯ ПОДБОРА n", Dock = DockStyle.Top, Height = 30, ForeColor = Color.FromArgb(215, 215, 215), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            var historyScroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(24, 24, 24) };
            lblHistory.Dock = DockStyle.Top; lblHistory.AutoSize = true; lblHistory.MaximumSize = new Size(1600, 0); lblHistory.ForeColor = Color.FromArgb(190, 190, 190); lblHistory.Font = new Font("Consolas", 9.2F); lblHistory.Text = "История разбиений появится после расчёта.";
            historyScroll.Controls.Add(lblHistory);
            historyCard.Controls.Add(historyScroll); historyCard.Controls.Add(historyTitle);

            bottomCards.Controls.Add(resultCard, 0, 0);
            bottomCards.Controls.Add(historyCard, 1, 0);
            cardsArea.Controls.Add(graphCard, 0, 0);
            cardsArea.Controls.Add(bottomCards, 0, 1);
            main.Controls.Add(cardsArea); main.Controls.Add(header);
            Controls.Add(main); Controls.Add(sidebar);
            ResumeLayout(false);
        }

        private Label SectionLabel(string text, int y) => new Label { Text = text, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(190, 190, 190), Location = new Point(32, y), AutoSize = true };

        private void StyleButton(SmoothButton button, string text, int y, EventHandler handler, bool accent)
        {
            button.Text = text; button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold); button.ForeColor = Color.White;
            button.BackColor = accent ? Color.FromArgb(55, 55, 55) : Color.FromArgb(34, 34, 34);
            button.HoverBackColor = Color.FromArgb(58, 58, 58); button.PressedBackColor = Color.FromArgb(25, 25, 25);
            button.BorderColor = Color.FromArgb(65, 65, 65); button.BorderThickness = 1; button.CornerRadius = 12;
            button.SetBounds(24, y, 272, 42); button.Cursor = Cursors.Hand; button.Click += handler;
        }

        private void AddInput(IntegralRoundedPanel card, string caption, TextBox input, string value, int y)
        {
            var label = new Label { Text = caption, Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(175, 175, 175), Location = new Point(16, y), AutoSize = true };
            var inputSurface = new IntegralRoundedPanel { BackColor = Color.FromArgb(42, 42, 42), Location = new Point(14, y + 22), Size = new Size(244, 30), CornerRadius = 8, BorderColor = Color.FromArgb(58, 58, 58) };
            input.Text = value; input.Font = new Font("Segoe UI", 10F); input.BackColor = Color.FromArgb(42, 42, 42); input.ForeColor = Color.White; input.BorderStyle = BorderStyle.None;
            input.SetBounds(9, 6, 226, 19); input.KeyDown += ExpressionBox_KeyDown;
            inputSurface.Controls.Add(input); card.Controls.Add(inputSurface); card.Controls.Add(label);
        }

        private void StyleCheck(NeonCheckBox cb, string text, int y, bool isChecked)
        {
            cb.Text = text; cb.Checked = isChecked; cb.ForeColor = Color.White; cb.BoxTextColor = Color.White;
            cb.BoxBackColor = Color.FromArgb(34, 34, 34); cb.BoxBorderClr = Color.FromArgb(105, 105, 105); cb.CheckColor = Color.White;
            cb.BackColor = Color.Transparent; cb.Location = new Point(34, y); cb.Size = new Size(260, 26); cb.Cursor = Cursors.Hand;
        }
    }

    internal sealed class IntegralRoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 14;
        public Color BorderColor { get; set; } = Color.FromArgb(48, 48, 48);
        public IntegralRoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using var path = UiRound.Path(rect, CornerRadius);
            using var brush = new SolidBrush(BackColor); e.Graphics.FillPath(brush, path);
            using var pen = new Pen(BorderColor, 1); e.Graphics.DrawPath(pen, path);
            base.OnPaint(e);
        }
    }
}
