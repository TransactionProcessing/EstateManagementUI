using EstateManagementUI.BlazorServer.Common;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BusinessLogic.Requests;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using TransactionProcessing.Shared.Exceptions;
using TransactionProcessing.UnionResults;
using System.Security.Claims;

namespace EstateManagementUI.BlazorServer.Components.Pages;

public partial class Home
{
    // Response code for low credit failures
    private const string LOW_CREDIT_RESPONSE_CODE = "1009";

    private bool isLoading = true;
    private bool isAdministrator;
    
    private TransactionModels.MerchantKpiModel? merchantKpi;
    private TransactionModels.TodaysSalesModel? todaysSales;
    private TransactionModels.TodaysSalesModel? todaysFailedSales;
    private List<ComparisonDateModel>? comparisonDates;
    private List<MerchantModels.RecentMerchantsModel>? recentMerchants;
    private string _selectedComparisonDate = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
    private int changeEventCounter = 0;
    
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender) {
            return;
        }

        // This runs once after the interactive circuit is established.
        await this.TraceDashboardAsync("OnAfterRenderAsync FIRST RENDER - starting interactive initialization");
        await this.TraceDashboardAsync($"Current URI: {NavigationManager.Uri}");

        try
        {
            var permissionResult = await OnAfterRender(PermissionSection.Dashboard, PermissionFunction.View);
            await this.TraceDashboardAsync($"Dashboard permission check result: {(!permissionResult.IsSuccess() ? "FAILED" : "SUCCESS")}");

            ClaimsPrincipal user = this.AuthState.User;
            await this.TraceDashboardAsync($"Authentication state: authenticated={user.Identity?.IsAuthenticated}, name={user.Identity?.Name ?? "<null>"}, authType={user.Identity?.AuthenticationType ?? "<null>"}");
            await this.TraceDashboardAsync($"Claims: {string.Join(", ", user.Claims.Select(c => $"{c.Type}={c.Value}"))}");

            // Redirect unauthenticated users to entry screen
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                await this.TraceDashboardAsync("User is not authenticated - redirecting to entry page");
                NavigationManager.NavigateToEntryPage();
                return;
            }

            // Determine role and admin flag now that we're interactive
            var role = await PermissionService.GetUserRoleAsync();
            this.isAdministrator = role == "Administrator";
            await this.TraceDashboardAsync($"User role resolved to '{role}', isAdministrator={this.isAdministrator}");

            // Only load dashboard data for non-admins
            if (this.isAdministrator == false)
            {
                CorrelationId correlationId = new CorrelationId(Guid.NewGuid());
                var estateId = await this.GetEstateId();
                await this.TraceDashboardAsync($"Resolved estateId for dashboard data load: {estateId}");
                await this.TraceDashboardAsync("Non-admin user - loading dashboard data");
                var result = await this.LoadDashboardData(correlationId, estateId);
                if (!result.IsSuccess())
                {
                    await this.TraceDashboardAsync($"Dashboard data load failed: {result.GetErrorMessage() ?? "<no error message>"}");
                    this.NavigationManager.NavigateToErrorPage();
                    return;
                }
            }
            else
            {
                await this.TraceDashboardAsync("Administrator detected - skipping dashboard data load and rendering welcome panel");
                this.isLoading = false;
                this.StateHasChanged();
            }
        }
        catch (Exception ex)
        {
            await this.TraceDashboardAsync($"Initialization exception: {ex}");
            this.errorMessage = $"Initialization error: {ex.Message}";
            this.isLoading = false;
            this.StateHasChanged();
            this.NavigationManager.NavigateToErrorPage();
            return;
        }

        await base.OnAfterRenderAsync(firstRender);
    }
        
    private async Task<Result> LoadDashboardData(CorrelationId correlationId, Guid estateId)
    {
        await this.TraceDashboardAsync($"LoadDashboardData START - selectedDate: {this._selectedComparisonDate}");
        try {
            this.isLoading = true;
            this.errorMessage = null;
            this.StateHasChanged();
                
            // Load comparison dates first (only if not already loaded)
            Result<DateTime> comparisonDateResult = await this.LoadComparisonDates(correlationId, estateId);
            if (!comparisonDateResult.IsSuccess()) {
                return ResultHelpers.CreateFailure(comparisonDateResult);
            }

            // Load all dashboard data in parallel
            var kpiTask = this.MerchantUiService.GetMerchantKpis(correlationId, estateId);
            var salesTask = this.TransactionUiService.GetTodaysSales(correlationId, estateId, comparisonDateResult.GetData());
            var failedSalesTask = this.TransactionUiService.GetTodaysFailedSales(correlationId, estateId, LOW_CREDIT_RESPONSE_CODE, comparisonDateResult.GetData());
            var merchantsTask = this.MerchantUiService.GetRecentMerchants(correlationId, estateId);

            await Task.WhenAll(kpiTask, salesTask, failedSalesTask, merchantsTask);

            // Process results
            if (!kpiTask.Result.IsSuccess())
                return ResultHelpers.CreateFailure(kpiTask.Result);
            this.merchantKpi = kpiTask.Result.GetData();

            if (!salesTask.Result.IsSuccess())
                return ResultHelpers.CreateFailure(salesTask.Result);
            this.todaysSales = salesTask.Result.GetData();

            if (!failedSalesTask.Result.IsSuccess())
                return ResultHelpers.CreateFailure(failedSalesTask.Result);
            this.todaysFailedSales = failedSalesTask.Result.GetData();

            if (!merchantsTask.Result.IsSuccess())
                return ResultHelpers.CreateFailure(merchantsTask.Result);

            // Note: API returns merchants in creation order (newest first)
            // If ordering is incorrect, would need CreatedDate field in the model
            this.recentMerchants = merchantsTask.Result.GetData();

            return TransactionProcessing.UnionResults.Results.Ok();
        }
        catch (Exception ex) {
            this.errorMessage = $"Failed to load dashboard data: {ex.Message}";
            return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, ex.GetCombinedExceptionMessages());
        }
        finally {
            this.isLoading = false;
            this.StateHasChanged();
            await this.LogToConsole("LoadDashboardData END");
        }
    }

    private async Task<Result<DateTime>> LoadComparisonDates(CorrelationId correlationId, Guid estateId) {

        if (this.comparisonDates == null || !this.comparisonDates.Any()) {
            await this.TraceDashboardAsync($"Loading comparison dates for estateId={estateId}");
            var comparisonDatesResult = await this.CalendarUiService.GetComparisonDates(correlationId, estateId);
            if (!comparisonDatesResult.IsSuccess()) {
                await this.TraceDashboardAsync($"Comparison dates load failed: {comparisonDatesResult.GetErrorMessage() ?? "<no error message>"}");
                return ResultHelpers.CreateFailure(comparisonDatesResult);
            }
            
            this.comparisonDates = comparisonDatesResult.GetData();
            if (this.comparisonDates != null && this.comparisonDates.Any()) {
                // Set default comparison date to the first one only on initial load
                this._selectedComparisonDate = this.comparisonDates.First().Date.ToString("yyyy-MM-dd");
            }
        }

        if (!DateTime.TryParse(this._selectedComparisonDate, out DateTime comparisonDate)) {
            // Fallback to a week ago if parse fails
            comparisonDate = DateTime.Now.AddDays(-7);
        }
        
        return TransactionProcessing.UnionResults.Results.Ok(comparisonDate);
    }

    private async Task OnComparisonDateChanged()
    {
        this.changeEventCounter++;
        await this.TraceDashboardAsync($"OnComparisonDateChanged fired. Count={this.changeEventCounter}, New value={this._selectedComparisonDate}");

        // This is called after _selectedComparisonDate is updated by @bind-Value
        if (this.isAdministrator == false) {

            CorrelationId correlationId = CorrelationIdHelper.New();
            Guid  estateId= await this.GetEstateId();
            
            await this.TraceDashboardAsync($"Loading dashboard data for date: {this._selectedComparisonDate}");
            var loadResult = await this.LoadDashboardData(correlationId,estateId);
            if (!loadResult.IsSuccess()) {
                await this.TraceDashboardAsync($"Dashboard refresh failed: {loadResult.GetErrorMessage() ?? "<no error message>"}");
                this.NavigationManager.NavigateToErrorPage();
                return;
            }
            this.StateHasChanged();
            await this.TraceDashboardAsync("Dashboard data reload complete");
        }
        else {
            await this.TraceDashboardAsync("Administrator user - skipping dashboard data reload");
        }
    }

    private async Task TraceDashboardAsync(string message)
    {
        var trace = $"[Home.razor {DateTime.Now:HH:mm:ss.fff}] {message}";
        Console.WriteLine(trace);
        await this.LogToConsole(message);
    }

    private async Task LogToConsole(string message)
    {
        try
        {
            await JSRuntimeExtensions.InvokeVoidAsync((IJSRuntime)this.JSRuntime, "console.log", $"[Home.razor {DateTime.Now:HH:mm:ss.fff}] {message}");
        }
        catch
        {
            // Ignore JS interop errors during prerendering
        }
    }
}


