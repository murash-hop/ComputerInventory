using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;

namespace ComputerInventory
{
    public partial class DictionaryForm : Form
    {
        private ComboBox cmbDictionary;
        private TextBox txtNewItem;
        private Button btnAdd, btnDelete, btnSave;
        private DataGridView dgvDictionary;
        private string currentTableName = "";
        private string currentIdColumn = "";
        private string currentNameColumn = "";

        public DictionaryForm()
        {
            InitializeComponent();

            if (DesignMode) return;

            LoadDictionaries();
        }

        private void InitializeComponent()
        {
            this.Text = "Справочники";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Верхняя панель
            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 100;
            topPanel.BackColor = Color.FromArgb(52, 73, 94);
            topPanel.Padding = new Padding(10);

            // Выбор справочника
            Label lblSelectDict = new Label();
            lblSelectDict.Text = "Выберите справочник:";
            lblSelectDict.ForeColor = Color.White;
            lblSelectDict.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSelectDict.Location = new Point(10, 15);
            lblSelectDict.AutoSize = true;

            cmbDictionary = new ComboBox();
            cmbDictionary.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDictionary.Font = new Font("Segoe UI", 11);
            cmbDictionary.Size = new Size(250, 28);
            cmbDictionary.Location = new Point(200, 12);
            cmbDictionary.SelectedIndexChanged += CmbDictionary_SelectedIndexChanged;

            // Добавление новой записи
            Label lblNewItem = new Label();
            lblNewItem.Text = "Новая запись:";
            lblNewItem.ForeColor = Color.White;
            lblNewItem.Font = new Font("Segoe UI", 11);
            lblNewItem.Location = new Point(10, 55);
            lblNewItem.AutoSize = true;

            txtNewItem = new TextBox();
            txtNewItem.Font = new Font("Segoe UI", 11);
            txtNewItem.Size = new Size(250, 27);
            txtNewItem.Location = new Point(130, 52);

            // Кнопки
            btnAdd = new Button();
            btnAdd.Text = "Добавить";
            btnAdd.Size = new Size(100, 35);
            btnAdd.Location = new Point(400, 50);
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Click += BtnAdd_Click;

            btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Size = new Size(100, 35);
            btnDelete.Location = new Point(510, 50);
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Click += BtnDelete_Click;

            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Size = new Size(120, 35);
            btnSave.Location = new Point(620, 50);
            btnSave.BackColor = Color.FromArgb(52, 152, 219);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += BtnSave_Click;

            // DataGridView
            dgvDictionary = new DataGridView();
            dgvDictionary.Dock = DockStyle.Fill;
            dgvDictionary.BackgroundColor = Color.White;
            dgvDictionary.AllowUserToAddRows = true;
            dgvDictionary.AllowUserToDeleteRows = true;
            dgvDictionary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            topPanel.Controls.Add(lblSelectDict);
            topPanel.Controls.Add(cmbDictionary);
            topPanel.Controls.Add(lblNewItem);
            topPanel.Controls.Add(txtNewItem);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnDelete);
            topPanel.Controls.Add(btnSave);

            this.Controls.Add(dgvDictionary);
            this.Controls.Add(topPanel);
        }

        private void LoadDictionaries()
        {
            cmbDictionary.Items.Clear();
            cmbDictionary.Items.AddRange(new string[] {
                "Отделы",
                "Должности",
                "Типы техники",
                "Статусы устройств"
            });
            cmbDictionary.SelectedIndex = 0;
        }

        private void CmbDictionary_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDictionaryData();
        }

        private void LoadDictionaryData()
        {
            string selectedDict = cmbDictionary.SelectedItem.ToString();
            string query = "";

            switch (selectedDict)
            {
                case "Отделы":
                    query = "SELECT DepartmentID as ID, DepartmentName as Название FROM Departments";
                    currentTableName = "Departments";
                    currentIdColumn = "DepartmentID";
                    currentNameColumn = "DepartmentName";
                    break;
                case "Должности":
                    query = "SELECT PositionID as ID, PositionName as Название FROM Positions";
                    currentTableName = "Positions";
                    currentIdColumn = "PositionID";
                    currentNameColumn = "PositionName";
                    break;
                case "Типы техники":
                    query = "SELECT TypeID as ID, TypeName as Название FROM DeviceTypes";
                    currentTableName = "DeviceTypes";
                    currentIdColumn = "TypeID";
                    currentNameColumn = "TypeName";
                    break;
                case "Статусы устройств":
                    query = "SELECT StatusID as ID, StatusName as Название FROM DeviceStatuses";
                    currentTableName = "DeviceStatuses";
                    currentIdColumn = "StatusID";
                    currentNameColumn = "StatusName";
                    break;
            }

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvDictionary.DataSource = dt;

                if (dgvDictionary.Columns["ID"] != null)
                    dgvDictionary.Columns["ID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewItem.Text))
            {
                MessageBox.Show("Введите название", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = $"INSERT INTO {currentTableName} ({currentNameColumn}) VALUES (@Name)";
                SqlParameter[] parameters = { new SqlParameter("@Name", txtNewItem.Text) };

                DatabaseHelper.ExecuteNonQuery(query, parameters);

                LoadDictionaryData();
                txtNewItem.Clear();

                MessageBox.Show("Запись успешно добавлена", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        int id = Convert.ToInt32(dgvDictionary.CurrentRow.Cells["ID"].Value);
                        string query = $"DELETE FROM {currentTableName} WHERE {currentIdColumn} = @ID";
                        SqlParameter[] parameters = { new SqlParameter("@ID", id) };

                        DatabaseHelper.ExecuteNonQuery(query, parameters);
                        LoadDictionaryData();

                        MessageBox.Show("Запись успешно удалена", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (DataGridViewRow row in dgvDictionary.Rows)
                {
                    if (!row.IsNewRow && row.Cells["Название"].Value != null)
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string name = row.Cells["Название"].Value.ToString();

                        string query = $"UPDATE {currentTableName} SET {currentNameColumn} = @Name WHERE {currentIdColumn} = @ID";
                        SqlParameter[] parameters = {
                            new SqlParameter("@Name", name),
                            new SqlParameter("@ID", id)
                        };

                        DatabaseHelper.ExecuteNonQuery(query, parameters);
                    }
                }

                MessageBox.Show("Изменения сохранены", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDictionaryData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}