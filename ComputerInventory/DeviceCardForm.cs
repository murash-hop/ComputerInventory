using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;

namespace ComputerInventory
{
    public partial class DeviceCardForm : Form
    {
        private TextBox txtInventoryNumber, txtSerialNumber, txtDeviceName, txtModel, txtPrice, txtNotes;
        private ComboBox cmbType, cmbStatus, cmbEmployee;
        private DateTimePicker dtpPurchaseDate;
        private Button btnSave, btnCancel;
        private Label lblTitle;
        private int deviceId = -1;
        private bool isEditMode = false;

        public DeviceCardForm(int id = -1)
        {
            InitializeComponent();

            if (DesignMode) return;

            deviceId = id;
            isEditMode = (id != -1);

            if (isEditMode)
            {
                this.Text = "Редактирование устройства";
                lblTitle.Text = "Редактирование устройства";
                LoadDeviceData();
            }
            else
            {
                this.Text = "Добавление устройства";
                lblTitle.Text = "Добавление нового устройства";
            }

            LoadComboBoxes();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(600, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(236, 240, 241);

            Panel panelMain = new Panel();
            panelMain.BackColor = Color.White;
            panelMain.Size = new Size(550, 600);
            panelMain.Location = new Point(25, 25);
            panelMain.Padding = new Padding(20);

            int y = 20;
            int labelX = 30;
            int controlX = 190;
            int controlWidth = 300;

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "Карточка устройства";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 73, 94);
            lblTitle.Location = new Point(150, y);
            lblTitle.Size = new Size(250, 35);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            panelMain.Controls.Add(lblTitle);
            y += 50;

            // Инвентарный номер
            Label lblInventoryNumber = new Label();
            lblInventoryNumber.Text = "Инвентарный номер:*";
            lblInventoryNumber.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblInventoryNumber.Location = new Point(labelX, y);
            lblInventoryNumber.Size = new Size(150, 25);
            panelMain.Controls.Add(lblInventoryNumber);

            txtInventoryNumber = new TextBox();
            txtInventoryNumber.Font = new Font("Segoe UI", 10);
            txtInventoryNumber.Location = new Point(controlX, y);
            txtInventoryNumber.Size = new Size(controlWidth, 27);
            panelMain.Controls.Add(txtInventoryNumber);
            y += 40;

            // Серийный номер
            Label lblSerialNumber = new Label();
            lblSerialNumber.Text = "Серийный номер:*";
            lblSerialNumber.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblSerialNumber.Location = new Point(labelX, y);
            lblSerialNumber.Size = new Size(150, 25);
            panelMain.Controls.Add(lblSerialNumber);

            txtSerialNumber = new TextBox();
            txtSerialNumber.Font = new Font("Segoe UI", 10);
            txtSerialNumber.Location = new Point(controlX, y);
            txtSerialNumber.Size = new Size(controlWidth, 27);
            panelMain.Controls.Add(txtSerialNumber);
            y += 40;

            // Название устройства
            Label lblDeviceName = new Label();
            lblDeviceName.Text = "Название устройства:*";
            lblDeviceName.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDeviceName.Location = new Point(labelX, y);
            lblDeviceName.Size = new Size(150, 25);
            panelMain.Controls.Add(lblDeviceName);

            txtDeviceName = new TextBox();
            txtDeviceName.Font = new Font("Segoe UI", 10);
            txtDeviceName.Location = new Point(controlX, y);
            txtDeviceName.Size = new Size(controlWidth, 27);
            panelMain.Controls.Add(txtDeviceName);
            y += 40;

            // Тип устройства
            Label lblType = new Label();
            lblType.Text = "Тип устройства:";
            lblType.Font = new Font("Segoe UI", 10);
            lblType.Location = new Point(labelX, y);
            lblType.Size = new Size(150, 25);
            panelMain.Controls.Add(lblType);

            cmbType = new ComboBox();
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Font = new Font("Segoe UI", 10);
            cmbType.Location = new Point(controlX, y);
            cmbType.Size = new Size(controlWidth, 27);
            panelMain.Controls.Add(cmbType);
            y += 40;

            // Модель
            Label lblModel = new Label();
            lblModel.Text = "Модель:";
            lblModel.Font = new Font("Segoe UI", 10);
            lblModel.Location = new Point(labelX, y);
            lblModel.Size = new Size(150, 25);
            panelMain.Controls.Add(lblModel);

            txtModel = new TextBox();
            txtModel.Font = new Font("Segoe UI", 10);
            txtModel.Location = new Point(controlX, y);
            txtModel.Size = new Size(controlWidth, 27);
            panelMain.Controls.Add(txtModel);
            y += 40;

            // Дата покупки
            Label lblPurchaseDate = new Label();
            lblPurchaseDate.Text = "Дата покупки:";
            lblPurchaseDate.Font = new Font("Segoe UI", 10);
            lblPurchaseDate.Location = new Point(labelX, y);
            lblPurchaseDate.Size = new Size(150, 25);
            panelMain.Controls.Add(lblPurchaseDate);

            dtpPurchaseDate = new DateTimePicker();
            dtpPurchaseDate.Format = DateTimePickerFormat.Short;
            dtpPurchaseDate.Font = new Font("Segoe UI", 10);
            dtpPurchaseDate.Location = new Point(controlX, y);
            dtpPurchaseDate.Size = new Size(150, 27);
            dtpPurchaseDate.Value = DateTime.Now;
            panelMain.Controls.Add(dtpPurchaseDate);
            y += 40;

            // Цена
            Label lblPrice = new Label();
            lblPrice.Text = "Цена (руб.):";
            lblPrice.Font = new Font("Segoe UI", 10);
            lblPrice.Location = new Point(labelX, y);
            lblPrice.Size = new Size(150, 25);
            panelMain.Controls.Add(lblPrice);

            txtPrice = new TextBox();
            txtPrice.Font = new Font("Segoe UI", 10);
            txtPrice.Location = new Point(controlX, y);
            txtPrice.Size = new Size(150, 27);
            panelMain.Controls.Add(txtPrice);
            y += 40;

            // Статус
            Label lblStatus = new Label();
            lblStatus.Text = "Статус:";
            lblStatus.Font = new Font("Segoe UI", 10);
            lblStatus.Location = new Point(labelX, y);
            lblStatus.Size = new Size(150, 25);
            panelMain.Controls.Add(lblStatus);

            cmbStatus = new ComboBox();
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 10);
            cmbStatus.Location = new Point(controlX, y);
            cmbStatus.Size = new Size(controlWidth, 27);
            panelMain.Controls.Add(cmbStatus);
            y += 40;

