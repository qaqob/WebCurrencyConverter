using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/convert", async (string from, string to, double amount) =>
{
    string config = File.ReadAllText("appsettings.json");
    var configDoc = JsonDocument.Parse(config);
    string apiKey = configDoc.RootElement.GetProperty("ApiKey").GetString()!.Trim();

    try
    {
        HttpClient client = new HttpClient();
        string response = await client.GetStringAsync($"https://v6.exchangerate-api.com/v6/{apiKey}/latest/{from.ToUpper()}");
        var doc = JsonDocument.Parse(response);
        var rate = doc.RootElement
            .GetProperty("conversion_rates")
            .GetProperty(to.ToUpper())
            .GetDouble();

        return $"{amount:N2} {from.ToUpper()} = {(amount * rate):N2} {to.ToUpper()}";
    }
    catch (Exception ex)
    {
        return $"Error: {ex.Message}";
    }
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.Run();
