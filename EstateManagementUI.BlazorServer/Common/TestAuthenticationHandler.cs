using System.Globalization;
using EstateManagementUI.BlazorServer.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace EstateManagementUI.BlazorServer.Common;

/// <summary>
/// Test authentication handler that bypasses OIDC for integration testing
/// Allows setting test user context directly without requiring authentication services
/// </summary>
public class TestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private const string TestUserRoleKey = "TestUserRole";
    private const string DefaultTestUserRole = "Estate";
    public static readonly string SchemeName = "TestAuthentication";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IHttpContextAccessor httpContextAccessor)
        : base(options, logger, encoder)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Check for role switch in query parameter
        string? roleName = null;
        if (_httpContextAccessor.HttpContext?.Request.Cookies.TryGetValue(TestUserRoleKey, out var cookieRole) == true)
        {
            roleName = cookieRole;
        }

        if (_httpContextAccessor.HttpContext?.Request.Query.TryGetValue("switchRole", out var roleQuery) == true)
        {
            roleName = roleQuery.ToString();
            // Store in session for persistence
            _httpContextAccessor.HttpContext.Session.SetString(TestUserRoleKey, roleName);
            _httpContextAccessor.HttpContext.Response.Cookies.Append(
                TestUserRoleKey,
                roleName,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    Path = "/",
                    SameSite = SameSiteMode.Lax,
                    IsEssential = true
                });
        }
        
        // Try to get from session first
        if (string.IsNullOrEmpty(roleName))
        {
            roleName = _httpContextAccessor.HttpContext?.Session.GetString("TestUserRole");
        }
        
        // Use the standard integration-test role when no role has been selected.
        if (string.IsNullOrEmpty(roleName))
        {
            roleName = DefaultTestUserRole;
        }
        
        // Get user name based on role
        var userName = GetUserNameForRole(roleName);
        
        // Create test user claims
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, $"test-user-{roleName.ToLower(CultureInfo.CurrentCulture)}"),
            new Claim(ClaimTypes.Name, userName),
            new Claim(ClaimTypes.Email, $"{roleName.ToLower(CultureInfo.CurrentCulture)}@test.com"),
            new Claim("estateId", "11111111-1111-1111-1111-111111111111"),
            new Claim(OidcUserAccessTokenProvider.AccessTokenClaimType, "test-user-access-token"),
            new Claim(ClaimTypes.Role, roleName),
            new Claim("role", roleName)
        };

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
    
    private string GetUserNameForRole(string roleName)
    {
        return roleName switch
        {
            "Administrator" => "Admin User",
            "Estate" => "Estate Manager",
            "Viewer" => "View Only User",
            _ => "Test User"
        };
    }
}
