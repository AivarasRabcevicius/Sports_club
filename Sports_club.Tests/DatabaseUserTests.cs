using Microsoft.Data.Sqlite;
using Sports_club;   // change this to your project's namespace if it is different

namespace Sports_club.Tests;

// Setup, administrator check, login and user management
public class DatabaseUserTests : DatabaseTestBase
{
    // ---------- Setup ----------

    [Fact]
    public void Setup_CreatesTheDatabaseFile()
    {
        Assert.True(File.Exists(DbPath));
    }

    [Fact]
    public void Setup_InsertsPredefinedRoomsAndMembershipTypes()
    {
        Assert.Equal(4, Database.GetRooms().Count);
        Assert.Equal(4, Database.GetMembershipTypes().Count);
    }

    [Fact]
    public void Setup_CalledAgain_DoesNotDuplicateOrWipeData()
    {
        CreateClient();

        Database.Setup();   // the file already exists, so this must do nothing

        Assert.Equal(4, Database.GetRooms().Count);
        Assert.Single(Database.GetUsers());
    }

    [Fact]
    public void Setup_DoesNotCreateAnAdministrator()
    {
        Assert.False(Database.AdminExists());
        Assert.Empty(Database.GetUsers());
    }

    // ---------- AdminExists ----------

    [Fact]
    public void AdminExists_IsTrue_AfterAddingAnAdministrator()
    {
        CreateUser("Administrator", "admin@club.local");

        Assert.True(Database.AdminExists());
    }

    [Fact]
    public void AdminExists_StaysFalse_WhenOnlyTrainersAndClientsExist()
    {
        CreateTrainer();
        CreateClient();

        Assert.False(Database.AdminExists());
    }

    // ---------- Login ----------

    [Theory]
    [InlineData("Administrator", typeof(Administrator))]
    [InlineData("Trainer", typeof(Trainer))]
    [InlineData("Client", typeof(Client))]
    public void Login_WithCorrectCredentials_ReturnsTheRightSubclass(string role, Type expectedType)
    {
        string email = role.ToLower() + "@club.local";
        CreateUser(role, email);

        User? user = Database.Login(email, "password");

        Assert.NotNull(user);
        Assert.IsType(expectedType, user);
        Assert.Equal(email, user!.Email);
        Assert.True(user.Id > 0);
    }

    [Fact]
    public void Login_WithWrongPassword_ReturnsNull()
    {
        CreateClient("client@club.local");

        Assert.Null(Database.Login("client@club.local", "wrong"));
    }

    [Fact]
    public void Login_WithUnknownEmail_ReturnsNull()
    {
        Assert.Null(Database.Login("nobody@club.local", "password"));
    }

    [Fact]
    public void Login_WithSqlInjectionText_ReturnsNull()
    {
        CreateClient();

        Assert.Null(Database.Login("' OR '1'='1", "' OR '1'='1"));
    }

    // ---------- AddUser / GetUsers / DeleteUser ----------

    [Fact]
    public void AddUser_WithDuplicateEmail_ThrowsConstraintError()
    {
        CreateClient("same@club.local");
        User second = User.Create(0, "Other", "Person", "same@club.local", "Client");

        var ex = Assert.Throws<SqliteException>(() => Database.AddUser(second, "password"));

        Assert.Equal(19, ex.SqliteErrorCode);   // 19 = constraint violation
    }

    [Fact]
    public void AddUser_StoresNamesWithApostrophes()
    {
        User user = User.Create(0, "Sean", "O'Brien", "sean@club.local", "Client");
        Database.AddUser(user, "password");

        Assert.Equal("O'Brien", Database.GetUsers().Single().LastName);
    }

    [Fact]
    public void GetUsers_ReturnsEveryUserAsItsCorrectSubclass()
    {
        CreateUser("Administrator", "a@club.local");
        CreateTrainer("t@club.local");
        CreateClient("c@club.local");

        List<User> users = Database.GetUsers();

        Assert.Equal(3, users.Count);
        Assert.Contains(users, u => u is Administrator);
        Assert.Contains(users, u => u is Trainer);
        Assert.Contains(users, u => u is Client);
    }

    [Fact]
    public void DeleteUser_RemovesTheUser()
    {
        User client = CreateClient();

        Database.DeleteUser(client.Id);

        Assert.Empty(Database.GetUsers());
    }

    [Fact]
    public void DeleteUser_WhoOwnsSessions_IsRejectedByForeignKey()
    {
        User trainer = CreateTrainer();
        CreateSession("Yoga", trainer.Id, Time(1, 18), Time(1, 19));

        Assert.Throws<SqliteException>(() => Database.DeleteUser(trainer.Id));
        Assert.Single(Database.GetUsers());
    }
}
