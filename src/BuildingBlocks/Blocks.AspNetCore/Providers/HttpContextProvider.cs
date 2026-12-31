
using Blocks.AspNetCore.Extensions;
using Blocks.Core.Extensions;
using Blocks.Core.Security;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Blocks.AspNetCore.Providers;

public class HttpContextProvider(IHttpContextAccessor _httpContextAccessor) : IClaimsProvider
{
    public string GetClaimValue(string claimName)
    {
        return TryGetClaimValue(claimName) ?? throw new InvalidOperationException($"Missing Claim : {claimName}");
    }
    public string? TryGetClaimValue(string claimName)
    {
        return _httpContextAccessor.GetClaimValue(claimName);
    }

    public string GetUserEmail()
    {
        return GetClaimValue(ClaimTypes.Email);
    }

    public int GetUserId()
    {
        return TryGetUserId() ?? throw new UnauthorizedAccessException($"Missing claim: {ClaimTypes.NameIdentifier}");
    }

    public int? TryGetUserId()
    {
       return TryGetClaimValue(ClaimTypes.NameIdentifier)?.ToInt();
    }

    public string GetUserName()
    {
        return GetClaimValue(ClaimTypes.NameIdentifier);

    }

    public string GetUserRole()
    {
        return GetClaimValue(ClaimTypes.Role);
    }

   
}
