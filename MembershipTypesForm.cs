namespace Sports_club;
using System.Globalization;
using Microsoft.Data.Sqlite;

public partial class MembershipTypesForm : Form
{
    public MembershipTypesForm()
    {
        InitializeComponent();
        Text = "Membership types";

        // When a row is selected, copy its values into the text boxes
        dgvTypes.SelectionChanged += dgvTypes_SelectionChanged;

        LoadTypes();
    }

    private void LoadTypes()
    {
        dgvTypes.DataSource = Database.GetMembershipTypes();
    }

    private void dgvTypes_SelectionChanged(object? sender, EventArgs e)
    {
        MembershipType? selected = dgvTypes.CurrentRow?.DataBoundItem as MembershipType;
        if (selected == null)
            return;

        txtName.Text = selected.Name;
        txtDays.Text = selected.DurationDays.ToString();
        txtPrice.Text = selected.Price.ToString("0.00");
    }

    // Reads the text boxes. Returns false (and shows a message) if something is wrong.
    private bool ReadInputs(out string name, out int days, out double price)
    {
        name = txtName.Text.Trim();
        days = 0;
        price = 0;

        if (name == "")
        {
            MessageBox.Show("Enter a name.");
            return false;
        }
        if (!int.TryParse(txtDays.Text, out days) || days <= 0)
        {
            MessageBox.Show("Duration must be a whole number above 0.");
            return false;
        }
        // Accept both 40.50 and 40,50
        if (!double.TryParse(txtPrice.Text.Replace(',', '.'), NumberStyles.Float,
                             CultureInfo.InvariantCulture, out price) || price < 0)
        {
            MessageBox.Show("Price must be a number, 0 or more.");
            return false;
        }
        return true;
    }

    private void btnAdd_Click_1(object sender, EventArgs e)
    {
        if (!ReadInputs(out string name, out int days, out double price))
            return;

        try
        {
            Database.AddMembershipType(name, days, price);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("A membership type with this name already exists.");
            return;
        }
        LoadTypes();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        MembershipType? selected = dgvTypes.CurrentRow?.DataBoundItem as MembershipType;
        if (selected == null)
        {
            MessageBox.Show("Select a row first.");
            return;
        }
        if (!ReadInputs(out string name, out int days, out double price))
            return;

        try
        {
            Database.UpdateMembershipType(selected.Id, name, days, price);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("A membership type with this name already exists.");
            return;
        }
        LoadTypes();
    }

    private void btnDelete_Click_1(object sender, EventArgs e)
    {
        MembershipType? selected = dgvTypes.CurrentRow?.DataBoundItem as MembershipType;
        if (selected == null)
        {
            MessageBox.Show("Select a row first.");
            return;
        }

        try
        {
            Database.DeleteMembershipType(selected.Id);
        }
        catch (SqliteException)
        {
            MessageBox.Show("This type can't be deleted because clients have bought it.");
            return;
        }
        LoadTypes();
    }
}