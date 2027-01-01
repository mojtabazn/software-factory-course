namespace FactoryDashboard.Tests;

public class LoginOptionsTests
{
    [Theory]
    [InlineData("Ali", "123", true)]
    [InlineData(" ali ", "123", true)]
    [InlineData("Ali", "124", false)]
    [InlineData("Bob", "123", false)]
    [InlineData(null, null, false)]
    public void Only_the_one_user_with_the_right_password_comes_in(string? user, string? password, bool accepted) =>
        Assert.Equal(accepted, new LoginOptions { User = "Ali", Password = "123" }.Accepts(user, password));

    [Fact]
    public void Without_a_password_nobody_comes_in() => Assert.False(new LoginOptions().Accepts("", ""));
}