            // Сотрудник
            Label lblEmployee = new Label();
            lblEmployee.Text = "Сотрудник:";
            lblEmployee.Font = new Font("Segoe UI", 10);
            lblEmployee.Location = new Point(labelX, y);
            lblEmployee.Size = new Size(150, 25);
            panelMain.Controls.Add(lblEmployee);

            cmbEmployee = new ComboBox();
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmployee.Font = new Font("Segoe UI", 10);
            cmbEmployee.Location = new Point(controlX, y);
            cmbEmployee.Size = new Size(controlWidth, 27);
            panelMain.Controls.Add(cmbEmployee);
            y += 40;

            // Примечания
            Label lblNotes = new Label();
            lblNotes.Text = "Примечания:";
            lblNotes.Font = new Font("Segoe UI", 10);
            lblNotes.Location = new Point(labelX, y);
            lblNotes.Size = new Size(150, 25);
            panelMain.Controls.Add(lblNotes);

            txtNotes = new TextBox();
            txtNotes.Font = new Font("Segoe UI", 10);
            txtNotes.Location = new Point(controlX, y);
            txtNotes.Size = new Size(controlWidth, 60);
            txtNotes.Multiline = true;
            panelMain.Controls.Add(txtNotes);
            y += 80;

            // Кнопки
            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Size = new Size(120, 40);
            btnSave.Location = new Point(130, y);
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnSave.Click += BtnSave_Click;
            panelMain.Controls.Add(btnSave);

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Size = new Size(120, 40);
            btnCancel.Location = new Point(290, y);
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancel.Click += BtnCancel_Click;
            panelMain.Controls.Add(btnCancel);

