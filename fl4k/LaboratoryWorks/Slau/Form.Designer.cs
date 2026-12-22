#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;
namespace fl4k
{
    public partial class SlauForm
    {
        private void InitializeComponent()
        {
            Text="Slau — Методы решения СЛАУ"; BackColor=Color.FromArgb(22,22,22); ForeColor=Color.White; Font=new Font("Segoe UI",11); MinimumSize=new Size(850,550);
            menu.BackColor=Color.FromArgb(35,35,35); menu.ForeColor=Color.White; menu.Dock=DockStyle.Top; menu.Padding=new Padding(12,5,12,5);
            void Item(string name, Action action) { var item=new ToolStripMenuItem(name); item.ForeColor=Color.White; item.Click+=(_,_)=>Safe(action); menu.Items.Add(item); }
            var calc=new ToolStripMenuItem("Рассчитать") { ForeColor=Color.White };
            string[] names={"Гаусса","Жордана — Гаусса","Крамера"};
            for(int i=0;i<3;i++) { int k=i; calc.DropDownItems.Add(names[i],null,async (_,_)=>await Solve(k)); } menu.Items.Add(calc);
            Item("Сгенерировать",Generate); Item("Очистить",()=>ResizeMatrix((int)dimension.Value));
            var import=new ToolStripMenuItem("Импорт") { ForeColor=Color.White }; import.DropDownItems.Add("Excel",null,(_,_)=>Safe(ImportExcel)); import.DropDownItems.Add("Google Sheets",null,(_,_)=>Safe(ImportGoogle)); menu.Items.Add(import);
            var export=new ToolStripMenuItem("Экспорт") { ForeColor=Color.White }; export.DropDownItems.Add("Excel",null,(_,_)=>Safe(ExportExcel)); export.DropDownItems.Add("Google Sheets",null,(_,_)=>Safe(ExportGoogle)); menu.Items.Add(export); Item("Назад",Close);
            var layout=new TableLayoutPanel { Dock=DockStyle.Fill, Padding=new Padding(30), ColumnCount=1, RowCount=4, BackColor=BackColor };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,64)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute,48)); layout.RowStyles.Add(new RowStyle(SizeType.Percent,100)); layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42));
            var heading=new Label { Text="Slau  /  Методы решения СЛАУ", Font=new Font("Segoe UI",22,FontStyle.Bold), Dock=DockStyle.Fill, ForeColor=Color.White };
            layout.Controls.Add(heading,0,0);
            var bar=new FlowLayoutPanel { Dock=DockStyle.Fill }; bar.Controls.Add(new Label { Text="Размер N:", AutoSize=true, Padding=new Padding(0,6,0,0) });
            dimension.Minimum=2; dimension.Maximum=50; dimension.Value=3; dimension.Width=75; dimension.BackColor=Color.FromArgb(45,45,45); dimension.ForeColor=Color.White; dimension.ValueChanged+=(_,_)=>ResizeMatrix((int)dimension.Value); bar.Controls.Add(dimension); bar.Controls.Add(new Label { Text="    A · X + B = 0", AutoSize=true, Padding=new Padding(0,6,0,0), ForeColor=Color.Silver }); layout.Controls.Add(bar,0,1);
            var grids=new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=3, RowCount=1 }; grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,65)); grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,17.5f)); grids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,17.5f));
            void Grid(DataGridView g,string name,int col,bool readOnly) {
                var panel=new Panel { Dock=DockStyle.Fill, Padding=new Padding(10), BackColor=Color.FromArgb(32,32,32), Margin=new Padding(5) };
                var label=new Label { Text=name, Dock=DockStyle.Top, Height=32, Font=new Font("Segoe UI",12,FontStyle.Bold), ForeColor=Color.FromArgb(245,193,90) };
                g.Dock=DockStyle.Fill; g.AllowUserToAddRows=false; g.AllowUserToDeleteRows=false; g.ReadOnly=readOnly; g.BackgroundColor=Color.FromArgb(26,26,26); g.GridColor=Color.FromArgb(65,65,65); g.EnableHeadersVisualStyles=false; g.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(48,48,48); g.ColumnHeadersDefaultCellStyle.ForeColor=Color.White; g.DefaultCellStyle.BackColor=Color.FromArgb(35,35,35); g.DefaultCellStyle.ForeColor=Color.White; g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(100,77,39); g.RowHeadersDefaultCellStyle.BackColor=Color.FromArgb(48,48,48); g.RowHeadersDefaultCellStyle.ForeColor=Color.White; g.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells; g.RowHeadersWidth=45; panel.Controls.Add(g); panel.Controls.Add(label); grids.Controls.Add(panel,col,0);
            }
            Grid(matrix,"Матрица A",0,false); Grid(vector,"Вектор B",1,false); Grid(result,"Решение X",2,true); layout.Controls.Add(grids,0,2);
            status.Dock=DockStyle.Fill; status.ForeColor=Color.Silver; status.TextAlign=ContentAlignment.MiddleLeft; layout.Controls.Add(status,0,3);
            Controls.Add(layout); Controls.Add(menu); MainMenuStrip=menu;
        }
    }
}
