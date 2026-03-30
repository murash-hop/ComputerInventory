using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing;

namespace ComputerInventory
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername, txtPassword;

        public LoginForm()
        {
            InitializeComponent();

            if (DesignMode) return;
        }

        private void InitializeComponent()
        {
            this.Text = "Авторизация";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(52, 73, 94);

            Panel panelMain = new Panel();
            panelMain.BackColor = Color.White;
            panelMain.Size = new Size(400, 280);
            panelMain.Location = new Point(25, 25);

            Label lblTitle = new Label();
            lblTitle.Text = "Вход в систему";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 73, 94);
            lblTitle.Location = new Point(120, 20);
            lblTitle.Size = new Size(200, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            Label lblUsername = new Label();
            lblUsername.Text = "Логин:";
            lblUsername.Font = new Font("Segoe UI", 11);
            lblUsername.Location = new Point(30, 80);
            lblUsername.Size = new Size(80, 25);

            txtUsername = new TextBox();
            txtUsername.Font = new Font("Segoe UI", 11);
            txtUsername.Location = new Point(120, 77);
            txtUsername.Size = new Size(230, 27);
            txtUsername.Text = "admin";

            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.Font = new Font("Segoe UI", 11);
            lblPassword.Location = new Point(30, 130);
            lblPassword.Size = new Size(80, 25);

            txtPassword = new TextBox();
            txtPassword.Font = new Font("Segoe UI", 11);
            txtPassword.Location = new Point(120, 127);
            txtPassword.Size = new Size(230, 27);
            txtPassword.PasswordChar = '*';
            txtPassword.Text = "admin123";

            Button btnLogin = new Button();
            btnLogin.Text = "Войти";
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.Size = new Size(120, 40);
            btnLogin.Location = new Point(80, 190);
            btnLogin.BackColor = Color.FromArgb(46, 204, 113);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Click += BtnLogin_Click;

            Button btnExit = new Button();
            btnExit.Text = "Выход";
            btnExit.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnExit.Size = new Size(120, 40);
            btnExit.Location = new Point(230, 190);
            btnExit.BackColor = Color.FromArgb(231, 76, 60);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Click += (s, e) => Application.Exit();

            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(lblUsername);
            panelMain.Controls.Add(txtUsername);
            panelMain.Controls.Add(lblPassword);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(btnLogin);
            panelMain.Controls.Add(btnExit);

            this.Controls.Add(panelMain);
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "SELECT UserID, FullName, Role FROM Users WHERE Username = @Username AND PasswordHash = @Password AND IsActive = 1";
                SqlParameter[] parameters = {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Password", password)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string userName = row["FullName"].ToString();
                    string userRole = row["Role"].ToString();

                    MessageBox.Show($"Добро пожаловать, {userName}!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MainForm mainForm = new MainForm(userRole);
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
