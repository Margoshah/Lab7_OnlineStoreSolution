using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace Lab6_OnlineStore.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(
        Path.GetTempPath(),
        $"onlinestore_integration_{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_dbPath}");
        builder.UseSetting("Jwt:Issuer", "OnlineStoreApi");
        builder.UseSetting("Jwt:Audience", "OnlineStoreClients");
        builder.UseSetting("Jwt:ExpirationMinutes", "60");
        builder.UseSetting("Jwt:SecretKey", "IntegrationTestSecretKey_Minimum32Chars_2026!");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(_dbPath))
            {
                try { File.Delete(_dbPath); } catch { /* ignore file lock on cleanup */ }
            }
        }
    }
}
