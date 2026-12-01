using System.ComponentModel;

namespace Sports_club;

partial class AdminForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    
    //Polymorphism demonstration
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
        dgvUsers = new System.Windows.Forms.DataGridView();
        txtFirstName = new System.Windows.Forms.TextBox();
        txtLastName = new System.Windows.Forms.TextBox();
        txtEmail = new System.Windows.Forms.TextBox();
        txtPassword = new System.Windows.Forms.TextBox();
        cmbRole = new System.Windows.Forms.ComboBox();
        btnAdd = new System.Windows.Forms.Button();
        btnDelete = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        btnTypes = new System.Windows.Forms.Button();
        btnRooms = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
        SuspendLayout();
        // 
        // dgvUsers
        // 
        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUsers.Location = new System.Drawing.Point(12, 1);
        dgvUsers.Name = "dgvUsers";
        dgvUsers.ReadOnly = true;
        dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.Size = new System.Drawing.Size(776, 188);
        dgvUsers.TabIndex = 0;
        dgvUsers.Text = "dataGridView1";
        // 
        // txtFirstName
        // 
        txtFirstName.Location = new System.Drawing.Point(118, 192);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.Size = new System.Drawing.Size(100, 23);
        txtFirstName.TabIndex = 1;
        // 
        // txtLastName
        // 
        txtLastName.Location = new System.Drawing.Point(118, 221);
        txtLastName.Name = "txtLastName";
        txtLastName.Size = new System.Drawing.Size(100, 23);
        txtLastName.TabIndex = 2;
        // 
        // txtEmail
        // 
        txtEmail.Location = new System.Drawing.Point(118, 250);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new System.Drawing.Size(100, 23);
        txtEmail.TabIndex = 3;
        // 
        // txtPassword
        // 
        txtPassword.Location = new System.Drawing.Point(118, 279);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new System.Drawing.Size(100, 23);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // cmbRole
        // 
        cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbRole.FormattingEnabled = true;
        cmbRole.Location = new System.Drawing.Point(118, 309);
        cmbRole.Name = "cmbRole";
        cmbRole.Size = new System.Drawing.Size(121, 23);
        cmbRole.TabIndex = 5;
        // 
        // btnAdd
        // 
        btnAdd.Location = new System.Drawing.Point(37, 338);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(75, 23);
        btnAdd.TabIndex = 6;
        btnAdd.Text = "Add user";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new System.Drawing.Point(118, 338);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(95, 23);
        btnDelete.TabIndex = 7;
        btnDelete.Text = "Delete selected";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click_1;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(12, 192);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(100, 23);
        label1.TabIndex = 8;
        label1.Text = "First name";
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(12, 221);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(100, 23);
        label2.TabIndex = 9;
        label2.Text = "Last name";
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(12, 250);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(100, 23);
        label3.TabIndex = 10;
        label3.Text = "Email";
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(12, 279);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(100, 23);
        label4.TabIndex = 11;
        label4.Text = "Password";
        // 
        // label5
        // 
        label5.Location = new System.Drawing.Point(12, 309);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(100, 23);
        label5.TabIndex = 12;
        label5.Text = "Role";
        // 
        // btnTypes
        // 
        btnTypes.Location = new System.Drawing.Point(355, 322);
        btnTypes.Name = "btnTypes";
        btnTypes.Size = new System.Drawing.Size(156, 23);
        btnTypes.TabIndex = 13;
        btnTypes.Text = "Membership types";
        btnTypes.UseVisualStyleBackColor = true;
        btnTypes.Click += btnTypes_Click;
        // 
        // btnRooms
        // 
        btnRooms.Location = new System.Drawing.Point(517, 322);
        btnRooms.Name = "btnRooms";
        btnRooms.Size = new System.Drawing.Size(75, 23);
        btnRooms.TabIndex = 14;
        btnRooms.Text = "Rooms";
        btnRooms.UseVisualStyleBackColor = true;
        btnRooms.Click += btnRooms_Click;
        // 
        // AdminForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(btnRooms);
        Controls.Add(btnTypes);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(btnDelete);
        Controls.Add(btnAdd);
        Controls.Add(cmbRole);
        Controls.Add(txtPassword);
        Controls.Add(txtEmail);
        Controls.Add(txtLastName);
        Controls.Add(txtFirstName);
        Controls.Add(dgvUsers);
        Text = "AdminForm";
        ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button btnTypes;
    private System.Windows.Forms.Button btnRooms;

    private System.Windows.Forms.Label label5;

    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.TextBox txtLastName;

    private System.Windows.Forms.Button btnDelete;

    private System.Windows.Forms.Button btnAdd;

    private System.Windows.Forms.ComboBox cmbRole;

    private System.Windows.Forms.TextBox txtPassword;

    private System.Windows.Forms.TextBox txtEmail;

    private System.Windows.Forms.TextBox txtFirstName;

    private System.Windows.Forms.DataGridView dgvUsers;

    #endregion
}