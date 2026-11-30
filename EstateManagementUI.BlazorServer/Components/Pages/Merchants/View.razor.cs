using EstateManagementUI.BlazorServer.Common;
using EstateManagementUI.BlazorServer.Factories;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BusinessLogic.Requests;
using Microsoft.AspNetCore.Components;
using TransactionProcessing.UnionResults;
using TransactionDetailModel = EstateManagementUI.BlazorServer.Models.TransactionModels.TransactionDetailModel;

namespace EstateManagementUI.BlazorServer.Components.Pages.Merchants
{
    public partial class View
    {
        [Parameter]
        public Guid MerchantId { get; set; }

        private MerchantModels.MerchantModel? merchant;
        private bool isLoading = true;
        private string activeTab = "details";

        // Mock assigned data
        private List<MerchantModels.MerchantOperatorModel> assignedOperators = new();
        private List<MerchantModels.MerchantContractModel> assignedContracts = new();
        private List<MerchantModels.MerchantDeviceModel> assignedDevices = new();
        private MerchantModels.MerchantOpeningHoursModel merchantOpeningHoursModel = new();

        // Settlement transaction history data
        private List<TransactionDetailModel> settlementTransactions = [];
        private bool loadingSettlementTransactions = false;

        // Pagination for settlement transactions
        private int settlementCurrentPage = 1;
        private int settlementPageSize = 25;
        private int settlementTotalPages = 0;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender)
            {
                return;
            }
            Result result = await OnAfterRender(PermissionSection.Merchant, PermissionFunction.View, this.LoadMerchant);
            if (!result.IsSuccess())
            {
                return;
            }

