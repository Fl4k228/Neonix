#nullable enable
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace fl4k
{
    partial class LeastSquaresForm
    {
        private IContainer? components;
        private MenuStrip menuStrip = null!;
        private ToolStripMenuItem calculateMenuItem = null!;
        private ToolStripMenuItem generateMenuItem = null!;
        private ToolStripMenuItem importExcelMenuItem = null!;
        private ToolStripMenuItem importGoogleMenuItem = null!;
        private ToolStripMenuItem addRowMenuItem = null!;
        private ToolStripMenuItem clearMenuItem = null!;
        private Panel headerPanel = null!;
        private DataGridView gridPoints = null!;
        private Panel graphPanel = null!;
        private Panel resultsPanel = null!;
        private Label labelTitle = null!;
        private Label labelSubtitle = null!;
        private Label labelTableTitle = null!;
        private Label labelGraphTitle = null!;
        private Label labelLinearResult = null!;
        private Label labelQuadraticResult = null!;
        private Label labelFooter = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            menuStrip = new MenuStrip();
            calculateMenuItem = new ToolStripMenuItem("Рассчитать");
            generateMenuItem = new ToolStripMenuItem("Сгенерировать точки");
            importExcelMenuItem = new ToolStripMenuItem("Импорт Excel / CSV");
            importGoogleMenuItem = new ToolStripMenuItem("Google Таблицы");
            addRowMenuItem = new ToolStripMenuItem("Добавить точку");
            clearMenuItem = new ToolStripMenuItem("Очистить");
            headerPanel = new Panel();
            gridPoints = new DataGridView();
            graphPanel = new Panel();
            resultsPanel = new Panel();
            labelTitle = new Label(); labelSubtitle = new Label();
            labelTableTitle = new Label(); labelGraphTitle = new Label();
            labelLinearResult = new Label(); labelQuadraticResult = new Label();
            labelFooter = new Label();

            SuspendLayout();
            menuStrip.Visible = false;
            menuStrip.Items.AddRange(new ToolStripItem[] { calculateMenuItem, generateMenuItem,
                importExcelMenuItem, importGoogleMenuItem, addRowMenuItem, clearMenuItem });
            calculateMenuItem.Click += calculateMenuItem_Click;
            generateMenuItem.Click += generateMenuItem_Click;
            importExcelMenuItem.Click += importExcelMenuItem_Click;
            importGoogleMenuItem.Click += importGoogleMenuItem_Click;
            addRowMenuItem.Click += addRowMenuItem_Click;
            clearMenuItem.Click += clearMenuItem_Click;

            // Боковая панель NEONIX
            var sidebar = new Panel { Name = "sidebar", BackColor = Color.FromArgb(18,18,18),
                Location = new Point(0,0), Size = new Size(238,760), Anchor = AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left };
            var brand = new Label { Text = "NEONIX", Font = new Font("Segoe UI",22F,FontStyle.Bold),
                ForeColor = Color.White, BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(18,22), Size = new Size(202,48) };
            var sideCaption = new Label { Text = "МЕТОД НАИМЕНЬШИХ КВАДРАТОВ", Font = new Font("Segoe UI",8.5F,FontStyle.Bold),
                ForeColor = Color.FromArgb(145,145,145), BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(14,76), Size = new Size(210,38) };
            sidebar.Controls.Add(brand); sidebar.Controls.Add(sideCaption);

            LeastSquaresRoundButton MakeButton(string text, int y, EventHandler handler, bool primary=false)
            {
                var b = new LeastSquaresRoundButton { Text=text, Location=new Point(20,y), Size=new Size(198,44),
                    Font=new Font("Segoe UI",9.5F,FontStyle.Bold), Cursor=Cursors.Hand,
                    BackColor=primary?Color.FromArgb(238,238,238):Color.FromArgb(38,38,38),
                    ForeColor=primary?Color.FromArgb(15,15,15):Color.FromArgb(238,238,238),
                    HoverBackColor=primary?Color.FromArgb(210,210,210):Color.FromArgb(58,58,58),
                    PressedBackColor=Color.FromArgb(75,75,75), CornerRadius=12 };
                b.Click += handler; sidebar.Controls.Add(b); return b;
            }
            MakeButton("РАССЧИТАТЬ", 142, calculateMenuItem_Click, true);
            MakeButton("СГЕНЕРИРОВАТЬ ТОЧКИ", 196, generateMenuItem_Click);
            MakeButton("ИМПОРТ EXCEL / CSV", 250, importExcelMenuItem_Click);
            MakeButton("GOOGLE ТАБЛИЦЫ", 304, importGoogleMenuItem_Click);
            MakeButton("ДОБАВИТЬ ТОЧКУ", 358, addRowMenuItem_Click);
            MakeButton("ОЧИСТИТЬ", 412, clearMenuItem_Click);

            headerPanel.BackColor = Color.FromArgb(22,22,22);
            headerPanel.Location = new Point(238,0); headerPanel.Size = new Size(1042,112);
            headerPanel.Anchor = AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
            labelTitle.AutoSize = true; labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Segoe UI",23F,FontStyle.Bold); labelTitle.ForeColor = Color.FromArgb(245,245,245);
            labelTitle.Location = new Point(28,16); labelTitle.Text = "МЕТОД НАИМЕНЬШИХ КВАДРАТОВ";
            labelSubtitle.AutoSize = true; labelSubtitle.BackColor = Color.Transparent;
            labelSubtitle.Font = new Font("Segoe UI",9F); labelSubtitle.ForeColor = Color.FromArgb(155,155,155);
            labelSubtitle.Location = new Point(32,68);
            labelSubtitle.Text = "Линейная и квадратичная аппроксимация по заданным точкам";
            headerPanel.Controls.Add(labelTitle); headerPanel.Controls.Add(labelSubtitle);

            labelTableTitle.AutoSize=true; labelTableTitle.Font=new Font("Segoe UI",10F,FontStyle.Bold);
            labelTableTitle.ForeColor=Color.FromArgb(225,225,225); labelTableTitle.Location=new Point(266,132);
            labelTableTitle.Text="ИСХОДНЫЕ ДАННЫЕ";
            labelGraphTitle.AutoSize=true; labelGraphTitle.Font=new Font("Segoe UI",10F,FontStyle.Bold);
            labelGraphTitle.ForeColor=Color.FromArgb(225,225,225); labelGraphTitle.Location=new Point(632,132);
            labelGraphTitle.Text="ГРАФИК АППРОКСИМАЦИИ";

            gridPoints.AllowUserToAddRows=true; gridPoints.AllowUserToDeleteRows=true;
            gridPoints.AllowUserToResizeRows=false; gridPoints.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            gridPoints.BackgroundColor=Color.FromArgb(25,25,25); gridPoints.BorderStyle=BorderStyle.None;
            gridPoints.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.Single; gridPoints.ColumnHeadersHeight=36;
            gridPoints.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridPoints.EnableHeadersVisualStyles=false; gridPoints.GridColor=Color.FromArgb(55,55,55);
            gridPoints.RowHeadersVisible=true; gridPoints.RowHeadersWidth=42; gridPoints.RowTemplate.Height=32;
            gridPoints.RowHeadersBorderStyle=DataGridViewHeaderBorderStyle.Single;
            gridPoints.RowHeadersDefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.FromArgb(35,35,35),
                ForeColor=Color.FromArgb(145,145,145), SelectionBackColor=Color.FromArgb(35,35,35),
                SelectionForeColor=Color.White, Alignment=DataGridViewContentAlignment.MiddleCenter,
                Font=new Font("Segoe UI",9F,FontStyle.Bold) };
            gridPoints.SelectionMode=DataGridViewSelectionMode.FullRowSelect; gridPoints.MultiSelect=false;
            gridPoints.Location=new Point(260,160); gridPoints.Size=new Size(350,520);
            gridPoints.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left;
            gridPoints.ColumnHeadersDefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.FromArgb(35,35,35),
                ForeColor=Color.FromArgb(230,230,230), SelectionBackColor=Color.FromArgb(35,35,35),
                SelectionForeColor=Color.White, Font=new Font("Segoe UI",9F,FontStyle.Bold), Alignment=DataGridViewContentAlignment.MiddleCenter };
            gridPoints.DefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.FromArgb(25,25,25),
                ForeColor=Color.FromArgb(240,240,240), SelectionBackColor=Color.FromArgb(68,68,68),
                SelectionForeColor=Color.White, Font=new Font("Segoe UI",9.5F), Alignment=DataGridViewContentAlignment.MiddleCenter };
            gridPoints.AlternatingRowsDefaultCellStyle=new DataGridViewCellStyle { BackColor=Color.FromArgb(31,31,31), ForeColor=Color.FromArgb(240,240,240) };
            gridPoints.Columns.Add(new DataGridViewTextBoxColumn { Name="ColumnX", HeaderText="X", SortMode=DataGridViewColumnSortMode.NotSortable });
            gridPoints.Columns.Add(new DataGridViewTextBoxColumn { Name="ColumnY", HeaderText="Y", SortMode=DataGridViewColumnSortMode.NotSortable });

            graphPanel.BackColor=Color.FromArgb(22,22,22); graphPanel.BorderStyle=BorderStyle.None;
            graphPanel.Location=new Point(626,160); graphPanel.Size=new Size(626,420);
            graphPanel.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
            graphPanel.Paint += graphPanel_Paint;

            resultsPanel.BackColor=Color.FromArgb(30,30,30); resultsPanel.Location=new Point(626,594);
            resultsPanel.Size=new Size(626,86); resultsPanel.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
            resultsPanel.Controls.Add(labelLinearResult); resultsPanel.Controls.Add(labelQuadraticResult);
            labelLinearResult.AutoSize=false; labelLinearResult.Font=new Font("Segoe UI",9.5F,FontStyle.Bold);
            labelLinearResult.ForeColor=Color.FromArgb(205,205,205); labelLinearResult.Location=new Point(14,8);
            labelLinearResult.Size=new Size(600,32); labelLinearResult.Text="n = 1   Результат ещё не рассчитан.";
            labelQuadraticResult.AutoSize=false; labelQuadraticResult.Font=new Font("Segoe UI",9.5F,FontStyle.Bold);
            labelQuadraticResult.ForeColor=Color.FromArgb(165,165,165); labelQuadraticResult.Location=new Point(14,46);
            labelQuadraticResult.Size=new Size(600,32); labelQuadraticResult.Text="n = 2   Результат ещё не рассчитан.";
            labelFooter.AutoSize=true; labelFooter.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
            labelFooter.Font=new Font("Segoe UI",8.5F); labelFooter.ForeColor=Color.FromArgb(135,135,135);
            labelFooter.Location=new Point(262,708);
            labelFooter.Text="Введите пары X и Y или используйте команды слева для загрузки данных.";

            AutoScaleDimensions=new SizeF(7F,15F); AutoScaleMode=AutoScaleMode.Font;
            BackColor=Color.FromArgb(14,14,14); ForeColor=Color.FromArgb(245,245,245);
            Font=new Font("Segoe UI",9F); ClientSize=new Size(1280,760); MinimumSize=new Size(1120,680);
            Controls.Add(labelFooter); Controls.Add(resultsPanel); Controls.Add(graphPanel); Controls.Add(gridPoints);
            Controls.Add(labelGraphTitle); Controls.Add(labelTableTitle); Controls.Add(headerPanel); Controls.Add(sidebar);
            Controls.Add(menuStrip); MainMenuStrip=menuStrip; Name="LeastSquaresForm";
            StartPosition=FormStartPosition.CenterScreen; Text="NEONIX — Метод наименьших квадратов";
            ResumeLayout(false); PerformLayout();
        }
    }
}
