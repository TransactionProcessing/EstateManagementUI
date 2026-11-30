using EstateManagementUI.BlazorServer.Common;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;
using MerchantListModel = EstateManagementUI.BlazorServer.Models.MerchantModels.MerchantListModel;
using MerchantModels = EstateManagementUI.BlazorServer.Models.MerchantModels;

namespace EstateManagementUI.BlazorServer.Components.Pages.Merchants
{
    public partial class Index
    {
        private bool isLoading = true;
        private List<MerchantListModel>? allMerchants;

        // Filter fields
        private string _filterName = "";
        private string filterName
        {
            get => _filterName;
            set { _filterName = value; currentPage = 1; }
        }

        private string _filterReference = "";
        private string filterReference
        {
            get => _filterReference;
            set { _filterReference = value; currentPage = 1; }
        }

        private string _filterSettlementSchedule = "-1";
        private string filterSettlementSchedule
        {
            get => _filterSettlementSchedule;
            set { _filterSettlementSchedule = value; currentPage = 1; }
        }

        private string _filterRegion = "";
        private string filterRegion
        {
            get => _filterRegion;
            set { _filterRegion = value; currentPage = 1; }
        }

        private string _filterPostcode = "";
        private string filterPostcode
        {
            get => _filterPostcode;
            set { _filterPostcode = value; currentPage = 1; }
        }

        // Pagination fields
        private int _currentPage = 1;
        private int currentPage
        {
            get => _currentPage;
            set { _currentPage = value; }
        }

        private int _pageSize = 10;
        private int pageSize
        {
            get => _pageSize;
            set { _pageSize = value; _currentPage = 1;  }
        }
        
        private List<MerchantListModel> _pagedMerchants = new();
        private List<MerchantListModel> pagedMerchants => _pagedMerchants;

        private int _totalPages = 1;
        private int totalPages => _totalPages;

        // Deposit modal fields
        private bool showDepositModal = false;
        private Guid depositMerchantId;
        private string? depositModalMerchantName;
        private MerchantModels.DepositModel depositModel = new();
        private bool isDepositSaving = false;
        private string? depositErrorMessage;
        private string? depositSuccessMessage;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender)
            {
                return;
            }
            Result result = await OnAfterRender(PermissionSection.Merchant, PermissionFunction.List, this.LoadMerchants);
            if (!result.IsSuccess())
            {
                return;
            }

            isLoading = false;
            this.StateHasChanged();
        }

        private async Task<Result> LoadMerchants() {
            CorrelationId correlationId = new(Guid.NewGuid());
            Guid estateId = await this.GetEstateId();
            int? settlementScheduleFilter = Int32.Parse(_filterSettlementSchedule);
            if (settlementScheduleFilter == -1)
            {
                settlementScheduleFilter = null;
            }

            var result = await this.MerchantUiService.GetMerchants(correlationId, estateId, this._filterName, this._filterReference, settlementScheduleFilter, this._filterRegion, this._filterPostcode);
            if (!result.IsSuccess()) {
                return ResultHelpers.CreateFailure(result);
            }

            allMerchants = result.GetData();
            this.UpdatePagedMerchants();

            return TransactionProcessing.UnionResults.Results.Ok();
        }
        
        private void UpdatePagedMerchants()
        {
            _pagedMerchants = this.allMerchants.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
        }

        private async Task ClearFilters()
        {
            _filterName = "";
            _filterReference = "";
            _filterSettlementSchedule = "-1";
            _filterRegion = "";
            _filterPostcode = "";
            _currentPage = 1;
            await this.LoadMerchants();
        }

        private void FirstPage()
        {
            _currentPage = 1;
        }

        private void PreviousPage()
        {
            if (_currentPage > 1)
            {
                _currentPage--;
            }
        }

        private void NextPage()
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
            }
        }

        private void LastPage()
        {
            _currentPage = _totalPages > 0 ? _totalPages : 1;
        }

        private void ViewMerchant(Guid merchantId) => NavigationManager.NavigateToMerchant(merchantId);

        private void EditMerchant(Guid merchantId) => NavigationManager.NavigateToEditMerchant(merchantId);

        private async Task MakeDeposit(Guid merchantId)
        {
            depositMerchantId = merchantId;
            depositModel = new MerchantModels.DepositModel();
            depositErrorMessage = null;
            depositSuccessMessage = null;

            CorrelationId correlationId = new(Guid.NewGuid());
            Guid estateId = await this.GetEstateId();
            Result<MerchantModels.MerchantModel> getMerchantResult = await this.MerchantUiService.GetMerchant(correlationId, estateId, merchantId);
            depositModalMerchantName = getMerchantResult.IsSuccess() ? getMerchantResult.GetData().MerchantName : null;

            showDepositModal = true;
        }

        private void CloseDepositModal()
        {
            showDepositModal = false;
            depositModel = new MerchantModels.DepositModel();
            depositErrorMessage = null;
            depositSuccessMessage = null;
        }

        private async Task HandleDepositSubmit()
        {
            isDepositSaving = true;
            depositErrorMessage = null;
            depositSuccessMessage = null;

            CorrelationId correlationId = new(Guid.NewGuid());
            Guid estateId = await this.GetEstateId();

            Result result = await this.MerchantUiService.MakeMerchantDeposit(correlationId, estateId, depositMerchantId, depositModel);

            if (result.IsSuccess())
            {
                depositSuccessMessage = "Deposit recorded successfully";
                StateHasChanged();
                await this.WaitOnUIRefresh();
                CloseDepositModal();
            }
            else
            {
                depositErrorMessage = "Failed to make deposit";
            }

            isDepositSaving = false;
        }

        private void NavigateToNewMerchant() => NavigationManager.NavigateToNewMerchant();
    }
}
