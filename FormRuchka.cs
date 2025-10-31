using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Okna1
{
    public partial class FormRuchka : Form
    {
        public FormRuchka()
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
            da = new SqlDataAdapter("select * from Ruchka", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Ruchka");
            ruchkaDataGridView.DataSource = ds.Tables["Ruchka"];
            ruchkaDataGridView.Columns[0].HeaderText = "Id ручки";
            ruchkaDataGridView.Columns[1].HeaderText = "Тип петль";
            ruchkaDataGridView.Columns[2].HeaderText = "Материал";
            ruchkaDataGridView.Columns[3].HeaderText = "Стоимость за единицу";
            con.Close();
        }

        private void FormRuchka_Load(object sender, EventArgs e)
        {
            Get_List();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Ruchka (Type_ruchka, Material, Cost) " +
                "VALUES (@Type_ruchka, @Material, @Cost)";
            cmd.Parameters.AddWithValue("@Type_ruchka", textBoxRuchka.Text);
            cmd.Parameters.AddWithValue("@Material", textBoxMaterial.Text);
            cmd.Parameters.AddWithValue("@Cost", textBoxCost.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Get_List();
            vidimost();
        }
        void vidimost()
        {
            textBoxRuchka.Text = "";
            textBoxMaterial.Text = "";
            textBoxCost.Text = "";
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            try 
            {
                cmd = new SqlCommand();
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = " delete from Ruchka  where Id_ruchka= " + ruchkaDataGridView[0, ruchkaDataGridView.CurrentRow.Index].Value.ToString();

                DialogResult rezalt = MessageBox.Show("Удалить запись? ", "УДАЛЕНИЕ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (rezalt == DialogResult.Yes)
                {
                    cmd.ExecuteNonQuery();
                }
                con.Close();
                Get_List();
            }
            catch (SqlException ex) when(ex.Message.Contains("REFERENCE constraint"))
            {
                MessageBox.Show("Нельзя удалить клиента, пока существуют связанные записи в заказах.");
                con.Close();
            }
}

        private void buttonAll_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Ruchka"];
            this.Validate();
            binding.Filter = "";
            vidimost();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Ruchka"];
            this.Validate();
            string keyword = textBoxRuchka.Text;
            binding.Filter = "Type_ruchka like" + "'" + keyword + "%" + "'";
            vidimost();
        }
    }
}
