using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Okna1
{
    public partial class FormClient : Form
    {
        public FormClient()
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
            da = new SqlDataAdapter("select * from Client1", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Client1");
            dataGridView1.DataSource=ds.Tables["Client1"];
            dataGridView1.Columns[0].HeaderText="Id клиента";
            dataGridView1.Columns[1].HeaderText="Клиент";
            dataGridView1.Columns[2].HeaderText="Телефон";
            con.Close();
        }

        private void client1BindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.client1BindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.okna1DBDataSet);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Get_List();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Client1 (Fio, Telephone) " +
                "VALUES (@Fio, @Telephone)";
            cmd.Parameters.AddWithValue("@Fio", textBox1.Text);
            cmd.Parameters.AddWithValue("@Telephone", textBox2.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Get_List();
            vidimost();
        }
        void vidimost()
        {
            textBox1.Text="";
            textBox2.Text="";
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand();
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = " delete from Client1 where Id_client= " + dataGridView1[0, dataGridView1.CurrentRow.Index].Value.ToString();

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

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Client1"];
            this.Validate();
            string keyword = textBox1.Text;
            binding.Filter = "Fio like" + "'" + keyword + "%" + "'";
            textBox1.Text = "";
        }

        private void buttonAll_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Client1"];
            this.Validate();
            binding.Filter = "";
            textBox1.Text = "";
        }
    }
}
