#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace fl4k
{
    public sealed partial class CoordinateDescentForm
    {
        private void InitializeComponent()
        {
            SuspendLayout();
            Controls.Clear();

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = BackColor,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(22, 22, 22),
                Margin = Padding.Empty
            };
            header.Controls.Add(new Label
            {
                Text = "МЕТОД ПОКООРДИНАТНОГО СПУСКА",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(26, 17),
                BackColor = Color.Transparent
            });
            root.Controls.Add(header, 0, 0);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = BackColor,
                Margin = Padding.Empty,
                Padding = new Padding(18, 14, 18, 14)
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.Controls.Add(body, 0, 1);

            var settings = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(28, 28, 28),
                Padding = new Padding(18),
                Margin = new Padding(0, 0, 16, 0),
                MinimumSize = new Size(0, 0)
            };
            body.Controls.Add(settings, 0, 0);

            int y = 16;
            AddLabel(settings, "Целевая функция", ref y);
            functionBox.DropDownStyle = ComboBoxStyle.DropDownList;
            if (functionBox.Items.Count == 0)
                functionBox.Items.AddRange(new object[] { "f(x,y) = x² + y²", "f(x,y) = (x − 2)² + 2(y + 1)²", "Функция Розенброка" });
            if (functionBox.SelectedIndex < 0) functionBox.SelectedIndex = 0;
            StyleInput(functionBox);
            functionBox.SetBounds(18, y, 276, 36);
            settings.Controls.Add(functionBox);
            y += 58;

            AddLabel(settings, "Начальная точка X₀", ref y);
            ConfigureNumeric(startX, -100, 100, 3, 0.1M);
            startX.SetBounds(18, y, 276, 34); settings.Controls.Add(startX); y += 54;
            AddLabel(settings, "Начальная точка Y₀", ref y);
            ConfigureNumeric(startY, -100, 100, 3, 0.1M);
            startY.SetBounds(18, y, 276, 34); settings.Controls.Add(startY); y += 54;
            AddLabel(settings, "Точность ε", ref y);
            ConfigureNumeric(tolerance, 0.000001M, 0.1M, 6, 0.0001M);
            tolerance.SetBounds(18, y, 276, 34); settings.Controls.Add(tolerance); y += 54;
            AddLabel(settings, "Максимум итераций", ref y);
            ConfigureNumeric(maxIterations, 1, 100000, 0, 1000);
            maxIterations.SetBounds(18, y, 276, 34); settings.Controls.Add(maxIterations); y += 62;

            calculateButton.Text = "РАССЧИТАТЬ";
            calculateButton.SetBounds(18, y, 276, 46);
            calculateButton.BackColor = Color.FromArgb(54, 54, 54);
            calculateButton.ForeColor = Color.White;
            calculateButton.FlatStyle = FlatStyle.Flat;
            calculateButton.FlatAppearance.BorderSize = 0;
            calculateButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            calculateButton.Cursor = Cursors.Hand;
            calculateButton.Click -= CalculateButton_Click;
            calculateButton.Click += CalculateButton_Click;
            settings.Controls.Add(calculateButton);
            y += 64;

            var back = new Button
            {
                Text = "НАЗАД В МЕНЮ",
                Bounds = new Rectangle(18, y, 276, 42),
                BackColor = Color.FromArgb(38, 38, 38),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            back.FlatAppearance.BorderSize = 0;
            back.Click += (_, _) => Close();
            settings.Controls.Add(back);
            settings.AutoScrollMinSize = new Size(0, y + 58);

            var right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = BackColor,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            body.Controls.Add(right, 1, 0);

            resultLabel.Dock = DockStyle.Fill;
            resultLabel.Height = 68;
            resultLabel.ForeColor = Color.FromArgb(235, 235, 235);
            resultLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            resultLabel.Text = "Задайте параметры и нажмите «Рассчитать».";
            resultLabel.TextAlign = ContentAlignment.MiddleLeft;
            resultLabel.AutoEllipsis = true;
            resultLabel.Padding = new Padding(4, 0, 4, 0);
            right.Controls.Add(resultLabel, 0, 0);

            plot.Dock = DockStyle.Fill;
            plot.MinimumSize = new Size(0, 120);
            plot.BackColor = Color.FromArgb(24, 24, 24);
            plot.Margin = new Padding(0, 0, 0, 10);
            right.Controls.Add(plot, 0, 1);

            stepsGrid.Dock = DockStyle.Fill;
            stepsGrid.BackgroundColor = Color.FromArgb(24, 24, 24);
            stepsGrid.ForeColor = Color.Black;
            stepsGrid.AllowUserToAddRows = false;
            stepsGrid.ReadOnly = true;
            stepsGrid.RowHeadersVisible = false;
            stepsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            stepsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            stepsGrid.Margin = Padding.Empty;
            if (stepsGrid.Columns.Count == 0)
            {
                stepsGrid.Columns.Add("iteration", "Итерация");
                stepsGrid.Columns.Add("x", "X");
                stepsGrid.Columns.Add("y", "Y");
                stepsGrid.Columns.Add("f", "f(x,y)");
            }
            right.Controls.Add(stepsGrid, 0, 2);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private void CalculateButton_Click(object? sender, EventArgs e) => Calculate();

        private static void AddLabel(Control parent, string text, ref int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(205, 205, 205),
                AutoSize = true,
                Location = new Point(18, y),
                BackColor = Color.Transparent
            });
            y += 24;
        }

        private static void ConfigureNumeric(NumericUpDown box, decimal min, decimal max, int decimals, decimal increment)
        {
            box.Minimum = min;
            box.Maximum = max;
            box.DecimalPlaces = decimals;
            box.Increment = increment;
            box.BackColor = Color.FromArgb(42, 42, 42);
            box.ForeColor = Color.White;
            box.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void StyleInput(ComboBox box)
        {
            box.BackColor = Color.FromArgb(42, 42, 42);
            box.ForeColor = Color.White;
            box.FlatStyle = FlatStyle.Flat;
        }
    }
}
