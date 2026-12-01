using System.ComponentModel;

namespace Sports_club;

partial class ClientForm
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
        tabControl1 = new System.Windows.Forms.TabControl();
        Membership = new System.Windows.Forms.TabPage();
        btnBuy = new System.Windows.Forms.Button();
        label2 = new System.Windows.Forms.Label();
        cmbMethod = new System.Windows.Forms.ComboBox();
        label1 = new System.Windows.Forms.Label();
        cmbType = new System.Windows.Forms.ComboBox();
        dgvMemberships = new System.Windows.Forms.DataGridView();
        lblMembership = new System.Windows.Forms.Label();
        Sessions = new System.Windows.Forms.TabPage();
        btnBook = new System.Windows.Forms.Button();
        dgvSessions = new System.Windows.Forms.DataGridView();
        My_bookings = new System.Windows.Forms.TabPage();
        btnCancelBooking = new System.Windows.Forms.Button();
        dgvBookings = new System.Windows.Forms.DataGridView();
        tabControl1.SuspendLayout();
        Membership.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMemberships).BeginInit();
        Sessions.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
        My_bookings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
        SuspendLayout();
        // 
        // tabControl1
        // 
        tabControl1.Controls.Add(Membership);
        tabControl1.Controls.Add(Sessions);
        tabControl1.Controls.Add(My_bookings);
        tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
        tabControl1.Location = new System.Drawing.Point(0, 0);
        tabControl1.Name = "tabControl1";
        tabControl1.SelectedIndex = 0;
        tabControl1.Size = new System.Drawing.Size(800, 450);
        tabControl1.TabIndex = 0;
        // 
        // Membership
        // 
        Membership.Controls.Add(btnBuy);
        Membership.Controls.Add(label2);
        Membership.Controls.Add(cmbMethod);
        Membership.Controls.Add(label1);
        Membership.Controls.Add(cmbType);
        Membership.Controls.Add(dgvMemberships);
        Membership.Controls.Add(lblMembership);
        Membership.Location = new System.Drawing.Point(4, 24);
        Membership.Name = "Membership";
        Membership.Padding = new System.Windows.Forms.Padding(3);
        Membership.Size = new System.Drawing.Size(792, 422);
        Membership.TabIndex = 0;
        Membership.Text = "Membership";
        Membership.UseVisualStyleBackColor = true;
        /*
        Membership.Click += Membership_Click;
        */
        // 
        // btnBuy
        // 
        btnBuy.Location = new System.Drawing.Point(110, 266);
        btnBuy.Name = "btnBuy";
        btnBuy.Size = new System.Drawing.Size(131, 23);
        btnBuy.TabIndex = 6;
        btnBuy.Text = "Buy / renew";
        btnBuy.UseVisualStyleBackColor = true;
        btnBuy.Click += btnBuy_Click;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(8, 237);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(96, 23);
        label2.TabIndex = 5;
        label2.Text = "Method";
        // 
        // cmbMethod
        // 
        cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbMethod.FormattingEnabled = true;
        cmbMethod.Location = new System.Drawing.Point(110, 237);
        cmbMethod.Name = "cmbMethod";
        cmbMethod.Size = new System.Drawing.Size(131, 23);
        cmbMethod.TabIndex = 4;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(8, 208);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(96, 23);
        label1.TabIndex = 3;
        label1.Text = "Type";
        // 
        // cmbType
        // 
        cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbType.FormattingEnabled = true;
        cmbType.Location = new System.Drawing.Point(110, 208);
        cmbType.Name = "cmbType";
        cmbType.Size = new System.Drawing.Size(131, 23);
        cmbType.TabIndex = 2;
        // 
        // dgvMemberships
        // 
        dgvMemberships.AllowUserToAddRows = false;
        dgvMemberships.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMemberships.Location = new System.Drawing.Point(3, 38);
        dgvMemberships.Name = "dgvMemberships";
        dgvMemberships.ReadOnly = true;
        dgvMemberships.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvMemberships.Size = new System.Drawing.Size(786, 164);
        dgvMemberships.TabIndex = 1;
        dgvMemberships.Text = "dataGridView1";
        // 
        // lblMembership
        // 
        lblMembership.Location = new System.Drawing.Point(3, 3);
        lblMembership.Name = "lblMembership";
        lblMembership.Size = new System.Drawing.Size(199, 32);
        lblMembership.TabIndex = 0;
        lblMembership.Text = "label1";
        // 
        // Sessions
        // 
        Sessions.Controls.Add(btnBook);
        Sessions.Controls.Add(dgvSessions);
        Sessions.Location = new System.Drawing.Point(4, 24);
        Sessions.Name = "Sessions";
        Sessions.Padding = new System.Windows.Forms.Padding(3);
        Sessions.Size = new System.Drawing.Size(792, 422);
        Sessions.TabIndex = 1;
        Sessions.Text = "Sessions";
        Sessions.UseVisualStyleBackColor = true;
        // 
        // btnBook
        // 
        btnBook.Location = new System.Drawing.Point(349, 234);
        btnBook.Name = "btnBook";
        btnBook.Size = new System.Drawing.Size(138, 96);
        btnBook.TabIndex = 1;
        btnBook.Text = "Book selected";
        btnBook.UseVisualStyleBackColor = true;
        btnBook.Click += btnBook_Click;
        // 
        // dgvSessions
        // 
        dgvSessions.AllowUserToAddRows = false;
        dgvSessions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSessions.Location = new System.Drawing.Point(8, 6);
        dgvSessions.Name = "dgvSessions";
        dgvSessions.ReadOnly = true;
        dgvSessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvSessions.Size = new System.Drawing.Size(776, 222);
        dgvSessions.TabIndex = 0;
        dgvSessions.Text = "dataGridView1";
        // 
        // My_bookings
        // 
        My_bookings.Controls.Add(btnCancelBooking);
        My_bookings.Controls.Add(dgvBookings);
        My_bookings.Location = new System.Drawing.Point(4, 24);
        My_bookings.Name = "My_bookings";
        My_bookings.Size = new System.Drawing.Size(792, 422);
        My_bookings.TabIndex = 2;
        My_bookings.Text = "My bookings";
        My_bookings.UseVisualStyleBackColor = true;
        // 
        // btnCancelBooking
        // 
        btnCancelBooking.Location = new System.Drawing.Point(307, 247);
        btnCancelBooking.Name = "btnCancelBooking";
        btnCancelBooking.Size = new System.Drawing.Size(215, 123);
        btnCancelBooking.TabIndex = 1;
        btnCancelBooking.Text = "Cancel booking";
        btnCancelBooking.UseVisualStyleBackColor = true;
        btnCancelBooking.Click += btnCancelBooking_Click;
        // 
        // dgvBookings
        // 
        dgvBookings.AllowUserToAddRows = false;
        dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvBookings.Location = new System.Drawing.Point(8, 3);
        dgvBookings.Name = "dgvBookings";
        dgvBookings.ReadOnly = true;
        dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvBookings.Size = new System.Drawing.Size(776, 220);
        dgvBookings.TabIndex = 0;
        dgvBookings.Text = "dataGridView1";
        // 
        // ClientForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(tabControl1);
        Text = "ClientForm";
        tabControl1.ResumeLayout(false);
        Membership.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvMemberships).EndInit();
        Sessions.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
        My_bookings.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.TabPage My_bookings;

    private System.Windows.Forms.Button btnCancelBooking;

    private System.Windows.Forms.DataGridView dgvBookings;

    private System.Windows.Forms.Button btnBook;

    private System.Windows.Forms.DataGridView dgvSessions;

    private System.Windows.Forms.Button btnBuy;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.ComboBox cmbMethod;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.ComboBox cmbType;

    private System.Windows.Forms.DataGridView dgvMemberships;

    private System.Windows.Forms.Label lblMembership;

    private System.Windows.Forms.TabPage tabPage3;

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage Membership;
    private System.Windows.Forms.TabPage Sessions;

    #endregion
}