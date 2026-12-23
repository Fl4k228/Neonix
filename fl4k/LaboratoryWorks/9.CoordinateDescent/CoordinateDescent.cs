using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace fl4k
{
    public sealed partial class CoordinateDescentForm : Form
    {
        private readonly ComboBox functionBox = new();
        private readonly NumericUpDown startX = new();
        private readonly NumericUpDown startY = new();
        private readonly NumericUpDown tolerance = new();
        private readonly NumericUpDown maxIterations = new();
        private readonly Button calculateButton = new();
        private readonly Label resultLabel = new();
        private readonly DataGridView stepsGrid = new();
        private readonly TrajectoryPanel plot = new();

        private readonly (double X, double Y)[] noPoints = Array.Empty<(double, double)>();
        private Func<double, double, double> currentFunction = (_, _) => 0;

        public CoordinateDescentForm()
        {
            Text = "Метод покоординатного спуска";
            BackColor = Color.FromArgb(14, 14, 14);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            KeyPreview = true;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            InitializeComponent();
            SelectFunction();
        }

        private void SelectFunction()
        {
            currentFunction = functionBox.SelectedIndex switch
            {
                1 => (x, y) => (x - 2) * (x - 2) + 2 * (y + 1) * (y + 1),
                2 => (x, y) => 100 * Math.Pow(y - x * x, 2) + Math.Pow(1 - x, 2),
                _ => (x, y) => x * x + y * y
            };
        }

        private void Calculate()
        {
            SelectFunction();
            double x = (double)startX.Value, y = (double)startY.Value;
            double eps = (double)tolerance.Value;
            int limit = (int)maxIterations.Value;
            var path = new List<(double X, double Y)> { (x, y) };
            stepsGrid.Rows.Clear();
            stepsGrid.Rows.Add(0, Fmt(x), Fmt(y), Fmt(currentFunction(x, y)));
            int iteration = 0;
            for (; iteration < limit; iteration++)
            {
                double oldX = x, oldY = y;
                x = MinimizeCoordinate(x, y, true, eps);
                y = MinimizeCoordinate(y, x, false, eps);
                path.Add((x, y));
                double value = currentFunction(x, y);
                stepsGrid.Rows.Add(iteration + 1, Fmt(x), Fmt(y), Fmt(value));
                if (Math.Sqrt((x - oldX) * (x - oldX) + (y - oldY) * (y - oldY)) <= eps)
                { iteration++; break; }
            }
            double result = currentFunction(x, y);
            resultLabel.Text = $"Результат: X = {Fmt(x)}    Y = {Fmt(y)}    f(X,Y) = {Fmt(result)}    Итераций: {iteration}";
            plot.SetTrajectory(path.ToArray(), currentFunction);
        }

        // Golden-section minimization along one coordinate; the other coordinate remains fixed.
        private double MinimizeCoordinate(double variable, double fixedValue, bool alongX, double eps)
        {
            double a = -100, b = 100;
            const double ratio = 0.6180339887498949;
            double c = b - ratio * (b - a), d = a + ratio * (b - a);
            double Eval(double t) => alongX ? currentFunction(t, fixedValue) : currentFunction(fixedValue, t);
            double fc = Eval(c), fd = Eval(d);
            for (int i = 0; i < 300 && b - a > eps; i++)
            {
                if (fc < fd) { b = d; d = c; fd = fc; c = b - ratio * (b - a); fc = Eval(c); }
                else { a = c; c = d; fc = fd; d = a + ratio * (b - a); fd = Eval(d); }
            }
            double candidate = (a + b) / 2;
            return Eval(candidate) <= Eval(variable) ? candidate : variable;
        }

        private static string Fmt(double value) => value.ToString("0.######", CultureInfo.InvariantCulture);
    }

    internal sealed class TrajectoryPanel : Panel
    {
        private (double X, double Y)[] points = Array.Empty<(double, double)>();
        private Func<double, double, double> function = (_, _) => 0;
        public TrajectoryPanel() { DoubleBuffered = true; }
        public void SetTrajectory((double X, double Y)[] values, Func<double, double, double> f) { points = values; function = f; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); if (ClientSize.Width < 20 || ClientSize.Height < 20) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int w = ClientSize.Width, h = ClientSize.Height; const int pad = 36;
            using var gridPen = new Pen(Color.FromArgb(48, 48, 48));
            for (int i = 0; i <= 10; i++) { int gx = pad + (w - 2 * pad) * i / 10; int gy = pad + (h - 2 * pad) * i / 10; e.Graphics.DrawLine(gridPen, gx, pad, gx, h - pad); e.Graphics.DrawLine(gridPen, pad, gy, w - pad, gy); }
            if (points.Length == 0) return;
            double minX = points.Min(p => p.X), maxX = points.Max(p => p.X), minY = points.Min(p => p.Y), maxY = points.Max(p => p.Y);
            double span = Math.Max(2, Math.Max(maxX - minX, maxY - minY));
            double centerX = (minX + maxX) / 2, centerY = (minY + maxY) / 2;
            minX = centerX - span * .65; maxX = centerX + span * .65;
            minY = centerY - span * .65; maxY = centerY + span * .65;
            PointF Map((double X, double Y) p) => new((float)(pad + (p.X - minX) / (maxX - minX) * (w - 2 * pad)), (float)(h - pad - (p.Y - minY) / (maxY - minY) * (h - 2 * pad)));
            if (points.Length > 1) { using var pen = new Pen(Color.FromArgb(90, 180, 240), 2.5f); e.Graphics.DrawLines(pen, points.Select(Map).ToArray()); }
            for (int i = 0; i < points.Length; i++) { var p = Map(points[i]); using var brush = new SolidBrush(i == points.Length - 1 ? Color.LightGreen : Color.Orange); e.Graphics.FillEllipse(brush, p.X - 4, p.Y - 4, 8, 8); }
            using var font = new Font("Segoe UI", 9); using var textBrush = new SolidBrush(Color.Gainsboro);
            e.Graphics.DrawString("Траектория изменения координат (проекция на плоскость X–Y)", font, textBrush, 12, 8);
        }
    }
}