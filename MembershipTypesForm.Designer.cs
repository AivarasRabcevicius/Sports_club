using System.ComponentModel;

namespace Sports_club;

partial class MembershipTypesForm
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
        dgvTypes = new System.Windows.Forms.DataGridView();
        txtName = new System.Windows.Forms.TextBox();
        txtDays = new System.Windows.Forms.TextBox();
        txtPrice = new System.Windows.Forms.TextBox();
        Name = new System.Windows.Forms.Label();
        Days = new System.Windows.Forms.Label();
        label1 = new System.Windows.Forms.Label();
        btnAdd = new System.Windows.Forms.Button();
        btnUpdate = new System.Windows.Forms.Button();
        btnDelete = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dgvTypes).BeginInit();
        SuspendLayout();
        // 
        // dgvTypes
        // 
        dgvTypes.AllowUserToAddRows = false;
        dgvTypes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTypes.Location = new System.Drawing.Point(0, 1);
        dgvTypes.Name = "dgvTypes";
        dgvTypes.ReadOnly = true;
        dgvTypes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvTypes.Size = new System.Drawing.Size(796, 161);
        dgvTypes.TabIndex = 0;
        dgvTypes.Text = "dataGridView1";
        // 
        // txtName
        // 
        txtName.Location = new System.Drawing.Point(162, 206);
        txtName.Name = "txtName";
        txtName.Size = new System.Drawing.Size(100, 23);
        txtName.TabIndex = 1;
        // 
        // txtDays
        // 
        txtDays.Location = new System.Drawing.Point(162, 235);
        txtDays.Name = "txtDays";
        txtDays.Size = new System.Drawing.Size(100, 23);
        txtDays.TabIndex = 2;
        // 
        // txtPrice
        // 
        txtPrice.Location = new System.Drawing.Point(162, 264);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new System.Drawing.Size(100, 23);
        txtPrice.TabIndex = 3;
        // 
        // Name
        // 
        Name.Location = new System.Drawing.Point(56, 206);
        Name.Name = "Name";
        Name.Size = new System.Drawing.Size(100, 23);
        Name.TabIndex = 4;
        Name.Text = "Name";
        // 
        // Days
        // 
        Days.Location = new System.Drawing.Point(56, 235);
        Days.Name = "Days";
        Days.Size = new System.Drawing.Size(100, 23);
        Days.TabIndex = 5;
        Days.Text = "Duration (days)";
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(56, 264);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(100, 23);
        label1.TabIndex = 6;
        label1.Text = "Price";
        // 
        // btnAdd
        // 
        btnAdd.Location = new System.Drawing.Point(157, 310);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(75, 23);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click_1;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new System.Drawing.Point(238, 310);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new System.Drawing.Size(111, 23);
        btnUpdate.TabIndex = 8;
        btnUpdate.Text = "Update selected";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new System.Drawing.Point(355, 310);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(111, 23);
        btnDelete.TabIndex = 9;
        btnDelete.Text = "Delete selected";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click_1;
        // 
        // MembershipTypesForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        CausesValidation = false;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(label1);
        Controls.Add(Days);
        Controls.Add(Name);
        Controls.Add(txtPrice);
        Controls.Add(txtDays);
        Controls.Add(txtName);
        Controls.Add(dgvTypes);
        Text = "MembershipTypesForm";
        ((System.ComponentModel.ISupportInitialize)dgvTypes).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button btnDelete;

    private System.Windows.Forms.Button btnUpdate;

    private System.Windows.Forms.Button btnAdd;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Label Name;

    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label Days;
    private System.Windows.Forms.TextBox txtDays;

    private System.Windows.Forms.TextBox txtPrice;

    private System.Windows.Forms.DataGridView dgvTypes;

    #endregion
}