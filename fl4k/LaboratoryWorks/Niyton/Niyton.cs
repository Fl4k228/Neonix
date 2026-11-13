using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace fl4k
{
    internal static class NewtonUiRound
    {
        public static GraphicsPath Path(Rectangle rect, int radius)
        {
            int d = Math.Max(2, radius * 2);
            var r = new Rectangle(rect.X, rect.Y,
                Math.Max(1, rect.Width - 1), Math.Max(1, rect.Height - 1));
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
    internal sealed class NewtonRoundedPanel : Panel
    {
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 14;
        [System.ComponentModel.Browsable(false)]
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Color BorderColor { get; set; } = Color.FromArgb(68, 68, 68);
        public NewtonRoundedPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }
        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (Width <= 1 || Height <= 1) return;
            using var path = NewtonUiRound.Path(new Rectangle(0, 0, Width, Height), Radius);
            Region?.Dispose();
            Region = new Region(path);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 1 || Height <= 1) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = NewtonUiRound.Path(new Rectangle(1, 1, Width - 2, Height - 2), Radius);
            using var pen = new Pen(BorderColor, 1f);
            e.Graphics.DrawPath(pen, path);
        }
    }
    internal sealed class NewtonActionButton : Button
    {
        private bool hovered;
        private bool pressed;

        public NewtonActionButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovered = false;
            pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            pressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            pressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color parentColor = Parent?.BackColor == Color.Transparent
                ? Color.FromArgb(18, 18, 18)
                : Parent?.BackColor ?? Color.FromArgb(18, 18, 18);
            e.Graphics.Clear(parentColor);

            var rect = new Rectangle(1, 1, Math.Max(1, Width - 3), Math.Max(1, Height - 3));
            using var path = NewtonUiRound.Path(rect, 12);

            Color fill = pressed
                ? Color.FromArgb(28, 28, 28)
                : hovered
                    ? Color.FromArgb(55, 55, 55)
                    : BackColor;

            using (var brush = new SolidBrush(fill))
                e.Graphics.FillPath(brush, path);
            using (var pen = new Pen(Color.FromArgb(72, 72, 72), 1f))
                e.Graphics.DrawPath(pen, path);

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class NewtonDarkMenuColorTable : ProfessionalColorTable
    {
        private readonly Color bg = Color.FromArgb(30, 30, 30);
        private readonly Color hover = Color.FromArgb(55, 55, 55);
        private readonly Color border = Color.FromArgb(72, 72, 72);
        public override Color MenuStripGradientBegin => bg;
        public override Color MenuStripGradientEnd => bg;
        public override Color ToolStripDropDownBackground => bg;
        public override Color MenuItemSelected => hover;
        public override Color MenuItemBorder => border;
        public override Color MenuItemSelectedGradientBegin => hover;
        public override Color MenuItemSelectedGradientEnd => hover;
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(40, 40, 40);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(40, 40, 40);
        public override Color ImageMarginGradientBegin => bg;
        public override Color ImageMarginGradientMiddle => bg;
        public override Color ImageMarginGradientEnd => bg;
        public override Color ToolStripBorder => border;
    }
    public partial class NewtonForm : Form
    {
        private static readonly Color BgDark = Color.FromArgb(14, 14, 14);
        private static readonly Color BgPanel = Color.FromArgb(22, 22, 22);
        private static readonly Color BgCard = Color.FromArgb(30, 30, 30);
        private static readonly Color TextMain = Color.FromArgb(245, 245, 245);
        private static readonly Color TextDim = Color.FromArgb(155, 155, 155);
        private static readonly Color Border = Color.FromArgb(68, 68, 68);
        private static readonly Color Axis = Color.FromArgb(110, 110, 110);
        private static readonly Color Curve = Color.FromArgb(235, 235, 235);
        private readonly TextBox txtA = new();
        private readonly TextBox txtB = new();
        private readonly TextBox txtEps = new();
        private readonly TextBox txtFunction = new();
        private readonly Label lblRoot = new();
        private readonly Label lblFx = new();
        private readonly Label lblStatus = new();
        private readonly Label lblStep = new();
        private readonly ListBox lstSteps = new();
        private readonly Panel graphPanel = new();
        private Func<double, double>? currentFunction;
        private Func<double, (double Value, double First, double Second)>? currentEvaluation;
        private double graphA;
        private double graphB;
        private double minimumX;
        private double minimumY;
        private bool hasResult;
        private bool minimumAtBoundary;
        private int displayDecimals = 3;
        private readonly List<(double x, double y)> minimumPoints = new();
        private readonly List<(double x, double y, double nextX, double nextY)> newtonSteps = new();
        private double initialGuess;
        private int stepViewIndex = -1;
        public NewtonForm()
        {
            InitializeComponent();
            Text = "Метод Ньютона: поиск минимума";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Maximized;
            Bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
            BackColor = BgDark;
            ForeColor = TextMain;
            Font = new Font("Segoe UI", 10F);
            KeyPreview = true;
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                    Close();
            };
            BuildUi();
        }
        private void BuildUi()
        {
            SuspendLayout();
            var leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 290,
                BackColor = Color.FromArgb(18, 18, 18),
                AutoScroll = true
            };
            leftPanel.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(58, 58, 58), 1f);
                e.Graphics.DrawLine(pen, leftPanel.Width - 1, 0,
                    leftPanel.Width - 1, leftPanel.Height);
            };
            var brand = new Label
            {
                Text = "NEONIX",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 18),
                Size = new Size(290, 42)
            };
            leftPanel.Controls.Add(brand);
            var separator = new Panel
            {
                BackColor = Color.FromArgb(62, 62, 62),
                Location = new Point(30, 76),
                Size = new Size(230, 1)
            };
            leftPanel.Controls.Add(separator);
            var paramsTitle = new Label
            {
                Text = "ПАРАМЕТРЫ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(205, 205, 205),
                BackColor = Color.Transparent,
                Location = new Point(30, 98),
                AutoSize = true
            };
            leftPanel.Controls.Add(paramsTitle);
            var paramsCard = new NewtonRoundedPanel
            {
                Radius = 14,
                BorderColor = Border,
                BackColor = BgCard,
                Location = new Point(30, 122),
                Size = new Size(230, 320)
            };
            leftPanel.Controls.Add(paramsCard);
            txtA.Text = "-5";
            txtB.Text = "5";
            txtEps.Text = "0,001";
            txtFunction.Text = "x^2 - 4x + 3";
            AddInput(paramsCard, "a", txtA, 18, 20, 194);
            AddInput(paramsCard, "b", txtB, 18, 94, 194);
            AddInput(paramsCard, "e", txtEps, 18, 168, 194);
            AddInput(paramsCard, "f(x)", txtFunction, 18, 242, 194);


            var actionsTitle = new Label
            {
                Text = "ДЕЙСТВИЯ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(205, 205, 205),
                BackColor = Color.Transparent,
                Location = new Point(30, 466),
                AutoSize = true
            };
            leftPanel.Controls.Add(actionsTitle);

            var btnCalculate = CreateActionButton("РАССЧИТАТЬ", 30, 490);
            var btnClear = CreateActionButton("ОЧИСТИТЬ", 30, 540);
            var btnMenu = CreateActionButton("МЕНЮ", 30, 590);
            btnCalculate.Click += (_, _) => CalculateMinimum();
            btnClear.Click += (_, _) => ClearAll();
            btnMenu.Click += (_, _) => Close();
            leftPanel.Controls.Add(btnCalculate);
            leftPanel.Controls.Add(btnClear);
            leftPanel.Controls.Add(btnMenu);

            var stepsTitle = new Label
            {
                Text = "ШАГИ ВЫЧИСЛЕНИЯ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(205, 205, 205),
                BackColor = Color.Transparent,
                Location = new Point(30, 650),
                AutoSize = true
            };
            leftPanel.Controls.Add(stepsTitle);

            lstSteps.Location = new Point(30, 674);
            lstSteps.Size = new Size(230, 202);
            lstSteps.BackColor = Color.FromArgb(30, 30, 30);
            lstSteps.ForeColor = TextMain;
            lstSteps.BorderStyle = BorderStyle.FixedSingle;
            lstSteps.Font = new Font("Segoe UI", 8.5F);
            lstSteps.IntegralHeight = false;
            lstSteps.HorizontalScrollbar = true;
            lstSteps.SelectionMode = SelectionMode.One;
            lstSteps.DrawMode = DrawMode.OwnerDrawFixed;
            lstSteps.ItemHeight = 34;
            lstSteps.DrawItem += StepsList_DrawItem;
            lstSteps.SelectedIndexChanged += StepsList_SelectedIndexChanged;
            leftPanel.Controls.Add(lstSteps);

            var hintCard = new NewtonRoundedPanel
            {
                Radius = 14,
                BorderColor = Border,
                BackColor = BgCard,
                Location = new Point(30, 892),
                Size = new Size(230, 112)
            };
            var hint = new Label
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                Text = "Метод Ньютона для поиска минимума\nxₙ₊₁ = xₙ − f′(xₙ) / f″(xₙ)\n\nEsc — меню",
                Font = new Font("Segoe UI", 9F),
                ForeColor = TextDim,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
            hintCard.Controls.Add(hint);
            leftPanel.Controls.Add(hintCard);
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88,
                BackColor = BgPanel
            };
            headerPanel.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(65, 65, 65), 1f);
                e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1,
                    headerPanel.Width, headerPanel.Height - 1);
            };

            var menuStrip = new MenuStrip
            {
                Dock = DockStyle.Top,
                Height = 30,
                BackColor = BgPanel,
                ForeColor = TextMain,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                GripStyle = ToolStripGripStyle.Hidden,
                Padding = new Padding(8, 0, 0, 0),
                Renderer = new ToolStripProfessionalRenderer(new NewtonDarkMenuColorTable())
            };

            var actionsMenu = new ToolStripMenuItem("ДЕЙСТВИЯ")
            {
                ForeColor = TextMain,
                BackColor = BgPanel
            };
            var calculateItem = new ToolStripMenuItem("Рассчитать")
            {
                ForeColor = TextMain,
                BackColor = BgCard
            };
            var clearItem = new ToolStripMenuItem("Очистить")
            {
                ForeColor = TextMain,
                BackColor = BgCard
            };
            var menuItem = new ToolStripMenuItem("МЕНЮ")
            {
                ForeColor = TextMain,
                BackColor = BgCard
            };

            calculateItem.Click += (_, _) => CalculateMinimum();
            clearItem.Click += (_, _) => ClearAll();
            menuItem.Click += (_, _) => Close();

            actionsMenu.DropDownItems.Add(calculateItem);
            actionsMenu.DropDownItems.Add(clearItem);
            actionsMenu.DropDownItems.Add(new ToolStripSeparator());
            actionsMenu.DropDownItems.Add(menuItem);
            menuStrip.Items.Add(actionsMenu);

            var pageTitle = new Label
            {
                Text = "МЕТОД НЬЮТОНА",
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = TextMain,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 38)
            };
            headerPanel.Controls.Add(pageTitle);
            headerPanel.Controls.Add(menuStrip);
            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BgDark,
                Padding = new Padding(20, 18, 20, 18),
                ColumnCount = 1,
                RowCount = 2
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            var graphCard = new NewtonRoundedPanel
            {
                Radius = 16,
                BorderColor = Border,
                BackColor = BgCard,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 14),
                Padding = new Padding(12)
            };
            var graphHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 34,
                BackColor = BgCard
            };
            var graphTitle = new Label
            {
                Text = "ГРАФИК ФУНКЦИИ",
                Dock = DockStyle.Left,
                Width = 190,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(215, 215, 215),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 0, 0)
            };
            var stepStatusPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 190,
                BackColor = Color.Transparent
            };
            lblStep.Text = "Пошаговый просмотр: —";
            lblStep.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblStep.ForeColor = TextDim;
            lblStep.BackColor = Color.Transparent;
            lblStep.TextAlign = ContentAlignment.MiddleRight;
            lblStep.Dock = DockStyle.Fill;
            stepStatusPanel.Controls.Add(lblStep);
            graphHeader.Controls.Add(graphTitle);
            graphHeader.Controls.Add(stepStatusPanel);
            graphPanel.Dock = DockStyle.Fill;
            graphPanel.BackColor = Color.FromArgb(24, 24, 24);
            graphPanel.Paint += GraphPanel_Paint;
            graphPanel.Resize += (_, _) => graphPanel.Invalidate();
            graphCard.Controls.Add(graphPanel);
            graphCard.Controls.Add(graphHeader);
            var resultCard = new NewtonRoundedPanel
            {
                Radius = 14,
                BorderColor = Border,
                BackColor = BgCard,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(18, 10, 18, 10)
            };
            var resultLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 3,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            resultLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AddResultBlock(resultLayout, "МИНИМУМ x", lblRoot, 0);
            AddResultBlock(resultLayout, "ЗНАЧЕНИЕ f(x)", lblFx, 1);
            AddResultBlock(resultLayout, "СОСТОЯНИЕ", lblStatus, 2);
            lblRoot.Text = "—";
            lblFx.Text = "—";
            lblStatus.Text = "Введите a, b, e и f(x), затем нажмите «Рассчитать».";
            lblStep.Text = "Выберите шаг в списке слева после расчёта.";
            lblStatus.ForeColor = TextDim;
            resultCard.Controls.Add(resultLayout);
            content.Controls.Add(graphCard, 0, 0);
            content.Controls.Add(resultCard, 0, 1);
            Controls.Add(content);
            Controls.Add(headerPanel);
            Controls.Add(leftPanel);
            ResumeLayout(true);
        }
        private NewtonActionButton CreateActionButton(string text, int x, int y)
        {
            return new NewtonActionButton
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(38, 38, 38),
                Location = new Point(x, y),
                Size = new Size(230, 40)
            };
        }

        private void AddInput(Control parent, string labelText, TextBox box,
            int x, int y, int width)
        {
            var label = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(215, 215, 215),
                BackColor = Color.Transparent,
                Location = new Point(x, y),
                AutoSize = true
            };
            box.Location = new Point(x, y + 24);
            box.Size = new Size(width, 29);
            box.Font = new Font("Segoe UI", 10.5F);
            box.BackColor = Color.FromArgb(18, 18, 18);
            box.ForeColor = TextMain;
            box.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(label);
            parent.Controls.Add(box);
        }
        private void AddResultBlock(TableLayoutPanel panel, string caption,
            Label valueLabel, int column)
        {
            var captionLabel = new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = TextDim,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.BottomLeft
            };
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            valueLabel.ForeColor = TextMain;
            valueLabel.BackColor = Color.Transparent;
            valueLabel.TextAlign = ContentAlignment.TopLeft;
            valueLabel.AutoEllipsis = true;
            panel.Controls.Add(captionLabel, column, 0);
            panel.Controls.Add(valueLabel, column, 1);
        }
        private void CalculateMinimum()
        {
            hasResult = false;
            currentFunction = null;
            currentEvaluation = null;
            minimumPoints.Clear();
            newtonSteps.Clear();
            minimumAtBoundary = false;
            stepViewIndex = -1;
            lstSteps.Items.Clear();
            lblStep.Text = "Выберите шаг в списке слева после расчёта.";
            lblRoot.Text = "—";
            lblFx.Text = "—";
            lblStatus.Text = "Выполняется расчёт...";
            lblStatus.ForeColor = TextDim;
            graphPanel.Invalidate();

            try
            {
                if (!TryParseNumber(txtA.Text, out double a) || !double.IsFinite(a))
                    throw new ArgumentException("Параметр a должен быть конечным вещественным числом.");

                if (!TryParseNumber(txtB.Text, out double b) || !double.IsFinite(b))
                    throw new ArgumentException("Параметр b должен быть конечным вещественным числом.");

                if (!TryParseNumber(txtEps.Text, out double eps) ||
                    !double.IsFinite(eps) || eps <= 0.0)
                    throw new ArgumentException("Точность e должна быть конечным числом больше нуля.");

                if (a >= b)
                    throw new ArgumentException("Должно выполняться условие a < b.");

                double intervalLength = b - a;
                if (!double.IsFinite(intervalLength) || intervalLength <= 0.0)
                    throw new ArgumentException("Длина интервала должна быть конечным положительным числом.");

                if (string.IsNullOrWhiteSpace(txtFunction.Text))
                    throw new ArgumentException("Введите формулу f(x).");

                displayDecimals = GetDecimalsFromEpsilon(eps);

                var parser = new NewtonExpressionParser(txtFunction.Text);
                currentEvaluation = parser.EvaluateWithDerivatives;
                currentFunction = parser.Evaluate;
                graphA = a;
                graphB = b;

                const int scanSegments = 800;
                double scanStep = intervalLength / scanSegments;
                if (!double.IsFinite(scanStep) || scanStep <= 0.0)
                    throw new ArgumentException("Не удалось разбить интервал на точки для анализа функции.");

                var candidates = new List<(
                    double x,
                    double y,
                    bool boundary,
                    double startX,
                    List<(double x, double y, double nextX, double nextY)> steps)>();

                // Проверяем концы отрезка: минимум может находиться на его границе.
                if (TryEvaluateFunction(a, out double fa) &&
                    TryEvaluateFunction(Math.Min(b, a + scanStep), out double nearA))
                {
                    double allowance = 1e-12 * Math.Max(1.0, Math.Max(Math.Abs(fa), Math.Abs(nearA)));
                    if (fa <= nearA + allowance)
                    {
                        candidates.Add((a, fa, true, a, new()));
                    }
                }

                if (TryEvaluateFunction(b, out double fb) &&
                    TryEvaluateFunction(Math.Max(a, b - scanStep), out double nearB))
                {
                    double allowance = 1e-12 * Math.Max(1.0, Math.Max(Math.Abs(fb), Math.Abs(nearB)));
                    if (fb <= nearB + allowance)
                    {
                        candidates.Add((b, fb, true, b, new()));
                    }
                }

                // Ищем интервалы, в которых f'(x) меняет знак с минуса на плюс.
                // Такой переход указывает на локальный минимум.
                var derivativeSamples = new List<(double x, double derivative)>();
                for (int i = 0; i <= scanSegments; i++)
                {
                    double x = a + scanStep * i;
                    if (TryEvaluateJet(x, out var value))
                        derivativeSamples.Add((x, value.First));
                }

                void TryAddInteriorMinimum(double left, double right)
                {
                    if (TryRunNewton(
                        left,
                        right,
                        eps,
                        out double minimumCandidateX,
                        out double minimumCandidateY,
                        out double startX,
                        out var steps))
                    {
                        candidates.Add((
                            minimumCandidateX,
                            minimumCandidateY,
                            false,
                            startX,
                            steps));
                    }
                }

                for (int i = 1; i < derivativeSamples.Count; i++)
                {
                    var leftSample = derivativeSamples[i - 1];
                    var rightSample = derivativeSamples[i];

                    // Не объединяем точки, если между ними есть большой разрыв
                    // (например, около разрыва функции).
                    if (rightSample.x - leftSample.x > scanStep * 1.6)
                        continue;

                    if (leftSample.derivative < 0.0 && rightSample.derivative > 0.0)
                    {
                        TryAddInteriorMinimum(leftSample.x, rightSample.x);
                    }
                    else if (leftSample.derivative < 0.0 &&
                             rightSample.derivative == 0.0 &&
                             i + 1 < derivativeSamples.Count)
                    {
                        var nextSample = derivativeSamples[i + 1];

                        // Если производная точно равна нулю в узле сетки,
                        // проверяем знак справа. Так не принимаем за минимум
                        // стационарную точку перегиба, где знак не меняется.
                        if (nextSample.x - rightSample.x <= scanStep * 1.6 &&
                            nextSample.derivative > 0.0)
                        {
                            TryAddInteriorMinimum(leftSample.x, rightSample.x);
                        }
                    }
                }

                if (candidates.Count == 0)
                {
                    throw new InvalidOperationException(
                        "На интервале [a; b] не удалось найти локальный минимум. " +
                        "Проверьте формулу и границы интервала. Для метода Ньютона " +
                        "в окрестности минимума должна существовать вторая производная.");
                }

                var selected = candidates
                    .OrderBy(candidate => candidate.y)
                    .ThenBy(candidate => candidate.x)
                    .First();

                minimumX = selected.x;
                minimumY = selected.y;
                minimumAtBoundary = selected.boundary;
                initialGuess = selected.startX;

                newtonSteps.Clear();
                newtonSteps.AddRange(selected.steps);
                stepViewIndex = -1;

                ShowResult();
            }
            catch (Exception ex)
            {
                minimumPoints.Clear();
                newtonSteps.Clear();
                hasResult = false;
                stepViewIndex = -1;
                lstSteps.Items.Clear();
                lblStep.Text = "Шаги не рассчитаны.";
                lblRoot.Text = "—";
                lblFx.Text = "—";
                lblStatus.Text = ex.Message;
                lblStatus.ForeColor = Color.FromArgb(220, 180, 180);
                graphPanel.Invalidate();

                MessageBox.Show(
                    ex.Message,
                    "Ошибка входных данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private bool TryRunNewton(
            double left,
            double right,
            double eps,
            out double resultX,
            out double resultY,
            out double startX,
            out List<(double x, double y, double nextX, double nextY)> resultSteps)
        {
            resultX = double.NaN;
            resultY = double.NaN;
            startX = double.NaN;
            resultSteps = new();

            double width = right - left;
            if (!double.IsFinite(width) || width <= 0.0)
                return false;

            double[] seeds =
            {
                left + width * 0.25,
                left + width * 0.50,
                left + width * 0.75
            };

            bool found = false;

            foreach (double seed in seeds)
            {
                if (!TryRunNewtonFromSeed(
                    left,
                    right,
                    seed,
                    eps,
                    out double candidateX,
                    out double candidateY,
                    out var candidateSteps))
                {
                    continue;
                }

                if (!found || candidateY < resultY)
                {
                    found = true;
                    resultX = candidateX;
                    resultY = candidateY;
                    startX = seed;
                    resultSteps = candidateSteps;
                }
            }

            return found;
        }

        private bool TryRunNewtonFromSeed(
            double left,
            double right,
            double start,
            double eps,
            out double resultX,
            out double resultY,
            out List<(double x, double y, double nextX, double nextY)> steps)
        {
            resultX = double.NaN;
            resultY = double.NaN;
            steps = new();

            double x = start;
            double currentLeft = left;
            double currentRight = right;

            const int maxIterations = 200;

            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                if (!TryEvaluateJet(x, out var current))
                    return false;

                // Формула метода Ньютона для поиска экстремума:
                // x(n+1) = x(n) - f'(x(n)) / f''(x(n)).
                if (current.Second == 0.0)
                {
                    // Например, f(x) = x^4: в точке минимума f''(x) = 0.
                    // Если первая производная также равна нулю, переход
                    // f' от минуса к плюсу уже подтвердил локальный минимум.
                    if (current.First == 0.0)
                    {
                        resultX = x;
                        resultY = current.Value;
                        return true;
                    }

                    return false;
                }

                if (current.Second < 0.0)
                    return false;

                double correction = current.First / current.Second;
                if (!double.IsFinite(correction))
                    return false;

                if (Math.Abs(correction) <= eps &&
                    currentRight - currentLeft <= eps)
                {
                    resultX = x;
                    resultY = current.Value;
                    return true;
                }

                double alpha = 1.0;
                bool accepted = false;
                double nextX = double.NaN;
                (double Value, double First, double Second) next = default;

                // Уменьшаем шаг Ньютона, если полный шаг выходит за скобку
                // или увеличивает значение функции.
                for (int attempt = 0; attempt < 60; attempt++)
                {
                    nextX = x - alpha * correction;

                    if (!double.IsFinite(nextX) ||
                        nextX < currentLeft ||
                        nextX > currentRight ||
                        nextX == x)
                    {
                        alpha *= 0.5;
                        continue;
                    }

                    if (!TryEvaluateJet(nextX, out next))
                    {
                        alpha *= 0.5;
                        continue;
                    }

                    double allowance = 1e-12 * Math.Max(1.0, Math.Abs(current.Value));
                    if (next.Value <= current.Value + allowance)
                    {
                        accepted = true;
                        break;
                    }

                    alpha *= 0.5;
                }

                if (!accepted)
                    return false;

                steps.Add((x, current.Value, nextX, next.Value));

                double movement = Math.Abs(nextX - x);

                if (next.First < 0.0)
                    currentLeft = nextX;
                else if (next.First > 0.0)
                    currentRight = nextX;
                else if (next.Second >= 0.0)
                {
                    resultX = nextX;
                    resultY = next.Value;
                    return true;
                }

                x = nextX;

                if (movement <= eps && next.Second > 0.0)
                {
                    double nextCorrection = next.First / next.Second;
                    if (double.IsFinite(nextCorrection) &&
                        Math.Abs(nextCorrection) <= eps &&
                        currentRight - currentLeft <= eps)
                    {
                        resultX = x;
                        resultY = next.Value;
                        return true;
                    }
                }
            }

            return false;
        }

        private bool TryEvaluateFunction(double x, out double value)
        {
            try
            {
                if (currentFunction == null)
                    throw new InvalidOperationException("Функция не задана.");

                value = currentFunction(x);
                return double.IsFinite(value);
            }
            catch
            {
                value = double.NaN;
                return false;
            }
        }

        private bool TryEvaluateJet(
            double x,
            out (double Value, double First, double Second) result)
        {
            try
            {
                if (currentEvaluation == null)
                    throw new InvalidOperationException("Функция не задана.");

                result = currentEvaluation(x);
                return double.IsFinite(result.Value) &&
                       double.IsFinite(result.First) &&
                       double.IsFinite(result.Second);
            }
            catch
            {
                result = default;
                return false;
            }
        }

        private static int GetDecimalsFromEpsilon(double eps)
        {
            if (eps >= 1.0)
                return 0;

            int decimals = (int)Math.Ceiling(-Math.Log10(eps));
            return Math.Clamp(decimals, 0, 12);
        }

        private string FormatByEpsilon(double value)
        {
            double zeroThreshold = 0.5 * Math.Pow(10.0, -displayDecimals);

            if (Math.Abs(value) < zeroThreshold)
                value = 0.0;

            return value.ToString(
                "F" + displayDecimals,
                CultureInfo.GetCultureInfo("ru-RU"));
        }

        private void ShowResult()
        {
            hasResult = true;
            minimumPoints.Clear();
            minimumPoints.Add((minimumX, minimumY));
            lblRoot.Text = FormatByEpsilon(minimumX);
            lblFx.Text = FormatByEpsilon(minimumY);

            if (minimumAtBoundary)
            {
                lblStatus.Text = "Минимум находится на границе интервала.";
            }
            else if (newtonSteps.Count > 0)
            {
                lblStatus.Text = "Минимум найден. Выберите итерацию в списке слева, чтобы увидеть её на графике.";
            }
            else
            {
                lblStatus.Text = "Минимум найден с заданной точностью.";
            }

            lblStatus.ForeColor = Color.FromArgb(220, 220, 220);
            PopulateStepList();
            graphPanel.Invalidate();
        }

        private void PopulateStepList()
        {
            lstSteps.BeginUpdate();
            lstSteps.Items.Clear();

            if (!hasResult)
            {
                lstSteps.EndUpdate();
                return;
            }

            if (minimumAtBoundary)
            {
                lstSteps.Items.Add($"Минимум на границе\n x = {FormatByEpsilon(minimumX)}");
            }
            else if (newtonSteps.Count == 0)
            {
                lstSteps.Items.Add($"Минимум найден\n x = {FormatByEpsilon(minimumX)}");
            }
            else
            {
                var first = newtonSteps[0];
                lstSteps.Items.Add($"СТАРТ  x₀ = {FormatByEpsilon(first.x)}\nf(x₀) = {FormatByEpsilon(first.y)}");

                for (int i = 0; i < newtonSteps.Count; i++)
                {
                    var step = newtonSteps[i];
                    lstSteps.Items.Add($"ШАГ {i + 1}  x₍{i + 1}₎ = {FormatByEpsilon(step.nextX)}\nf(x₍{i + 1}₎) = {FormatByEpsilon(step.nextY)}");
                }
            }

            lstSteps.EndUpdate();
            if (lstSteps.Items.Count > 0)
                lstSteps.SelectedIndex = 0;
        }

        private void StepsList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!hasResult || lstSteps.SelectedIndex < 0)
                return;

            int selected = lstSteps.SelectedIndex;
            if (newtonSteps.Count == 0)
            {
                stepViewIndex = -1;
                lblStep.Text = minimumAtBoundary
                    ? "Минимум на границе интервала"
                    : "Найденная точка минимума";
            }
            else if (selected == 0)
            {
                stepViewIndex = -1;
                lblStep.Text = "Начальное приближение x₀";
            }
            else
            {
                stepViewIndex = Math.Min(selected - 1, newtonSteps.Count - 1);
                lblStep.Text = $"Выбран шаг {selected} из {newtonSteps.Count}";
            }

            graphPanel.Invalidate();
        }

        private void StepsList_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstSteps.Items.Count)
                return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color background = selected
                ? Color.FromArgb(65, 65, 65)
                : Color.FromArgb(30, 30, 30);
            Color foreground = selected ? Color.White : Color.FromArgb(215, 215, 215);

            using (var brush = new SolidBrush(background))
                e.Graphics.FillRectangle(brush, e.Bounds);

            string text = Convert.ToString(lstSteps.Items[e.Index]) ?? string.Empty;
            TextRenderer.DrawText(
                e.Graphics,
                text,
                lstSteps.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 3, e.Bounds.Width - 14, e.Bounds.Height - 6),
                foreground,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.WordBreak |
                TextFormatFlags.EndEllipsis);

            if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
                e.DrawFocusRectangle();
        }

        private void ClearAll()
        {
            txtA.Clear();
            txtB.Clear();
            txtEps.Clear();
            txtFunction.Clear();
            lblRoot.Text = "—";
            lblFx.Text = "—";
            lblStatus.Text = "Данные очищены.";
            lblStatus.ForeColor = TextDim;
            currentFunction = null;
            currentEvaluation = null;
            minimumPoints.Clear();
            newtonSteps.Clear();
            hasResult = false;
            minimumAtBoundary = false;
            stepViewIndex = -1;
            lstSteps.Items.Clear();
            lblStep.Text = "Выберите шаг в списке слева после расчёта.";
            graphPanel.Invalidate();
            txtA.Focus();
        }

        private static bool TryParseNumber(string text, out double value)
        {
            text = (text ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out value);
        }
        private void GraphPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.Clear(Color.FromArgb(24, 24, 24));

            if (currentFunction == null || graphB <= graphA)
            {
                using var emptyFont = new Font("Segoe UI", 11F);
                TextRenderer.DrawText(g,
                    "После расчёта здесь будет построен график f(x).",
                    emptyFont, graphPanel.ClientRectangle, TextDim,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            int leftPad = 58, rightPad = 20, topPad = 18, bottomPad = 42;
            var plot = new Rectangle(
                leftPad,
                topPad,
                Math.Max(1, graphPanel.ClientSize.Width - leftPad - rightPad),
                Math.Max(1, graphPanel.ClientSize.Height - topPad - bottomPad));
            if (plot.Width < 20 || plot.Height < 20) return;

            const int samples = 1200;
            var points = new List<(double x, double y)>();
            for (int i = 0; i <= samples; i++)
            {
                double x = graphA + (graphB - graphA) * i / samples;
                if (!TryEvaluateFunction(x, out double y))
                    continue;
                points.Add((x, y));
            }
            if (points.Count < 2) return;

            var sortedY = points.Select(p => p.y).OrderBy(v => v).ToArray();
            double rawMinY = sortedY[0];
            double rawMaxY = sortedY[^1];
            int lowIndex = Math.Clamp((int)(sortedY.Length * 0.02), 0, sortedY.Length - 1);
            int highIndex = Math.Clamp((int)(sortedY.Length * 0.98), 0, sortedY.Length - 1);
            double centralMinY = sortedY[lowIndex];
            double centralMaxY = sortedY[highIndex];
            double rawRange = rawMaxY - rawMinY;
            double centralRange = centralMaxY - centralMinY;
            double minY, maxY;

            if (centralRange > 1e-12 && rawRange > centralRange * 4.0)
            {
                minY = centralMinY;
                maxY = centralMaxY;
            }
            else
            {
                minY = rawMinY;
                maxY = rawMaxY;
            }

            if (hasResult)
            {
                foreach (var point in minimumPoints)
                {
                    minY = Math.Min(minY, point.y);
                    maxY = Math.Max(maxY, point.y);
                }
            }

            if (minY > 0) minY = 0;
            if (maxY < 0) maxY = 0;
            if (Math.Abs(maxY - minY) < 1e-12)
            {
                minY -= 1;
                maxY += 1;
            }
            else
            {
                double margin = (maxY - minY) * 0.08;
                minY -= margin;
                maxY += margin;
            }

            float MapX(double x) => plot.Left + (float)((x - graphA) / (graphB - graphA) * plot.Width);
            float MapY(double y) => plot.Bottom - (float)((y - minY) / (maxY - minY) * plot.Height);

            using var borderPen = new Pen(Color.FromArgb(68, 68, 68));
            using var axisPen = new Pen(Axis, 1.2f);
            using var curvePen = new Pen(Curve, 2f);
            using var textBrush = new SolidBrush(Color.FromArgb(205, 205, 205));
            using var smallFont = new Font("Segoe UI", 8F);
            g.DrawRectangle(borderPen, plot);

            if (graphA <= 0 && graphB >= 0)
                g.DrawLine(axisPen, MapX(0), plot.Top, MapX(0), plot.Bottom);
            if (minY <= 0 && maxY >= 0)
                g.DrawLine(axisPen, plot.Left, MapY(0), plot.Right, MapY(0));

            var curveState = g.Save();
            g.SetClip(plot);
            PointF? previousPoint = null;
            double? previousY = null;
            double visibleRange = Math.Max(1e-12, maxY - minY);
            foreach (var point in points)
            {
                if (point.y < minY || point.y > maxY)
                {
                    previousPoint = null;
                    previousY = null;
                    continue;
                }

                var currentPoint = new PointF(MapX(point.x), MapY(point.y));
                if (previousPoint.HasValue && previousY.HasValue)
                {
                    double valueJump = Math.Abs(point.y - previousY.Value);
                    float pixelJump = Math.Abs(currentPoint.Y - previousPoint.Value.Y);
                    if (valueJump <= visibleRange * 0.45 && pixelJump <= plot.Height * 0.45f)
                        g.DrawLine(curvePen, previousPoint.Value, currentPoint);
                }
                previousPoint = currentPoint;
                previousY = point.y;
            }
            g.Restore(curveState);

            // Показываем переходы до выбранной пользователем итерации.
            var stepsState = g.Save();
            g.SetClip(plot);
            using var stepPen = new Pen(Color.FromArgb(170, 120, 185, 235), 1.6f)
            {
                DashStyle = DashStyle.Dash
            };
            using var stepBrush = new SolidBrush(Color.FromArgb(225, 130, 190, 240));
            using var currentBrush = new SolidBrush(Color.FromArgb(255, 245, 245, 245));
            using var currentOutline = new Pen(Color.FromArgb(115, 190, 245), 2f);

            if (hasResult && newtonSteps.Count > 0 && stepViewIndex < 0 &&
                TryEvaluateFunction(initialGuess, out double initialY))
            {
                float ix = MapX(initialGuess);
                float iy = MapY(initialY);
                if (ix >= plot.Left && ix <= plot.Right && iy >= plot.Top && iy <= plot.Bottom)
                {
                    g.FillEllipse(currentBrush, ix - 5, iy - 5, 10, 10);
                    g.DrawEllipse(currentOutline, ix - 7, iy - 7, 14, 14);
                    g.DrawString("x₀", smallFont, currentBrush, ix + 8, iy - 20);
                }
            }

            for (int i = 0; i < newtonSteps.Count && i <= stepViewIndex; i++)
            {
                var step = newtonSteps[i];
                if (step.x < graphA || step.x > graphB ||
                    step.nextX < graphA || step.nextX > graphB ||
                    step.y < minY || step.y > maxY ||
                    step.nextY < minY || step.nextY > maxY)
                    continue;

                float sx = MapX(step.x);
                float sy = MapY(step.y);
                float nx = MapX(step.nextX);
                float ny = MapY(step.nextY);
                g.DrawLine(stepPen, sx, sy, nx, ny);
                g.FillEllipse(stepBrush, sx - 3, sy - 3, 6, 6);
                g.FillEllipse(stepBrush, nx - 3, ny - 3, 6, 6);

                if (i == stepViewIndex)
                {
                    g.FillEllipse(currentBrush, nx - 5, ny - 5, 10, 10);
                    g.DrawEllipse(currentOutline, nx - 8, ny - 8, 16, 16);
                    g.DrawString($"x₍{i + 1}₎", smallFont, currentBrush, nx + 8, ny - 20);
                }
            }
            g.Restore(stepsState);

            bool showFinalMinimum = hasResult &&
                (newtonSteps.Count == 0 || stepViewIndex >= newtonSteps.Count - 1);
            if (showFinalMinimum)
            {
                foreach (var point in minimumPoints)
                {
                    float mx = MapX(point.x);
                    float my = MapY(point.y);
                    if (mx < plot.Left || mx > plot.Right || my < plot.Top || my > plot.Bottom)
                        continue;

                    using var minBrush = new SolidBrush(Color.White);
                    using var minOutline = new Pen(Color.FromArgb(125, 190, 245), 2f);
                    g.FillEllipse(minBrush, mx - 5, my - 5, 10, 10);
                    g.DrawEllipse(minOutline, mx - 8, my - 8, 16, 16);
                    g.DrawString($"x_min ≈ {FormatByEpsilon(point.x)}", smallFont,
                        minBrush, Math.Min(mx + 8, plot.Right - 110), Math.Max(plot.Top, my - 22));
                }
            }

            g.DrawString(graphA.ToString("G5"), smallFont, textBrush, plot.Left - 4, plot.Bottom + 8);
            string bText = graphB.ToString("G5");
            var bSize = g.MeasureString(bText, smallFont);
            g.DrawString(bText, smallFont, textBrush, plot.Right - bSize.Width, plot.Bottom + 8);
            g.DrawString(maxY.ToString("G5"), smallFont, textBrush, 4, plot.Top - 4);
            g.DrawString(minY.ToString("G5"), smallFont, textBrush, 4, plot.Bottom - 12);
        }
    }
    internal sealed class NewtonExpressionParser
    {
        private readonly string expression;

        public NewtonExpressionParser(string expression)
        {
            this.expression = expression ?? throw new ArgumentNullException(nameof(expression));
        }

        public double Evaluate(double x) => EvaluateWithDerivatives(x).Value;

        public (double Value, double First, double Second) EvaluateWithDerivatives(double x)
        {
            var parser = new Parser(expression, x);
            Jet result = parser.ParseExpression();
            parser.SkipSpaces();

            if (!parser.End)
                throw new FormatException($"Неожиданный символ в формуле: '{parser.Current}'.");

            return (result.Value, result.First, result.Second);
        }

        private readonly struct Jet
        {
            public double Value { get; }
            public double First { get; }
            public double Second { get; }

            public Jet(double value, double first, double second)
            {
                Value = value;
                First = first;
                Second = second;
            }

            public static Jet Constant(double value) => new(value, 0.0, 0.0);
            public static Jet Variable(double value) => new(value, 1.0, 0.0);

            public static Jet operator +(Jet a, Jet b) =>
                new(a.Value + b.Value, a.First + b.First, a.Second + b.Second);

            public static Jet operator -(Jet a, Jet b) =>
                new(a.Value - b.Value, a.First - b.First, a.Second - b.Second);

            public static Jet operator -(Jet a) =>
                new(-a.Value, -a.First, -a.Second);

            public static Jet operator *(Jet a, Jet b) =>
                new(
                    a.Value * b.Value,
                    a.First * b.Value + a.Value * b.First,
                    a.Second * b.Value + 2.0 * a.First * b.First + a.Value * b.Second);

            public static Jet operator /(Jet a, Jet b)
            {
                if (Math.Abs(b.Value) < 1e-300)
                    throw new DivideByZeroException("Деление на ноль в формуле.");

                double inverse = 1.0 / b.Value;
                double inverseFirst = -b.First / (b.Value * b.Value);
                double inverseSecond =
                    2.0 * b.First * b.First / (b.Value * b.Value * b.Value) -
                    b.Second / (b.Value * b.Value);

                return a * new Jet(inverse, inverseFirst, inverseSecond);
            }
        }

        private static Jet Compose(Jet argument, double value, double first, double second)
        {
            return new Jet(
                value,
                first * argument.First,
                second * argument.First * argument.First + first * argument.Second);
        }

        private static Jet Power(Jet basis, Jet exponent)
        {
            double value = Math.Pow(basis.Value, exponent.Value);

            if (exponent.First == 0.0 && exponent.Second == 0.0)
            {
                double n = exponent.Value;
                double firstFactor = n == 0.0
                    ? 0.0
                    : n * Math.Pow(basis.Value, n - 1.0);

                double secondFactor = n == 0.0 || n == 1.0
                    ? 0.0
                    : n * (n - 1.0) * Math.Pow(basis.Value, n - 2.0);

                return new Jet(
                    value,
                    firstFactor * basis.First,
                    secondFactor * basis.First * basis.First + firstFactor * basis.Second);
            }

            if (basis.Value <= 0.0)
                throw new ArithmeticException(
                    "Для переменного показателя степени основание должно быть положительным.");

            Jet logarithm = Compose(
                basis,
                Math.Log(basis.Value),
                1.0 / basis.Value,
                -1.0 / (basis.Value * basis.Value));

            Jet exponentTimesLog = exponent * logarithm;
            return Compose(
                exponentTimesLog,
                Math.Exp(exponentTimesLog.Value),
                Math.Exp(exponentTimesLog.Value),
                Math.Exp(exponentTimesLog.Value));
        }

        private sealed class Parser
        {
            private readonly string text;
            private readonly double x;
            private int pos;

            public Parser(string text, double x)
            {
                this.text = text;
                this.x = x;
            }

            public bool End => pos >= text.Length;
            public char Current => End ? '\0' : text[pos];

            public void SkipSpaces()
            {
                while (!End && char.IsWhiteSpace(Current))
                    pos++;
            }

            public Jet ParseExpression()
            {
                Jet value = ParseTerm();

                while (true)
                {
                    SkipSpaces();

                    if (Match('+'))
                        value += ParseTerm();
                    else if (Match('-'))
                        value -= ParseTerm();
                    else
                        break;
                }

                return value;
            }

            private Jet ParseTerm()
            {
                Jet value = ParseUnary();

                while (true)
                {
                    SkipSpaces();

                    if (Match('*'))
                        value *= ParseUnary();
                    else if (Match('/'))
                        value /= ParseUnary();
                    else if (StartsImplicitFactor())
                        value *= ParseUnary();
                    else
                        break;
                }

                return value;
            }

            private bool StartsImplicitFactor()
            {
                SkipSpaces();
                return !End &&
                    (Current == '(' || char.IsLetter(Current) ||
                     char.IsDigit(Current) || Current == '.' || Current == ',');
            }

            // Так -x^2 читается как -(x^2), а степень остаётся правоассоциативной.
            private Jet ParseUnary()
            {
                SkipSpaces();

                if (Match('+'))
                    return ParseUnary();

                if (Match('-'))
                    return -ParseUnary();

                return ParsePower();
            }

            private Jet ParsePower()
            {
                Jet value = ParsePrimary();
                SkipSpaces();

                if (Match('^'))
                    value = Power(value, ParseUnary());

                return value;
            }

            private Jet ParsePrimary()
            {
                SkipSpaces();

                if (Match('('))
                {
                    Jet value = ParseExpression();
                    SkipSpaces();

                    if (!Match(')'))
                        throw new FormatException("Не хватает закрывающей скобки ')'.");

                    return value;
                }

                if (char.IsDigit(Current) || Current == '.' || Current == ',')
                    return ParseNumber();

                if (char.IsLetter(Current))
                {
                    string name = ParseIdentifier().ToLowerInvariant();

                    if (name == "x")
                        return Jet.Variable(x);

                    if (name == "pi")
                        return Jet.Constant(Math.PI);

                    if (name == "e")
                        return Jet.Constant(Math.E);

                    SkipSpaces();

                    if (!Match('('))
                        throw new FormatException($"После функции '{name}' ожидается '('.");

                    Jet argument = ParseExpression();
                    SkipSpaces();

                    if (!Match(')'))
                        throw new FormatException("Не хватает закрывающей скобки ')'.");

                    return name switch
                    {
                        "sin" => Compose(argument,
                            Math.Sin(argument.Value),
                            Math.Cos(argument.Value),
                            -Math.Sin(argument.Value)),

                        "cos" => Compose(argument,
                            Math.Cos(argument.Value),
                            -Math.Sin(argument.Value),
                            -Math.Cos(argument.Value)),

                        "tan" or "tg" => Tan(argument),
                        "sqrt" => Sqrt(argument),
                        "abs" => Abs(argument),
                        "ln" => Logarithm(argument),
                        "log" => Logarithm10(argument),
                        "exp" => Exponential(argument),

                        _ => throw new FormatException($"Неизвестная функция '{name}'.")
                    };
                }

                throw new FormatException(
                    End
                        ? "Неожиданный конец формулы."
                        : $"Неожиданный символ '{Current}' в формуле.");
            }

            private static Jet Tan(Jet argument)
            {
                double value = Math.Tan(argument.Value);
                double cosine = Math.Cos(argument.Value);
                double first = 1.0 / (cosine * cosine);
                double second = 2.0 * value * first;

                return Compose(argument, value, first, second);
            }

            private static Jet Sqrt(Jet argument)
            {
                double value = Math.Sqrt(argument.Value);

                if (value == 0.0)
                {
                    if (argument.First == 0.0 && argument.Second == 0.0)
                        return Jet.Constant(0.0);

                    throw new ArithmeticException(
                        "Производная sqrt(x) не определена в этой точке.");
                }

                double first = 1.0 / (2.0 * value);
                double second = -1.0 / (4.0 * value * value * value);
                return Compose(argument, value, first, second);
            }

            private static Jet Abs(Jet argument)
            {
                if (argument.Value > 0.0)
                    return argument;

                if (argument.Value < 0.0)
                    return -argument;

                if (argument.First > 0.0)
                    throw new ArithmeticException("Функция abs(x) не дифференцируема в этой точке.");

                if (argument.First < 0.0)
                    throw new ArithmeticException("Функция abs(x) не дифференцируема в этой точке.");

                return new Jet(0.0, 0.0, Math.Abs(argument.Second));
            }

            private static Jet Logarithm(Jet argument)
            {
                double value = Math.Log(argument.Value);
                double first = 1.0 / argument.Value;
                double second = -1.0 / (argument.Value * argument.Value);
                return Compose(argument, value, first, second);
            }

            private static Jet Logarithm10(Jet argument)
            {
                double value = Math.Log10(argument.Value);
                double factor = 1.0 / Math.Log(10.0);
                double first = factor / argument.Value;
                double second = -factor / (argument.Value * argument.Value);
                return Compose(argument, value, first, second);
            }

            private static Jet Exponential(Jet argument)
            {
                double value = Math.Exp(argument.Value);
                return Compose(argument, value, value, value);
            }

            private Jet ParseNumber()
            {
                SkipSpaces();
                int start = pos;
                bool hasExponent = false;

                while (!End)
                {
                    char c = Current;

                    if (char.IsDigit(c) || c == '.' || c == ',')
                    {
                        pos++;
                    }
                    else if ((c == 'e' || c == 'E') && !hasExponent)
                    {
                        int exponentStart = pos + 1;

                        if (exponentStart < text.Length &&
                            (text[exponentStart] == '+' || text[exponentStart] == '-'))
                        {
                            exponentStart++;
                        }

                        if (exponentStart < text.Length && char.IsDigit(text[exponentStart]))
                        {
                            hasExponent = true;
                            pos++;

                            if (!End && (Current == '+' || Current == '-'))
                                pos++;
                        }
                        else
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }

                string number = text[start..pos].Replace(',', '.');

                if (!double.TryParse(
                    number,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double value))
                {
                    throw new FormatException($"Некорректное число '{number}'.");
                }

                return Jet.Constant(value);
            }

            private string ParseIdentifier()
            {
                SkipSpaces();
                int start = pos;

                while (!End && char.IsLetter(Current))
                    pos++;

                return text[start..pos];
            }

            private bool Match(char c)
            {
                SkipSpaces();

                if (!End && Current == c)
                {
                    pos++;
                    return true;
                }

                return false;
            }
        }
    }

}