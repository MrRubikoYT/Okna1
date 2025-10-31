using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Okna1
{
    public partial class FormZakaz : Form
    {
        public FormZakaz()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;
        void Get_List()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30");
            da = new SqlDataAdapter("select * from Zakaz", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Zakaz");
            zakazDataGridView.DataSource = ds.Tables["Zakaz"];
            zakazDataGridView.Columns[0].HeaderText = "Id заказа";
            zakazDataGridView.Columns[1].HeaderText = "Id клиента";
            zakazDataGridView.Columns[2].HeaderText = "Дата заказа";
            zakazDataGridView.Columns[3].HeaderText = "Срок изготовления";
            zakazDataGridView.Columns[4].HeaderText = "Статус оплаты";
            con.Close();
        }
        private void FormZakaz_Load(object sender, EventArgs e)
        {
            Get_List();
            LoadClient();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Zakaz"];
            this.Validate();
            string keyword = comboBox1.Text;
            binding.Filter = "id_client like" + "'" + keyword + "%" + "'";
            comboBox1.Text = "";
        }

        void vidimost()
        {
            comboBox1.Text ="";
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Zakaz (Id_client, Date_zakaz, Date_order, Status) " +
                "VALUES (@Id_client, @Date_zakaz, @Date_order, @Status)";
            cmd.Parameters.AddWithValue("@Id_client", comboBox1.Text);
            cmd.Parameters.AddWithValue("@Date_zakaz", zakazDateTimePicker.Value);
            cmd.Parameters.AddWithValue("@Date_order", orderDateTimePicker.Value);
            cmd.Parameters.AddWithValue("@Status", statusCheckBox.Checked);
            cmd.ExecuteNonQuery();
            con.Close();
            Get_List();
            vidimost();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand();
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = " delete from Zakaz where Id_zakaz= " + zakazDataGridView[0, zakazDataGridView.CurrentRow.Index].Value.ToString();

                DialogResult rezalt = MessageBox.Show("Удалить запись? ", "УДАЛЕНИЕ",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (rezalt == DialogResult.Yes)
                {
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                Get_List();
            }
            catch (SqlException ex) when (ex.Message.Contains("REFERENCE constraint"))
            {
                MessageBox.Show("Нельзя удалить клиента, пока существуют связанные записи в заказах.");
            }
        }

        private void buttonAll_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Zakaz"];
            this.Validate();
            binding.Filter = "";
        }

        void LoadClient()
        {
            comboBox1.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Fio FROM Client1", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["Fio"].ToString());
                }

                reader.Close();
            }
        }
    }
}
