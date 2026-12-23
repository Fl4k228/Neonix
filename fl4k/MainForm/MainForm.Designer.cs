using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace fl4k
{
    partial class MainForm
    {
        private IContainer components;
        private Panel leftPanel = null!;
        private Panel headerPanel = null!;
        private Panel contentPanel = null!;
        private MainRoundedPanel choiceCard = null!;
        private MainMenuButton btnDichotomy = null!;
        private MainMenuButton btnGoldenSection = null!;
        private MainMenuButton btnSlau = null!;
        private MainMenuButton btnSortirovka = null!;
        private MainMenuButton btnVieto = null!;
        private MainMenuButton btnNewton = null!;
        private MainMenuButton btnIntegral = null!;
        private MainMenuButton btnLeastSquares = null!;
        private MainMenuButton btnCoordinateDescent = null!;
        private MainMenuButton btnExit = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();

            leftPanel = new Panel();
            headerPanel = new Panel();
            contentPanel = new Panel();
            choiceCard = new MainRoundedPanel();

            btnDichotomy = new MainMenuButton();
            btnGoldenSection = new MainMenuButton();
            btnSlau = new MainMenuButton();
            btnSortirovka = new MainMenuButton();
            btnVieto = new MainMenuButton();
            btnNewton = new MainMenuButton();
            btnIntegral = new MainMenuButton();
            btnLeastSquares = new MainMenuButton();
            btnCoordinateDescent = new MainMenuButton();
            btnExit = new MainMenuButton();

            var brand = new Label();
            var separator = new Panel();
            var menuCaption = new Label();
            var headerTitle = new Label();
            var headerSubtitle = new Label();
            var cardTitle = new Label();
            var cardSubtitle = new Label();

            SuspendLayout();

            BackColor = Color.FromArgb(14, 14, 14);
            ForeColor = Color.FromArgb(245, 245, 245);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ClientSize = new Size(1280, 760);
            Name = "MainForm";
            Text = "NEONIX — Лабораторные работы";

            leftPanel.Dock = DockStyle.Left;
            leftPanel.Width = 260;
            leftPanel.BackColor = Color.FromArgb(18, 18, 18);

            brand.Text = "NEONIX";
            brand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            brand.ForeColor = Color.White;
            brand.BackColor = Color.Transparent;
            brand.TextAlign = ContentAlignment.MiddleCenter;
            brand.SetBounds(0, 20, 260, 40);

            separator.BackColor = Color.FromArgb(62, 62, 62);
            separator.SetBounds(30, 78, 200, 1);

            menuCaption.Text = "ГЛАВНОЕ МЕНЮ";
            menuCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            menuCaption.ForeColor = Color.FromArgb(205, 205, 205);
            menuCaption.BackColor = Color.Transparent;
            menuCaption.AutoSize = true;
            menuCaption.Location = new Point(30, 98);

            leftPanel.Controls.Add(brand);
            leftPanel.Controls.Add(separator);
            leftPanel.Controls.Add(menuCaption);

            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 78;
            headerPanel.BackColor = Color.FromArgb(22, 22, 22);

            headerTitle.Text = "ЛАБОРАТОРНЫЕ РАБОТЫ";
            headerTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            headerTitle.ForeColor = Color.FromArgb(245, 245, 245);
            headerTitle.BackColor = Color.Transparent;
            headerTitle.AutoSize = true;
            headerTitle.Location = new Point(22, 8);

            headerSubtitle.Font = new Font("Segoe UI", 9F);
            headerSubtitle.ForeColor = Color.FromArgb(155, 155, 155);
            headerSubtitle.BackColor = Color.Transparent;
            headerSubtitle.AutoSize = true;
            headerSubtitle.Location = new Point(25, 50);

            headerPanel.Controls.Add(headerTitle);
            headerPanel.Controls.Add(headerSubtitle);

            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.FromArgb(14, 14, 14);

            choiceCard.Size = new Size(660, 730);
            choiceCard.BackColor = Color.FromArgb(30, 30, 30);

            cardTitle.Text = "ВЫБЕРИТЕ ЛАБОРАТОРНУЮ РАБОТУ";
            cardTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            cardTitle.ForeColor = Color.White;
            cardTitle.BackColor = Color.Transparent;
            cardTitle.TextAlign = ContentAlignment.MiddleCenter;
            cardTitle.SetBounds(30, 28, 600, 38);

            cardSubtitle.Text = "После выхода из лабораторной работы вы вернётесь в это меню.";
            cardSubtitle.Font = new Font("Segoe UI", 9F);
            cardSubtitle.ForeColor = Color.FromArgb(155, 155, 155);
            cardSubtitle.BackColor = Color.Transparent;
            cardSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            cardSubtitle.SetBounds(30, 66, 600, 28);

            btnDichotomy.Text = "ДИХОТОМИЯ";
            btnDichotomy.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDichotomy.ForeColor = Color.White;
            btnDichotomy.BackColor = Color.FromArgb(38, 38, 38);
            btnDichotomy.SetBounds(80, 176, 500, 52);
            btnDichotomy.Click += btnDichotomy_Click;

            btnGoldenSection.Text = "ЗОЛОТОЕ СЕЧЕНИЕ";
            btnGoldenSection.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGoldenSection.ForeColor = Color.White;
            btnGoldenSection.BackColor = Color.FromArgb(38, 38, 38);
            btnGoldenSection.SetBounds(80, 236, 500, 52);
            btnGoldenSection.Click += btnGoldenSection_Click;

            btnVieto.Text = "ТЕОРЕМА ВИЕТА";
            btnVieto.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnVieto.ForeColor = Color.White;
            btnVieto.BackColor = Color.FromArgb(38, 38, 38);
            btnVieto.SetBounds(80, 296, 500, 52);
            btnVieto.Click += btnVieto_Click;

            btnNewton.Text = "МЕТОД НЬЮТОНА";
            btnNewton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNewton.ForeColor = Color.White;
            btnNewton.BackColor = Color.FromArgb(38, 38, 38);
            btnNewton.SetBounds(80, 356, 500, 52);
            btnNewton.Click += btnNewton_Click;

            btnSlau.Text = "МЕТОДЫ РЕШЕНИЯ СЛАУ";
            btnSlau.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSlau.ForeColor = Color.White;
            btnSlau.BackColor = Color.FromArgb(38, 38, 38);
            btnSlau.SetBounds(80, 536, 500, 52);
            btnSlau.Click += btnSlau_Click;

            btnExit.Text = "ВЫХОД";
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.BackColor = Color.FromArgb(34, 34, 34);
            btnIntegral.Text = "ВЫЧИСЛЕНИЕ ИНТЕГРАЛА";
            btnIntegral.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIntegral.ForeColor = Color.White;
            btnIntegral.BackColor = Color.FromArgb(38, 38, 38);
            btnIntegral.SetBounds(80, 416, 500, 52);
            btnIntegral.Click += btnIntegral_Click;

            btnLeastSquares.Text = "МЕТОД НАИМЕНЬШИХ КВАДРАТОВ";
            btnLeastSquares.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLeastSquares.ForeColor = Color.White;
            btnLeastSquares.BackColor = Color.FromArgb(38, 38, 38);
            btnLeastSquares.SetBounds(80, 476, 500, 52);
            btnLeastSquares.Click += btnLeastSquares_Click;

            btnSortirovka.Text = "СОРТИРОВКА";
            btnSortirovka.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSortirovka.ForeColor = Color.White;
            btnSortirovka.BackColor = Color.FromArgb(38, 38, 38);
            btnSortirovka.SetBounds(80, 116, 500, 52);
            btnSortirovka.Click += btnSortirovka_Click;

            btnCoordinateDescent.Text = "МЕТОД ПОКООРДИНАТНОГО СПУСКА";
            btnCoordinateDescent.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCoordinateDescent.ForeColor = Color.White;
            btnCoordinateDescent.BackColor = Color.FromArgb(38, 38, 38);
            btnCoordinateDescent.SetBounds(80, 596, 500, 52);
            btnCoordinateDescent.Click += btnCoordinateDescent_Click;

            btnExit.SetBounds(80, 656, 500, 48);
            btnExit.Click += btnExit_Click;

            // Кнопки добавляются в том же порядке, в котором они расположены в меню.
            choiceCard.Controls.Add(cardTitle);
            choiceCard.Controls.Add(cardSubtitle);
            choiceCard.Controls.Add(btnSortirovka);
            choiceCard.Controls.Add(btnDichotomy);
            choiceCard.Controls.Add(btnGoldenSection);
            choiceCard.Controls.Add(btnVieto);
            choiceCard.Controls.Add(btnNewton);
            choiceCard.Controls.Add(btnIntegral);
            choiceCard.Controls.Add(btnLeastSquares);
            choiceCard.Controls.Add(btnSlau);
            choiceCard.Controls.Add(btnCoordinateDescent);
            choiceCard.Controls.Add(btnExit);

            contentPanel.Controls.Add(choiceCard);

            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(leftPanel);

            ResumeLayout(false);
        }
    }
}