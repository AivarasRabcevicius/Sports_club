namespace Sports_club;
using Microsoft.Data.Sqlite;

public static class Database
{
    private static string dbPath = Path.Combine(AppContext.BaseDirectory, "sportsclub.db");
    private static string schemaPath = Path.Combine(AppContext.BaseDirectory, "schema.sql");
    private static string connectionString = "Data Source=" + dbPath;
    
    public static void Setup()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Users'";
        if (Convert.ToInt64(command.ExecuteScalar()) == 0)
        {
            command.CommandText = File.ReadAllText(schemaPath);
            command.ExecuteNonQuery();
        }
    }
    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }
    // Returns true if at least one admin exists
    public static bool AdminExists()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Users WHERE Role = 'Administrator'";
        return Convert.ToInt64(command.ExecuteScalar()) > 0;
    }

    public static bool ValidateCredentials(string email, string password)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Users WHERE Email = $email AND Password = $password)";
        command.Parameters.AddWithValue("$email", email);
        command.Parameters.AddWithValue("$password", password);
        return Convert.ToInt64(command.ExecuteScalar()) == 1;
    }

    // Adds a new user to the table
    public static void AddUser(string firstName, string lastName, string email, string password, string role)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        INSERT INTO Users (FirstName, LastName, Email, Password, Role)
        VALUES ($first, $last, $email, $password, $role)";
        command.Parameters.AddWithValue("$first", firstName);
        command.Parameters.AddWithValue("$last", lastName);
        command.Parameters.AddWithValue("$email", email);
        command.Parameters.AddWithValue("$password", password);
        command.Parameters.AddWithValue("$role", role);
        command.ExecuteNonQuery();
    }
    // Returns the user if email and password match, otherwise null
    public static User? Login(string email, string password)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT Id, FirstName, LastName, Email, Role
        FROM Users
        WHERE Email = $email AND Password = $password";
        command.Parameters.AddWithValue("$email", email);
        command.Parameters.AddWithValue("$password", password);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                Role = reader.GetString(4)
            };
        }
        return null;
    }
    // Returns all users (without passwords)
    public static List<User> GetUsers()
    {
        var users = new List<User>();

        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, FirstName, LastName, Email, Role FROM Users ORDER BY Id";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new User
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                Role = reader.GetString(4)
            });
        }
        return users;
    }

// Deletes one user by Id
    public static void DeleteUser(int id)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Users WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}

public class User // a simple class to hold logged in user
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Database.Setup();

        if (!Database.AdminExists())
        {
            // First launch: make the user create an admin
            var setup = new CreateAdminForm();
            setup.ShowDialog();

            // If they closed the form without creating one, quit
            if (!Database.AdminExists())
                return;
        }

        Application.Run(new LoginForm());
    }
}

