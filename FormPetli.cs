using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Okna1
{
    public partial class FormPetli : Form
    {
        public FormPetli()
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
            da = new SqlDataAdapter("select * from Petli", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Petli");
            petliDataGridView.DataSource = ds.Tables["Petli"];
            petliDataGridView.Columns[0].HeaderText = "Id петель";
            petliDataGridView.Columns[1].HeaderText = "Тип петль";
            petliDataGridView.Columns[2].HeaderText = "Материал";
            petliDataGridView.Columns[3].HeaderText = "Стоимость за единицу";
            con.Close();
        }

        private void FormPetli_Load(object sender, EventArgs e)
        {
            Get_List();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand();
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = " delete from Petli  where Id_petli= " + petliDataGridView[0, petliDataGridView.CurrentRow.Index].Value.ToString();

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

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Petli (Type_petli, Material, Cost) " +
                "VALUES (@Type_petli, @Material, @Cost)";
            cmd.Parameters.AddWithValue("@Type_petli", textBoxPetli.Text);
            cmd.Parameters.AddWithValue("@Material", textBoxMaterial.Text);
            cmd.Parameters.AddWithValue("@Cost", textBoxCost.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Get_List();
            vidimost();
        }
        void vidimost()
        {
            textBoxPetli.Text ="";
            textBoxMaterial.Text = "";
            textBoxCost.Text = "";
        }
        private void buttonAll_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Petli"];
            this.Validate();
            binding.Filter = "";
            vidimost();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Petli"];
            this.Validate();
            string keyword = textBoxPetli.Text;
            binding.Filter = "Type_petli like"+"'"+keyword+ "%"+ "'";
            textBoxPetli.Text = "";
        }
    }
}
