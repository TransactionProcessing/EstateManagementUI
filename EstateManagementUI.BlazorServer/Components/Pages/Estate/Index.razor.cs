using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BlazorServer.Components.Pages.Estate;

public partial class Index {
    private bool isLoading = true;
    private EstateModel? estate;
    private bool showAddOperator = false;
    private string? selectedOperatorId;

    public Index() {
        this.SetActiveTab("overview");
    }

    protected override async Task OnAfterRenderAsync(bool firstRender) {
        if (!firstRender)
        {
            return;
        }
        Result result = await OnAfterRender(PermissionSection.Operator, PermissionFunction.Edit, this.LoadEstateData);
        if (!result.IsSuccess())
        {
            return;
        }

        isLoading = false;
        this.StateHasChanged();
    }

    private async Task<Result> LoadEstateData() {
        CorrelationId correlationId = new(Guid.NewGuid());
        Guid estateId = await this.GetEstateId();
        Result<EstateModel> result = await this.EstateUiService.LoadEstate(correlationId, estateId);
        if (!result.IsSuccess()) {
            return ResultHelpers.CreateFailure(result);
        }

        estate = result.GetData();
        return TransactionProcessing.UnionResults.Results.Ok();
    }
        
    private async Task AddOperatorToEstate() {
        if (string.IsNullOrEmpty(selectedOperatorId)) return;

        ClearMessages();

        try {
            CorrelationId correlationId = new CorrelationId(Guid.NewGuid());
            Guid estateId = await this.GetEstateId();
            
            var result = await this.EstateUiService.AddOperatorToEstate(correlationId, estateId, this.selectedOperatorId);

            if (result.IsSuccess()) {
                successMessage = "Operator added successfully";
                selectedOperatorId = null;
                showAddOperator = false;

                await this.LoadEstateData();
            }
            else {
                errorMessage = "Failed to add operator";
            }
        }
        finally {
            // Small delay so user sees confirmation (adjust duration as needed)
            await this.WaitOnUIRefresh();
            this.StateHasChanged();
        }
    }

    private async Task RemoveOperatorFromEstate(Guid operatorId) {
        ClearMessages();

        try {
            CorrelationId correlationId = new CorrelationId(Guid.NewGuid());
            Guid estateId = await this.GetEstateId();
            var result = await this.EstateUiService.RemoveOperatorFromEstate(correlationId, estateId, operatorId);

            if (result.IsSuccess()) {
                successMessage = "Operator removed successfully";
                await this.LoadEstateData();
            }
            else {
                errorMessage = "Failed to remove operator";
            }
        }
        finally {
            // Small delay so user sees confirmation (adjust duration as needed)
            await this.WaitOnUIRefresh();
            this.StateHasChanged();
        }
    }

}