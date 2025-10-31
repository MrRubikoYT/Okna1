using Microsoft.Office.Interop.Excel;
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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30");

            SqlCommand cmd = new SqlCommand("Check_Login", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@login", textBoxLogin.Text.Trim());
            cmd.Parameters.AddWithValue("@password", textBoxPassword.Text.Trim());

            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            System.Data.DataTable dt = new System.Data.DataTable();
            sda.Fill(dt);
            con.Close();

            if (dt.Rows.Count > 0)
            {
                FormGlav gl = new FormGlav();
                this.Hide();
                gl.Show();
            }
            else
            {
                MessageBox.Show("Введите правильно логин и пароль.");
            }
        }
    }
}
