namespace Okna1
{
    partial class FormSostav
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label clientLabel;
            System.Windows.Forms.Label heightLabel;
            System.Windows.Forms.Label widthLabel;
            System.Windows.Forms.Label materialLabel;
            System.Windows.Forms.Label podokonnikLabel;
            System.Windows.Forms.Label id_zakazLabel;
            System.Windows.Forms.Label ruchkaLabel;
            System.Windows.Forms.Label petliLabel;
            System.Windows.Forms.Label zamokLabel;
            System.Windows.Forms.Label kolvoLabel;
            this.buttonAdd = new System.Windows.Forms.Button();
            this.heightTextBox = new System.Windows.Forms.TextBox();
            this.widthTextBox = new System.Windows.Forms.TextBox();
            this.statusCheckBox = new System.Windows.Forms.CheckBox();
            this.kolvoTextBox = new System.Windows.Forms.TextBox();
            this.comboBoxclient = new System.Windows.Forms.ComboBox();
            this.comboBoxmaterial = new System.Windows.Forms.ComboBox();
            this.comboBoxruchka = new System.Windows.Forms.ComboBox();
            this.comboBoxpetli = new System.Windows.Forms.ComboBox();
            this.comboBoxzamok = new System.Windows.Forms.ComboBox();
            this.buttonAll = new System.Windows.Forms.Button();
            this.buttonDel = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.okna1DBDataSet = new Okna1.Okna1DBDataSet();
            this.sostav_zakazBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sostav_zakazTableAdapter = new Okna1.Okna1DBDataSetTableAdapters.Sostav_zakazTableAdapter();
            this.tableAdapterManager = new Okna1.Okna1DBDataSetTableAdapters.TableAdapterManager();
            this.sostav_zakazDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            clientLabel = new System.Windows.Forms.Label();
            heightLabel = new System.Windows.Forms.Label();
            widthLabel = new System.Windows.Forms.Label();
            materialLabel = new System.Windows.Forms.Label();
            podokonnikLabel = new System.Windows.Forms.Label();
            id_zakazLabel = new System.Windows.Forms.Label();
            ruchkaLabel = new System.Windows.Forms.Label();
            petliLabel = new System.Windows.Forms.Label();
            zamokLabel = new System.Windows.Forms.Label();
            kolvoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.okna1DBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sostav_zakazBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sostav_zakazDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // clientLabel
            // 
            clientLabel.AutoSize = true;
            clientLabel.Location = new System.Drawing.Point(41, 9);
            clientLabel.Name = "clientLabel";
            clientLabel.Size = new System.Drawing.Size(46, 13);
            clientLabel.TabIndex = 23;
            clientLabel.Text = "Клиент:";
            // 
            // heightLabel
            // 
            heightLabel.AutoSize = true;
            heightLabel.Location = new System.Drawing.Point(41, 35);
            heightLabel.Name = "heightLabel";
            heightLabel.Size = new System.Drawing.Size(75, 13);
            heightLabel.TabIndex = 25;
            heightLabel.Text = "Высота окна:";
            // 
            // widthLabel
            // 
            widthLabel.AutoSize = true;
            widthLabel.Location = new System.Drawing.Point(41, 61);
            widthLabel.Name = "widthLabel";
            widthLabel.Size = new System.Drawing.Size(76, 13);
            widthLabel.TabIndex = 27;
            widthLabel.Text = "Ширина окна:";
            // 
            // materialLabel
            // 
            materialLabel.AutoSize = true;
            materialLabel.Location = new System.Drawing.Point(41, 87);
            materialLabel.Name = "materialLabel";
            materialLabel.Size = new System.Drawing.Size(60, 13);
            materialLabel.TabIndex = 29;
            materialLabel.Text = "Материал:";
            // 
            // podokonnikLabel
            // 
            podokonnikLabel.AutoSize = true;
            podokonnikLabel.Location = new System.Drawing.Point(41, 115);
            podokonnikLabel.Name = "podokonnikLabel";
            podokonnikLabel.Size = new System.Drawing.Size(72, 13);
            podokonnikLabel.TabIndex = 31;
            podokonnikLabel.Text = "Подоконник:";
            // 
            // id_zakazLabel
            // 
            id_zakazLabel.AutoSize = true;
            id_zakazLabel.Location = new System.Drawing.Point(339, 9);
            id_zakazLabel.Name = "id_zakazLabel";
            id_zakazLabel.Size = new System.Drawing.Size(58, 13);
            id_zakazLabel.TabIndex = 33;
            id_zakazLabel.Text = "Id заказа:";
            // 
            // ruchkaLabel
            // 
            ruchkaLabel.AutoSize = true;
            ruchkaLabel.Location = new System.Drawing.Point(339, 35);
            ruchkaLabel.Name = "ruchkaLabel";
            ruchkaLabel.Size = new System.Drawing.Size(39, 13);
            ruchkaLabel.TabIndex = 35;
            ruchkaLabel.Text = "Ручка:";
            // 
            // petliLabel
            // 
            petliLabel.AutoSize = true;
            petliLabel.Location = new System.Drawing.Point(339, 61);
            petliLabel.Name = "petliLabel";
            petliLabel.Size = new System.Drawing.Size(41, 13);
            petliLabel.TabIndex = 37;
            petliLabel.Text = "Петли:";
            // 
            // zamokLabel
            // 
            zamokLabel.AutoSize = true;
            zamokLabel.Location = new System.Drawing.Point(339, 87);
            zamokLabel.Name = "zamokLabel";
            zamokLabel.Size = new System.Drawing.Size(43, 13);
            zamokLabel.TabIndex = 39;
            zamokLabel.Text = "Замок:";
            // 
            // kolvoLabel
            // 
            kolvoLabel.AutoSize = true;
            kolvoLabel.Location = new System.Drawing.Point(339, 113);
            kolvoLabel.Name = "kolvoLabel";
            kolvoLabel.Size = new System.Drawing.Size(69, 13);
            kolvoLabel.TabIndex = 41;
            kolvoLabel.Text = "Количество:";
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(12, 336);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonAdd.Size = new System.Drawing.Size(68, 23);
            this.buttonAdd.TabIndex = 23;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // heightTextBox
            // 
            this.heightTextBox.Location = new System.Drawing.Point(123, 32);
            this.heightTextBox.Name = "heightTextBox";
            this.heightTextBox.Size = new System.Drawing.Size(104, 20);
            this.heightTextBox.TabIndex = 26;
            // 
            // widthTextBox
            // 
            this.widthTextBox.Location = new System.Drawing.Point(123, 58);
            this.widthTextBox.Name = "widthTextBox";
            this.widthTextBox.Size = new System.Drawing.Size(104, 20);
            this.widthTextBox.TabIndex = 28;
            // 
            // statusCheckBox
            // 
            this.statusCheckBox.Location = new System.Drawing.Point(123, 110);
            this.statusCheckBox.Name = "statusCheckBox";
            this.statusCheckBox.Size = new System.Drawing.Size(104, 24);
            this.statusCheckBox.TabIndex = 32;
            this.statusCheckBox.UseVisualStyleBackColor = true;
            // 
            // kolvoTextBox
            // 
            this.kolvoTextBox.Location = new System.Drawing.Point(421, 110);
            this.kolvoTextBox.Name = "kolvoTextBox";
            this.kolvoTextBox.Size = new System.Drawing.Size(104, 20);
            this.kolvoTextBox.TabIndex = 42;
            // 
            // comboBoxclient
            // 
            this.comboBoxclient.DisplayMember = "Клиент";
            this.comboBoxclient.FormattingEnabled = true;
            this.comboBoxclient.Location = new System.Drawing.Point(123, 6);
            this.comboBoxclient.Name = "comboBoxclient";
            this.comboBoxclient.Size = new System.Drawing.Size(104, 21);
            this.comboBoxclient.TabIndex = 43;
            this.comboBoxclient.ValueMember = "Клиент";
            // 
            // comboBoxmaterial
            // 
            this.comboBoxmaterial.FormattingEnabled = true;
            this.comboBoxmaterial.Location = new System.Drawing.Point(123, 83);
            this.comboBoxmaterial.Name = "comboBoxmaterial";
            this.comboBoxmaterial.Size = new System.Drawing.Size(104, 21);
            this.comboBoxmaterial.TabIndex = 44;
            // 
            // comboBoxruchka
            // 
            this.comboBoxruchka.DisplayMember = "Клиент";
            this.comboBoxruchka.FormattingEnabled = true;
            this.comboBoxruchka.Location = new System.Drawing.Point(421, 32);
            this.comboBoxruchka.Name = "comboBoxruchka";
            this.comboBoxruchka.Size = new System.Drawing.Size(104, 21);
            this.comboBoxruchka.TabIndex = 45;
            this.comboBoxruchka.ValueMember = "Клиент";
            // 
            // comboBoxpetli
            // 
            this.comboBoxpetli.DisplayMember = "Клиент";
            this.comboBoxpetli.FormattingEnabled = true;
            this.comboBoxpetli.Location = new System.Drawing.Point(421, 58);
            this.comboBoxpetli.Name = "comboBoxpetli";
            this.comboBoxpetli.Size = new System.Drawing.Size(104, 21);
            this.comboBoxpetli.TabIndex = 46;
            this.comboBoxpetli.ValueMember = "Клиент";
            // 
            // comboBoxzamok
            // 
            this.comboBoxzamok.DisplayMember = "Клиент";
            this.comboBoxzamok.FormattingEnabled = true;
            this.comboBoxzamok.Location = new System.Drawing.Point(421, 84);
            this.comboBoxzamok.Name = "comboBoxzamok";
            this.comboBoxzamok.Size = new System.Drawing.Size(104, 21);
            this.comboBoxzamok.TabIndex = 47;
            this.comboBoxzamok.ValueMember = "Клиент";
            // 
            // buttonAll
            // 
            this.buttonAll.Location = new System.Drawing.Point(193, 336);
            this.buttonAll.Name = "buttonAll";
            this.buttonAll.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonAll.Size = new System.Drawing.Size(86, 23);
            this.buttonAll.TabIndex = 49;
            this.buttonAll.Text = "Показать все";
            this.buttonAll.UseVisualStyleBackColor = true;
            this.buttonAll.Click += new System.EventHandler(this.buttonAll_Click);
            // 
            // buttonDel
            // 
            this.buttonDel.Location = new System.Drawing.Point(101, 336);
            this.buttonDel.Name = "buttonDel";
            this.buttonDel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonDel.Size = new System.Drawing.Size(75, 23);
            this.buttonDel.TabIndex = 48;
            this.buttonDel.Text = "Удалить";
            this.buttonDel.UseVisualStyleBackColor = true;
            this.buttonDel.Click += new System.EventHandler(this.buttonDel_Click);
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(242, 6);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonSearch.Size = new System.Drawing.Size(75, 24);
            this.buttonSearch.TabIndex = 50;
            this.buttonSearch.Text = "Поиск";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // comboBox1
            // 
            this.comboBox1.DisplayMember = "Клиент";
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(421, 5);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(104, 21);
            this.comboBox1.TabIndex = 51;
            this.comboBox1.ValueMember = "Клиент";
            // 
            // okna1DBDataSet
            // 
            this.okna1DBDataSet.DataSetName = "Okna1DBDataSet";
            this.okna1DBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // sostav_zakazBindingSource
            // 
            this.sostav_zakazBindingSource.DataMember = "Sostav_zakaz";
            this.sostav_zakazBindingSource.DataSource = this.okna1DBDataSet;
            // 
            // sostav_zakazTableAdapter
            // 
            this.sostav_zakazTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Client1TableAdapter = null;
            this.tableAdapterManager.MaterialTableAdapter = null;
            this.tableAdapterManager.PetliTableAdapter = null;
            this.tableAdapterManager.RuchkaTableAdapter = null;
            this.tableAdapterManager.Sostav_zakazTableAdapter = this.sostav_zakazTableAdapter;
            this.tableAdapterManager.UpdateOrder = Okna1.Okna1DBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.ZakazTableAdapter = null;
            this.tableAdapterManager.ZamokTableAdapter = null;
            // 
            // sostav_zakazDataGridView
            // 
            this.sostav_zakazDataGridView.AutoGenerateColumns = false;
            this.sostav_zakazDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.sostav_zakazDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewCheckBoxColumn1,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn11});
            this.sostav_zakazDataGridView.DataSource = this.sostav_zakazBindingSource;
            this.sostav_zakazDataGridView.Location = new System.Drawing.Point(-1, 140);
            this.sostav_zakazDataGridView.Name = "sostav_zakazDataGridView";
            this.sostav_zakazDataGridView.Size = new System.Drawing.Size(1245, 190);
            this.sostav_zakazDataGridView.TabIndex = 51;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_sostav";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_sostav";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "Id_client";
            this.dataGridViewTextBoxColumn10.HeaderText = "Id_client";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Height";
            this.dataGridViewTextBoxColumn2.HeaderText = "Height";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Width";
            this.dataGridViewTextBoxColumn3.HeaderText = "Width";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Material";
            this.dataGridViewTextBoxColumn4.HeaderText = "Material";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "Podokonnik";
            this.dataGridViewCheckBoxColumn1.HeaderText = "Podokonnik";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Id_zakaz";
            this.dataGridViewTextBoxColumn5.HeaderText = "Id_zakaz";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "Id_ruchka";
            this.dataGridViewTextBoxColumn6.HeaderText = "Id_ruchka";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Id_petli";
            this.dataGridViewTextBoxColumn7.HeaderText = "Id_petli";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Id_zamok";
            this.dataGridViewTextBoxColumn8.HeaderText = "Id_zamok";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Kolvo";
            this.dataGridViewTextBoxColumn9.HeaderText = "Kolvo";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "Cena";
            this.dataGridViewTextBoxColumn11.HeaderText = "Cena";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            // 
            // FormSostav
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1245, 367);
            this.Controls.Add(this.sostav_zakazDataGridView);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.buttonAll);
            this.Controls.Add(this.buttonDel);
            this.Controls.Add(this.comboBoxzamok);
            this.Controls.Add(this.comboBoxpetli);
            this.Controls.Add(this.comboBoxruchka);
            this.Controls.Add(this.comboBoxmaterial);
            this.Controls.Add(this.comboBoxclient);
            this.Controls.Add(clientLabel);
            this.Controls.Add(heightLabel);
            this.Controls.Add(this.heightTextBox);
            this.Controls.Add(widthLabel);
            this.Controls.Add(this.widthTextBox);
            this.Controls.Add(materialLabel);
            this.Controls.Add(podokonnikLabel);
            this.Controls.Add(this.statusCheckBox);
            this.Controls.Add(id_zakazLabel);
            this.Controls.Add(ruchkaLabel);
            this.Controls.Add(petliLabel);
            this.Controls.Add(zamokLabel);
            this.Controls.Add(kolvoLabel);
            this.Controls.Add(this.kolvoTextBox);
            this.Controls.Add(this.buttonAdd);
            this.Name = "FormSostav";
            this.Text = "Составы заказов";
            this.Load += new System.EventHandler(this.FormSostav_Load);
            ((System.ComponentModel.ISupportInitialize)(this.okna1DBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sostav_zakazBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sostav_zakazDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.TextBox heightTextBox;
        private System.Windows.Forms.TextBox widthTextBox;
        private System.Windows.Forms.CheckBox statusCheckBox;
        private System.Windows.Forms.TextBox kolvoTextBox;
        private System.Windows.Forms.ComboBox comboBoxclient;
        private System.Windows.Forms.ComboBox comboBoxmaterial;
        private System.Windows.Forms.ComboBox comboBoxruchka;
        private System.Windows.Forms.ComboBox comboBoxpetli;
        private System.Windows.Forms.ComboBox comboBoxzamok;
        private System.Windows.Forms.Button buttonAll;
        private System.Windows.Forms.Button buttonDel;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.ComboBox comboBox1;
        private Okna1DBDataSet okna1DBDataSet;
        private System.Windows.Forms.BindingSource sostav_zakazBindingSource;
        private Okna1DBDataSetTableAdapters.Sostav_zakazTableAdapter sostav_zakazTableAdapter;
        private Okna1DBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView sostav_zakazDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
    }
}