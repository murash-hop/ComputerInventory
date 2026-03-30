using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using OfficeOpenXml;

namespace ComputerInventory
{
    public partial class HistoryForm : Form
    {
        private DataGridView dgvHistory;
        private TextBox txtInventoryNumber;
        private DateTimePicker dtpFromDate, dtpToDate;
        private CheckBox chkFromDate, chkToDate;
        private Button btnSearch, btnReset, btnExportExcel;
        private Label lblTitle, lblInventory, lblFromDate, lblToDate;
        private Panel topPanel;

        public HistoryForm()
        {
            InitializeComponent();

            if (DesignMode) return;

            LoadHistory();
        }

        private void InitializeComponent()
        {
            this.Text = "История перемещений техники";
            this.Size = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 120;
            topPanel.BackColor = Color.FromArgb(52, 73, 94);
            topPanel.Padding = new Padding(10);

            lblTitle = new Label();
            lblTitle.Text = "История перемещений";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(10, 10);
            lblTitle.AutoSize = true;

            lblInventory = new Label();
            lblInventory.Text = "Инвентарный номер:";
            lblInventory.ForeColor = Color.White;
            lblInventory.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblInventory.Location = new Point(10, 55);
            lblInventory.Size = new Size(130, 25);

            txtInventoryNumber = new TextBox();
            txtInventoryNumber.Font = new Font("Segoe UI", 10);
            txtInventoryNumber.Size = new Size(200, 25);
            txtInventoryNumber.Location = new Point(150, 52);
            txtInventoryNumber.Text = "";

            lblFromDate = new Label();
            lblFromDate.Text = "Дата с:";
            lblFromDate.ForeColor = Color.White;
            lblFromDate.Font = new Font("Segoe UI", 10);
            lblFromDate.Location = new Point(380, 55);
            lblFromDate.Size = new Size(60, 25);

            chkFromDate = new CheckBox();
            chkFromDate.Text = "Вкл";
            chkFromDate.ForeColor = Color.White;
            chkFromDate.Location = new Point(440, 55);
            chkFromDate.Size = new Size(45, 25);
            chkFromDate.Checked = false;
            chkFromDate.CheckedChanged += (s, e) => dtpFromDate.Enabled = chkFromDate.Checked;

            dtpFromDate = new DateTimePicker();
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Enabled = false;
            dtpFromDate.Location = new Point(490, 52);
            dtpFromDate.Size = new Size(120, 25);
            dtpFromDate.Value = DateTime.Now.AddMonths(-1);

            lblToDate = new Label();
            lblToDate.Text = "по:";
            lblToDate.ForeColor = Color.White;
            lblToDate.Font = new Font("Segoe UI", 10);
            lblToDate.Location = new Point(630, 55);
            lblToDate.Size = new Size(30, 25);

            chkToDate = new CheckBox();
            chkToDate.Text = "Вкл";
            chkToDate.ForeColor = Color.White;
            chkToDate.Location = new Point(665, 55);
            chkToDate.Size = new Size(45, 25);
            chkToDate.Checked = false;
            chkToDate.CheckedChanged += (s, e) => dtpToDate.Enabled = chkToDate.Checked;

            dtpToDate = new DateTimePicker();
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Enabled = false;
            dtpToDate.Location = new Point(715, 52);
            dtpToDate.Size = new Size(120, 25);
            dtpToDate.Value = DateTime.Now;

            btnSearch = new Button();
            btnSearch.Text = "Поиск";
            btnSearch.Size = new Size(100, 35);
            btnSearch.Location = new Point(860, 48);
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSearch.Click += BtnSearch_Click;

            btnReset = new Button();
            btnReset.Text = "Сброс";
            btnReset.Size = new Size(100, 35);
            btnReset.Location = new Point(970, 48);
            btnReset.BackColor = Color.FromArgb(149, 165, 166);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnReset.Click += BtnReset_Click;

            btnExportExcel = new Button();
            btnExportExcel.Text = "Экспорт в Excel";
            btnExportExcel.Size = new Size(150, 40);
            btnExportExcel.Location = new Point(1100, 15);
            btnExportExcel.BackColor = Color.FromArgb(46, 204, 113);
            btnExportExcel.ForeColor = Color.White;
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExportExcel.Click += BtnExportExcel_Click;

            dgvHistory = new DataGridView();
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.Fixed3D;
            dgvHistory.Font = new Font("Segoe UI", 10);
            dgvHistory.RowTemplate.Height = 30;
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.ReadOnly = true;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(lblInventory);
            topPanel.Controls.Add(txtInventoryNumber);
            topPanel.Controls.Add(lblFromDate);
            topPanel.Controls.Add(chkFromDate);
            topPanel.Controls.Add(dtpFromDate);
            topPanel.Controls.Add(lblToDate);
            topPanel.Controls.Add(chkToDate);
            topPanel.Controls.Add(dtpToDate);
            topPanel.Controls.Add(btnSearch);
            topPanel.Controls.Add(btnReset);
            topPanel.Controls.Add(btnExportExcel);

            this.Controls.Add(dgvHistory);
            this.Controls.Add(topPanel);
        }

