using EstateManagementUI.BlazorServer.Common;
using EstateManagementUI.BlazorServer.Permissions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EstateManagementUI.BlazorServer.Components.Common;
using TransactionProcessing.UnionResults;

public abstract class AuthorizedComponentBase : CustomComponentBase
{
    [CascadingParameter]
    private Task<AuthenticationState> AuthenticationStateTask { get; set; } = default!;

    protected ClaimsPrincipal User { get; private set; } = default!;
    protected AuthenticationState AuthState { get; private set; } = default!;
    
    [Inject] protected IPermissionService PermissionService { get; set; } = default!;
    [Inject] protected NavigationManager NavigationManager { get; set; } = default!;

    protected async Task<Result> RequirePermission(PermissionSection permissionSection, PermissionFunction permissionFunction)
    {
        // Do a permission check here
        Boolean hasPermission = await this.PermissionService.HasPermissionAsync(permissionSection, permissionFunction);
        Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] RequirePermission section={permissionSection}, function={permissionFunction}, result={hasPermission}");
        if (hasPermission == false)
        {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] Permission denied - navigating to access denied page");
            this.NavigationManager.NavigateToAccessDeniedPage();
            return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Unauthorized, "You are not authorized to perform this action.");
        }

        return TransactionProcessing.UnionResults.Results.Ok();
    }

    protected async Task<Guid> GetEstateId() {
        Result<Guid> estateIdResult = this.AuthState.GetEstateIdFromClaims();
        if (!estateIdResult.IsSuccess()) {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] Failed to resolve estateId from claims");
            this.NavigationManager.NavigateToErrorPage();
        }
        else
        {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] Resolved estateId={estateIdResult.GetData()}");
        }
        return estateIdResult.GetData();
    }

    protected async Task<Guid> GetUserId()
    {
        string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(ClaimTypes.Email)
            ?? User.Identity?.Name;

        if (string.IsNullOrWhiteSpace(userIdValue))
        {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] Failed to resolve userId from claims");
            this.NavigationManager.NavigateToErrorPage();
            return Guid.Empty;
        }

        if (Guid.TryParse(userIdValue, out Guid userId))
        {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] Resolved userId={userId}");
            return userId;
        }

        Guid deterministicUserId = CreateDeterministicGuid(userIdValue);
        Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] Derived deterministic userId={deterministicUserId} from '{userIdValue}'");
        return deterministicUserId;
    }

    protected async Task<Result> OnAfterRender(PermissionSection section,
                                               PermissionFunction function) =>
        await OnAfterRender(section, function, null);

    protected async Task<Result> OnAfterRender(PermissionSection section,
                                               PermissionFunction function,
                                               Func<Task<Result>>? loadFunc)
    {
        this.AuthState = await AuthenticationStateTask;
        User = this.AuthState.User;
        Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] OnAfterRender authState authenticated={User.Identity?.IsAuthenticated}, name={User.Identity?.Name ?? "<null>"}, authType={User.Identity?.AuthenticationType ?? "<null>"}, claims={string.Join(", ", User.Claims.Select(c => $"{c.Type}={c.Value}"))}");

        Result authResult = await RequirePermission(section, function);
        if (!authResult.IsSuccess())
        {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] OnAfterRender stopped because permission check failed");
            return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "Permission check failed.");
        }

        if (loadFunc == null)
        {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] OnAfterRender completed without loadFunc");
            return TransactionProcessing.UnionResults.Results.Ok();
        }

        Result result = await loadFunc();
        if (!result.IsSuccess())
        {
            Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] OnAfterRender loadFunc failed");
            this.NavigationManager.NavigateToErrorPage();
            return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The page failed to load.");
        }
        Console.WriteLine($"[AuthorizedComponentBase {DateTime.Now:HH:mm:ss.fff}] OnAfterRender loadFunc succeeded");
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    private static Guid CreateDeterministicGuid(string value)
    {
        byte[] namespaceBytes = Guid.Parse("d9d9e8ce-91bb-4d09-a1ec-3f1fbda72dc4").ToByteArray();
        byte[] nameBytes = Encoding.UTF8.GetBytes(value);
        byte[] data = new byte[namespaceBytes.Length + nameBytes.Length];

        Buffer.BlockCopy(namespaceBytes, 0, data, 0, namespaceBytes.Length);
        Buffer.BlockCopy(nameBytes, 0, data, namespaceBytes.Length, nameBytes.Length);

        byte[] hash = SHA1.HashData(data);
        hash[6] = (byte)((hash[6] & 0x0F) | 0x50);
        hash[8] = (byte)((hash[8] & 0x3F) | 0x80);

        return new Guid(hash.AsSpan(0, 16));
    }
}
