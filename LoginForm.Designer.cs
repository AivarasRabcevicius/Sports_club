namespace Sports_club;

partial class LoginForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
        txtEmail = new System.Windows.Forms.TextBox();
        txtPassword = new System.Windows.Forms.TextBox();
        Email = new System.Windows.Forms.Label();
        Password = new System.Windows.Forms.Label();
        BtnLogin = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // txtEmail
        // 
        txtEmail.Location = new System.Drawing.Point(284, 124);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new System.Drawing.Size(141, 23);
        txtEmail.TabIndex = 0;
        // 
        // txtPassword
        // 
        txtPassword.Location = new System.Drawing.Point(284, 153);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new System.Drawing.Size(141, 23);
        txtPassword.TabIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        /*
        txtPassword.TextChanged += textBox2_TextChanged;
        */
        // 
        // Email
        // 
        Email.Location = new System.Drawing.Point(134, 124);
        Email.Name = "Email";
        Email.Size = new System.Drawing.Size(144, 23);
        Email.TabIndex = 2;
        Email.Text = "Email";
        // 
        // Password
        // 
        Password.Location = new System.Drawing.Point(134, 153);
        Password.Name = "Password";
        Password.Size = new System.Drawing.Size(144, 23);
        Password.TabIndex = 3;
        Password.Text = "Password";
        // 
        // BtnLogin
        // 
        BtnLogin.Location = new System.Drawing.Point(320, 182);
        BtnLogin.Name = "BtnLogin";
        BtnLogin.Size = new System.Drawing.Size(75, 23);
        BtnLogin.TabIndex = 4;
        BtnLogin.Text = "Login";
        BtnLogin.UseVisualStyleBackColor = true;
        BtnLogin.Click += button1_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(BtnLogin);
        Controls.Add(Password);
        Controls.Add(Email);
        Controls.Add(txtPassword);
        Controls.Add(txtEmail);
        Text = "Login";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button BtnLogin;

    private System.Windows.Forms.Label Password;

    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Label Email;

    #endregion
}