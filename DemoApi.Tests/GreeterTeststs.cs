using Xunit;

public class GreeterTests
{
    [Fact]
    public void Say_ReturnsGreeting()
    {
        Assert.Equal("Hello, World!", Greeter.Say("World"));
    }

    [Fact]
    public void Say_UsesGivenName()
    {
        Assert.Equal("Hello, Prince!", Greeter.Say("Prince"));
    }
}