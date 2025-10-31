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
    public partial class FormSostav : Form
    {
        public FormSostav()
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
            da = new SqlDataAdapter("select * from Sostav_zakaz", con);
            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Sostav_zakaz");
            sostav_zakazDataGridView.DataSource = ds.Tables["Sostav_zakaz"];
            sostav_zakazDataGridView.Columns[0].HeaderText = "ID Состава";
            sostav_zakazDataGridView.Columns[1].HeaderText = "Клиент";
            sostav_zakazDataGridView.Columns[2].HeaderText = "Высота окна";
            sostav_zakazDataGridView.Columns[3].HeaderText = "Ширина окна";
            sostav_zakazDataGridView.Columns[4].HeaderText = "Материал";
            sostav_zakazDataGridView.Columns[5].HeaderText = "Подоконик";
            sostav_zakazDataGridView.Columns[6].HeaderText = "Заказ";
            sostav_zakazDataGridView.Columns[7].HeaderText = "Ручка";
            sostav_zakazDataGridView.Columns[8].HeaderText = "Петли";
            sostav_zakazDataGridView.Columns[9].HeaderText = "Замок";
            sostav_zakazDataGridView.Columns[10].HeaderText = "Количесво";
            sostav_zakazDataGridView.Columns[11].HeaderText = "Стоимость";
            con.Close();
        }

        private void FormSostav_Load(object sender, EventArgs e)
        {
            Get_List();
            LoadClient();
            LoadMaterial();
            LoadRuchka();
            LoadPetli();
            LoadZamok();
            LoadZakaz();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(heightTextBox.Text) ||
                string.IsNullOrWhiteSpace(widthTextBox.Text) ||
                string.IsNullOrWhiteSpace(comboBoxmaterial.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text) ||
                string.IsNullOrWhiteSpace(comboBoxruchka.Text) ||
                string.IsNullOrWhiteSpace(comboBoxpetli.Text) ||
                string.IsNullOrWhiteSpace(comboBoxzamok.Text) ||
                string.IsNullOrWhiteSpace(comboBoxclient.Text) ||
                string.IsNullOrWhiteSpace(kolvoTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Объявляем переменные для цен
            decimal priceRuchka = 0;
            decimal pricePetli = 0;
            decimal priceZamok = 0;
            decimal priceMaterial = 0;
            decimal pricePodokonnik = 0;
            decimal height = 0;
            decimal width = 0;
            int quantity = 0;

            using (SqlCommand cmdPrice = new SqlCommand())
            {
                con.Open();
                cmdPrice.Connection = con;

                // Получение цены ручки
                cmdPrice.CommandText = "SELECT Cost FROM Ruchka WHERE Type_ruchka = @Ruchka";
                cmdPrice.Parameters.AddWithValue("@Ruchka", comboBoxruchka.Text);
                priceRuchka = (decimal)cmdPrice.ExecuteScalar();

                // Получение цены петли
                cmdPrice.CommandText = "SELECT Cost FROM Petli WHERE Type_petli = @Petli";
                cmdPrice.Parameters.Clear();
                cmdPrice.Parameters.AddWithValue("@Petli", comboBoxpetli.Text);
                pricePetli = (decimal)cmdPrice.ExecuteScalar();

                // Получение цены замка
                cmdPrice.CommandText = "SELECT Cost FROM Zamok WHERE Type_Zamok = @Zamok";
                cmdPrice.Parameters.Clear();
                cmdPrice.Parameters.AddWithValue("@Zamok", comboBoxzamok.Text);
                priceZamok = (decimal)cmdPrice.ExecuteScalar();

                // Получение цены материала
                cmdPrice.CommandText = "SELECT Cost_edinica FROM Material WHERE Name_material = @Material";
                cmdPrice.Parameters.Clear();
                cmdPrice.Parameters.AddWithValue("@Material", comboBoxmaterial.Text);
                priceMaterial = (decimal)cmdPrice.ExecuteScalar();

                con.Close();
            }
            // Обработка подоконника (наличие)
            if (statusCheckBox.Checked)
                pricePodokonnik = 2000;
            else
                pricePodokonnik = 0;

            // Конвертация высоты и ширины в decimal
            if (!decimal.TryParse(heightTextBox.Text, out height))
            {
                MessageBox.Show("Некорректное значение высоты!", "Ошибка");
                con.Close();
                return;
            }

            if (!decimal.TryParse(widthTextBox.Text, out width))
            {
                MessageBox.Show("Некорректное значение ширины!", "Ошибка");
                con.Close();
                return;
            }

            // Получение количества
            if (!int.TryParse(kolvoTextBox.Text, out quantity))
            {
                MessageBox.Show("Некорректное значение количества!", "Ошибка");
                con.Close();
                return;
            }

            con.Close();


            // Расчет стоимости по высоте и ширине (по 10 за см)
            decimal sizeCost = ((height * 10) + (width * 10)) * 10;

            // Итоговая цена за единицу
            decimal totalPricePerUnit = priceRuchka + pricePetli + priceZamok + priceMaterial + pricePodokonnik + sizeCost;

            // Итоговая цена за количество
            decimal finalPrice = totalPricePerUnit * quantity;

            // Вставка данных с рассчитанной ценой
            using (SqlCommand cmd = new SqlCommand())
            {
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = "INSERT INTO Sostav_zakaz (Height, Width, Material, Podokonnik," +
                    "Id_zakaz, id_ruchka, id_petli, id_zamok, id_client, Kolvo, cena) " +
                    "VALUES (@Height, @Width, @Material, @Podokonnik, " +
                    "@Id_zakaz, @id_ruchka, @id_petli, @id_zamok, @id_client, @Kolvo, @cena)";

                cmd.Parameters.AddWithValue("@id_client", comboBoxclient.Text);
                cmd.Parameters.AddWithValue("@Height", heightTextBox.Text);
                cmd.Parameters.AddWithValue("@Width", widthTextBox.Text);
                cmd.Parameters.AddWithValue("@Material", comboBoxmaterial.Text);
                cmd.Parameters.AddWithValue("@Podokonnik", statusCheckBox.Checked);
                cmd.Parameters.AddWithValue("@Id_zakaz", comboBox1.Text);
                cmd.Parameters.AddWithValue("@id_ruchka", comboBoxruchka.Text);
                cmd.Parameters.AddWithValue("@id_petli", comboBoxpetli.Text);
                cmd.Parameters.AddWithValue("@id_zamok", comboBoxzamok.Text);
                cmd.Parameters.AddWithValue("@Kolvo", kolvoTextBox.Text);
                cmd.Parameters.AddWithValue("@cena", finalPrice);

                cmd.ExecuteNonQuery();
                con.Close();
            }

            Get_List();
            vidimost();
        }

        void vidimost()
        {
            comboBoxclient.Text = "";
            heightTextBox.Text = "";
            widthTextBox.Text = "";
            comboBoxmaterial.Text = "";
            comboBox1.Text = "";
            comboBoxruchka.Text = "";
            comboBoxpetli.Text = "";
            comboBoxzamok.Text = "";
            kolvoTextBox.Text = "";
            statusCheckBox.Checked = false;
        }
        void LoadClient()
        {
            comboBoxclient.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Fio FROM Client1", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBoxclient.Items.Add(reader["Fio"].ToString());
                }

                reader.Close();
            }
        }

        void LoadMaterial()
        {
            comboBoxmaterial.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Name_material FROM Material", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBoxmaterial.Items.Add(reader["Name_material"].ToString());
                }

                reader.Close();
            }
        }

        void LoadRuchka()
        {
            comboBoxruchka.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Type_ruchka FROM Ruchka", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBoxruchka.Items.Add(reader["Type_ruchka"].ToString());
                }

                reader.Close();
            }
        }

        void LoadPetli()
        {
            comboBoxpetli.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Type_petli FROM Petli", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBoxpetli.Items.Add(reader["Type_petli"].ToString());
                }

                reader.Close();
            }
        }

        void LoadZamok()
        {
            comboBoxzamok.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                SqlCommand cmd = new SqlCommand("SELECT Type_zamok FROM Zamok", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBoxzamok.Items.Add(reader["Type_zamok"].ToString());
                }

                reader.Close();
            }
        }

        void LoadZakaz()
        {
            comboBox1.Items.Clear();

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Okna1DB.mdf;Integrated Security=True;Connect Timeout=30"))
            {
                SqlCommand cmd = new SqlCommand("SELECT id_zakaz FROM Zakaz", con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["id_zakaz"].ToString());
                }

                reader.Close();
            }
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand();
                con.Open();
                cmd.Connection = con;
                cmd.CommandText = " delete from Sostav_zakaz where Id_sostav= " + sostav_zakazDataGridView[0, sostav_zakazDataGridView.CurrentRow.Index].Value.ToString();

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
            binding.DataSource = ds.Tables["Sostav_zakaz"];
            this.Validate();
            string keyword = comboBoxclient.Text;
            binding.Filter = "id_client like" + "'" + keyword + "%" + "'";
            comboBoxclient.Text = "";
        }

        private void buttonAll_Click(object sender, EventArgs e)
        {
            BindingSource binding = new BindingSource();
            binding.DataSource = ds.Tables["Sostav_zakaz"];
            this.Validate();
            binding.Filter = "";
        }
    }
}
