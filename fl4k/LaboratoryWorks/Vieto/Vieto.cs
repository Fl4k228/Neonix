using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace fl4k
{
    public partial class VietoForm : Form
    {
        private static readonly Color BgDark = Color.FromArgb(14, 14, 14);
        private static readonly Color BgPanel = Color.FromArgb(22, 22, 22);
        private static readonly Color BgCard = Color.FromArgb(30, 30, 30);
        private static readonly Color TextMain = Color.FromArgb(245, 245, 245);
        private static readonly Color TextDim = Color.FromArgb(155, 155, 155);

        private readonly TextBox txtA = new();
        private readonly TextBox txtB = new();
        private readonly TextBox txtC = new();

        private readonly Label lblD = new();
        private readonly Label lblX1 = new();
        private readonly Label lblX2 = new();
        private readonly Label lblVieta = new();
        private readonly Label lblStatus = new();

        private double discriminant;
        private double root1;
        private double root2;

        public VietoForm()
        {
            InitializeComponent();

            Text = "Лабораторная работа — Теорема Виета";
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

            var leftPanel = new Panel()
            {
                Dock = DockStyle.Left,
                Width = 290,
                BackColor = Color.FromArgb(18, 18, 18),
                AutoScroll = true
            };

            leftPanel.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(58, 58, 58));
                e.Graphics.DrawLine(pen, leftPanel.Width - 1, 0,
                    leftPanel.Width - 1, leftPanel.Height);
            };

            var brand = new Label()
            {
                Text = "NEONIX",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 18),
                Size = new Size(290, 42)
            };

            var separator = new Panel()
            {
                BackColor = Color.FromArgb(62, 62, 62),
                Location = new Point(30, 76),
                Size = new Size(230, 1)
            };

            var actionsTitle = new Label()
            {
                Text = "ДЕЙСТВИЯ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(205, 205, 205),
                BackColor = Color.Transparent,
                Location = new Point(30, 94),
                AutoSize = true
            };

            var btnCalculate = CreateButton("Рассчитать", 30, 118, 230, 40);
            var btnClear = CreateButton("Очистить", 30, 168, 230, 40);
            var btnBack = CreateButton("Назад", 30, 218, 230, 40);

            btnCalculate.Click += (_, _) => Calculate();
            btnClear.Click += (_, _) => ClearAll();
            btnBack.Click += (_, _) => Close();

            var paramsTitle = new Label()
            {
                Text = "ПАРАМЕТРЫ",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(205, 205, 205),
                BackColor = Color.Transparent,
                Location = new Point(30, 290),
                AutoSize = true
            };

            var paramsCard = new VietoRoundedPanel()
            {
                BackColor = BgCard,
                Location = new Point(30, 314),
                Size = new Size(230, 246)
            };

            txtA.Text = "1";
            txtB.Text = "-5";
            txtC.Text = "6";

            AddInput(paramsCard, "a", txtA, 18, 18, 194);
            AddInput(paramsCard, "b", txtB, 18, 88, 194);
            AddInput(paramsCard, "c", txtC, 18, 158, 194);

            leftPanel.Controls.Add(brand);
            leftPanel.Controls.Add(separator);
            leftPanel.Controls.Add(actionsTitle);
            leftPanel.Controls.Add(btnCalculate);
            leftPanel.Controls.Add(btnClear);
            leftPanel.Controls.Add(btnBack);
            leftPanel.Controls.Add(paramsTitle);
            leftPanel.Controls.Add(paramsCard);

            var headerPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = BgPanel
            };

            headerPanel.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(65, 65, 65));
                e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1,
                    headerPanel.Width, headerPanel.Height - 1);
            };

            var pageTitle = new Label()
            {
                Text = "ТЕОРЕМА ВИЕТА",
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = TextMain,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(22, 8)
            };

            headerPanel.Controls.Add(pageTitle);

            var content = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = BgDark,
                Padding = new Padding(20, 18, 20, 18)
            };

            var resultCard = new VietoRoundedPanel()
            {
                BackColor = BgCard,
                Dock = DockStyle.Top,
                Height = 150,
                Padding = new Padding(18, 10, 18, 10)
            };

            var resultLayout = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 5,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            resultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            resultLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            resultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            AddResultBlock(resultLayout, "ДИСКРИМИНАНТ D", lblD, 0);
            AddResultBlock(resultLayout, "КОРЕНЬ x₁", lblX1, 1);
            AddResultBlock(resultLayout, "КОРЕНЬ x₂", lblX2, 2);
            AddResultBlock(resultLayout, "ПРОВЕРКА ПО ВИЕТУ", lblVieta, 3);
            AddResultBlock(resultLayout, "СОСТОЯНИЕ", lblStatus, 4);

            ResetResultLabels();
            resultCard.Controls.Add(resultLayout);
            content.Controls.Add(resultCard);

            Controls.Add(content);
            Controls.Add(headerPanel);
            Controls.Add(leftPanel);

            ResumeLayout(true);
        }

        private Button CreateButton(string text, int x, int y, int width, int height)
        {
            return new VietoButton()
            {
                Text = text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(38, 38, 38),
                Location = new Point(x, y),
                Size = new Size(width, height)
            };
        }

        private void AddInput(Control parent, string labelText, TextBox box,
            int x, int y, int width)
        {
            var label = new Label()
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
            var captionLabel = new Label()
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

        private void ResetResultLabels()
        {
            lblD.Text = "—";
            lblX1.Text = "—";
            lblX2.Text = "—";
            lblVieta.Text = "—";
            lblStatus.Text = "Введите коэффициенты и нажмите «Рассчитать».";
            lblStatus.ForeColor = TextDim;
        }

        private void Calculate()
        {
            try
            {
                if (!TryParseNumber(txtA.Text, out double a))
                    throw new ArgumentException("Коэффициент a должен быть числом.");
                if (!TryParseNumber(txtB.Text, out double b))
                    throw new ArgumentException("Коэффициент b должен быть числом.");
                if (!TryParseNumber(txtC.Text, out double c))
                    throw new ArgumentException("Коэффициент c должен быть числом.");
                if (Math.Abs(a) < 1e-15)
                    throw new ArgumentException("Коэффициент a не должен быть равен нулю.");

                discriminant = b * b - 4.0 * a * c;

                lblD.Text = FormatNumber(discriminant);

                const double zeroTolerance = 1e-12;

                if (discriminant > zeroTolerance)
                {
                    double sqrtD = Math.Sqrt(discriminant);
                    root1 = (-b - sqrtD) / (2.0 * a);
                    root2 = (-b + sqrtD) / (2.0 * a);
    
                    lblX1.Text = FormatNumber(root1);
                    lblX2.Text = FormatNumber(root2);
                    lblVieta.Text = BuildVietaCheck(a, b, c, root1, root2);
                    lblStatus.Text = "Найдено два действительных корня.";
                }
                else if (Math.Abs(discriminant) <= zeroTolerance)
                {
                    root1 = -b / (2.0 * a);
                    root2 = root1;
    
                    lblX1.Text = FormatNumber(root1);
                    lblX2.Text = FormatNumber(root2);
                    lblVieta.Text = BuildVietaCheck(a, b, c, root1, root2);
                    lblStatus.Text = "Один действительный корень (двукратный).";
                }
                else
                {
                    root1 = root2 = double.NaN;
    
                    lblX1.Text = "нет";
                    lblX2.Text = "нет";
                    lblVieta.Text = "В действительных числах проверка корней невозможна.";
                    lblStatus.Text = "D < 0: действительных корней нет.";
                }

                lblStatus.ForeColor = Color.FromArgb(220, 220, 220);
            }
            catch (Exception ex)
            {
                ResetResultLabels();
                lblStatus.Text = ex.Message;
                lblStatus.ForeColor = Color.FromArgb(220, 180, 180);

                MessageBox.Show(ex.Message, "Ошибка входных данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string BuildVietaCheck(double a, double b, double c,
            double x1, double x2)
        {
            double sumRoots = x1 + x2;
            double productRoots = x1 * x2;
            double expectedSum = -b / a;
            double expectedProduct = c / a;

            return $"x₁+x₂ = {FormatNumber(sumRoots)} = -b/a = {FormatNumber(expectedSum)}; " +
                   $"x₁·x₂ = {FormatNumber(productRoots)} = c/a = {FormatNumber(expectedProduct)}";
        }

        private void ClearAll()
        {
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            ResetResultLabels();
            lblStatus.Text = "Данные очищены.";
            txtA.Focus();
        }

        private static bool TryParseNumber(string text, out double value)
        {
            text = (text ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float,
                CultureInfo.InvariantCulture, out value);
        }

        private static string FormatNumber(double value)
        {
            if (Math.Abs(value) < 1e-12)
                value = 0.0;

            return value.ToString("0.######",
                CultureInfo.GetCultureInfo("ru-RU"));
        }

    }

    internal sealed class VietoRoundedPanel : Panel
    {
        public VietoRoundedPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (Width < 3 || Height < 3) return;

            using var path = CreateRoundedPath(new Rectangle(0, 0, Width, Height), 14);
            Region?.Dispose();
            Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 3 || Height < 3) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CreateRoundedPath(new Rectangle(1, 1, Width - 3, Height - 3), 14);
            using var pen = new Pen(Color.FromArgb(68, 68, 68));
            e.Graphics.DrawPath(pen, path);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            int d = Math.Max(2, radius * 2);
            var path = new GraphicsPath();
            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal sealed class VietoButton : Button
    {
        private bool hovered;
        private bool pressed;

        public VietoButton()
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

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            pressed = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            pressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color parentColor = Parent?.BackColor == Color.Transparent
                ? Color.FromArgb(18, 18, 18)
                : Parent?.BackColor ?? Color.FromArgb(18, 18, 18);

            e.Graphics.Clear(parentColor);

            var rect = new Rectangle(1, 1,
                Math.Max(1, Width - 3), Math.Max(1, Height - 3));
            using var path = CreateRoundedPath(rect, 12);

            Color fill = pressed
                ? Color.FromArgb(28, 28, 28)
                : hovered
                    ? Color.FromArgb(55, 55, 55)
                    : BackColor;

            using (var brush = new SolidBrush(fill))
                e.Graphics.FillPath(brush, path);

            using (var pen = new Pen(Color.FromArgb(72, 72, 72)))
                e.Graphics.DrawPath(pen, path);

            TextRenderer.DrawText(e.Graphics, Text, Font, rect, ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            int d = Math.Max(2, radius * 2);
            var path = new GraphicsPath();
            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
 
    }
}