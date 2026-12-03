using HackathonApi.Auth;
using HackathonApi.Data;
using HackathonApi.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HackathonApi.Controllers;

[ApiController]
[Authorize]
[Route("api/accounts")]
public class AccountsController(AppDbContext db) : ControllerBase
{
    private const string DefaultCurrency = "INR";

    /// <summary>Balance summary for the logged-in user. The user is taken from the token only.</summary>
    [HttpGet("summary")]
    [ProducesResponseType<AccountSummaryResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        if (User.GetUserId() is not { } userId)
            return Unauthorized();

        var customerName = await db.Users
            .Where(u => u.Id == userId)
            .Select(u => u.Name)
            .SingleOrDefaultAsync(ct);
        if (customerName is null)
            return Unauthorized(); // token for a user that no longer exists

        var accounts = await db.Accounts
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Id)
            .Select(a => new { a.Id, a.AccountNumber, a.AccountType, a.Balance, a.Currency })
            .ToListAsync(ct);

        var recent = await db.Transactions
            .AsNoTracking()
            .Where(t => t.Account.UserId == userId)
            .OrderByDescending(t => t.Date).ThenByDescending(t => t.Id)
            .Take(5)
            .Select(t => new { t.Id, t.Account.AccountNumber, t.Date, t.Description, t.Amount, t.Type, t.BalanceAfter })
            .ToListAsync(ct);

        var response = new AccountSummaryResponse(
            CustomerName: customerName,
            TotalBalance: accounts.Sum(a => a.Balance),
            Currency: accounts.FirstOrDefault()?.Currency ?? DefaultCurrency,
            Accounts: accounts
                .Select(a => new AccountDto(a.Id, Mask(a.AccountNumber), a.AccountType.ToString(), a.Balance, a.Currency))
                .ToList(),
            RecentTransactions: recent
                .Select(t => new TransactionDto(t.Id, Mask(t.AccountNumber), t.Date, t.Description, t.Amount, t.Type.ToString(), t.BalanceAfter))
                .ToList());

        return Ok(response);
    }

    private static string Mask(string accountNumber) =>
        accountNumber.Length <= 4 ? accountNumber : "XXXX" + accountNumber[^4..];
}
