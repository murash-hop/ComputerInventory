using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;

namespace ComputerInventory
{
    public partial class MainForm : Form
    {
        private DataGridView dgvDevices;
        private TextBox txtSearch;
        private Button btnAdd, btnEdit, btnDelete, btnDictionary, btnHistory, btnRefresh, btnBack;
        private string currentUserRole;

        public MainForm(string userRole)
        {
            InitializeComponent();

            if (DesignMode) return;

            currentUserRole = userRole;
            LoadDevices();
            SetupPermissions();
        }

        private void InitializeComponent()
        {
            this.Text = "Инвентарный учет техники";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 80;
            topPanel.BackColor = Color.FromArgb(52, 73, 94);

            Label lblTitle = new Label();
            lblTitle.Text = "Инвентарный учет компьютерной техники";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 10);
            lblTitle.AutoSize = true;

            btnBack = new Button();
            btnBack.Text = "← Выход";
            btnBack.Size = new Size(100, 35);
            btnBack.Location = new Point(10, 40);
            btnBack.BackColor = Color.FromArgb(149, 165, 166);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Click += BtnBack_Click;

            Label lblSearch = new Label();
            lblSearch.Text = "Поиск:";
            lblSearch.ForeColor = Color.White;
            lblSearch.Location = new Point(900, 15);
            lblSearch.Size = new Size(50, 25);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(950, 12);
            txtSearch.Size = new Size(200, 27);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            btnAdd = new Button();
            btnAdd.Text = "Добавить";
            btnAdd.Size = new Size(100, 35);
            btnAdd.Location = new Point(130, 40);
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button();
            btnEdit.Text = "Изменить";
            btnEdit.Size = new Size(100, 35);
            btnEdit.Location = new Point(240, 40);
            btnEdit.BackColor = Color.FromArgb(52, 152, 219);
            btnEdit.ForeColor = Color.White;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button();
            btnDelete.Text = "Удалить";
            btnDelete.Size = new Size(100, 35);
            btnDelete.Location = new Point(350, 40);
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Click += BtnDelete_Click;

            btnDictionary = new Button();
            btnDictionary.Text = "Справочник";
            btnDictionary.Size = new Size(120, 35);
            btnDictionary.Location = new Point(460, 40);
            btnDictionary.BackColor = Color.FromArgb(155, 89, 182);
            btnDictionary.ForeColor = Color.White;
            btnDictionary.FlatStyle = FlatStyle.Flat;
            btnDictionary.Click += BtnDictionary_Click;

            btnHistory = new Button();
            btnHistory.Text = "История";
            btnHistory.Size = new Size(100, 35);
            btnHistory.Location = new Point(590, 40);
            btnHistory.BackColor = Color.FromArgb(241, 196, 15);
            btnHistory.ForeColor = Color.White;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Click += BtnHistory_Click;

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.Location = new Point(700, 40);
            btnRefresh.BackColor = Color.FromArgb(149, 165, 166);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Click += BtnRefresh_Click;

            dgvDevices = new DataGridView();
            dgvDevices.Dock = DockStyle.Fill;
            dgvDevices.BackgroundColor = Color.White;
            dgvDevices.ReadOnly = true;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            topPanel.Controls.Add(btnBack);
            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblSearch);
            topPanel.Controls.Add(txtSearch);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnEdit);
            topPanel.Controls.Add(btnDelete);
            topPanel.Controls.Add(btnDictionary);
            topPanel.Controls.Add(btnHistory);
            topPanel.Controls.Add(btnRefresh);

            this.Controls.Add(dgvDevices);
            this.Controls.Add(topPanel);
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void SetupPermissions()
        {
            if (currentUserRole != "Admin")
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void LoadDevices(string searchText = "")
        {
            if (DesignMode) return;

            string query = @"SELECT d.DeviceID, d.InventoryNumber AS [Инвентарный номер], 
                            d.SerialNumber AS [Серийный номер], d.DeviceName AS [Название], 
                            dt.TypeName AS [Тип], d.Model AS [Модель], 
                            CONVERT(varchar, d.PurchaseDate, 104) AS [Дата покупки], 
                            d.Price AS [Цена], ds.StatusName AS [Статус],
                            ISNULL(e.FullName, 'Не назначен') AS [Сотрудник]
                            FROM Devices d
                            LEFT JOIN DeviceTypes dt ON d.TypeID = dt.TypeID
                            LEFT JOIN DeviceStatuses ds ON d.StatusID = ds.StatusID
                            LEFT JOIN Employees e ON d.CurrentEmployeeID = e.EmployeeID";

            if (!string.IsNullOrEmpty(searchText))
            {
                query += " WHERE d.InventoryNumber LIKE @search OR d.SerialNumber LIKE @search OR d.DeviceName LIKE @search";
                SqlParameter[] parameters = { new SqlParameter("@search", "%" + searchText + "%") };
                dgvDevices.DataSource = DatabaseHelper.ExecuteQuery(query, parameters);
            }
            else
            {
                dgvDevices.DataSource = DatabaseHelper.ExecuteQuery(query);
            }

            if (dgvDevices.Columns["DeviceID"] != null)
                dgvDevices.Columns["DeviceID"].Visible = false;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadDevices(txtSearch.Text);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var cardForm = new DeviceCardForm();
            if (cardForm.ShowDialog() == DialogResult.OK)
                LoadDevices(txtSearch.Text);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDevices.CurrentRow != null)
            {
                int deviceId = Convert.ToInt32(dgvDevices.CurrentRow.Cells["DeviceID"].Value);
                var cardForm = new DeviceCardForm(deviceId);
                if (cardForm.ShowDialog() == DialogResult.OK)
                    LoadDevices(txtSearch.Text);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDevices.CurrentRow != null &&
                MessageBox.Show("Удалить устройство?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int deviceId = Convert.ToInt32(dgvDevices.CurrentRow.Cells["DeviceID"].Value);
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Devices WHERE DeviceID = @DeviceID",
                    new[] { new SqlParameter("@DeviceID", deviceId) });
                LoadDevices(txtSearch.Text);
            }
        }

        private void BtnDictionary_Click(object sender, EventArgs e)
        {
            new DictionaryForm().ShowDialog();
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            new HistoryForm().ShowDialog();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadDevices(txtSearch.Text);
        }
    }
}
