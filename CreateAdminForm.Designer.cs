using System.ComponentModel;

namespace Sports_club;

partial class CreateAdminForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        txtFirstName = new System.Windows.Forms.TextBox();
        txtLastName = new System.Windows.Forms.TextBox();
        txtEmail = new System.Windows.Forms.TextBox();
        txtPassword = new System.Windows.Forms.TextBox();
        txtConfirm = new System.Windows.Forms.TextBox();
        button1 = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // txtFirstName
        // 
        txtFirstName.Location = new System.Drawing.Point(331, 130);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new System.Drawing.Size(133, 23);
        txtFirstName.TabIndex = 0;
        /*
        txtFirstName.TextChanged += textBox1_TextChanged;
        */
        // 
        // txtLastName
        // 
        txtLastName.Location = new System.Drawing.Point(331, 159);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new System.Drawing.Size(133, 23);
        txtLastName.TabIndex = 1;
        /*
        txtLastName.TextChanged += textBox2_TextChanged;
        */
        // 
        // txtEmail
        // 
        txtEmail.Location = new System.Drawing.Point(331, 188);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new System.Drawing.Size(133, 23);
        txtEmail.TabIndex = 2;
        // 
        // txtPassword
        // 
        txtPassword.Location = new System.Drawing.Point(331, 217);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new System.Drawing.Size(133, 23);
        txtPassword.TabIndex = 3;
        txtPassword.UseSystemPasswordChar = true;
        /*
        txtPassword.TextChanged += textBox4_TextChanged;
        */
        // 
        // txtConfirm
        // 
        txtConfirm.Location = new System.Drawing.Point(331, 246);
        txtConfirm.Name = "txtConfirm";
        txtConfirm.Size = new System.Drawing.Size(133, 23);
        txtConfirm.TabIndex = 4;
        txtConfirm.UseSystemPasswordChar = true;
        /*
        txtConfirm.TextChanged += textBox5_TextChanged;
        */
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(331, 275);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(133, 23);
        button1.TabIndex = 5;
        button1.Text = "Create admin";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(192, 130);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(133, 23);
        label1.TabIndex = 6;
        label1.Text = "First name";
        /*
        label1.Click += label1_Click;
        */
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(192, 162);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(133, 23);
        label2.TabIndex = 7;
        label2.Text = "Last name";
        /*
        label2.Click += label2_Click;
        */
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(192, 188);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(133, 23);
        label3.TabIndex = 8;
        label3.Text = "Email";
        /*
        label3.Click += label3_Click;
        */
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(192, 220);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(133, 23);
        label4.TabIndex = 9;
        label4.Text = "Password";
        // 
        // label5
        // 
        label5.Location = new System.Drawing.Point(192, 249);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(133, 23);
        label5.TabIndex = 10;
        label5.Text = "Confirm password";
        // 
        // CreateAdminForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(button1);
        Controls.Add(txtConfirm);
        Controls.Add(txtPassword);
        Controls.Add(txtEmail);
        Controls.Add(txtLastName);
        Controls.Add(txtFirstName);
        Text = "CreateAdminForm";
        /*
        Load += CreateAdminForm_Load;
        */
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.TextBox txtConfirm;

    private System.Windows.Forms.TextBox txtPassword;

    private System.Windows.Forms.TextBox txtLastName;
    private System.Windows.Forms.TextBox txtEmail;

    private System.Windows.Forms.TextBox txtFirstName;

    #endregion
}