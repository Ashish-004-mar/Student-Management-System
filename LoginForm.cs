namespace Student_Record_Management_System;

// Simple startup login form.
// Checks hardcoded credentials (admin / admin123) and returns DialogResult.OK on success.
public class LoginForm : Form
{
    private TextBox txtUsername = new TextBox();
    private TextBox txtPassword = new TextBox();
    private Button btnLogin = new Button();
    private Button btnCancel = new Button();

    public LoginForm()
    {
        SetupForm();
    }

    private void SetupForm()
    {
        this.Text = "Login - Student Record Management System";
        this.Size = new Size(460, 280);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(244, 246, 249);
        this.Font = new Font("Segoe UI", 9.5f);
        try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        // Header
        Label lblTitle = new Label();
        lblTitle.Text = "Student Record Management System";
        lblTitle.Font = new Font("Segoe UI", 12.5f, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 64, 175);
        lblTitle.Location = new Point(25, 18);
        lblTitle.AutoSize = true;
        this.Controls.Add(lblTitle);

        // White card panel
        Panel card = new Panel();
        card.Location = new Point(25, 55);
        card.Size = new Size(395, 135);
        card.BackColor = Color.White;
        card.BorderStyle = BorderStyle.FixedSingle;
        this.Controls.Add(card);

        Label lblUser = new Label();
        lblUser.Text = "Username:";
        lblUser.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblUser.Location = new Point(18, 22);
        lblUser.AutoSize = true;
        card.Controls.Add(lblUser);

        txtUsername.Location = new Point(110, 19);
        txtUsername.Width = 200;
        card.Controls.Add(txtUsername);

        Label lblPass = new Label();
        lblPass.Text = "Password:";
        lblPass.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        lblPass.Location = new Point(18, 58);
        lblPass.AutoSize = true;
        card.Controls.Add(lblPass);

        txtPassword.Location = new Point(110, 55);
        txtPassword.Width = 200;
        txtPassword.PasswordChar = '*';
        card.Controls.Add(txtPassword);

        // Login & Cancel buttons
        btnLogin.Text = "Login";
        btnLogin.Location = new Point(110, 90);
        btnLogin.Size = new Size(95, 30);
        btnLogin.BackColor = Color.FromArgb(37, 99, 235);
        btnLogin.ForeColor = Color.White;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.Click += BtnLogin_Click;
        card.Controls.Add(btnLogin);

        btnCancel.Text = "Cancel";
        btnCancel.Location = new Point(215, 90);
        btnCancel.Size = new Size(95, 30);
        btnCancel.BackColor = Color.FromArgb(71, 85, 105);
        btnCancel.ForeColor = Color.White;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
        card.Controls.Add(btnCancel);

        // Hint label at bottom
        Label lblHint = new Label();
        lblHint.Text = "Default Login: admin / admin123";
        lblHint.ForeColor = Color.FromArgb(100, 116, 139);
        lblHint.Location = new Point(25, 195);
        lblHint.AutoSize = true;
        this.Controls.Add(lblHint);

        this.AcceptButton = btnLogin;
        this.CancelButton = btnCancel;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string user = txtUsername.Text.Trim();
        string pass = txtPassword.Text.Trim();

        if (user == "admin" && pass == "admin123")
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        else
        {
            MessageBox.Show("Invalid username or password.", "Login Failed",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Clear();
            txtPassword.Focus();
        }
    }
}
