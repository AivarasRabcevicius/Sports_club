using Sports_club;   // change this to your project's namespace if it is different

namespace Sports_club.Tests;

// Encapsulation in MembershipType (the validating properties from the optional OOP step).
// If you did not add the checks to MembershipType, delete this file.
public class MembershipTypeTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void DurationDays_ZeroOrNegative_Throws(int days)
    {
        var type = new MembershipType();

        Assert.Throws<ArgumentException>(() => type.DurationDays = days);
    }

    [Fact]
    public void Price_Negative_Throws()
    {
        var type = new MembershipType();

        Assert.Throws<ArgumentException>(() => type.Price = -1);
    }

    [Fact]
    public void ValidValues_AreAccepted()
    {
        var type = new MembershipType { Name = "Monthly", DurationDays = 30, Price = 40.5 };

        Assert.Equal(30, type.DurationDays);
        Assert.Equal(40.5, type.Price);
    }

    [Fact]
    public void Price_Zero_IsAllowed()
    {
        var type = new MembershipType();
        type.Price = 0;

        Assert.Equal(0, type.Price);
    }
}