            isLoading = false;
            this.StateHasChanged();
        }

        private async Task<Result> LoadMerchant()
        {
            try
            {
                isLoading = true;
                CorrelationId correlationId = new(Guid.NewGuid());
                Guid estateId = await this.GetEstateId();

                Result<MerchantModels.MerchantModel> getMerchantResult = await this.MerchantUIService.GetMerchant(correlationId, estateId, MerchantId);

                if (!getMerchantResult.IsSuccess())
                    return ResultHelpers.CreateFailure(getMerchantResult);

                merchant = getMerchantResult.GetData();

                var operatorsResultTask = this.MerchantUIService.GetMerchantOperators(correlationId, estateId, MerchantId);
                var contractsResultTask = this.MerchantUIService.GetMerchantContracts(correlationId, estateId, MerchantId);
                var devicesResultTask = this.MerchantUIService.GetMerchantDevices(correlationId, estateId, MerchantId);
                var openingHoursResultTask = this.MerchantUIService.GetMerchantOpeningHours(correlationId, estateId, MerchantId);

                await Task.WhenAll(operatorsResultTask, contractsResultTask, devicesResultTask, openingHoursResultTask);

                if (!operatorsResultTask.Result.IsSuccess() && !operatorsResultTask.Result.GetErrors().Any(error => error.ErrorType == ErrorType.NotFound))
                    return ResultHelpers.CreateFailure(operatorsResultTask.Result);
                
                if (!contractsResultTask.Result.IsSuccess() && !contractsResultTask.Result.GetErrors().Any(error => error.ErrorType == ErrorType.NotFound))
                    return ResultHelpers.CreateFailure(contractsResultTask.Result);

                if (!devicesResultTask.Result.IsSuccess() && !devicesResultTask.Result.GetErrors().Any(error => error.ErrorType == ErrorType.NotFound))
                    return ResultHelpers.CreateFailure(devicesResultTask.Result);
                if (!openingHoursResultTask.Result.IsSuccess() && !openingHoursResultTask.Result.GetErrors().Any(error => error.ErrorType == ErrorType.NotFound))
                    return ResultHelpers.CreateFailure(openingHoursResultTask.Result);

                assignedOperators = !operatorsResultTask.Result.IsSuccess() ? [] : operatorsResultTask.Result.GetData() ?? [];
                assignedContracts = !contractsResultTask.Result.IsSuccess() ? [] : contractsResultTask.Result.GetData() ?? [];
                this.assignedDevices = !devicesResultTask.Result.IsSuccess() ? [] : devicesResultTask.Result.GetData() ?? [];

                if (!openingHoursResultTask.Result.IsSuccess() || openingHoursResultTask.Result.GetData() == null) {
                    merchantOpeningHoursModel = new MerchantModels.MerchantOpeningHoursModel {
                        Friday = new MerchantModels.DayOpeningHoursModel(),
                        Monday = new MerchantModels.DayOpeningHoursModel(),
                        Saturday = new MerchantModels.DayOpeningHoursModel(),
                        Sunday = new MerchantModels.DayOpeningHoursModel(),
                        Thursday = new MerchantModels.DayOpeningHoursModel(),
                        Tuesday = new MerchantModels.DayOpeningHoursModel(),
                        Wednesday = new MerchantModels.DayOpeningHoursModel()
                    };
                }
                else {
                    merchantOpeningHoursModel = new MerchantModels.MerchantOpeningHoursModel {
                        Sunday = new MerchantModels.DayOpeningHoursModel { Opening = openingHoursResultTask.Result.GetData().Sunday.Opening, Closing = openingHoursResultTask.Result.GetData().Sunday.Closing },
                        Monday = new MerchantModels.DayOpeningHoursModel { Opening = openingHoursResultTask.Result.GetData().Monday.Opening, Closing = openingHoursResultTask.Result.GetData().Monday.Closing },
                        Tuesday = new MerchantModels.DayOpeningHoursModel { Opening = openingHoursResultTask.Result.GetData().Tuesday.Opening, Closing = openingHoursResultTask.Result.GetData().Tuesday.Closing },
                        Wednesday = new MerchantModels.DayOpeningHoursModel { Opening = openingHoursResultTask.Result.GetData().Wednesday.Opening, Closing = openingHoursResultTask.Result.GetData().Wednesday.Closing },
                        Thursday = new MerchantModels.DayOpeningHoursModel { Opening = openingHoursResultTask.Result.GetData().Thursday.Opening, Closing = openingHoursResultTask.Result.GetData().Thursday.Closing },
                        Friday = new MerchantModels.DayOpeningHoursModel { Opening = openingHoursResultTask.Result.GetData().Friday.Opening, Closing = openingHoursResultTask.Result.GetData().Friday.Closing },
                        Saturday = new MerchantModels.DayOpeningHoursModel { Opening = openingHoursResultTask.Result.GetData().Saturday.Opening, Closing = openingHoursResultTask.Result.GetData().Saturday.Closing }
                    };
                }

                return TransactionProcessing.UnionResults.Results.Ok();
            }
            finally
            {
                isLoading = false;
            }
        }

        private Task LoadSettlementTransactions()
        {
            settlementTransactions = [];
            settlementCurrentPage = 1;
            settlementTotalPages = 0;
            return Task.CompletedTask;
        }

        private string GetResultBadgeClass(string? status)
        {
            return status switch
            {
                "Successful" => "inline-flex px-2 py-1 text-xs font-semibold rounded-full bg-green-100 text-green-800",
                "Failed" => "inline-flex px-2 py-1 text-xs font-semibold rounded-full bg-red-100 text-red-800",
                "Reversed" => "inline-flex px-2 py-1 text-xs font-semibold rounded-full bg-yellow-100 text-yellow-800",
                _ => "inline-flex px-2 py-1 text-xs font-semibold rounded-full bg-gray-100 text-gray-800"
            };
        }

        private string GetResultText(string? status)
        {
            return status switch
            {
                "Successful" => "Authorised",
                "Failed" => "Not Authorised",
                "Reversed" => "Reversed",
                _ => status ?? "Unknown"
            };
        }

        private string GetSettlementStatusBadgeClass(string? settlementReference)
        {
            return string.IsNullOrEmpty(settlementReference)
                ? "inline-flex px-2 py-1 text-xs font-semibold rounded-full bg-orange-100 text-orange-800"
                : "inline-flex px-2 py-1 text-xs font-semibold rounded-full bg-blue-100 text-blue-800";
        }

        private string GetSettlementStatusText(string? settlementReference)
        {
            return string.IsNullOrEmpty(settlementReference) ? "Pending" : "Settled";
        }

        private async Task OnSettlementsTabClick()
        {
            activeTab = "settlements";
            if (settlementTransactions.Count == 0)
            {
                await LoadSettlementTransactions();
            }
        }

        private List<TransactionDetailModel> GetPagedSettlementTransactions()
        {
            if (!settlementTransactions.Any())
                return new List<TransactionDetailModel>();

            settlementTotalPages = (int)Math.Ceiling(settlementTransactions.Count / (double)settlementPageSize);

            return settlementTransactions
                .Skip((settlementCurrentPage - 1) * settlementPageSize)
                .Take(settlementPageSize)
                .ToList();
        }

        private void SettlementNextPage()
        {
            if (settlementCurrentPage < settlementTotalPages)
                settlementCurrentPage++;
        }

        private void SettlementPreviousPage()
        {
            if (settlementCurrentPage > 1)
                settlementCurrentPage--;
        }

        private string GetTabClass(string tab)
        {
            var baseClass = "px-6 py-3 text-sm font-medium border-b-2 transition-colors ";
            return tab == activeTab
                ? baseClass + "border-blue-600 text-blue-600"
                : baseClass + "border-transparent text-gray-600 hover:text-gray-800 hover:border-gray-300";
        }

        private IReadOnlyList<OpeningHoursRow> GetOpeningHoursRows() =>
        [
            new("Monday", merchantOpeningHoursModel.Monday ?? new MerchantModels.DayOpeningHoursModel()),
            new("Tuesday", merchantOpeningHoursModel.Tuesday ?? new MerchantModels.DayOpeningHoursModel()),
            new("Wednesday", merchantOpeningHoursModel.Wednesday ?? new MerchantModels.DayOpeningHoursModel()),
            new("Thursday", merchantOpeningHoursModel.Thursday ?? new MerchantModels.DayOpeningHoursModel()),
            new("Friday", merchantOpeningHoursModel.Friday ?? new MerchantModels.DayOpeningHoursModel()),
            new("Saturday", merchantOpeningHoursModel.Saturday ?? new MerchantModels.DayOpeningHoursModel()),
            new("Sunday", merchantOpeningHoursModel.Sunday ?? new MerchantModels.DayOpeningHoursModel())
        ];

        private void ViewSchedule() => NavigationManager.NavigateToMerchantSchedule(this.MerchantId, readOnly: true);

        private void BackToList() => NavigationManager.NavigateToMerchantList();

        private sealed record OpeningHoursRow(string DayName, MerchantModels.DayOpeningHoursModel Hours);
    }
}
