namespace CrmApp.Tests;

public class IsValidEmailTests
{
    [Theory]
    [InlineData("anna@example.test", true)]
    [InlineData("anna@", false)]
    [InlineData("@example.test", false)]
    [InlineData("@", false)]
    [InlineData("@@", false)]
    [InlineData("anna@@example.test", false)]
    [InlineData(" @ ", false)]
    [InlineData("anna @example.test", false)]
    [InlineData("anna@localhost", false)]
    [InlineData("anna@.test", false)]
    [InlineData("anna@example.", false)]
    public void Email_needs_local_part_and_domain_with_dot(string email, bool expected)
    {
        var result = Helpers.IsValidEmail(email);

        Assert.Equal(expected, result);
    }
}
