using System.ComponentModel;

namespace Sports_club;

partial class RoomsForm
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
        dgvRooms = new System.Windows.Forms.DataGridView();
        txtName = new System.Windows.Forms.TextBox();
        txtType = new System.Windows.Forms.TextBox();
        txtCapacity = new System.Windows.Forms.TextBox();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        btnAdd = new System.Windows.Forms.Button();
        btnUpdate = new System.Windows.Forms.Button();
        btnDelete = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
        SuspendLayout();
        // 
        // dgvRooms
        // 
        dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRooms.Location = new System.Drawing.Point(-5, -5);
        dgvRooms.Name = "dgvRooms";
        dgvRooms.Size = new System.Drawing.Size(802, 192);
        dgvRooms.TabIndex = 0;
        dgvRooms.Text = "dataGridView1";
        // 
        // txtName
        // 
        txtName.Location = new System.Drawing.Point(137, 222);
        txtName.Name = "txtName";
        txtName.Size = new System.Drawing.Size(100, 23);
        txtName.TabIndex = 1;
        // 
        // txtType
        // 
        txtType.Location = new System.Drawing.Point(137, 251);
        txtType.Name = "txtType";
        txtType.Size = new System.Drawing.Size(100, 23);
        txtType.TabIndex = 2;
        // 
        // txtCapacity
        // 
        txtCapacity.Location = new System.Drawing.Point(137, 280);
        txtCapacity.Name = "txtCapacity";
        txtCapacity.Size = new System.Drawing.Size(100, 23);
        txtCapacity.TabIndex = 3;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(31, 222);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(100, 23);
        label1.TabIndex = 4;
        label1.Text = "Name";
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(31, 251);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(100, 23);
        label2.TabIndex = 5;
        label2.Text = "Type";
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(31, 280);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(100, 23);
        label3.TabIndex = 6;
        label3.Text = "Capacity";
        // 
        // btnAdd
        // 
        btnAdd.Location = new System.Drawing.Point(137, 336);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(75, 23);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new System.Drawing.Point(218, 336);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new System.Drawing.Size(75, 23);
        btnUpdate.TabIndex = 8;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new System.Drawing.Point(299, 336);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(75, 23);
        btnDelete.TabIndex = 9;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        // 
        // RoomsForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(txtCapacity);
        Controls.Add(txtType);
        Controls.Add(txtName);
        Controls.Add(dgvRooms);
        Text = "RoomsForm";
        ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button btnAdd;

    private System.Windows.Forms.Button btnDelete;

    private System.Windows.Forms.Button btnUpdate;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.TextBox txtType;
    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.TextBox txtCapacity;

    private System.Windows.Forms.TextBox txtName;

    private System.Windows.Forms.DataGridView dgvRooms;

    #endregion
}