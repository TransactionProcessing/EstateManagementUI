using EstateManagementUI.BlazorServer.Factories;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BlazorServer.Components.Pages.Reporting
{
    public partial class ProductPerformance
    {
        private bool isLoading = true;
        private bool showChart = false;

        // Filter states
        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-7));
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Now);

        // Data
        private TransactionModels.ProductPerformanceResponse? performanceData;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender)
            {
                return;
            }

            Result result = await OnAfterRender(PermissionSection.Reporting, PermissionFunction.ProductPerformanceReport, this.LoadData);
            if (!result.IsSuccess())
            {
                return;
            }
        }

        private async Task<Result> LoadData()
        {
            try
            {
                isLoading = true;
                errorMessage = null;
                StateHasChanged();

                var correlationId = new CorrelationId(Guid.NewGuid());
                var estateId = await this.GetEstateId();

                var startDate = _startDate.ToDateTime(TimeOnly.MinValue);
                var endDate = _endDate.ToDateTime(TimeOnly.MaxValue);

                var result = await this.TransactionUiService.GetProductPerformance(correlationId, estateId, startDate, endDate);

                if (result.IsSuccess() && result.GetData() != null)
                {
                    performanceData = result.GetData();
                }
                else
                {
                    errorMessage = result.GetErrorMessage() ?? "Failed to load product performance data";
                }
                
                return TransactionProcessing.UnionResults.Results.Ok();
            }
            catch (Exception ex)
            {
                errorMessage = $"Failed to load product performance data: {ex.Message}";
                return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, errorMessage);
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }
    }
}
