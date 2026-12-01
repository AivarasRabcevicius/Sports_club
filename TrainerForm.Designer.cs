using System.ComponentModel;

namespace Sports_club;

partial class TrainerForm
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
        dgvSessions = new System.Windows.Forms.DataGridView();
        dgvClients = new System.Windows.Forms.DataGridView();
        txtName = new System.Windows.Forms.TextBox();
        label1 = new System.Windows.Forms.Label();
        cmbRoom = new System.Windows.Forms.ComboBox();
        label2 = new System.Windows.Forms.Label();
        dtpDate = new System.Windows.Forms.DateTimePicker();
        label3 = new System.Windows.Forms.Label();
        dtpStart = new System.Windows.Forms.DateTimePicker();
        label4 = new System.Windows.Forms.Label();
        dtpEnd = new System.Windows.Forms.DateTimePicker();
        label5 = new System.Windows.Forms.Label();
        txtCapacity = new System.Windows.Forms.TextBox();
        label6 = new System.Windows.Forms.Label();
        btnAdd = new System.Windows.Forms.Button();
        btnUpdate = new System.Windows.Forms.Button();
        btnCancelSession = new System.Windows.Forms.Button();
        label7 = new System.Windows.Forms.Label();
        label8 = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
        SuspendLayout();
        // 
        // dgvSessions
        // 
        dgvSessions.AllowUserToAddRows = false;
        dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSessions.Location = new System.Drawing.Point(12, 26);
        dgvSessions.Name = "dgvSessions";
        dgvSessions.ReadOnly = true;
        dgvSessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvSessions.Size = new System.Drawing.Size(362, 150);
        dgvSessions.TabIndex = 0;
        dgvSessions.Text = "dataGridView1";
        // 
        // dgvClients
        // 
        dgvClients.AllowUserToAddRows = false;
        dgvClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvClients.Location = new System.Drawing.Point(380, 26);
        dgvClients.Name = "dgvClients";
        dgvClients.ReadOnly = true;
        dgvClients.Size = new System.Drawing.Size(408, 412);
        dgvClients.TabIndex = 1;
        dgvClients.Text = "dataGridView1";
        // 
        // txtName
        // 
        txtName.Location = new System.Drawing.Point(119, 182);
        txtName.Name = "txtName";
        txtName.Size = new System.Drawing.Size(153, 23);
        txtName.TabIndex = 2;
        /*
        txtName.TextChanged += txtName_TextChanged;
        */
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(54, 182);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(59, 23);
        label1.TabIndex = 3;
        label1.Text = "Name";
        // 
        // cmbRoom
        // 
        cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbRoom.FormattingEnabled = true;
        cmbRoom.Location = new System.Drawing.Point(119, 211);
        cmbRoom.Name = "cmbRoom";
        cmbRoom.Size = new System.Drawing.Size(153, 23);
        cmbRoom.TabIndex = 4;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(54, 211);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(59, 23);
        label2.TabIndex = 5;
        label2.Text = "Room";
        // 
        // dtpDate
        // 
        dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpDate.Location = new System.Drawing.Point(119, 240);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new System.Drawing.Size(153, 23);
        dtpDate.TabIndex = 6;
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(54, 240);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(59, 23);
        label3.TabIndex = 7;
        label3.Text = "Date";
        // 
        // dtpStart
        // 
        dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        dtpStart.Location = new System.Drawing.Point(119, 269);
        dtpStart.Name = "dtpStart";
        dtpStart.ShowUpDown = true;
        dtpStart.Size = new System.Drawing.Size(153, 23);
        dtpStart.TabIndex = 8;
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(54, 269);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(59, 23);
        label4.TabIndex = 9;
        label4.Text = "Start";
        // 
        // dtpEnd
        // 
        dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time;
        dtpEnd.Location = new System.Drawing.Point(119, 298);
        dtpEnd.Name = "dtpEnd";
        dtpEnd.ShowUpDown = true;
        dtpEnd.Size = new System.Drawing.Size(153, 23);
        dtpEnd.TabIndex = 10;
        // 
        // label5
        // 
        label5.Location = new System.Drawing.Point(54, 298);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(59, 23);
        label5.TabIndex = 11;
        label5.Text = "End";
        // 
        // txtCapacity
        // 
        txtCapacity.Location = new System.Drawing.Point(119, 327);
        txtCapacity.Name = "txtCapacity";
        txtCapacity.Size = new System.Drawing.Size(153, 23);
        txtCapacity.TabIndex = 12;
        // 
        // label6
        // 
        label6.Location = new System.Drawing.Point(54, 330);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(59, 23);
        label6.TabIndex = 13;
        label6.Text = "Capacity";
        // 
        // btnAdd
        // 
        btnAdd.Location = new System.Drawing.Point(54, 376);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(78, 24);
        btnAdd.TabIndex = 14;
        btnAdd.Text = "Add session";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new System.Drawing.Point(138, 376);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new System.Drawing.Size(107, 24);
        btnUpdate.TabIndex = 15;
        btnUpdate.Text = "Update selected";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnCancelSession
        // 
        btnCancelSession.Location = new System.Drawing.Point(251, 376);
        btnCancelSession.Name = "btnCancelSession";
        btnCancelSession.Size = new System.Drawing.Size(107, 24);
        btnCancelSession.TabIndex = 16;
        btnCancelSession.Text = "Cancel session";
        btnCancelSession.UseVisualStyleBackColor = true;
        btnCancelSession.Click += btnCancelSession_Click;
        // 
        // label7
        // 
        label7.Location = new System.Drawing.Point(524, 0);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(100, 23);
        label7.TabIndex = 17;
        label7.Text = "Booked clients";
        // 
        // label8
        // 
        label8.Location = new System.Drawing.Point(119, 0);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(100, 23);
        label8.TabIndex = 18;
        label8.Text = "Scheduled events";
        // 
        // TrainerForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(label8);
        Controls.Add(label7);
        Controls.Add(btnCancelSession);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(label6);
        Controls.Add(txtCapacity);
        Controls.Add(label5);
        Controls.Add(dtpEnd);
        Controls.Add(label4);
        Controls.Add(dtpStart);
        Controls.Add(label3);
        Controls.Add(dtpDate);
        Controls.Add(label2);
        Controls.Add(cmbRoom);
        Controls.Add(label1);
        Controls.Add(txtName);
        Controls.Add(dgvClients);
        Controls.Add(dgvSessions);
        Text = "TrainerForm";
        ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label label8;

    private System.Windows.Forms.Label label7;

    private System.Windows.Forms.Button btnCancelSession;

    private System.Windows.Forms.Button btnUpdate;

    private System.Windows.Forms.Button btnAdd;

    private System.Windows.Forms.Label label6;

    private System.Windows.Forms.TextBox txtCapacity;

    private System.Windows.Forms.Label label5;

    private System.Windows.Forms.DateTimePicker dtpEnd;

    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.DateTimePicker dtpStart;

    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.DateTimePicker dtpDate;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ComboBox cmbRoom;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.TextBox txtName;

    private System.Windows.Forms.DataGridView dgvClients;

    private System.Windows.Forms.DataGridView dgvSessions;

    #endregion
}