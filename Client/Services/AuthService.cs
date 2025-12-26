using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Client.Services;

public class AuthService
{
    private readonly IHttpClientFactory _factory;
    private readonly IHttpContextAccessor _context;

    public AuthService(IHttpClientFactory factory, IHttpContextAccessor context)
    {
        _factory = factory;
        _context = context;
    }

    public async Task<string?> Login(string username, string password)
    {
        var client = _factory.CreateClient("Api");

        var content = new StringContent(
            JsonSerializer.Serialize(new { username, password }),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("auth/login", content);
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);

        var token = doc.RootElement.GetProperty("token").GetString();

        _context.HttpContext!.Session.SetString("token", token!);
        return token;
    }

    public async Task Register(string username, string password)
    {
        var client = _factory.CreateClient("Api");

        var content = new StringContent(
            JsonSerializer.Serialize(new { username, password }),
            Encoding.UTF8,
            "application/json");

        await client.PostAsync("auth/register", content);
    }

    public string? GetToken()
        => _context.HttpContext?.Session.GetString("token");
}
