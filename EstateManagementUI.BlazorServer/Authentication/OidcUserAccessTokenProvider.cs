using EstateManagementUI.BusinessLogic.Client;
using Microsoft.AspNetCore.Components.Authorization;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BlazorServer.Authentication;

public sealed class OidcUserAccessTokenProvider : IUserAccessTokenProvider
{
    public static string AccessTokenClaimType => "estate_management_access_token";

    private readonly AuthenticationStateProvider AuthenticationStateProvider;

    public OidcUserAccessTokenProvider(AuthenticationStateProvider authenticationStateProvider)
    {
        this.AuthenticationStateProvider = authenticationStateProvider;
    }

    public async Task<Result<string>> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var authenticationState = await this.AuthenticationStateProvider.GetAuthenticationStateAsync();
        if (authenticationState.User.Identity?.IsAuthenticated != true)
            return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The current user is not authenticated.");

        var accessToken = authenticationState.User.FindFirst(AccessTokenClaimType)?.Value;
        if (String.IsNullOrWhiteSpace(accessToken))
            return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The current user authentication state does not contain an access token.");

        return TransactionProcessing.UnionResults.Results.Ok<string>(accessToken);
    }
}
