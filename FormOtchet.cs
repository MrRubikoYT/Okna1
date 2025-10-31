using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Okna1
{
    public partial class FormOtchet : Form
    {
        public FormOtchet()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;
        private Excel.Application excelapp;
        private Excel.Window excelwindow;
        private Excel.Worksheet excelsheet;
        private Excel.Workbooks excelbook;
        void Get_List()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30");
            da = new SqlDataAdapter("select * from SostavZakazDetails", con);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);

            ds = new DataSet();
            con.Open();
            da.Fill(ds, "SostavZakazDetails");

            sostavZakazDetailsDataGridView.DataSource = ds.Tables["SostavZakazDetails"];

            sostavZakazDetailsDataGridView.Columns[0].HeaderText = "Клиент";
            sostavZakazDetailsDataGridView.Columns[1].HeaderText = "ID Заказа";
            sostavZakazDetailsDataGridView.Columns[2].HeaderText = "Количество";
            sostavZakazDetailsDataGridView.Columns[3].HeaderText = "Цена";
            sostavZakazDetailsDataGridView.Columns[4].HeaderText = "Дата заказа";
            sostavZakazDetailsDataGridView.Columns[5].HeaderText = "Дата доставки";
            con.Close();
        }
        private void FormOtchet_Load(object sender, EventArgs e)
        {
            Get_List();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Excel.Application excelapp = new Excel.Application();
            excelapp.Visible = true;
            excelapp.SheetsInNewWorkbook = 1;
            excelapp.Workbooks.Add(Type.Missing);

            Excel.Range headerRange = (Excel.Range)excelapp.get_Range("A1", "G1").Cells;
            headerRange.Merge(Type.Missing);
            excelapp.Cells[1, 1].Value = "Заказы за период с " + dateTimePicker1.Text + " по " + dateTimePicker2.Text;
            excelapp.Cells[1, 1].Font.Size = 14;
            excelapp.Cells[1, 1].Font.Italic = true;
            excelapp.Cells[1, 1].Font.Bold = true;
            excelapp.Cells[1, 1].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

            excelapp.Cells[3, 1].Value = "№";
            excelapp.Cells[3, 1].Font.Size = 14;
            excelapp.Cells[3, 1].Font.Italic = true;
            excelapp.Cells[3, 1].Font.Bold = true;
            excelapp.Cells[3, 1].Borders.LineStyle = 1;
            excelapp.Cells[3, 1].Borders.Weight = Excel.XlBorderWeight.xlThick;
            excelapp.Columns[1].ColumnWidth = 5;

            excelapp.Cells[3, 2].Value = "Клиент";
            excelapp.Cells[3, 2].Font.Size = 14;
            excelapp.Cells[3, 2].Font.Italic = true;
            excelapp.Cells[3, 2].Font.Bold = true;
            excelapp.Cells[3, 2].Borders.LineStyle = 1;
            excelapp.Cells[3, 2].Borders.Weight = Excel.XlBorderWeight.xlThick;
            excelapp.Columns[2].ColumnWidth = 30;

            excelapp.Cells[3, 3].Value = "Id заказа";
            excelapp.Cells[3, 3].Font.Size = 14;
            excelapp.Cells[3, 3].Font.Italic = true;
            excelapp.Cells[3, 3].Font.Bold = true;
            excelapp.Cells[3, 3].Borders.LineStyle = 1;
            excelapp.Cells[3, 3].Borders.Weight = Excel.XlBorderWeight.xlThick;
            excelapp.Columns[3].ColumnWidth = 12;

            excelapp.Cells[3, 4].Value = "Количество";
            excelapp.Cells[3, 4].Font.Size = 14;
            excelapp.Cells[3, 4].Font.Italic = true;
            excelapp.Cells[3, 4].Font.Bold = true;
            excelapp.Cells[3, 4].Borders.LineStyle = 1;
            excelapp.Cells[3, 4].Borders.Weight = Excel.XlBorderWeight.xlThick;
            excelapp.Columns[4].ColumnWidth = 12;

            excelapp.Cells[3, 5].Value = "Цена";
            excelapp.Cells[3, 5].Font.Size = 14;
            excelapp.Cells[3, 5].Font.Italic = true;
            excelapp.Cells[3, 5].Font.Bold = true;
            excelapp.Cells[3, 5].Borders.LineStyle = 1;
            excelapp.Cells[3, 5].Borders.Weight = Excel.XlBorderWeight.xlThick;
            excelapp.Columns[5].ColumnWidth = 12;

            excelapp.Cells[3, 6].Value = "Дата заказа";
            excelapp.Cells[3, 6].Font.Size = 14;
            excelapp.Cells[3, 6].Font.Italic = true;
            excelapp.Cells[3, 6].Font.Bold = true;
            excelapp.Cells[3, 6].Borders.LineStyle = 1;
            excelapp.Cells[3, 6].Borders.Weight = Excel.XlBorderWeight.xlThick;
            excelapp.Columns[6].ColumnWidth = 15;

            excelapp.Cells[3, 7].Value = "Дата доставки";
            excelapp.Cells[3, 7].Font.Size = 14;
            excelapp.Cells[3, 7].Font.Italic = true;
            excelapp.Cells[3, 7].Font.Bold = true;
            excelapp.Cells[3, 7].Borders.LineStyle = 1;
            excelapp.Cells[3, 7].Borders.Weight = Excel.XlBorderWeight.xlThick;
            excelapp.Columns[7].ColumnWidth = 15;

            string sql = @"
                        SELECT Клиент, Id_заказа, Количество, Цена, Дата_заказа, Дата_доставки
                        FROM SostavZakazDetails
                        WHERE Дата_заказа >= @StartDate AND Дата_заказа <= @EndDate";

            string connstring = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30";

            using (SqlConnection conn = new SqlConnection(connstring))
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand(sql, conn))
                {
                    command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = dateTimePicker1.Value.Date;
                    command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = dateTimePicker2.Value.Date;

                    using (SqlDataReader dr = command.ExecuteReader())
                    {
                        int rowIndex = 4;
                        int counter = 1;

                        while (dr.Read())
                        {
                            excelapp.Cells[rowIndex, 1].Value = counter++;
                            excelapp.Cells[rowIndex, 2].Value = dr["Клиент"].ToString();
                            excelapp.Cells[rowIndex, 3].Value = dr["Id_заказа"].ToString();
                            excelapp.Cells[rowIndex, 4].Value = dr["Количество"].ToString();
                            excelapp.Cells[rowIndex, 5].Value = dr["Цена"].ToString();

                            if (DateTime.TryParse(dr["Дата_заказа"].ToString(), out DateTime dateZakaz))
                                excelapp.Cells[rowIndex, 6].Value = dateZakaz.ToString("dd.MM.yyyy");
                            else
                                excelapp.Cells[rowIndex, 6].Value = dr["Дата_заказа"].ToString();

                            if (DateTime.TryParse(dr["Дата_доставки"].ToString(), out DateTime dateOrder))
                                excelapp.Cells[rowIndex, 7].Value = dateOrder.ToString("dd.MM.yyyy");
                            else
                                excelapp.Cells[rowIndex, 7].Value = dr["Дата_доставки"].ToString();

                            for (int col = 1; col <= 7; col++)
                            {
                                Excel.Range cell = (Excel.Range)excelapp.Cells[rowIndex, col];
                                cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                cell.Borders.Weight = Excel.XlBorderWeight.xlThin;
                            }

                            rowIndex++;
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["SostavZakazDetails"];
            this.Validate();

            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date;

            if (fromDate <= toDate)
            {
                // Форматируем даты для фильтра (для DataView/BindingSource используется формат MM/dd/yyyy)
                string filter = $"[Дата_заказа] >= #{fromDate:MM/dd/yyyy}# AND [Дата_заказа] <= #{toDate:MM/dd/yyyy}#";
                binding.Filter = filter;
            }
            else
            {
                MessageBox.Show("Дата начала должна быть меньше или равна дате окончания");
                binding.RemoveFilter();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["SostavZakazDetails"];
            this.Validate();
            binding.Filter = "";
        }
    }
}
