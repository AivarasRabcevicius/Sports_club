namespace Sports_club;

using Microsoft.Data.Sqlite;

public partial class RoomsForm : Form
{
    public RoomsForm()
    {
        InitializeComponent();
        Text = "Rooms";

        dgvRooms.SelectionChanged += dgvRooms_SelectionChanged;
        LoadRooms();
    }

    private void LoadRooms()
    {
        dgvRooms.DataSource = Database.GetRooms();
    }

    private void dgvRooms_SelectionChanged(object? sender, EventArgs e)
    {
        Room? selected = dgvRooms.CurrentRow?.DataBoundItem as Room;
        if (selected == null)
            return;

        txtName.Text = selected.Name;
        txtType.Text = selected.Type;
        txtCapacity.Text = selected.Capacity.ToString();
    }

    private bool ReadInputs(out string name, out string type, out int capacity)
    {
        name = txtName.Text.Trim();
        type = txtType.Text.Trim();
        capacity = 0;

        if (name == "" || type == "")
        {
            MessageBox.Show("Enter a name and a type.");
            return false;
        }
        if (!int.TryParse(txtCapacity.Text, out capacity) || capacity <= 0)
        {
            MessageBox.Show("Capacity must be a whole number above 0.");
            return false;
        }
        return true;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ReadInputs(out string name, out string type, out int capacity))
            return;

        try
        {
            Database.AddRoom(name, type, capacity);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("A room with this name already exists.");
            return;
        }
        LoadRooms();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        Room? selected = dgvRooms.CurrentRow?.DataBoundItem as Room;
        if (selected == null)
        {
            MessageBox.Show("Select a row first.");
            return;
        }
        if (!ReadInputs(out string name, out string type, out int capacity))
            return;

        try
        {
            Database.UpdateRoom(selected.Id, name, type, capacity);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("A room with this name already exists.");
            return;
        }
        LoadRooms();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        Room? selected = dgvRooms.CurrentRow?.DataBoundItem as Room;
        if (selected == null)
        {
            MessageBox.Show("Select a row first.");
            return;
        }

        try
        {
            Database.DeleteRoom(selected.Id);
        }
        catch (SqliteException)
        {
            MessageBox.Show("This room can't be deleted because sessions use it.");
            return;
        }
        LoadRooms();
    }
}