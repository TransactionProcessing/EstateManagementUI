using EstateManagementUI.BlazorServer.Common;
using EstateManagementUI.BlazorServer.Factories;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using TransactionProcessing.UnionResults;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static FastExpressionCompiler.ExpressionCompiler;
using Result = TransactionProcessing.UnionResults.Result;

namespace EstateManagementUI.BlazorServer.Components.Pages.Merchants;
    public partial class Edit {
        [Parameter] public Guid MerchantId { get; set; }

        private static readonly String[] OpeningHoursFormats = ["HHmm", "Hmm", "HH:mm", "H:mm"];

        private MerchantModels.MerchantModel? merchant;
        private bool isLoading = true;
        private bool isSaving = false;

        // Unified model for editing
        private MerchantModels.MerchantEditModel merchantEditModel = new();
        private MerchantModels.MerchantOpeningHoursModel merchantOpeningHoursModel = new();

        // Operators
        private List<OperatorModels.OperatorDropDownModel>? availableOperators;
        private List<MerchantModels.MerchantOperatorModel> assignedOperators = new();
        private bool showAddOperator = false;
        private string? selectedOperatorId;
        private OperatorModels.OperatorModel? selectedOperator;
        private string? merchantNumber;
        private string? terminalNumber;
        private string? merchantNumberError;
        private string? terminalNumberError;

        // Contracts
        private List<ContractModels.ContractDropDownModel>? availableContracts;
        private List<MerchantModels.MerchantContractModel> assignedContracts = new();
        private bool showAddContract = false;
        private string? selectedContractId;

        // Devices
        private List<MerchantModels.MerchantDeviceModel> assignedDevices = new();
        private bool showAddDevice = false;
        private string? deviceIdentifier;

        protected override async Task OnInitializedAsync() {
            await base.OnInitializedAsync();
            this.SetActiveTab("details");
        }

        protected override async Task OnAfterRenderAsync(bool firstRender) {
            if (!firstRender) {
                return;
            }

            Result result = await OnAfterRender(PermissionSection.Merchant, PermissionFunction.Edit, this.LoadMerchant);
            if (!result.IsSuccess()) {
                return;
            }

            isLoading = false;
            this.StateHasChanged();
        }

        private async Task<Result> LoadMerchant() {
            try {
                isLoading = true;
                var correlationId = new CorrelationId(Guid.NewGuid());
                var estateId = await this.GetEstateId();

                var getMerchantResult = await this.MerchantUiService.GetMerchant(correlationId, estateId, MerchantId);

                if (!getMerchantResult.IsSuccess())
                    return ResultHelpers.CreateFailure(getMerchantResult);

                merchant = getMerchantResult.GetData();

                // Initialize unified model with current values
                merchantEditModel = new MerchantModels.MerchantEditModel {
                    MerchantName = merchant.MerchantName,
                    SettlementSchedule = merchant.SettlementSchedule ?? "Immediate",
                    AddressId = this.merchant.AddressId,
                    AddressLine1 = merchant.AddressLine1,
                    AddressLine2 = merchant.AddressLine2,
                    Town = merchant.Town,
                    Region = merchant.Region,
                    PostalCode = merchant.PostalCode,
                    Country = merchant.Country,
                    ContactId = this.merchant.ContactId,
                    ContactName = merchant.ContactName,
                    ContactEmailAddress = merchant.ContactEmailAddress,
                    ContactPhoneNumber = merchant.ContactPhoneNumber,
                };

                var operatorsResultTask = this.MerchantUiService.GetMerchantOperators(correlationId, estateId, MerchantId);
                var contractsResultTask = this.MerchantUiService.GetMerchantContracts(correlationId, estateId, MerchantId);
                var devicesResultTask = this.MerchantUiService.GetMerchantDevices(correlationId, estateId, MerchantId);
                var openingHoursResultTask = this.MerchantUiService.GetMerchantOpeningHours(correlationId, estateId, MerchantId);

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
                
                Task<Result<List<OperatorModels.OperatorDropDownModel>>> operatorsDropDownTask = this.OperatorUiService.GetOperatorsForDropDown(correlationId, estateId);
                Task<Result<List<ContractModels.ContractDropDownModel>>> contractsDropDownTask = this.ContractUiService.GetContractsForDropDown(correlationId, estateId);

                await Task.WhenAll(operatorsDropDownTask, contractsDropDownTask);

                if (!operatorsDropDownTask.Result.IsSuccess())
                    return ResultHelpers.CreateFailure(operatorsResultTask.Result);

                if (!contractsDropDownTask.Result.IsSuccess())
                    return ResultHelpers.CreateFailure(contractsResultTask.Result);

                var unfilteredOperator = operatorsDropDownTask.Result.GetData();
                this.availableOperators = unfilteredOperator.Where(u => this.assignedOperators.Select(a => a.OperatorId).Contains(u.OperatorId) == false).ToList();

                var unfilteredContracts = contractsDropDownTask.Result.GetData();
                this.availableContracts = unfilteredContracts.Where(u => this.assignedContracts.Select(a => a.ContractId).Contains(u.ContractId) == false).ToList();

                return TransactionProcessing.UnionResults.Results.Ok();
            }
            finally {
                isLoading = false;
            }
        }

        private string GetTabClass(string tab) {
            var baseClass = "px-6 py-3 text-sm font-medium border-b-2 transition-colors ";
            return tab == activeTab ? baseClass + "border-blue-600 text-blue-600" : baseClass + "border-transparent text-gray-600 hover:text-gray-800 hover:border-gray-300";
        }

        private void HandleInvalidSubmit(EditContext editContext) {
            // Aggregate validation messages so the user sees why the submit didn't run
            var errors = editContext.GetValidationMessages().ToList();
            if (errors.Any()) {
                errorMessage = string.Join(" \u2014 ", errors); // em dash separator
            }
            else {
                errorMessage = "Form is invalid. Please check the highlighted fields.";
            }

            // Ensure UI updates
            StateHasChanged();
        }

        private async Task SaveAllChanges() {
            isSaving = true;
            ClearMessages();

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();

            var result = await this.MerchantUiService.UpdateMerchant(correlationId, estateId, this.MerchantId, this.merchantEditModel);

            if (result.IsSuccess()) {
                successMessage = "Merchant details updated successfully";

                StateHasChanged();

                // Small delay so user sees confirmation (adjust duration as needed)
                await this.WaitOnUIRefresh();

                // Navigate to contracts list with success
                NavigationManager.NavigateToMerchantList();
            }
            else {
                this.errorMessage = "Failed to update merchant";
            }

            isSaving = false;
        }

        private async Task SaveOpeningHours() {
            isSaving = true;
            ClearMessages();

            if (TryNormaliseAndValidateOpeningHours(out String validationError) == false) {
                errorMessage = validationError;
                isSaving = false;
                StateHasChanged();
                return;
            }

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();

            var result = await this.MerchantUiService.UpdateMerchantOpeningHours(correlationId, estateId, this.MerchantId, this.merchantOpeningHoursModel);

            if (result.IsSuccess()) {
                successMessage = "Merchant opening hours updated successfully";
            }
            else {
                errorMessage = "Failed to update merchant opening hours";
            }

            isSaving = false;
            StateHasChanged();
        }

        private async Task OnOperatorSelected() {
            if (string.IsNullOrEmpty(selectedOperatorId)) {
                selectedOperator = null;
                merchantNumber = null;
                terminalNumber = null;
                merchantNumberError = null;
                terminalNumberError = null;
            }
            else {
                var operatorId = Guid.Parse(selectedOperatorId);
                var result = await this.OperatorUiService.GetOperator(CorrelationIdHelper.New(), await this.GetEstateId(), operatorId);
                if (!result.IsSuccess())
                    NavigationManager.NavigateToErrorPage();

                selectedOperator = result.GetData();
                merchantNumber = null;
                terminalNumber = null;
                merchantNumberError = null;
                terminalNumberError = null;
            }
        }

        private bool ValidateOperatorFields() {
            bool isValid = true;
            merchantNumberError = null;
            terminalNumberError = null;

            if (selectedOperator != null) {
                if (selectedOperator.RequireCustomMerchantNumber) {
                    if (string.IsNullOrWhiteSpace(merchantNumber)) {
                        merchantNumberError = "Merchant number is required";
                        isValid = false;
                    }
                    else if (!System.Text.RegularExpressions.Regex.IsMatch(merchantNumber, @"^\d+$")) {
                        merchantNumberError = "Merchant number must be numeric";
                        isValid = false;
                    }
                }

                if (selectedOperator.RequireCustomTerminalNumber) {
                    if (string.IsNullOrWhiteSpace(terminalNumber)) {
                        terminalNumberError = "Terminal number is required";
                        isValid = false;
                    }
                    else if (!System.Text.RegularExpressions.Regex.IsMatch(terminalNumber, @"^\d+$")) {
                        terminalNumberError = "Terminal number must be numeric";
                        isValid = false;
                    }
                }
            }

            return isValid;
        }

        private async Task AddOperatorToMerchant() {
            if (string.IsNullOrEmpty(selectedOperatorId)) return;

            ClearMessages();

            // Validate fields
            if (!ValidateOperatorFields()) {
                return;
            }

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();
            var operatorId = Guid.Parse(selectedOperatorId);

            var result = await this.MerchantUiService.AddOperatorToMerchant(correlationId, estateId, MerchantId, operatorId, merchantNumber, terminalNumber);

            if (result.IsSuccess()) {
                successMessage = "Operator added successfully";
                selectedOperatorId = null;
                selectedOperator = null;
                merchantNumber = null;
                terminalNumber = null;
                merchantNumberError = null;
                terminalNumberError = null;
                showAddOperator = false;
                
                await this.LoadMerchant();
            }
            else {
                errorMessage = "Failed to add operator";
            }
        }

        private async Task RemoveOperatorFromMerchant(Guid operatorId) {
            ClearMessages();

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();

            var result = await this.MerchantUiService.RemoveOperatorFromMerchant(correlationId, estateId, MerchantId, operatorId);

            if (result.IsSuccess()) {
                successMessage = "Operator removed successfully";
                await this.LoadMerchant();
            }
            else {
                errorMessage = "Failed to remove operator";
            }
        }

        private async Task AssignContractToMerchant() {
            if (string.IsNullOrEmpty(selectedContractId)) return;

            ClearMessages();

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();
            var contractId = Guid.Parse(selectedContractId);

            var result = await this.MerchantUiService.AssignContractToMerchant(correlationId, estateId, MerchantId, contractId);

            if (result.IsSuccess()) {
                successMessage = "Contract assigned successfully";
                selectedContractId = null;
                showAddContract = false;

                // Add to assigned list (in real implementation, reload from server)
                await this.LoadMerchant();
            }
            else {
                errorMessage = "Failed to assign contract";
            }
        }

        private async Task RemoveContractFromMerchant(Guid contractId) {
            ClearMessages();

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();

            var result = await this.MerchantUiService.RemoveContractFromMerchant(correlationId, estateId, MerchantId, contractId);


            if (result.IsSuccess()) {
                successMessage = "Contract removed successfully";
                await this.LoadMerchant();
            }
            else {
                errorMessage = "Failed to remove contract";
            }
        }

        private async Task AddDeviceToMerchant() {
            if (string.IsNullOrEmpty(deviceIdentifier)) return;

            ClearMessages();

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();

            var result = await this.MerchantUiService.AddMerchantDevice(correlationId, estateId, MerchantId, deviceIdentifier);

            if (result.IsSuccess()) {
                successMessage = "Device added successfully";

                await this.LoadMerchant();

                deviceIdentifier = null;
                showAddDevice = false;
            }
            else {
                errorMessage = "Failed to add device";
            }
        }

        private IReadOnlyList<OpeningHoursRow> GetOpeningHoursRows() =>
        [
            new("Monday", merchantOpeningHoursModel.Monday),
            new("Tuesday", merchantOpeningHoursModel.Tuesday),
            new("Wednesday", merchantOpeningHoursModel.Wednesday),
            new("Thursday", merchantOpeningHoursModel.Thursday),
            new("Friday", merchantOpeningHoursModel.Friday),
            new("Saturday", merchantOpeningHoursModel.Saturday),
            new("Sunday", merchantOpeningHoursModel.Sunday)
        ];

        private Boolean TryNormaliseAndValidateOpeningHours(out String validationError) {
            foreach (OpeningHoursRow row in this.GetOpeningHoursRows()) {
                if (TryValidateOpeningHoursRow(row, out validationError) == false) {
                    return false;
                }
            }

            validationError = String.Empty;
            return true;
        }

        private static String? NormaliseOpeningHoursValue(String? value) {
            if (String.IsNullOrWhiteSpace(value)) {
                return value;
            }

            String trimmedValue = value.Trim();

            if (trimmedValue.Length == 4 &&
                Int32.TryParse(trimmedValue.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out Int32 hours) &&
                Int32.TryParse(trimmedValue.AsSpan(2, 2), NumberStyles.None, CultureInfo.InvariantCulture, out Int32 minutes) &&
                (hours > 23 || minutes > 59)) {
                return trimmedValue;
            }

            if (TimeOnly.TryParseExact(trimmedValue,
                                       OpeningHoursFormats,
                                       CultureInfo.InvariantCulture,
                                       DateTimeStyles.None,
                                       out TimeOnly parsed) == false) {
                return trimmedValue;
            }

            return parsed.ToString("HHmm", CultureInfo.InvariantCulture);
        }

        private static Boolean TryParseOpeningHoursValue(String? value, out TimeSpan time) {
            time = default;

            if (String.IsNullOrWhiteSpace(value)) {
                return false;
            }

            if (value.Length == 4 &&
                Int32.TryParse(value.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out Int32 hours) &&
                Int32.TryParse(value.AsSpan(2, 2), NumberStyles.None, CultureInfo.InvariantCulture, out Int32 minutes) &&
                (hours > 23 || minutes > 59)) {
                return false;
            }

            if (TimeOnly.TryParseExact(value, "HHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly parsed) == false) {
                return false;
            }

            time = parsed.ToTimeSpan();
            return true;
        }

        private static Boolean TryValidateOpeningHoursRow(OpeningHoursRow row, out String validationError) {
            row.Hours.Opening = NormaliseOpeningHoursValue(row.Hours.Opening);
            row.Hours.Closing = NormaliseOpeningHoursValue(row.Hours.Closing);

            if (TryParseOpeningHoursValue(row.Hours.Opening, out TimeSpan openingTime) == false) {
                validationError = $"{row.DayName} opening time must be entered in HHmm format.";
                return false;
            }

            if (TryParseOpeningHoursValue(row.Hours.Closing, out TimeSpan closingTime) == false) {
                validationError = $"{row.DayName} closing time must be entered in HHmm format.";
                return false;
            }

            if (closingTime <= openingTime) {
                validationError = $"{row.DayName} closing time must be later than opening time.";
                return false;
            }

            validationError = String.Empty;
            return true;
        }

        // inside partial class Edit (add the following fields and methods)

        // Swap device UI state
        private string? selectedDeviceToSwap;
        private string? swapDeviceIdentifier;
        private string? swapDeviceError;

        private void StartSwapDevice(string device) {
            ClearMessages();
            selectedDeviceToSwap = device;
            swapDeviceIdentifier = string.Empty;
            swapDeviceError = null;
        }

        private void CancelSwapDevice() {
            swapDeviceIdentifier = null;
            swapDeviceError = null;
            selectedDeviceToSwap = null;
        }

        private async Task SwapDeviceConfirm(string originalDevice) {
            ClearMessages();

            var newId = swapDeviceIdentifier?.Trim();

            // Validation
            if (string.IsNullOrWhiteSpace(newId)) {
                swapDeviceError = "New device identifier is required.";
                return;
            }

            // Case-insensitive comparison for equality/duplicates
            if (string.Equals(originalDevice?.Trim(), newId, StringComparison.OrdinalIgnoreCase)) {
                swapDeviceError = "New device identifier cannot be the same as the current device.";
                return;
            }

            if (assignedDevices.Any(d => string.Equals(d.DeviceIdentifier.Trim(), newId, StringComparison.OrdinalIgnoreCase))) {
                swapDeviceError = "The specified device identifier is already assigned.";
                return;
            }

            var correlationId = new CorrelationId(Guid.NewGuid());
            var estateId = await this.GetEstateId();

            var result = await this.MerchantUiService.SwapMerchantDevice(correlationId, estateId, this.MerchantId, this.assignedDevices.Single().DeviceIdentifier, newId);

            if (result.IsSuccess()) {
                successMessage = $"Device {originalDevice} swapped for {newId}.";
            }
            else {
                swapDeviceError = "Original device not found.";
            }

            // Reset swap UI
            CancelSwapDevice();
            StateHasChanged();
        }

        private void BackToList() => NavigationManager.NavigateToMerchantList();

        private void EditSchedule() => NavigationManager.NavigateToMerchantSchedule(this.MerchantId);

        private sealed record OpeningHoursRow(String DayName, MerchantModels.DayOpeningHoursModel Hours);
    }