            this.Controls.Add(panelMain);
        }

        private void LoadComboBoxes()
        {
            // Проверяем, не в режиме ли конструктора
            if (DesignMode)
                return;

            try
            {
                DataTable types = DatabaseHelper.ExecuteQuery("SELECT TypeID, TypeName FROM DeviceTypes ORDER BY TypeName");
                if (types != null && types.Rows.Count > 0)
                {
                    cmbType.DataSource = types;
                    cmbType.DisplayMember = "TypeName";
                    cmbType.ValueMember = "TypeID";
                    cmbType.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов: " + ex.Message);
            }

            try
            {
                DataTable statuses = DatabaseHelper.ExecuteQuery("SELECT StatusID, StatusName FROM DeviceStatuses ORDER BY StatusName");
                if (statuses != null && statuses.Rows.Count > 0)
                {
                    cmbStatus.DataSource = statuses;
                    cmbStatus.DisplayMember = "StatusName";
                    cmbStatus.ValueMember = "StatusID";
                    cmbStatus.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки статусов: " + ex.Message);
            }

            try
            {
                DataTable employees = DatabaseHelper.ExecuteQuery("SELECT EmployeeID, FullName FROM Employees ORDER BY FullName");
                if (employees != null && employees.Rows.Count > 0)
                {
                    cmbEmployee.DataSource = employees;
                    cmbEmployee.DisplayMember = "FullName";
                    cmbEmployee.ValueMember = "EmployeeID";
                    cmbEmployee.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }

        private void LoadDeviceData()
        {
            // Проверяем, не в режиме ли конструктора
            if (DesignMode)
                return;

            try
            {
                string query = "SELECT * FROM Devices WHERE DeviceID = @DeviceID";
                SqlParameter[] parameters = { new SqlParameter("@DeviceID", deviceId) };
                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtInventoryNumber.Text = row["InventoryNumber"].ToString();
                    txtSerialNumber.Text = row["SerialNumber"].ToString();
                    txtDeviceName.Text = row["DeviceName"].ToString();

                    if (row["TypeID"] != DBNull.Value && cmbType.Items.Count > 0)
                        cmbType.SelectedValue = row["TypeID"];

                    txtModel.Text = row["Model"].ToString();

                    if (row["PurchaseDate"] != DBNull.Value)
                        dtpPurchaseDate.Value = Convert.ToDateTime(row["PurchaseDate"]);

                    if (row["Price"] != DBNull.Value)
                        txtPrice.Text = Convert.ToDecimal(row["Price"]).ToString("N2");

                    if (row["StatusID"] != DBNull.Value && cmbStatus.Items.Count > 0)
                        cmbStatus.SelectedValue = row["StatusID"];

                    if (row["CurrentEmployeeID"] != DBNull.Value && cmbEmployee.Items.Count > 0)
                        cmbEmployee.SelectedValue = row["CurrentEmployeeID"];

                    txtNotes.Text = row["Notes"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных устройства: " + ex.Message);
            }
        }

        private bool CheckDuplicate(string inventoryNumber, string serialNumber)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Devices WHERE (InventoryNumber = @InventoryNumber OR SerialNumber = @SerialNumber)";
                if (isEditMode)
                {
                    query += " AND DeviceID != @DeviceID";
                }

                var parameters = new System.Collections.Generic.List<SqlParameter>();
                parameters.Add(new SqlParameter("@InventoryNumber", inventoryNumber));
                parameters.Add(new SqlParameter("@SerialNumber", serialNumber));

                if (isEditMode)
                {
                    parameters.Add(new SqlParameter("@DeviceID", deviceId));
                }

                int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(query, parameters.ToArray()));
                return count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка проверки дубликатов: " + ex.Message);
                return false;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            // Проверка на дубликаты
            if (CheckDuplicate(txtInventoryNumber.Text, txtSerialNumber.Text))
            {
                MessageBox.Show("Устройство с таким инвентарным или серийным номером уже существует!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query;
            SqlParameter[] parameters;

            if (isEditMode)
            {
                query = @"UPDATE Devices SET InventoryNumber = @InventoryNumber, SerialNumber = @SerialNumber,
                         DeviceName = @DeviceName, TypeID = @TypeID, Model = @Model, 
                         PurchaseDate = @PurchaseDate, Price = @Price, StatusID = @StatusID,
                         CurrentEmployeeID = @CurrentEmployeeID, Notes = @Notes
                         WHERE DeviceID = @DeviceID";
                parameters = new SqlParameter[]
                {
                    new SqlParameter("@InventoryNumber", txtInventoryNumber.Text),
                    new SqlParameter("@SerialNumber", txtSerialNumber.Text),
                    new SqlParameter("@DeviceName", txtDeviceName.Text),
                    new SqlParameter("@TypeID", GetComboBoxValue(cmbType)),
                    new SqlParameter("@Model", txtModel.Text),
                    new SqlParameter("@PurchaseDate", dtpPurchaseDate.Value),
                    new SqlParameter("@Price", GetPriceValue()),
                    new SqlParameter("@StatusID", GetComboBoxValue(cmbStatus)),
                    new SqlParameter("@CurrentEmployeeID", GetComboBoxValue(cmbEmployee)),
                    new SqlParameter("@Notes", txtNotes.Text),
                    new SqlParameter("@DeviceID", deviceId)
                };
            }
            else
            {
                query = @"INSERT INTO Devices (InventoryNumber, SerialNumber, DeviceName, TypeID, Model, 
                         PurchaseDate, Price, StatusID, CurrentEmployeeID, Notes)
                         VALUES (@InventoryNumber, @SerialNumber, @DeviceName, @TypeID, @Model, 
                         @PurchaseDate, @Price, @StatusID, @CurrentEmployeeID, @Notes)";
                parameters = new SqlParameter[]
                {
                    new SqlParameter("@InventoryNumber", txtInventoryNumber.Text),
                    new SqlParameter("@SerialNumber", txtSerialNumber.Text),
                    new SqlParameter("@DeviceName", txtDeviceName.Text),
                    new SqlParameter("@TypeID", GetComboBoxValue(cmbType)),
                    new SqlParameter("@Model", txtModel.Text),
                    new SqlParameter("@PurchaseDate", dtpPurchaseDate.Value),
                    new SqlParameter("@Price", GetPriceValue()),
                    new SqlParameter("@StatusID", GetComboBoxValue(cmbStatus)),
                    new SqlParameter("@CurrentEmployeeID", GetComboBoxValue(cmbEmployee)),
                    new SqlParameter("@Notes", txtNotes.Text)
                };
            }

            try
            {
                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Данные успешно сохранены!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении данных", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private object GetComboBoxValue(ComboBox comboBox)
        {
            if (comboBox.SelectedValue != null && comboBox.SelectedValue != DBNull.Value)
                return comboBox.SelectedValue;
            return DBNull.Value;
        }

        private object GetPriceValue()
        {
            if (string.IsNullOrWhiteSpace(txtPrice.Text))
                return DBNull.Value;

            string priceText = txtPrice.Text.Replace(" ", "").Replace(",", ".");
            if (decimal.TryParse(priceText, out decimal price))
                return price;
            return DBNull.Value;
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtInventoryNumber.Text))
            {
                MessageBox.Show("Введите инвентарный номер", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtInventoryNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSerialNumber.Text))
            {
                MessageBox.Show("Введите серийный номер", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSerialNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                MessageBox.Show("Введите название устройства", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDeviceName.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
