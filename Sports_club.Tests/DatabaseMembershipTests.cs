using Sports_club;   // change this to your project's namespace if it is different

namespace Sports_club.Tests;

// Buying memberships and recording payments
public class DatabaseMembershipTests : DatabaseTestBase
{
    [Fact]
    public void BuyMembership_CreatesAnActiveMembershipStartingToday()
    {
        User client = CreateClient();

        Database.BuyMembership(client.Id, TypeByName("Monthly"), "Card");

        MembershipInfo membership = Database.GetClientMemberships(client.Id).Single();
        Assert.Equal("Monthly", membership.TypeName);
        Assert.Equal("Active", membership.Status);
        Assert.Equal(Date(DateTime.Today), membership.StartDate);
        Assert.Equal(Date(DateTime.Today.AddDays(29)), membership.EndDate);   // 30 days, both ends counted
    }

    [Fact]
    public void BuyMembership_DayPass_LastsExactlyOneDay()
    {
        User client = CreateClient();

        Database.BuyMembership(client.Id, TypeByName("Day Pass"), "Cash");

        MembershipInfo membership = Database.GetClientMemberships(client.Id).Single();
        Assert.Equal(membership.StartDate, membership.EndDate);
    }

    [Fact]
    public void BuyMembership_RecordsOnePaymentWithTheTypePrice()
    {
        User client = CreateClient();
        MembershipType monthly = TypeByName("Monthly");

        Database.BuyMembership(client.Id, monthly, "Card");

        Assert.Equal(1L, Scalar("SELECT COUNT(*) FROM Payments WHERE ClientId = " + client.Id));
        double amount = Convert.ToDouble(Scalar("SELECT Amount FROM Payments WHERE ClientId = " + client.Id));
        Assert.Equal(monthly.Price, amount);
        Assert.Equal("Card", Scalar("SELECT Method FROM Payments WHERE ClientId = " + client.Id));
    }

    [Fact]
    public void BuyMembership_WhileOneIsActive_StartsTheDayAfterItEnds()
    {
        User client = CreateClient();
        Database.BuyMembership(client.Id, TypeByName("Monthly"), "Card");
        Database.BuyMembership(client.Id, TypeByName("Monthly"), "Card");

        List<MembershipInfo> memberships = Database.GetClientMemberships(client.Id);

        Assert.Equal(2, memberships.Count);
        MembershipInfo second = memberships.First(m => m.Status == "Upcoming");
        Assert.Equal(Date(DateTime.Today.AddDays(30)), second.StartDate);
        Assert.Equal(Date(DateTime.Today.AddDays(59)), second.EndDate);
    }

    [Fact]
    public void GetClientMemberships_OnlyReturnsThatClientsMemberships()
    {
        User anna = CreateClient("anna@club.local");
        User ben = CreateClient("ben@club.local");

        GiveMonthlyMembership(anna);

        Assert.Single(Database.GetClientMemberships(anna.Id));
        Assert.Empty(Database.GetClientMemberships(ben.Id));
    }
}
