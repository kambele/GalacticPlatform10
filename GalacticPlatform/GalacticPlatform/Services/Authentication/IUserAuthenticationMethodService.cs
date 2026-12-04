using Microsoft.AspNetCore.Identity;

namespace ThePlatformCore.Services.Authentication;

public interface IUserAuthenticationMethodService
{
    Task<string> GetAsync(IdentityUser user);
    Task<IdentityResult> SetAsync(IdentityUser user, string method);
    Task<IdentityResult> ValidateAsync(IdentityUser user, string method);
}
