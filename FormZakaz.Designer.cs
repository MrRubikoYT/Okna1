namespace Okna1
{
    partial class FormZakaz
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
            System.Windows.Forms.Label id_clientLabel;
            System.Windows.Forms.Label date_zakazLabel;
            System.Windows.Forms.Label date_orderLabel;
            System.Windows.Forms.Label statusLabel;
            this.okna1DBDataSet = new Okna1.Okna1DBDataSet();
            this.tableAdapterManager = new Okna1.Okna1DBDataSetTableAdapters.TableAdapterManager();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.buttonAll = new System.Windows.Forms.Button();
            this.buttonDel = new System.Windows.Forms.Button();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.zakazBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.zakazTableAdapter = new Okna1.Okna1DBDataSetTableAdapters.ZakazTableAdapter();
            this.zakazDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.orderDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.statusCheckBox = new System.Windows.Forms.CheckBox();
            this.sqlCommand1 = new System.Data.SqlClient.SqlCommand();
            this.sqlConnection1 = new System.Data.SqlClient.SqlConnection();
            this.zakazDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            id_clientLabel = new System.Windows.Forms.Label();
            date_zakazLabel = new System.Windows.Forms.Label();
            date_orderLabel = new System.Windows.Forms.Label();
            statusLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.okna1DBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zakazBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.zakazDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // id_clientLabel
            // 
            id_clientLabel.AutoSize = true;
            id_clientLabel.Location = new System.Drawing.Point(9, 21);
            id_clientLabel.Name = "id_clientLabel";
            id_clientLabel.Size = new System.Drawing.Size(43, 13);
            id_clientLabel.TabIndex = 29;
            id_clientLabel.Text = "Клиент";
            // 
            // date_zakazLabel
            // 
            date_zakazLabel.AutoSize = true;
            date_zakazLabel.Location = new System.Drawing.Point(9, 48);
            date_zakazLabel.Name = "date_zakazLabel";
            date_zakazLabel.Size = new System.Drawing.Size(72, 13);
            date_zakazLabel.TabIndex = 31;
            date_zakazLabel.Text = "Дата заказа";
            // 
            // date_orderLabel
            // 
            date_orderLabel.AutoSize = true;
            date_orderLabel.Location = new System.Drawing.Point(9, 74);
            date_orderLabel.Name = "date_orderLabel";
            date_orderLabel.Size = new System.Drawing.Size(105, 13);
            date_orderLabel.TabIndex = 33;
            date_orderLabel.Text = "Срок изготовления";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new System.Drawing.Point(9, 101);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new System.Drawing.Size(81, 13);
            statusLabel.TabIndex = 35;
            statusLabel.Text = "Статус оплаты";
            // 
            // okna1DBDataSet
            // 
            this.okna1DBDataSet.DataSetName = "Okna1DBDataSet";
            this.okna1DBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Client1TableAdapter = null;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.MaterialTableAdapter = null;
            this.tableAdapterManager.PetliTableAdapter = null;
            this.tableAdapterManager.RuchkaTableAdapter = null;
            this.tableAdapterManager.Sostav_zakazTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = Okna1.Okna1DBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.ZakazTableAdapter = null;
            this.tableAdapterManager.ZamokTableAdapter = null;
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(338, 13);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonSearch.Size = new System.Drawing.Size(75, 24);
            this.buttonSearch.TabIndex = 12;
            this.buttonSearch.Text = "Поиск";
            this.buttonSearch.UseVisualStyleBackColor = true;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // buttonAll
            // 
            this.buttonAll.Location = new System.Drawing.Point(194, 370);
            this.buttonAll.Name = "buttonAll";
            this.buttonAll.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonAll.Size = new System.Drawing.Size(86, 23);
            this.buttonAll.TabIndex = 24;
            this.buttonAll.Text = "Показать все";
            this.buttonAll.UseVisualStyleBackColor = true;
            this.buttonAll.Click += new System.EventHandler(this.buttonAll_Click);
            // 
            // buttonDel
            // 
            this.buttonDel.Location = new System.Drawing.Point(102, 370);
            this.buttonDel.Name = "buttonDel";
            this.buttonDel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonDel.Size = new System.Drawing.Size(75, 23);
            this.buttonDel.TabIndex = 23;
            this.buttonDel.Text = "Удалить";
            this.buttonDel.UseVisualStyleBackColor = true;
            this.buttonDel.Click += new System.EventHandler(this.buttonDel_Click);
            // 
            // buttonAdd
            // 
            this.buttonAdd.Location = new System.Drawing.Point(12, 370);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonAdd.Size = new System.Drawing.Size(75, 23);
            this.buttonAdd.TabIndex = 22;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // zakazBindingSource
            // 
            this.zakazBindingSource.DataMember = "Zakaz";
            this.zakazBindingSource.DataSource = this.okna1DBDataSet;
            // 
            // zakazTableAdapter
            // 
            this.zakazTableAdapter.ClearBeforeFill = true;
            // 
            // zakazDateTimePicker
            // 
            this.zakazDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.zakazBindingSource, "Date_zakaz", true));
            this.zakazDateTimePicker.Location = new System.Drawing.Point(120, 42);
            this.zakazDateTimePicker.Name = "zakazDateTimePicker";
            this.zakazDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.zakazDateTimePicker.TabIndex = 32;
            // 
            // orderDateTimePicker
            // 
            this.orderDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.zakazBindingSource, "Date_order", true));
            this.orderDateTimePicker.Location = new System.Drawing.Point(120, 68);
            this.orderDateTimePicker.Name = "orderDateTimePicker";
            this.orderDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.orderDateTimePicker.TabIndex = 34;
            // 
            // statusCheckBox
            // 
            this.statusCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("CheckState", this.zakazBindingSource, "Status", true));
            this.statusCheckBox.Location = new System.Drawing.Point(120, 96);
            this.statusCheckBox.Name = "statusCheckBox";
            this.statusCheckBox.Size = new System.Drawing.Size(200, 24);
            this.statusCheckBox.TabIndex = 36;
            this.statusCheckBox.UseVisualStyleBackColor = true;
            // 
            // sqlConnection1
            // 
            this.sqlConnection1.FireInfoMessageEventOnUserErrors = false;
            // 
            // zakazDataGridView
            // 
            this.zakazDataGridView.AutoGenerateColumns = false;
            this.zakazDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.zakazDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.zakazDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewCheckBoxColumn1});
            this.zakazDataGridView.DataSource = this.zakazBindingSource;
            this.zakazDataGridView.Location = new System.Drawing.Point(12, 133);
            this.zakazDataGridView.Name = "zakazDataGridView";
            this.zakazDataGridView.ReadOnly = true;
            this.zakazDataGridView.Size = new System.Drawing.Size(597, 220);
            this.zakazDataGridView.TabIndex = 37;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Id_zakaz";
            this.dataGridViewTextBoxColumn1.HeaderText = "Id_zakaz";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Id_client";
            this.dataGridViewTextBoxColumn2.HeaderText = "Id_client";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Date_zakaz";
            this.dataGridViewTextBoxColumn3.HeaderText = "Date_zakaz";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Date_order";
            this.dataGridViewTextBoxColumn4.HeaderText = "Date_order";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.DataPropertyName = "Status";
            this.dataGridViewCheckBoxColumn1.HeaderText = "Status";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            this.dataGridViewCheckBoxColumn1.ReadOnly = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(120, 12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(200, 21);
            this.comboBox1.TabIndex = 38;
            // 
            // FormZakaz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(621, 405);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.zakazDataGridView);
            this.Controls.Add(id_clientLabel);
            this.Controls.Add(date_zakazLabel);
            this.Controls.Add(this.zakazDateTimePicker);
            this.Controls.Add(date_orderLabel);
            this.Controls.Add(this.orderDateTimePicker);
            this.Controls.Add(statusLabel);
            this.Controls.Add(this.statusCheckBox);
            this.Controls.Add(this.buttonAll);
            this.Controls.Add(this.buttonDel);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonSearch);
            this.Name = "FormZakaz";
            this.Text = "Заказы";
            this.Load += new System.EventHandler(this.FormZakaz_Load);
            ((System.ComponentModel.ISupportInitialize)(this.okna1DBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zakazBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.zakazDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Okna1DBDataSet okna1DBDataSet;
        private System.Windows.Forms.BindingSource zakazDetailsBindingSource;
        private Okna1DBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.Button buttonAll;
        private System.Windows.Forms.Button buttonDel;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.BindingSource zakazBindingSource;
        private Okna1DBDataSetTableAdapters.ZakazTableAdapter zakazTableAdapter;
        private System.Windows.Forms.DateTimePicker zakazDateTimePicker;
        private System.Windows.Forms.DateTimePicker orderDateTimePicker;
        private System.Windows.Forms.CheckBox statusCheckBox;
        private System.Data.SqlClient.SqlCommand sqlCommand1;
        private System.Data.SqlClient.SqlConnection sqlConnection1;
        private System.Windows.Forms.DataGridView zakazDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}