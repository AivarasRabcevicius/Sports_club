using Sports_club;   // change this to your project's namespace if it is different

namespace Sports_club.Tests;

// These tests don't touch the database. They check the OOP design of the User classes.
public class UserTests
{
    // ---------- inheritance and the factory method ----------

    [Theory]
    [InlineData("Administrator", typeof(Administrator))]
    [InlineData("Trainer", typeof(Trainer))]
    [InlineData("Client", typeof(Client))]
    public void Create_ReturnsTheCorrectSubclass(string role, Type expectedType)
    {
        User user = User.Create(1, "Anna", "Smith", "anna@club.local", role);

        Assert.IsType(expectedType, user);
        Assert.Equal(role, user.Role);
    }

    [Fact]
    public void Create_WithUnknownRole_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(1, "Anna", "Smith", "anna@club.local", "Manager"));
    }

    [Fact]
    public void Subclasses_InheritFromUser()
    {
        Assert.Equal(typeof(User), typeof(Administrator).BaseType);
        Assert.Equal(typeof(User), typeof(Trainer).BaseType);
        Assert.Equal(typeof(User), typeof(Client).BaseType);
    }

    // ---------- abstraction ----------

    [Fact]
    public void User_IsAbstract()
    {
        Assert.True(typeof(User).IsAbstract);
    }

    // ---------- polymorphism ----------

    [Fact]
    public void SameCallOnUserVariables_GivesRoleSpecificResults()
    {
        var users = new List<User>
        {
            new Administrator(1, "A", "Admin", "a@club.local"),
            new Trainer(2, "T", "Trainer", "t@club.local"),
            new Client(3, "C", "Client", "c@club.local")
        };

        List<string> roles = users.Select(u => u.Role).ToList();

        Assert.Equal(new List<string> { "Administrator", "Trainer", "Client" }, roles);
    }

    [Fact]
    public void GetPermissions_IsDifferentForEachRole()
    {
        User admin = new Administrator(1, "A", "Admin", "a@club.local");
        User trainer = new Trainer(2, "T", "Trainer", "t@club.local");
        User client = new Client(3, "C", "Client", "c@club.local");

        Assert.NotEmpty(admin.GetPermissions());
        Assert.NotEmpty(trainer.GetPermissions());
        Assert.NotEmpty(client.GetPermissions());

        Assert.NotEqual(admin.GetPermissions(), trainer.GetPermissions());
        Assert.NotEqual(trainer.GetPermissions(), client.GetPermissions());
    }

    [Fact]
    public void GetWindowTitle_ForAdministrator_IsOverridden()
    {
        User admin = new Administrator(1, "Anna", "Smith", "anna@club.local");

        Assert.Equal("Administrator - Anna Smith (full access)", admin.GetWindowTitle());
    }

    [Fact]
    public void GetWindowTitle_ForTrainerAndClient_UsesTheBaseVersion()
    {
        User trainer = new Trainer(1, "Tom", "Jones", "tom@club.local");
        User client = new Client(2, "Cara", "Lee", "cara@club.local");

        Assert.Equal("Trainer - Tom Jones", trainer.GetWindowTitle());
        Assert.Equal("Client - Cara Lee", client.GetWindowTitle());
    }

    // ---------- encapsulation ----------

    [Fact]
    public void Id_CanOnlyBeSetInsideTheClass()
    {
        var setter = typeof(User).GetProperty("Id")!.SetMethod!;

        Assert.True(setter.IsPrivate);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void FirstName_Empty_Throws(string? value)
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(1, value!, "Smith", "anna@club.local", "Client"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void LastName_Empty_Throws(string? value)
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(1, "Anna", value!, "anna@club.local", "Client"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("no-at-sign")]
    public void Email_Invalid_Throws(string value)
    {
        Assert.Throws<ArgumentException>(() =>
            User.Create(1, "Anna", "Smith", value, "Client"));
    }

    [Fact]
    public void Properties_TrimWhitespace()
    {
        User user = User.Create(1, "  Anna ", " Smith  ", "  anna@club.local ", "Client");

        Assert.Equal("Anna", user.FirstName);
        Assert.Equal("Smith", user.LastName);
        Assert.Equal("anna@club.local", user.Email);
    }

    [Fact]
    public void Setter_RejectsInvalidValueAfterCreation()
    {
        User user = User.Create(1, "Anna", "Smith", "anna@club.local", "Client");

        Assert.Throws<ArgumentException>(() => user.Email = "broken");
        Assert.Equal("anna@club.local", user.Email);   // the old value is kept
    }

    [Fact]
    public void FullName_JoinsFirstAndLastName()
    {
        User user = User.Create(1, "Anna", "Smith", "anna@club.local", "Client");

        Assert.Equal("Anna Smith", user.FullName);
        Assert.Equal("Anna Smith", user.ToString());
    }
}
