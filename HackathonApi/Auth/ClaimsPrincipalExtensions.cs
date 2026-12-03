using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace HackathonApi.Auth;

public static class ClaimsPrincipalExtensions
{
    /// <summary>The user id from the JWT "sub" claim, or null if missing or malformed.</summary>
    public static int? GetUserId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : null;
}