        private void LoadHistory()
        {
            string query = @"SELECT 
                            th.TransferID,
                            CONVERT(varchar, th.TransferDate, 104) + ' ' + 
                            CONVERT(varchar, th.TransferDate, 108) AS [Дата перемещения],
                            d.InventoryNumber AS [Инвентарный номер],
                            d.DeviceName AS [Устройство],
                            ISNULL(e1.FullName, 'Склад') AS [От кого],
                            ISNULL(e2.FullName, 'Склад') AS [Кому],
                            ISNULL(th.Reason, 'Перемещение') AS [Причина],
                            ISNULL(th.DocumentNumber, 'Н/Д') AS [Номер документа]
                            FROM TransferHistory th
                            INNER JOIN Devices d ON th.DeviceID = d.DeviceID
                            LEFT JOIN Employees e1 ON th.FromEmployeeID = e1.EmployeeID
                            LEFT JOIN Employees e2 ON th.ToEmployeeID = e2.EmployeeID
                            WHERE 1=1";

            var parameters = new System.Collections.Generic.List<SqlParameter>();

            // Фильтрация по инвентарному номеру
            if (!string.IsNullOrWhiteSpace(txtInventoryNumber.Text))
            {
                query += " AND d.InventoryNumber LIKE @InventoryNumber";
                parameters.Add(new SqlParameter("@InventoryNumber", "%" + txtInventoryNumber.Text.Trim() + "%"));
            }

            // Фильтрация по дате "С"
            if (chkFromDate.Checked)
            {
                query += " AND th.TransferDate >= @FromDate";
                parameters.Add(new SqlParameter("@FromDate", dtpFromDate.Value.Date));
            }

            // Фильтрация по дате "По"
            if (chkToDate.Checked)
            {
                query += " AND th.TransferDate <= @ToDate";
                parameters.Add(new SqlParameter("@ToDate", dtpToDate.Value.Date.AddDays(1)));
            }

            // Сортировка по дате (сначала новые)
            query += " ORDER BY th.TransferDate DESC";

            try
            {
                DataTable historyTable = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
                dgvHistory.DataSource = historyTable;

                if (dgvHistory.Columns["TransferID"] != null)
                    dgvHistory.Columns["TransferID"].Visible = false;

                dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                int count = dgvHistory.Rows.Count;
                lblTitle.Text = $"История перемещений (Найдено записей: {count})";

                if (count == 0)
                {
                    // Показываем подсказку, если нет данных
                    lblTitle.Text = "История перемещений (Нет записей. Добавьте перемещения через SQL)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtInventoryNumber.Clear();
            chkFromDate.Checked = false;
            chkToDate.Checked = false;
            dtpFromDate.Value = DateTime.Now.AddMonths(-1);
            dtpToDate.Value = DateTime.Now;
            LoadHistory();
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            if (dgvHistory.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel Files|*.xlsx";
                saveDialog.Title = "Сохранить историю перемещений";
                saveDialog.FileName = $"History_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (ExcelPackage package = new ExcelPackage())
                        {
                            ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("История перемещений");

                            for (int i = 0; i < dgvHistory.Columns.Count; i++)
                            {
                                worksheet.Cells[1, i + 1].Value = dgvHistory.Columns[i].HeaderText;
                                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                            }

                            for (int i = 0; i < dgvHistory.Rows.Count; i++)
                            {
                                for (int j = 0; j < dgvHistory.Columns.Count; j++)
                                {
                                    worksheet.Cells[i + 2, j + 1].Value = dgvHistory.Rows[i].Cells[j].Value?.ToString();
                                }
                            }

                            worksheet.Cells.AutoFitColumns();
                            package.SaveAs(new FileInfo(saveDialog.FileName));
                        }

                        MessageBox.Show("Экспорт выполнен успешно!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}