using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace fl4k
{
    public partial class Integral : Form
    {
        private double a, b, eps;
        private Func<double, double>? function;
        private readonly List<PointF> curvePoints = new();
        private readonly List<(int n, double value, string method)> history = new();
        private int displayedN;
        private string displayedMethod = "";
        private double minY, maxY;

        public Integral()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
            KeyPreview = true;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            txtFunction.Text = "sin(x)";
            txtA.Text = "0";
            txtB.Text = "3.141592653589793";
            txtEps.Text = "0.001";
            // Render the default curve immediately when the form opens.
            function = x => ExpressionParser.Evaluate(txtFunction.Text, x);
            a = 0;
            b = Math.PI;
            BuildCurve();
            graphPanel.Invalidate();
        }

        private void Graph_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtA.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out a) ||
                    !double.TryParse(txtB.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out b) ||
                    !double.IsFinite(a) || !double.IsFinite(b) || a >= b)
                    throw new ArgumentException("Введите корректные числовые границы интервала a < b.");
                function = x => ExpressionParser.Evaluate(txtFunction.Text, x);
                BuildCurve();
                graphPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Не удалось построить график", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Calculate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtA.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out a) ||
                    !double.TryParse(txtB.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out b) ||
                    !double.TryParse(txtEps.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out eps))
                    throw new ArgumentException("Введите границы и точность числами. Используйте точку для дробной части.");
                if (!double.IsFinite(a) || !double.IsFinite(b) || a >= b)
                    throw new ArgumentException("Границы должны быть конечными и удовлетворять условию a < b.");
                if (!double.IsFinite(eps) || eps <= 0 || eps >= 1)
                    throw new ArgumentException("Точность ε должна быть больше 0 и меньше 1.");
                if (!checkRect.Checked && !checkTrap.Checked && !checkSimpson.Checked)
                    throw new ArgumentException("Отметьте хотя бы один метод вычисления.");

                function = x => ExpressionParser.Evaluate(txtFunction.Text, x);
                for (int i = 0; i <= 50; i++)
                {
                    double x = a + (b - a) * i / 50.0;
                    if (!double.IsFinite(function(x))) throw new ArgumentException("Функция не определена на заданном интервале.");
                }

                history.Clear();
                var lines = new List<string>();
                if (checkRect.Checked) lines.Add(FindResult("Метод прямоугольников", 1));
                if (checkTrap.Checked) lines.Add(FindResult("Метод трапеций", 2));
                if (checkSimpson.Checked) lines.Add(FindResult("Метод Симпсона", 3));
                BuildCurve();
                lblResults.Text = string.Join(Environment.NewLine, lines) + Environment.NewLine +
                    "История подбора n отображается в графике/таблице ниже.";
                graphPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string FindResult(string name, int method)
        {
            int n = method == 3 ? 2 : 1;
            double previous = Integrate(n, method);
            history.Add((n, previous, name));
            double current = previous;
            int maxIterations = 25;
            for (int iteration = 0; iteration < maxIterations; iteration++)
            {
                n *= 2;
                current = Integrate(n, method);
                history.Add((n, current, name));
                double divisor = method == 3 ? 15.0 : method == 2 ? 3.0 : 1.0;
                if (Math.Abs(current - previous) / divisor <= eps) break;
                previous = current;
                if (n >= 1_000_000) break;
            }
            displayedN = n;
            displayedMethod = name;
            return $"{name}: I ≈ {current.ToString("G12", CultureInfo.InvariantCulture)}; n = {n}";
        }

        private double Integrate(int n, int method)
        {
            double h = (b - a) / n;
            if (method == 1)
            {
                double sum = 0;
                for (int i = 0; i < n; i++) sum += function!(a + (i + 0.5) * h);
                return sum * h;
            }
            if (method == 2)
            {
                double sum = (function!(a) + function!(b)) / 2.0;
                for (int i = 1; i < n; i++) sum += function!(a + i * h);
                return sum * h;
            }
            if (n % 2 != 0) n++;
            h = (b - a) / n;
            double simpson = function!(a) + function!(b);
            for (int i = 1; i < n; i++) simpson += (i % 2 == 0 ? 2 : 4) * function!(a + i * h);
            return simpson * h / 3.0;
        }

        private void BuildCurve()
        {
            curvePoints.Clear();
            minY = double.PositiveInfinity; maxY = double.NegativeInfinity;
            for (int i = 0; i <= 700; i++)
            {
                double x = a + (b - a) * i / 700.0;
                double y = function!(x);
                if (!double.IsFinite(y)) continue;
                curvePoints.Add(new PointF((float)x, (float)y));
                minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
            }
            minY = Math.Min(minY, 0); maxY = Math.Max(maxY, 0);
            if (curvePoints.Count < 2) { minY = -1; maxY = 1; }
            if (Math.Abs(maxY - minY) < 1e-10) { minY -= 1; maxY += 1; }
            lblHistory.Text = history.Count == 0 ? "История разбиений отсутствует." :
                string.Join(Environment.NewLine, history.Select(h => $"{h.method}: n={h.n}, I={h.value.ToString("G10", CultureInfo.InvariantCulture)}"));
        }

        private void GraphPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(graphPanel.BackColor);
            if (curvePoints.Count < 2 || b <= a) return;
            float pad = 42, width = graphPanel.ClientSize.Width, height = graphPanel.ClientSize.Height;
            float X(double x) => pad + (float)((x - a) / (b - a) * (width - 2 * pad));
            float Y(double y) => height - pad - (float)((y - minY) / (maxY - minY) * (height - 2 * pad));
            using var axis = new Pen(Color.FromArgb(125, 125, 125), 1);
            using var grid = new Pen(Color.FromArgb(42, 42, 42), 1);
            using var curve = new Pen(Color.DeepSkyBlue, 2.4F);
            using var part = new Pen(Color.FromArgb(95, 255, 170, 0), 1);
            // Subtle plotting grid, similar to the graph panels in the other NEONIX works.
            for (int k = 1; k < 8; k++)
            {
                float gx = pad + (width - 2 * pad) * k / 8f;
                g.DrawLine(grid, gx, pad, gx, height - pad);
            }
            for (int k = 1; k < 6; k++)
            {
                float gy = pad + (height - 2 * pad) * k / 6f;
                g.DrawLine(grid, pad, gy, width - pad, gy);
            }
            g.DrawLine(axis, pad, Y(0), width - pad, Y(0));
            g.DrawLine(axis, X(a), pad, X(a), height - pad);
            g.DrawLines(curve, curvePoints.Select(p => new PointF(X(p.X), Y(p.Y))).ToArray());
            if (checkShowPartitions.Checked && displayedN > 0)
            {
                int n = Math.Min(displayedN, 350);
                for (int i = 0; i <= n; i++)
                {
                    float x = X(a + (b - a) * i / n);
                    g.DrawLine(part, x, pad, x, height - pad);
                }
            }
            using var fnt = new Font("Segoe UI", 9);
            g.DrawString("f(x) = " + txtFunction.Text, fnt, Brushes.White, 8, 8);
            g.DrawString(displayedMethod + "  n=" + displayedN, fnt, Brushes.Orange, 8, 24);
        }

        private void Generate_Click(object? sender, EventArgs e)
        {
            string[] functions = { "sin(x)", "cos(x)", "x^2", "exp(-x)", "sqrt(x+2)", "1/(x+2)" };
            var random = new Random();
            txtFunction.Text = functions[random.Next(functions.Length)];
            txtA.Text = "-1"; txtB.Text = "2"; txtEps.Text = "0.001";
        }

        private void Clear_Click(object? sender, EventArgs e)
        {
            txtFunction.Clear(); txtA.Clear(); txtB.Clear(); txtEps.Clear();
            lblResults.Text = "Результаты появятся после расчёта."; lblHistory.Text = "История разбиений отсутствует.";
            history.Clear(); curvePoints.Clear(); displayedN = 0; graphPanel.Invalidate();
        }

        private void ExpressionBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { Calculate_Click(sender, EventArgs.Empty); e.SuppressKeyPress = true; }
        }

        private static class ExpressionParser
        {
            public static double Evaluate(string text, double x)
            {
                var parser = new Parser(text, x);
                double result = parser.Parse();
                if (!double.IsFinite(result)) throw new ArgumentException("Значение функции не является конечным числом.");
                return result;
            }
            private sealed class Parser
            {
                private readonly string s; private readonly double x; private int i;
                public Parser(string text, double value) { s = text.Replace(" ", "").ToLowerInvariant(); x = value; }
                public double Parse() { double v = Add(); if (i != s.Length) throw new ArgumentException("Ошибка разбора функции возле: " + s[i..]); return v; }
                private double Add() { double v = Mul(); while (i < s.Length && (s[i] == '+' || s[i] == '-')) { char op = s[i++]; double r = Mul(); v = op == '+' ? v + r : v - r; } return v; }
                private double Mul() { double v = Pow(); while (i < s.Length && (s[i] == '*' || s[i] == '/')) { char op = s[i++]; double r = Pow(); v = op == '*' ? v * r : v / r; } return v; }
                private double Pow() { double v = Unary(); if (i < s.Length && s[i] == '^') { i++; v = Math.Pow(v, Pow()); } return v; }
                private double Unary() { if (i < s.Length && (s[i] == '+' || s[i] == '-')) { char op = s[i++]; double v = Unary(); return op == '-' ? -v : v; } return Atom(); }
                private double Atom()
                {
                    if (i >= s.Length) throw new ArgumentException("Ожидалось число или выражение.");
                    if (s[i] == '(') { i++; double v = Add(); Need(')'); return v; }
                    if (char.IsDigit(s[i]) || s[i] == '.') { int start = i; while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.')) i++; return double.Parse(s[start..i], CultureInfo.InvariantCulture); }
                    int startName = i; while (i < s.Length && char.IsLetter(s[i])) i++; string name = s[startName..i];
                    if (name == "x") return x; if (name == "pi") return Math.PI; if (name == "e") return Math.E;
                    Need('('); double arg = Add(); Need(')');
                    return name switch { "sin" => Math.Sin(arg), "cos" => Math.Cos(arg), "tan" => Math.Tan(arg), "asin" => Math.Asin(arg), "acos" => Math.Acos(arg), "atan" => Math.Atan(arg), "sqrt" => Math.Sqrt(arg), "abs" => Math.Abs(arg), "exp" => Math.Exp(arg), "ln" => Math.Log(arg), "log" => Math.Log10(arg), "sinh" => Math.Sinh(arg), "cosh" => Math.Cosh(arg), "tanh" => Math.Tanh(arg), _ => throw new ArgumentException("Неизвестная функция: " + name) };
                }
                private void Need(char c) { if (i >= s.Length || s[i] != c) throw new ArgumentException("Ожидался символ " + c + "."); i++; }
            }
        }
    }
}
