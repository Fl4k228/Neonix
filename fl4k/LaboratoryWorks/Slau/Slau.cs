#nullable enable
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExcelDataReader;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;

namespace fl4k
{
    public partial class SlauForm : Form
    {
        private readonly DataGridView matrix = new(), vector = new(), result = new();
        private readonly NumericUpDown dimension = new();
        private readonly Label status = new();
        private readonly MenuStrip menu = new();
        private readonly Random random = new();
        private bool busy;
        private const double Eps = 1e-12;
        public SlauForm()
        {
            InitializeComponent();
            ResizeMatrix(3);
            KeyPreview = true;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape && !busy) Close(); };
            Load += (_, _) => { FormBorderStyle = FormBorderStyle.None; WindowState = FormWindowState.Normal; Bounds = Screen.FromControl(this).Bounds; };
        }
        private void ResizeMatrix(int n)
        {
            matrix.Columns.Clear(); matrix.Rows.Clear(); vector.Columns.Clear(); vector.Rows.Clear(); result.Columns.Clear(); result.Rows.Clear();
            for (int j = 0; j < n; j++) matrix.Columns.Add("a" + j, "A" + (j + 1));
            vector.Columns.Add("b", "B"); result.Columns.Add("x", "X");
            matrix.Rows.Add(n); vector.Rows.Add(n); result.Rows.Add(n);
            for (int i = 0; i < n; i++) { matrix.Rows[i].HeaderCell.Value = (i+1).ToString(); vector.Rows[i].HeaderCell.Value = (i+1).ToString(); result.Rows[i].HeaderCell.Value = (i+1).ToString(); }
            status.Text = "Введите коэффициенты A и B";
        }
        private (double[,] a, double[] b) ReadInput()
        {
            matrix.EndEdit(); vector.EndEdit(); int n = (int)dimension.Value;
            var a = new double[n,n]; var b = new double[n];
            double Read(object? value, string cell) {
                string s = Convert.ToString(value)?.Trim() ?? "";
                if (!double.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double v) || !double.IsFinite(v)) throw new FormatException("Некорректное значение: " + cell);
                return v;
            }
            for (int i=0;i<n;i++) { b[i]=Read(vector.Rows[i].Cells[0].Value, "B"+(i+1)); for(int j=0;j<n;j++) a[i,j]=Read(matrix.Rows[i].Cells[j].Value, $"A[{i+1},{j+1}]"); }
            return (a,b);
        }
        private void Generate()
        {
            int n=(int)dimension.Value;
            for(int i=0;i<n;i++) { vector.Rows[i].Cells[0].Value=random.Next(-10,11); for(int j=0;j<n;j++) matrix.Rows[i].Cells[j].Value=random.Next(-10,11)+(i==j ? 10*n : 0); }
            status.Text="Данные сгенерированы";
        }
        private async Task Solve(int method)
        {
            if(busy) return;
            try {
                var (a,b)=ReadInput();
                busy=true; menu.Enabled=false; dimension.Enabled=false; matrix.Enabled=false; vector.Enabled=false; status.Text="Вычисление…";
                var (x,ms)=await Task.Run(() => { var sw=Stopwatch.StartNew(); var answer=method==2 ? Cramer(a,b) : Eliminate(a,b,method==1); sw.Stop(); return (answer,sw.Elapsed.TotalMilliseconds); });
                for(int i=0;i<x.Length;i++) result.Rows[i].Cells[0].Value=x[i].ToString("G12");
                status.Text=$"{new[]{"Гаусс","Жордана — Гаусса","Крамер"}[method]}: {ms:F3} мс";
            } catch(Exception ex) { status.Text="Ошибка вычисления"; MessageBox.Show(this,ex.Message,"СЛАУ",MessageBoxButtons.OK,MessageBoxIcon.Warning); }
            finally { busy=false; menu.Enabled=true; dimension.Enabled=true; matrix.Enabled=true; vector.Enabled=true; }
        }
        private static double[] Eliminate(double[,] a, double[] b, bool jordan)
        {
            int n=b.Length; var m=new double[n,n+1];
            for(int i=0;i<n;i++) { for(int j=0;j<n;j++) m[i,j]=a[i,j]; m[i,n]=-b[i]; }
            for(int k=0;k<n;k++) {
                int p=k; for(int i=k+1;i<n;i++) if(Math.Abs(m[i,k])>Math.Abs(m[p,k])) p=i;
                if(Math.Abs(m[p,k])<Eps) throw new InvalidOperationException("Матрица вырождена или система не имеет единственного решения.");
                if(p!=k) for(int j=k;j<=n;j++) (m[k,j],m[p,j])=(m[p,j],m[k,j]);
                double pivot=m[k,k]; for(int j=k;j<=n;j++) m[k,j]/=pivot;
                for(int i=jordan?0:k+1;i<n;i++) { if(i==k) continue; double f=m[i,k]; for(int j=k;j<=n;j++) m[i,j]-=f*m[k,j]; }
            }
            var x=new double[n]; for(int i=n-1;i>=0;i--) { x[i]=m[i,n]; for(int j=i+1;j<n;j++) x[i]-=m[i,j]*x[j]; } return x;
        }
        private static double Determinant(double[,] a)
        {
            var m=(double[,])a.Clone(); int n=m.GetLength(0); double d=1;
            for(int k=0;k<n;k++) { int p=k; for(int i=k+1;i<n;i++) if(Math.Abs(m[i,k])>Math.Abs(m[p,k])) p=i;
                if(Math.Abs(m[p,k])<Eps) return 0;
                if(p!=k) { for(int j=k;j<n;j++) (m[k,j],m[p,j])=(m[p,j],m[k,j]); d=-d; }
                double pivot=m[k,k]; d*=pivot; for(int i=k+1;i<n;i++) { double f=m[i,k]/pivot; for(int j=k+1;j<n;j++) m[i,j]-=f*m[k,j]; }
            } return d;
        }
        private static double[] Cramer(double[,] a, double[] b)
        {
            double d=Determinant(a); if(d==0 || !double.IsFinite(d)) throw new InvalidOperationException("Определитель равен нулю или слишком велик.");
            int n=b.Length; var x=new double[n]; for(int j=0;j<n;j++) { var m=(double[,])a.Clone(); for(int i=0;i<n;i++) m[i,j]=-b[i]; x[j]=Determinant(m)/d; } return x;
        }
        private void LoadRows(IList<IList<object>> rows)
        {
            int n=rows.Count;
            if(n<2 || n>50 || rows.Any(r=>r.Count<n+1)) throw new FormatException("Нужны N строк и N+1 столбцов: A и B (2–50 строк).");
            dimension.Value=n;
            for(int i=0;i<n;i++) { for(int j=0;j<n;j++) matrix.Rows[i].Cells[j].Value=rows[i][j]; vector.Rows[i].Cells[0].Value=rows[i][n]; }
            ReadInput(); status.Text="Данные загружены";
        }
        private void ImportExcel()
        {
            using var d=new OpenFileDialog { Filter="Excel (*.xlsx;*.xls)|*.xlsx;*.xls" };
            if(d.ShowDialog()!=DialogResult.OK) return;
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using var stream=File.OpenRead(d.FileName); using var reader=ExcelReaderFactory.CreateReader(stream);
            var rows=new List<IList<object>>(); while(reader.Read()) { var row=new List<object>(); for(int j=0;j<reader.FieldCount;j++) row.Add(reader.GetValue(j) ?? ""); rows.Add(row); }
            LoadRows(rows);
        }
        private static SheetsService Sheets()
        {
            using var d=new OpenFileDialog { Filter="JSON (*.json)|*.json", Title="Ключ сервисного аккаунта Google" };
            if(d.ShowDialog()!=DialogResult.OK) throw new OperationCanceledException();
            var cred=CredentialFactory.FromFile<ServiceAccountCredential>(d.FileName).ToGoogleCredential().CreateScoped(SheetsService.Scope.Spreadsheets);
            return new SheetsService(new BaseClientService.Initializer { HttpClientInitializer=cred, ApplicationName="Slau" });
        }
        private static string Ask(string prompt)
        {
            using var f=new Form { Text=prompt, Width=470, Height=145, StartPosition=FormStartPosition.CenterParent, FormBorderStyle=FormBorderStyle.FixedDialog };
            var t=new TextBox { Dock=DockStyle.Top }; var ok=new Button { Text="ОК", Dock=DockStyle.Bottom, DialogResult=DialogResult.OK }; f.Controls.Add(t); f.Controls.Add(ok); f.AcceptButton=ok;
            if(f.ShowDialog()!=DialogResult.OK) throw new OperationCanceledException(); return t.Text.Trim();
        }
        private void ImportGoogle()
        {
            string id=Ask("ID таблицы Google"); string range=Ask("Диапазон, например Лист1!A1:D3");
            using var s=Sheets(); var data=s.Spreadsheets.Values.Get(id,range).Execute().Values;
            if(data==null) throw new FormatException("Нет данных"); LoadRows(data);
        }
        private List<IList<object>> ExportRows()
        {
            var (a,b)=ReadInput(); int n=b.Length; var rows=new List<IList<object>>();
            for(int i=0;i<n;i++) { var row=new List<object>(); for(int j=0;j<n;j++) row.Add(a[i,j]); row.Add(b[i]); row.Add(result.Rows[i].Cells[0].Value ?? ""); rows.Add(row); } return rows;
        }
        private void ExportGoogle()
        {
            var rows=ExportRows(); string id=Ask("ID таблицы Google"); string name=Ask("Название нового листа");
            using var s=Sheets(); var batch=new BatchUpdateSpreadsheetRequest { Requests=new List<Request> { new Request { AddSheet=new AddSheetRequest { Properties=new SheetProperties { Title=name } } } } };
            s.Spreadsheets.BatchUpdate(batch,id).Execute();
            var v=new ValueRange { Values=rows }; var req=s.Spreadsheets.Values.Update(v,id,"'"+name.Replace("'","''")+"'!A1"); req.ValueInputOption=SpreadsheetsResource.ValuesResource.UpdateRequest.ValueInputOptionEnum.RAW; req.Execute(); status.Text="Экспортировано в Google Sheets";
        }
        private void ExportExcel()
        {
            var rows=ExportRows(); using var d=new SaveFileDialog { Filter="Excel (*.xlsx)|*.xlsx", FileName="СЛАУ.xlsx" }; if(d.ShowDialog()!=DialogResult.OK) return;
            using var book=new ClosedXML.Excel.XLWorkbook(); var sheet=book.Worksheets.Add("СЛАУ");
            for(int i=0;i<rows.Count;i++) for(int j=0;j<rows[i].Count;j++) { var c=sheet.Cell(i+1,j+1); if(rows[i][j] is double v) c.Value=v; else c.Value=Convert.ToString(rows[i][j]) ?? ""; }
            book.SaveAs(d.FileName); status.Text="Экспортировано в Excel";
        }
        private void Safe(Action action) { try { action(); } catch(OperationCanceledException) {} catch(Exception ex) { MessageBox.Show(this,ex.Message,"СЛАУ",MessageBoxButtons.OK,MessageBoxIcon.Warning); } }
    }
}
