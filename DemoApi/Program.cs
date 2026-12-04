var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/hello", () => Greeter.Say("World"));
app.MapGet("/health", () => "OK");

app.Run();

public static class Greeter
{
    public static string Say(string name) => $"Hello, {name}!";
}