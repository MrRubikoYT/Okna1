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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Okna1
{
    public partial class FormMaterial : Form
    {
        public FormMaterial()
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
            da = new SqlDataAdapter("select * from Material", con);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);

            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Material");

            dataGridView1.DataSource = ds.Tables["Material"];

            dataGridView1.Columns[0].HeaderText = "Id материала";
            dataGridView1.Columns[1].HeaderText = "Материал";
            dataGridView1.Columns[2].HeaderText = "Единица измерения";
            dataGridView1.Columns[3].HeaderText = "Стоимость за единицу";
            con.Close();
        }

        private void FormMaterial_Load(object sender, EventArgs e)
        {
            Get_List();
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = " delete from Material  where Id_material= " + dataGridView1[0, dataGridView1.CurrentRow.Index].Value.ToString();

            DialogResult rezalt = MessageBox.Show("Удалить запись? ", "УДАЛЕНИЕ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rezalt == DialogResult.Yes)
            {
                cmd.ExecuteNonQuery();
            }
            con.Close();
            Get_List();
        }
        void vidimost()
        {
            textBoxMaterial.Text = "";
            textBoxEdinica.Text = "";
            textBoxCost.Text = "";
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Material"];
            this.Validate();
            string keyword = textBoxMaterial.Text;
            binding.Filter = "Name_material like"+"'"+keyword+ "%"+ "'";
            textBoxMaterial.Text = "";
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "INSERT INTO Material (Name_material, Edinica_izm, Cost_edinica) " +
                "VALUES (@Name_material, @Edinica_izm, @Cost_edinica)";

            cmd.Parameters.AddWithValue("@Name_material", textBoxMaterial.Text);
            cmd.Parameters.AddWithValue("@Edinica_izm", textBoxEdinica.Text);
            cmd.Parameters.AddWithValue("@Cost_edinica", textBoxCost.Text);
            cmd.ExecuteNonQuery();
            con.Close();
            Get_List();
            vidimost();
        }

        private void buttonAll_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Material"];
            this.Validate();
            binding.Filter = "";
        }
    }
}
