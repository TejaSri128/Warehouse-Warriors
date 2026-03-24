using System.Globalization;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations;

public class AdminCredentialService : IAdminCredentialService
{
    private const string AdminFileName = "default-admin.txt";

    private readonly IWebHostEnvironment _environment;

    public AdminCredentialService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public (string Email, string Password, string FirstName, string LastName) GetOrCreateDefaultAdminCredentials()
    {
        var path = GetAdminFilePath();

        if (!File.Exists(path))
        {
            File.WriteAllText(path, GetDefaultTemplate());
        }

        var content = File.ReadAllLines(path);
        var values = ParseKeyValuePairs(content);

        var email = GetValue(values, "Email", "admin@retail.local");
        var password = GetValue(values, "Password", "Admin@12345");
        var firstName = GetValue(values, "FirstName", "System");
        var lastName = GetValue(values, "LastName", "Admin");

        return (email, password, firstName, lastName);
    }

    public bool ValidateAdminLogin(string email, string password)
    {
        var admin = GetOrCreateDefaultAdminCredentials();

        return email.Trim().Equals(admin.Email.Trim(), StringComparison.OrdinalIgnoreCase)
               && password == admin.Password;
    }

    private string GetAdminFilePath()
    {
        return Path.Combine(_environment.ContentRootPath, AdminFileName);
    }

    private static Dictionary<string, string> ParseKeyValuePairs(IEnumerable<string> lines)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
            {
                continue;
            }

            var index = line.IndexOf(':');
            if (index <= 0 || index >= line.Length - 1)
            {
                continue;
            }

            var key = line[..index].Trim();
            var value = line[(index + 1)..].Trim();

            if (!string.IsNullOrWhiteSpace(key))
            {
                result[key] = value;
            }
        }

        return result;
    }

    private static string GetValue(Dictionary<string, string> values, string key, string fallback)
    {
        return values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : fallback;
    }

    private static string GetDefaultTemplate()
    {
        return string.Join(Environment.NewLine, new[]
        {
            "# Default admin login used by the system.",
            "# Admin cannot register through public registration endpoint.",
            "Email: admin@retail.local",
            "Password: Admin@12345",
            "FirstName: System",
            "LastName: Admin",
            "Role: Admin"
        });
    }
}
