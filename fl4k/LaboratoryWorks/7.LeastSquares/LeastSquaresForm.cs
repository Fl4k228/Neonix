#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace fl4k
{
    public partial class LeastSquaresForm : Form
    {
        private readonly HttpClient httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private readonly List<DataPoint> points = new List<DataPoint>();
        private double[]? linearCoefficients;
        private double[]? quadraticCoefficients;
        private int hoveredRowHeaderIndex = -1;

        private sealed class DataPoint
        {
            public double X { get; }
            public double Y { get; }

            public DataPoint(double x, double y)
            {
                X = x;
                Y = y;
            }
        }

        public LeastSquaresForm()
        {
            InitializeComponent();

            // Полноэкранный режим запускается при загрузке формы,
            // точно так же, как в Sortirovka.cs.
            KeyPreview = true;

            menuStrip.Renderer = new ToolStripProfessionalRenderer(
                new LeastSquaresMenuColorTable());

            AddExamplePoints();

            // Удаление строки по наведению на её номер — как в Sortirovka.cs.
            gridPoints.CellMouseEnter += GridPoints_CellMouseEnter;
            gridPoints.CellMouseLeave += GridPoints_CellMouseLeave;
            gridPoints.CellMouseClick += GridPoints_CellMouseClick;
            gridPoints.CellPainting += GridPoints_CellPainting;
            gridPoints.MouseLeave += (s, e) =>
            {
                if (hoveredRowHeaderIndex >= 0)
                {
                    int oldIndex = hoveredRowHeaderIndex;
                    hoveredRowHeaderIndex = -1;
                    gridPoints.Cursor = Cursors.Default;
                    if (oldIndex < gridPoints.Rows.Count)
                        gridPoints.InvalidateCell(-1, oldIndex);
                }
            };
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Настоящий полноэкранный режим: без рамки и заголовка окна,
            // с заполнением всего экрана, включая область панели задач.
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Normal;
            Bounds = Screen.FromControl(this).Bounds;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                // Закрытие лабораторной возвращает пользователя в главное меню
                // через LaboratoryApplicationContext в Program.cs.
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            httpClient.Dispose();
            base.OnFormClosed(e);
        }

        private void AddExamplePoints()
        {
            double[] x = { -3, -2, -1, 0, 1, 2, 3 };
            double[] y = { 7.2, 3.8, 2.1, 1.2, 2.4, 4.9, 8.8 };

            for (int i = 0; i < x.Length; i++)
            {
                gridPoints.Rows.Add(
                    x[i].ToString(CultureInfo.InvariantCulture),
                    y[i].ToString(CultureInfo.InvariantCulture));
            }
        }

        private static bool TryParseNumber(string? value, out double number)
        {
            number = 0;

            if (string.IsNullOrWhiteSpace(value))
                return false;

            value = value.Trim();

            bool parsed =
                double.TryParse(value, NumberStyles.Float,
                    CultureInfo.CurrentCulture, out number)
                || double.TryParse(value, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out number);

            if (!parsed && value.Contains(',') && !value.Contains('.'))
            {
                parsed = double.TryParse(value.Replace(',', '.'),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out number);
            }

            return parsed && !double.IsNaN(number) && !double.IsInfinity(number);
        }

        private bool TryReadPoints(out List<DataPoint> result)
        {
            result = new List<DataPoint>();
            gridPoints.EndEdit();

            for (int rowIndex = 0; rowIndex < gridPoints.Rows.Count; rowIndex++)
            {
                DataGridViewRow row = gridPoints.Rows[rowIndex];

                if (row.IsNewRow)
                    continue;

                string? xText = Convert.ToString(row.Cells[0].Value)?.Trim();
                string? yText = Convert.ToString(row.Cells[1].Value)?.Trim();

                if (string.IsNullOrWhiteSpace(xText) &&
                    string.IsNullOrWhiteSpace(yText))
                    continue;

                if (!TryParseNumber(xText, out double x) ||
                    !TryParseNumber(yText, out double y))
                {
                    MessageBox.Show(
                        $"Проверьте значения X и Y в строке {rowIndex + 1}. " +
                        "Необходимо ввести два конечных числовых значения.",
                        "Некорректные данные",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return false;
                }

                result.Add(new DataPoint(x, y));
            }

            if (result.Count < 2)
            {
                MessageBox.Show(
                    "Для линейной аппроксимации необходимо не менее двух точек.",
                    "Недостаточно данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (result.Select(p => p.X).Distinct().Count() < 2)
            {
                MessageBox.Show(
                    "Для расчёта необходимо как минимум два различных значения X.",
                    "Недостаточно данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void Calculate()
        {
            if (!TryReadPoints(out List<DataPoint> enteredPoints))
                return;

            points.Clear();
            points.AddRange(enteredPoints);

            try
            {
                linearCoefficients = FitPolynomial(points, 1);

                quadraticCoefficients =
                    points.Select(p => p.X).Distinct().Count() >= 3
                        ? FitPolynomial(points, 2)
                        : null;

                double linearRmse = CalculateRmse(points, linearCoefficients);
                double linearR2 = CalculateR2(points, linearCoefficients);

                labelLinearResult.Text =
                    $"n = 1   f₁(x) = {FormatPolynomial(linearCoefficients)}" +
                    Environment.NewLine +
                    $"RMSE = {linearRmse:G6}     R² = {linearR2:G6}";

                if (quadraticCoefficients != null)
                {
                    double quadraticRmse =
                        CalculateRmse(points, quadraticCoefficients);
                    double quadraticR2 =
                        CalculateR2(points, quadraticCoefficients);

                    labelQuadraticResult.Text =
                        $"n = 2   f₂(x) = {FormatPolynomial(quadraticCoefficients)}" +
                        Environment.NewLine +
                        $"RMSE = {quadraticRmse:G6}     R² = {quadraticR2:G6}";
                }
                else
                {
                    labelQuadraticResult.Text =
                        "n = 2   Для квадратичной аппроксимации нужны " +
                        "не менее трёх различных значений X.";
                }

                graphPanel.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось выполнить аппроксимацию." +
                    Environment.NewLine + ex.Message,
                    "Ошибка расчёта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Метод наименьших квадратов. Решение строится через QR-разложение
        // матрицы Вандермонда методом отражений Хаусхолдера.
        // Нормировка X повышает устойчивость вычислений.
        private static double[] FitPolynomial(List<DataPoint> data, int degree)
        {
            int columnCount = degree + 1;
            int rowCount = data.Count;

            if (rowCount < columnCount ||
                data.Select(p => p.X).Distinct().Count() < columnCount)
            {
                throw new InvalidOperationException(
                    $"Для полинома степени {degree} необходимо не менее " +
                    $"{columnCount} точек с различными значениями X.");
            }

            double meanX = data.Average(p => p.X);
            double scaleX = data.Max(p => Math.Abs(p.X - meanX));

            if (scaleX <= 1e-14)
                throw new InvalidOperationException(
                    "Все значения X совпадают. Коэффициенты определить нельзя.");

            double[,] matrix = new double[rowCount, columnCount];
            double[] rightPart = new double[rowCount];

            for (int i = 0; i < rowCount; i++)
            {
                double t = (data[i].X - meanX) / scaleX;
                double power = 1.0;

                for (int j = 0; j < columnCount; j++)
                {
                    matrix[i, j] = power;
                    power *= t;
                }

                rightPart[i] = data[i].Y;
            }

            // Преобразование матрицы к верхнетреугольному виду.
            for (int k = 0; k < columnCount; k++)
            {
                double norm = 0.0;

                for (int i = k; i < rowCount; i++)
                    norm = Hypotenuse(norm, matrix[i, k]);

                if (norm < 1e-12)
                    throw new InvalidOperationException(
                        "Матрица системы вырождена. Проверьте значения X.");

                double alpha = matrix[k, k] >= 0 ? -norm : norm;
                double[] vector = new double[rowCount - k];
                vector[0] = matrix[k, k] - alpha;

                for (int i = k + 1; i < rowCount; i++)
                    vector[i - k] = matrix[i, k];

                double vectorNormSquared = 0.0;
                foreach (double value in vector)
                    vectorNormSquared += value * value;

                if (vectorNormSquared < 1e-28)
                    throw new InvalidOperationException(
                        "Не удалось выполнить QR-разложение матрицы.");

                for (int j = k; j < columnCount; j++)
                {
                    double dot = 0.0;

                    for (int i = k; i < rowCount; i++)
                        dot += vector[i - k] * matrix[i, j];

                    double factor = 2.0 * dot / vectorNormSquared;

                    for (int i = k; i < rowCount; i++)
                        matrix[i, j] -= factor * vector[i - k];
                }

                double rightDot = 0.0;

                for (int i = k; i < rowCount; i++)
                    rightDot += vector[i - k] * rightPart[i];

                double rightFactor = 2.0 * rightDot / vectorNormSquared;

                for (int i = k; i < rowCount; i++)
                    rightPart[i] -= rightFactor * vector[i - k];
            }

            // Обратный ход: R*c = Q^T*b.
            double[] normalizedCoefficients = new double[columnCount];

            for (int i = columnCount - 1; i >= 0; i--)
            {
                double sum = rightPart[i];

                for (int j = i + 1; j < columnCount; j++)
                    sum -= matrix[i, j] * normalizedCoefficients[j];

                if (Math.Abs(matrix[i, i]) < 1e-12)
                    throw new InvalidOperationException(
                        "Матрица системы вырождена.");

                normalizedCoefficients[i] = sum / matrix[i, i];
            }

            // Возврат от t=(x-meanX)/scaleX к исходной переменной x.
            double[] coefficients = new double[columnCount];

            if (degree == 1)
            {
                coefficients[1] = normalizedCoefficients[1] / scaleX;
                coefficients[0] = normalizedCoefficients[0]
                    - normalizedCoefficients[1] * meanX / scaleX;
            }
            else
            {
                double c0 = normalizedCoefficients[0];
                double c1 = normalizedCoefficients[1];
                double c2 = normalizedCoefficients[2];

                coefficients[2] = c2 / (scaleX * scaleX);
                coefficients[1] = c1 / scaleX
                    - 2.0 * c2 * meanX / (scaleX * scaleX);
                coefficients[0] = c0
                    - c1 * meanX / scaleX
                    + c2 * meanX * meanX / (scaleX * scaleX);
            }

            return coefficients;
        }

        private static double Hypotenuse(double a, double b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);

            if (a < b)
            {
                double temp = a;
                a = b;
                b = temp;
            }

            if (a == 0.0)
                return 0.0;

            double ratio = b / a;
            return a * Math.Sqrt(1.0 + ratio * ratio);
        }

        private static double EvaluatePolynomial(double[] coefficients, double x)
        {
            double value = 0.0;

            for (int i = coefficients.Length - 1; i >= 0; i--)
                value = value * x + coefficients[i];

            return value;
        }

        private static double CalculateRmse(
            List<DataPoint> data, double[] coefficients)
        {
            double sum = 0.0;

            foreach (DataPoint point in data)
            {
                double error = point.Y -
                    EvaluatePolynomial(coefficients, point.X);
                sum += error * error;
            }

            return Math.Sqrt(sum / data.Count);
        }

        private static double CalculateR2(
            List<DataPoint> data, double[] coefficients)
        {
            double meanY = data.Average(p => p.Y);
            double total = 0.0;
            double residual = 0.0;

            foreach (DataPoint point in data)
            {
                double deviation = point.Y - meanY;
                double error = point.Y -
                    EvaluatePolynomial(coefficients, point.X);

                total += deviation * deviation;
                residual += error * error;
            }

            if (total < 1e-20)
                return residual < 1e-20 ? 1.0 : 0.0;

            return 1.0 - residual / total;
        }

        private static string FormatPolynomial(double[] coefficients)
        {
            var terms = new List<string>();

            for (int power = coefficients.Length - 1; power >= 0; power--)
            {
                double coefficient = coefficients[power];

                if (Math.Abs(coefficient) < 1e-12)
                    continue;

                string number = Math.Abs(coefficient).ToString(
                    "G6", CultureInfo.CurrentCulture);

                string variable = power switch
                {
                    0 => "",
                    1 => "·x",
                    _ => $"·x^{power}"
                };

                string term = number + variable;

                if (terms.Count == 0)
                    terms.Add((coefficient < 0 ? "−" : "") + term);
                else
                    terms.Add((coefficient < 0 ? " − " : " + ") + term);
            }

            return terms.Count == 0 ? "0" : string.Concat(terms);
        }

        private void graphPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.FromArgb(22, 22, 22));

            if (points.Count == 0 || graphPanel.Width < 100 ||
                graphPanel.Height < 100)
                return;

            double minX = points.Min(p => p.X);
            double maxX = points.Max(p => p.X);
            double minY = points.Min(p => p.Y);
            double maxY = points.Max(p => p.Y);

            AddCurveBounds(linearCoefficients, minX, maxX,
                ref minY, ref maxY);
            AddCurveBounds(quadraticCoefficients, minX, maxX,
                ref minY, ref maxY);

            if (Math.Abs(maxX - minX) < 1e-12)
            {
                minX -= 1.0;
                maxX += 1.0;
            }

            if (Math.Abs(maxY - minY) < 1e-12)
            {
                minY -= 1.0;
                maxY += 1.0;
            }

            double xPadding = (maxX - minX) * 0.08;
            double yPadding = (maxY - minY) * 0.12;
            minX -= xPadding;
            maxX += xPadding;
            minY -= yPadding;
            maxY += yPadding;

            Rectangle plot = new Rectangle(
                58, 18,
                Math.Max(20, graphPanel.ClientSize.Width - 78),
                Math.Max(20, graphPanel.ClientSize.Height - 56));

            Func<double, float> screenX = x =>
                (float)(plot.Left + (x - minX) / (maxX - minX) * plot.Width);

            Func<double, float> screenY = y =>
                (float)(plot.Bottom - (y - minY) / (maxY - minY) * plot.Height);

            using var gridPen = new Pen(Color.FromArgb(48, 150, 150, 150), 1f);
            using var axisPen = new Pen(Color.FromArgb(115, 190, 190, 190), 1f);
            using var pointBrush = new SolidBrush(Color.FromArgb(245, 190, 75));
            using var linearPen = new Pen(Color.FromArgb(80, 175, 245), 2.4f);
            using var quadraticPen = new Pen(Color.FromArgb(105, 205, 145), 2.4f);
            using var textBrush = new SolidBrush(Color.FromArgb(205, 205, 205));
            using var legendFont = new Font("Segoe UI", 8.5f);
            using var tickFont = new Font("Segoe UI", 8f);

            for (int i = 0; i <= 5; i++)
            {
                float x = plot.Left + plot.Width * i / 5f;
                float y = plot.Top + plot.Height * i / 5f;

                graphics.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
                graphics.DrawLine(gridPen, plot.Left, y, plot.Right, y);

                double xValue = minX + (maxX - minX) * i / 5.0;
                double yValue = maxY - (maxY - minY) * i / 5.0;

                graphics.DrawString(xValue.ToString("G3"), tickFont,
                    textBrush, x - 14, plot.Bottom + 5);
                graphics.DrawString(yValue.ToString("G3"), tickFont,
                    textBrush, 3, y - 8);
            }

            graphics.DrawRectangle(axisPen, plot);

            GraphicsState state = graphics.Save();
            graphics.SetClip(plot);

            DrawCurve(graphics, minX, maxX, screenX, screenY,
                linearCoefficients, linearPen);
            DrawCurve(graphics, minX, maxX, screenX, screenY,
                quadraticCoefficients, quadraticPen);

            // Точки данных используют те же преобразования координат, что и кривые.
            // Рисуем их в той же области графика, чтобы они не смещались относительно осей.
            foreach (DataPoint point in points)
            {
                float px = screenX(point.X);
                float py = screenY(point.Y);
                graphics.FillEllipse(pointBrush, px - 4.5f, py - 4.5f, 9f, 9f);
            }

            graphics.Restore(state);

            int legendX = plot.Left + 12;
            int legendY = plot.Top + 10;

            graphics.FillEllipse(pointBrush, legendX, legendY + 2, 8, 8);
            graphics.DrawString("Точки", legendFont, textBrush,
                legendX + 14, legendY - 2);

            graphics.DrawLine(linearPen, legendX + 82, legendY + 6,
                legendX + 108, legendY + 6);
            graphics.DrawString("n = 1", legendFont, textBrush,
                legendX + 113, legendY - 2);

            graphics.DrawLine(quadraticPen, legendX + 172, legendY + 6,
                legendX + 198, legendY + 6);
            graphics.DrawString("n = 2", legendFont, textBrush,
                legendX + 203, legendY - 2);
        }

        private static void AddCurveBounds(
            double[]? coefficients,
            double minX,
            double maxX,
            ref double minY,
            ref double maxY)
        {
            if (coefficients == null)
                return;

            for (int i = 0; i <= 100; i++)
            {
                double x = minX + (maxX - minX) * i / 100.0;
                double y = EvaluatePolynomial(coefficients, x);

                if (double.IsNaN(y) || double.IsInfinity(y))
                    continue;

                minY = Math.Min(minY, y);
                maxY = Math.Max(maxY, y);
            }
        }

        private static void DrawCurve(
            Graphics graphics,
            double minX,
            double maxX,
            Func<double, float> screenX,
            Func<double, float> screenY,
            double[]? coefficients,
            Pen pen)
        {
            if (coefficients == null)
                return;

            PointF? previous = null;

            for (int i = 0; i <= 200; i++)
            {
                double x = minX + (maxX - minX) * i / 200.0;
                double y = EvaluatePolynomial(coefficients, x);

                if (double.IsNaN(y) || double.IsInfinity(y))
                {
                    previous = null;
                    continue;
                }

                PointF current = new PointF(screenX(x), screenY(y));

                if (previous.HasValue)
                    graphics.DrawLine(pen, previous.Value, current);

                previous = current;
            }
        }

        private void calculateMenuItem_Click(object? sender, EventArgs e)
        {
            Calculate();
        }

        private void generateMenuItem_Click(object? sender, EventArgs e)
        {
            var random = new Random();
            gridPoints.Rows.Clear();

            for (int i = 0; i < 13; i++)
            {
                double x = -5.0 + i * 10.0 / 12.0;
                double noise = (random.NextDouble() - 0.5) * 1.8;
                double y = 2.0 + 1.4 * x - 0.22 * x * x + noise;

                gridPoints.Rows.Add(
                    x.ToString("G8", CultureInfo.InvariantCulture),
                    y.ToString("G8", CultureInfo.InvariantCulture));
            }

            Calculate();
        }

        private void addRowMenuItem_Click(object? sender, EventArgs e)
        {
            int index = gridPoints.Rows.Add();
            gridPoints.CurrentCell = gridPoints.Rows[index].Cells[0];
            gridPoints.BeginEdit(true);
        }

        private void GridPoints_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != -1 || e.RowIndex < 0 || e.RowIndex >= gridPoints.Rows.Count ||
                gridPoints.Rows[e.RowIndex].IsNewRow)
                return;

            int oldIndex = hoveredRowHeaderIndex;
            hoveredRowHeaderIndex = e.RowIndex;
            gridPoints.Cursor = Cursors.Hand;
            if (oldIndex >= 0 && oldIndex < gridPoints.Rows.Count)
                gridPoints.InvalidateCell(-1, oldIndex);
            gridPoints.InvalidateCell(-1, e.RowIndex);
        }

        private void GridPoints_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != -1 || e.RowIndex != hoveredRowHeaderIndex)
                return;

            int oldIndex = hoveredRowHeaderIndex;
            hoveredRowHeaderIndex = -1;
            gridPoints.Cursor = Cursors.Default;
            if (oldIndex >= 0 && oldIndex < gridPoints.Rows.Count)
                gridPoints.InvalidateCell(-1, oldIndex);
        }

        private void GridPoints_CellMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.ColumnIndex != -1 || e.RowIndex < 0 ||
                e.RowIndex >= gridPoints.Rows.Count || gridPoints.Rows[e.RowIndex].IsNewRow)
                return;

            if (gridPoints.IsCurrentCellInEditMode)
                gridPoints.EndEdit();

            hoveredRowHeaderIndex = -1;
            gridPoints.Cursor = Cursors.Default;
            gridPoints.Rows.RemoveAt(e.RowIndex);
        }

        private void GridPoints_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex != -1 || e.RowIndex < 0 || e.RowIndex >= gridPoints.Rows.Count ||
                gridPoints.Rows[e.RowIndex].IsNewRow || e.RowIndex != hoveredRowHeaderIndex)
                return;

            e.PaintBackground(e.ClipBounds, true);
            Graphics? graphics = e.Graphics;
            if (graphics == null)
                return;

            Rectangle rect = e.CellBounds;
            using (var brush = new SolidBrush(Color.FromArgb(46, 46, 46)))
                graphics.FillRectangle(brush, rect);
            using (var pen = new Pen(Color.FromArgb(235, 235, 235), 2f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                int cx = rect.Left + rect.Width / 2;
                int cy = rect.Top + rect.Height / 2;
                int r = 5;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.DrawLine(pen, cx - r, cy - r, cx + r, cy + r);
                graphics.DrawLine(pen, cx + r, cy - r, cx - r, cy + r);
            }
            e.Handled = true;
        }

        private void deleteRowMenuItem_Click(object? sender, EventArgs e)
        {
            if (gridPoints.CurrentRow != null &&
                !gridPoints.CurrentRow.IsNewRow)
            {
                gridPoints.Rows.Remove(gridPoints.CurrentRow);
            }
        }

        private void clearMenuItem_Click(object? sender, EventArgs e)
        {
            gridPoints.Rows.Clear();
            points.Clear();
            linearCoefficients = null;
            quadraticCoefficients = null;

            labelLinearResult.Text = "n = 1   Результат ещё не рассчитан.";
            labelQuadraticResult.Text = "n = 2   Результат ещё не рассчитан.";
            graphPanel.Invalidate();
        }

        private void importExcelMenuItem_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Загрузка данных",
                Filter = "Книги Excel (*.xlsx)|*.xlsx|CSV (*.csv)|*.csv|Все файлы (*.*)|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                int skipped;

                if (Path.GetExtension(dialog.FileName)
                    .Equals(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    skipped = LoadCsv(File.ReadAllText(dialog.FileName, Encoding.UTF8));
                }
                else if (Path.GetExtension(dialog.FileName)
                    .Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
                {
                    skipped = LoadXlsx(dialog.FileName);
                }
                else
                {
                    throw new NotSupportedException(
                        "Поддерживаются файлы Excel .xlsx и таблицы .csv. " +
                        "Файл старого формата .xls предварительно сохраните в .xlsx.");
                }

                Calculate();

                if (skipped > 0)
                {
                    MessageBox.Show(
                        $"Импорт завершён. Пропущено строк без двух числовых значений: {skipped}.",
                        "Импорт данных",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось импортировать данные." +
                    Environment.NewLine + ex.Message,
                    "Ошибка импорта",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void importGoogleMenuItem_Click(object? sender, EventArgs e)
        {
            string? url = AskForGoogleSheetsUrl();

            if (string.IsNullOrWhiteSpace(url))
                return;

            importGoogleMenuItem.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                string csvUrl = ConvertGoogleUrlToCsv(url.Trim());
                string csv = await httpClient.GetStringAsync(csvUrl);
                int skipped = LoadCsv(csv);

                Calculate();

                if (skipped > 0)
                {
                    MessageBox.Show(
                        $"Импорт завершён. Пропущено строк без двух числовых значений: {skipped}.",
                        "Google Таблицы",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить таблицу. Убедитесь, что она доступна " +
                    "для просмотра по ссылке или опубликована в формате CSV." +
                    Environment.NewLine + ex.Message,
                    "Импорт Google Таблиц",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                importGoogleMenuItem.Enabled = true;
            }
        }

        private string? AskForGoogleSheetsUrl()
        {
            using var dialog = new Form
            {
                Text = "Импорт из Google Таблиц",
                ClientSize = new Size(560, 145),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f)
            };

            var prompt = new Label
            {
                Text = "Вставьте ссылку на Google Таблицу, доступную для просмотра:",
                AutoSize = false,
                Location = new Point(16, 14),
                Size = new Size(525, 24),
                ForeColor = Color.Gainsboro
            };

            var urlBox = new TextBox
            {
                Location = new Point(16, 43),
                Size = new Size(525, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var okButton = new Button
            {
                Text = "Загрузить",
                DialogResult = DialogResult.OK,
                Location = new Point(345, 91),
                Size = new Size(95, 32),
                BackColor = Color.FromArgb(55, 55, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            var cancelButton = new Button
            {
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Location = new Point(446, 91),
                Size = new Size(95, 32),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            dialog.Controls.Add(prompt);
            dialog.Controls.Add(urlBox);
            dialog.Controls.Add(okButton);
            dialog.Controls.Add(cancelButton);
            dialog.AcceptButton = okButton;
            dialog.CancelButton = cancelButton;

            return dialog.ShowDialog(this) == DialogResult.OK
                ? urlBox.Text.Trim()
                : null;
        }

        private static string ConvertGoogleUrlToCsv(string url)
        {
            if (url.Contains("format=csv", StringComparison.OrdinalIgnoreCase) ||
                url.Contains("output=csv", StringComparison.OrdinalIgnoreCase))
                return url;

            Match idMatch = Regex.Match(
                url,
                @"/spreadsheets/d/([a-zA-Z0-9_-]+)");

            if (!idMatch.Success)
                throw new InvalidOperationException(
                    "Ссылка не распознана как ссылка на Google Таблицу.");

            Match gidMatch = Regex.Match(url, @"(?:[?&#])gid=(\d+)");
            string gid = gidMatch.Success ? gidMatch.Groups[1].Value : "0";

            return "https://docs.google.com/spreadsheets/d/" +
                idMatch.Groups[1].Value +
                "/export?format=csv&gid=" + gid;
        }

        // Чтение первого листа книги .xlsx без сторонних библиотек.
        private int LoadXlsx(string fileName)
        {
            using FileStream fileStream = File.Open(
                fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var archive = new ZipArchive(fileStream, ZipArchiveMode.Read);

            List<string> sharedStrings = ReadSharedStrings(archive);
            string worksheetPath = FindFirstWorksheetPath(archive);
            ZipArchiveEntry? worksheetEntry = archive.GetEntry(worksheetPath);

            if (worksheetEntry == null)
                throw new InvalidDataException(
                    "Не найден XML-файл первого листа Excel-книги.");

            XDocument worksheet = LoadXml(worksheetEntry);
            int skipped = 0;
            int imported = 0;

            gridPoints.Rows.Clear();

            foreach (XElement row in worksheet.Descendants()
                .Where(element => element.Name.LocalName == "row"))
            {
                string? xText = null;
                string? yText = null;

                foreach (XElement cell in row.Elements()
                    .Where(element => element.Name.LocalName == "c"))
                {
                    string? reference = (string?)cell.Attribute("r");
                    int columnIndex = GetColumnIndex(reference);

                    if (columnIndex < 0 || columnIndex > 1)
                        continue;

                    string value = ReadXlsxCell(cell, sharedStrings);

                    if (columnIndex == 0)
                        xText = value;
                    else
                        yText = value;
                }

                if (string.IsNullOrWhiteSpace(xText) &&
                    string.IsNullOrWhiteSpace(yText))
                    continue;

                if (TryParseNumber(xText, out double x) &&
                    TryParseNumber(yText, out double y))
                {
                    gridPoints.Rows.Add(
                        x.ToString("G17", CultureInfo.InvariantCulture),
                        y.ToString("G17", CultureInfo.InvariantCulture));
                    imported++;
                }
                else
                {
                    skipped++;
                }
            }

            if (imported == 0)
                throw new InvalidDataException(
                    "На первом листе не найдено строк с двумя числовыми столбцами X и Y.");

            return skipped;
        }

        private static XDocument LoadXml(ZipArchiveEntry entry)
        {
            using Stream stream = entry.Open();
            return XDocument.Load(stream);
        }

        private static List<string> ReadSharedStrings(ZipArchive archive)
        {
            ZipArchiveEntry? entry = archive.GetEntry("xl/sharedStrings.xml");

            if (entry == null)
                return new List<string>();

            XDocument document = LoadXml(entry);

            return document.Descendants()
                .Where(element => element.Name.LocalName == "si")
                .Select(item => string.Concat(
                    item.Descendants()
                        .Where(element => element.Name.LocalName == "t")
                        .Select(element => element.Value)))
                .ToList();
        }

        private static string FindFirstWorksheetPath(ZipArchive archive)
        {
            ZipArchiveEntry? workbookEntry =
                archive.GetEntry("xl/workbook.xml");
            ZipArchiveEntry? relationshipsEntry =
                archive.GetEntry("xl/_rels/workbook.xml.rels");

            if (workbookEntry == null || relationshipsEntry == null)
                throw new InvalidDataException(
                    "Файл не содержит корректную структуру книги Excel.");

            XDocument workbook = LoadXml(workbookEntry);
            XDocument relationships = LoadXml(relationshipsEntry);

            XElement? firstSheet = workbook.Descendants()
                .FirstOrDefault(element => element.Name.LocalName == "sheet");

            if (firstSheet == null)
                throw new InvalidDataException(
                    "В книге Excel не найден ни один лист.");

            XNamespace relationshipNamespace =
                "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

            string? relationshipId =
                (string?)firstSheet.Attribute(relationshipNamespace + "id");

            XElement? relationship = relationships.Descendants()
                .FirstOrDefault(element =>
                    element.Name.LocalName == "Relationship" &&
                    (string?)element.Attribute("Id") == relationshipId);

            string? target = (string?)relationship?.Attribute("Target");

            if (string.IsNullOrWhiteSpace(target))
                throw new InvalidDataException(
                    "Не удалось определить путь к первому листу Excel.");

            return NormalizeZipPath(
                target.StartsWith("/", StringComparison.Ordinal)
                    ? target.TrimStart('/')
                    : "xl/" + target);
        }

        private static string NormalizeZipPath(string path)
        {
            var parts = new List<string>();

            foreach (string part in path.Replace('\\', '/').Split('/'))
            {
                if (part.Length == 0 || part == ".")
                    continue;

                if (part == "..")
                {
                    if (parts.Count > 0)
                        parts.RemoveAt(parts.Count - 1);
                }
                else
                {
                    parts.Add(part);
                }
            }

            return string.Join("/", parts);
        }

        private static int GetColumnIndex(string? cellReference)
        {
            if (string.IsNullOrWhiteSpace(cellReference))
                return -1;

            int value = 0;
            bool foundLetter = false;

            foreach (char character in cellReference)
            {
                if (character >= 'A' && character <= 'Z')
                {
                    value = value * 26 + character - 'A' + 1;
                    foundLetter = true;
                }
                else if (character >= 'a' && character <= 'z')
                {
                    value = value * 26 + character - 'a' + 1;
                    foundLetter = true;
                }
                else
                {
                    break;
                }
            }

            return foundLetter ? value - 1 : -1;
        }

        private static string ReadXlsxCell(
            XElement cell, List<string> sharedStrings)
        {
            string? type = (string?)cell.Attribute("t");

            if (type == "inlineStr")
            {
                return string.Concat(
                    cell.Descendants()
                        .Where(element => element.Name.LocalName == "t")
                        .Select(element => element.Value));
            }

            string? value = cell.Elements()
                .FirstOrDefault(element => element.Name.LocalName == "v")
                ?.Value;

            if (value == null)
                return string.Empty;

            if (type == "s" &&
                int.TryParse(value, NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int sharedIndex) &&
                sharedIndex >= 0 && sharedIndex < sharedStrings.Count)
            {
                return sharedStrings[sharedIndex];
            }

            return value;
        }

        private int LoadCsv(string csv)
        {
            gridPoints.Rows.Clear();

            string[] lines = csv.Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Split('\n');

            string? firstLine = lines.FirstOrDefault(
                line => !string.IsNullOrWhiteSpace(line));

            if (firstLine == null)
                throw new InvalidDataException("CSV-файл пуст.");

            char delimiter = DetectDelimiter(firstLine);
            int imported = 0;
            int skipped = 0;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                List<string> cells = ParseDelimitedLine(line, delimiter);

                if (cells.Count < 2)
                {
                    skipped++;
                    continue;
                }

                if (TryParseNumber(cells[0], out double x) &&
                    TryParseNumber(cells[1], out double y))
                {
                    gridPoints.Rows.Add(
                        x.ToString("G17", CultureInfo.InvariantCulture),
                        y.ToString("G17", CultureInfo.InvariantCulture));
                    imported++;
                }
                else
                {
                    // Строка заголовка и прочие строки без пары чисел пропускаются.
                    skipped++;
                }
            }

            if (imported == 0)
                throw new InvalidDataException(
                    "В CSV не найдено строк с двумя числовыми столбцами X и Y.");

            return skipped;
        }

        private static char DetectDelimiter(string line)
        {
            int commas = CountOutsideQuotes(line, ',');
            int semicolons = CountOutsideQuotes(line, ';');
            int tabs = CountOutsideQuotes(line, '\t');

            if (tabs > commas && tabs > semicolons)
                return '\t';

            if (semicolons > commas)
                return ';';

            return ',';
        }

        private static int CountOutsideQuotes(string line, char delimiter)
        {
            bool quoted = false;
            int count = 0;

            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"')
                {
                    if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                        i++;
                    else
                        quoted = !quoted;
                }
                else if (!quoted && line[i] == delimiter)
                {
                    count++;
                }
            }

            return count;
        }

        private static List<string> ParseDelimitedLine(
            string line, char delimiter)
        {
            var cells = new List<string>();
            var current = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < line.Length; i++)
            {
                char character = line[i];

                if (character == '"')
                {
                    if (quoted && i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = !quoted;
                    }
                }
                else if (character == delimiter && !quoted)
                {
                    cells.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(character);
                }
            }

            cells.Add(current.ToString().Trim());
            return cells;
        }
    }


    internal sealed class LeastSquaresRoundButton : Button
    {
        private bool hovered;
        private bool pressed;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CornerRadius { get; set; } = 12;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color HoverBackColor { get; set; } = Color.FromArgb(58,58,58);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color PressedBackColor { get; set; } = Color.FromArgb(75,75,75);
        public LeastSquaresRoundButton()
        {
            FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0,0,Width-1,Height-1);
            using var path = new GraphicsPath();
            int d = CornerRadius * 2;
            path.AddArc(r.X,r.Y,d,d,180,90); path.AddArc(r.Right-d,r.Y,d,d,270,90);
            path.AddArc(r.Right-d,r.Bottom-d,d,d,0,90); path.AddArc(r.X,r.Bottom-d,d,d,90,90); path.CloseFigure();
            Color fill = pressed ? PressedBackColor : hovered ? HoverBackColor : BackColor;
            using (var brush = new SolidBrush(fill)) e.Graphics.FillPath(brush,path);
            TextRenderer.DrawText(e.Graphics, Text, Font, r, Enabled ? ForeColor : Color.Gray,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class LeastSquaresMenuColorTable : ProfessionalColorTable
    {
        private static readonly Color Background = Color.FromArgb(30, 30, 30);
        private static readonly Color Hover = Color.FromArgb(58, 58, 58);

        public override Color ToolStripDropDownBackground => Background;
        public override Color MenuItemSelected => Hover;
        public override Color MenuItemSelectedGradientBegin => Hover;
        public override Color MenuItemSelectedGradientEnd => Hover;
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(45, 45, 45);
        public override Color MenuItemPressedGradientMiddle => Color.FromArgb(45, 45, 45);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(45, 45, 45);
        public override Color MenuBorder => Color.FromArgb(75, 75, 75);
        public override Color SeparatorDark => Color.FromArgb(70, 70, 70);
        public override Color SeparatorLight => Background;
        public override Color ImageMarginGradientBegin => Background;
        public override Color ImageMarginGradientMiddle => Background;
        public override Color ImageMarginGradientEnd => Background;
    }
}
