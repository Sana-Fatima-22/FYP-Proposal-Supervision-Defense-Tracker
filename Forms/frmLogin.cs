using System;
using System.Drawing;
using FYPTracker.BLL;
using System.Windows.Forms;

namespace FYPTracker.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();

            Text = "FYPTracker - Login";
            ClientSize = new Size(500, 360);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            Label heading = new Label
            {
                Text = "FYPTracker Login",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                Location = new Point(100, 25),
                AutoSize = true
            };

            Label lblUsername = new Label
            {
                Text = "Username",
                Location = new Point(100, 90),
                AutoSize = true
            };

            TextBox txtUsername = new TextBox
            {
                Location = new Point(100, 115),
                Width = 300,
                PlaceholderText = "Enter username"
            };

            Label lblPassword = new Label
            {
                Text = "Password",
                Location = new Point(100, 155),
                AutoSize = true
            };

            TextBox txtPassword = new TextBox
            {
                Location = new Point(100, 180),
                Width = 300,
                PlaceholderText = "Enter password",
                UseSystemPasswordChar = true
            };

            Button btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(100, 230),
                Size = new Size(300, 40),
                BackColor = Color.DarkBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.AddRange(new Control[]
            {
                heading,
                lblUsername,
                txtUsername,
                lblPassword,
                txtPassword,
                btnLogin
            });
            AcceptButton = btnLogin;

            btnLogin.Click += (sender, e) =>
            {

                MessageBox.Show("Login button clicked!");

    
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Please enter your username and password.");
                    return;
                }

                try
                {
                    if (AuthService.Login(username, password))
                    {
                        MessageBox.Show("Login successful!");

                        this.Hide();

                        using (frmMain dashboard = new frmMain())
                        {
                            dashboard.ShowDialog();
                        }

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Login failed: " + ex.Message);
                }
            };
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
        }
    }
}