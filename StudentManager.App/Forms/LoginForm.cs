using System;
using System.Drawing;
using System.Windows.Forms;
using StudentManager.App.Services;

namespace StudentManager.App.Forms;

public partial class LoginForm : Form
{
    private readonly LoginService _loginService = new();

    private readonly TextBox txtUsername = new();
    private readonly TextBox txtPassword = new();
    private readonly Button btnLogin = new();
    private readonly Label lblAttemptInfo = new();

    public LoginForm()
    {
        InitializeComponent();
        BuildUI();
    }

    private void BuildUI()
    {
        this.Text = "Student Manager — Login";
        this.ClientSize = new Size(400, 290);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.WhiteSmoke;
        this.Font = new Font("Segoe UI", 10F);

        var lblTitle = new Label
        {
            Text = "STUDENT MANAGER LOGIN",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.DarkSlateBlue,
            Location = new Point(30, 22),
            Size = new Size(340, 32),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var lblUser = new Label
        {
            Text = "Username:",
            Location = new Point(35, 80),
            AutoSize = true
        };
        txtUsername.Location = new Point(130, 77);
        txtUsername.Size = new Size(225, 27);
        txtUsername.TabIndex = 0;

        var lblPass = new Label
        {
            Text = "Password:",
            Location = new Point(35, 125),
            AutoSize = true
        };
        txtPassword.Location = new Point(130, 122);
        txtPassword.Size = new Size(225, 27);
        txtPassword.UseSystemPasswordChar = true;
        txtPassword.TabIndex = 1;

        btnLogin.Text = "Login";
        btnLogin.Location = new Point(130, 172);
        btnLogin.Size = new Size(225, 40);
        btnLogin.BackColor = Color.DarkSlateBlue;
        btnLogin.ForeColor = Color.White;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.TabIndex = 2;
        btnLogin.Click += BtnLogin_Click;

        lblAttemptInfo.Text = "Enter credentials (default: admin / 1234)";
        lblAttemptInfo.Location = new Point(30, 232);
        lblAttemptInfo.Size = new Size(340, 28);
        lblAttemptInfo.ForeColor = Color.DimGray;
        lblAttemptInfo.TextAlign = ContentAlignment.MiddleCenter;

        this.Controls.AddRange(new Control[]
        {
            lblTitle, lblUser, txtUsername, lblPass, txtPassword, btnLogin, lblAttemptInfo
        });

        this.AcceptButton = btnLogin;
        this.Shown += (s, e) => txtUsername.Focus();
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        LoginAttemptResult result = _loginService.TryLogin(txtUsername.Text, txtPassword.Text);

        if (result.Succeeded)
        {
            string username = txtUsername.Text.Trim();
            this.Hide();
            using (var mainForm = new MainForm(username))
            {
                mainForm.ShowDialog(this);
            }
            this.Close();
            return;
        }

        if (result.IsLockedOut)
        {
            btnLogin.Enabled = false;
            btnLogin.BackColor = Color.Gray;
            lblAttemptInfo.Text = "Login disabled after 3 wrong attempts.";
            lblAttemptInfo.ForeColor = Color.Crimson;
            MessageBox.Show(
                "Maximum login attempts (3) reached. Login has been disabled.",
                "Account Locked",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
            return;
        }

        lblAttemptInfo.Text = $"Invalid credentials. {result.RemainingAttempts} attempt(s) remaining.";
        lblAttemptInfo.ForeColor = Color.DarkRed;
        MessageBox.Show(
            $"Invalid username or password. Remaining attempts: {result.RemainingAttempts}",
            "Login Failed",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning
        );
        txtPassword.Clear();
        txtPassword.Focus();
    }
}
