using HackathonApi.Data;
using Microsoft.EntityFrameworkCore;

namespace HackathonApi.Services;

/// <summary>
/// Startup seed: gives demo accounts to every existing user who has none.
/// Safe to run on every start — users who already have accounts are skipped, so each user is seeded at most once.
/// </summary>
public static class DemoDataSeeder
{
    public static async Task SeedMissingAccountsAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DemoDataSeeder));

        var users = await db.Users.Where(u => !u.Accounts.Any()).ToListAsync(ct);
        if (users.Count == 0) return;

        foreach (var user in users)
            user.Accounts.AddRange(DemoData.CreateAccounts());

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded demo accounts for {Count} user(s) without accounts.", users.Count);
    }
}
