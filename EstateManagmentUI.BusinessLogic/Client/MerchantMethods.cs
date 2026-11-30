using EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects;
using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;
using TransactionProcessor.DataTransferObjects.Requests.Merchant;
using TransactionProcessor.DataTransferObjects.Requests.MerchantSchedule;
using TransactionProcessor.DataTransferObjects.Responses.Merchant;
using MerchantScheduleResponse = EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects.MerchantScheduleResponse;

namespace EstateManagementUI.BusinessLogic.Client
{
    public partial interface IApiClient
    {
        Task<Result<MerchantModels.MerchantKpiModel>> GetMerchantKpi(MerchantQueries.GetMerchantKpiQuery request, CancellationToken cancellationToken);
        Task<Result<List<MerchantModels.RecentMerchantsModel>>> GetRecentMerchants(MerchantQueries.GetRecentMerchantsQuery request, CancellationToken cancellationToken);
        Task<Result<List<MerchantModels.MerchantListModel>>> GetMerchants(MerchantQueries.GetMerchantsQuery request, CancellationToken cancellationToken);
        Task<Result<List<MerchantModels.MerchantDropDownModel>>> GetMerchants(MerchantQueries.GetMerchantsForDropDownQuery request, CancellationToken cancellationToken);
        Task<Result<MerchantModels.MerchantModel>> GetMerchant(MerchantQueries.GetMerchantQuery request, CancellationToken cancellationToken);
        Task<Result<MerchantModels.MerchantScheduleModel>> GetMerchantSchedule(MerchantQueries.GetMerchantScheduleQuery request, CancellationToken cancellationToken);
        Task<Result<List<MerchantModels.MerchantOperatorModel>>> GetMerchantOperators(MerchantQueries.GetMerchantOperatorsQuery request, CancellationToken cancellationToken);
        Task<Result<List<MerchantModels.MerchantContractModel>>> GetMerchantContracts(MerchantQueries.GetMerchantContractsQuery request, CancellationToken cancellationToken);
        Task<Result<List<MerchantModels.MerchantDeviceModel>>> GetMerchantDevices(MerchantQueries.GetMerchantDevicesQuery request, CancellationToken cancellationToken);
        Task<Result> UpdateMerchant(MerchantCommands.UpdateMerchantCommand request, CancellationToken cancellationToken);
        Task<Result> CreateMerchantSchedule(MerchantCommands.CreateMerchantScheduleCommand request, CancellationToken cancellationToken);
        Task<Result> UpdateMerchantOpeningHours(MerchantCommands.UpdateMerchantOpeningHoursCommand request, CancellationToken cancellationToken);
        Task<Result> UpdateMerchantAddress(MerchantCommands.UpdateMerchantCommand request, CancellationToken cancellationToken);
        Task<Result> UpdateMerchantContact(MerchantCommands.UpdateMerchantCommand request, CancellationToken cancellationToken);
        Task<Result> RemoveOperatorFromMerchant(MerchantCommands.RemoveOperatorFromMerchantCommand request, CancellationToken cancellationToken);
        Task<Result> AddOperatorToMerchant(MerchantCommands.AddOperatorToMerchantCommand request, CancellationToken cancellationToken);
        Task<Result> RemoveContractFromMerchant(MerchantCommands.RemoveContractFromMerchantCommand request, CancellationToken cancellationToken);
        Task<Result> AddContractToMerchant(MerchantCommands.AssignContractToMerchantCommand request, CancellationToken cancellationToken);
        Task<Result> AddDeviceToMerchant(MerchantCommands.AddMerchantDeviceCommand request, CancellationToken cancellationToken);
        Task<Result> SwapMerchantDevice(MerchantCommands.SwapMerchantDeviceCommand request, CancellationToken cancellationToken);
        Task<Result> MakeMerchantDeposit(MerchantCommands.MakeMerchantDepositCommand request, CancellationToken cancellationToken);
        Task<Result> CreateMerchant(MerchantCommands.CreateMerchantCommand request, CancellationToken cancellationToken);
        Task<Result<MerchantModels.MerchantOpeningHoursModel>> GetMerchantOpeningHours(MerchantQueries.GetMerchantOpeningHoursQuery request,
                                                                                       CancellationToken cancellationToken);
        Task<Result> UpdateMerchantSchedule(MerchantCommands.UpdateMerchantScheduleCommand request, CancellationToken cancellationToken);
    }

    public partial class ApiClient : IApiClient {

        public async Task<Result> AddOperatorToMerchant(MerchantCommands.AddOperatorToMerchantCommand request,
                                                             CancellationToken cancellationToken)
        {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiRequest = new AssignOperatorRequest { TerminalNumber = request.TerminalNumber, MerchantNumber = request.MerchantNumber, OperatorId = request.OperatorId };

            var apiResult = await this.TransactionProcessorClient.AssignOperatorToMerchant(token.GetData(), request.EstateId, request.MerchantId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> RemoveContractFromMerchant(MerchantCommands.RemoveContractFromMerchantCommand request,
                                                             CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.TransactionProcessorClient.RemoveContractFromMerchant(token.GetData(), request.EstateId, request.MerchantId, request.ContractId, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> AddContractToMerchant(MerchantCommands.AssignContractToMerchantCommand request,
                                                          CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            AddMerchantContractRequest apiRequest = new() { ContractId = request.ContractId };

            var apiResult = await this.TransactionProcessorClient.AddContractToMerchant(token.GetData(), request.EstateId, request.MerchantId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> AddDeviceToMerchant(MerchantCommands.AddMerchantDeviceCommand request,
                                                      CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            AddMerchantDeviceRequest apiRequest = new() { DeviceIdentifier = request.DeviceIdentifier};

            var apiResult = await this.TransactionProcessorClient.AddDeviceToMerchant(token.GetData(), request.EstateId, request.MerchantId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> SwapMerchantDevice(MerchantCommands.SwapMerchantDeviceCommand request,
                                                     CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            SwapMerchantDeviceRequest apiRequest = new() { NewDeviceIdentifier  = request.NewDevice};

            var apiResult = await this.TransactionProcessorClient.SwapDeviceForMerchant(token.GetData(), request.EstateId, request.MerchantId, request.OldDevice,apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> MakeMerchantDeposit(MerchantCommands.MakeMerchantDepositCommand request,
                                                      CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            MakeMerchantDepositRequest apiRequest = new() { Amount = request.Amount, DepositDateTime = request.Date, Reference = request.Reference};

            var apiResult = await this.TransactionProcessorClient.MakeMerchantDeposit(token.GetData(), request.EstateId, request.MerchantId,apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> CreateMerchant(MerchantCommands.CreateMerchantCommand request,
                                                 CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            SettlementSchedule settlementSchedule = Enum.Parse<SettlementSchedule>(request.SettlementSchedule);
            CreateMerchantRequest apiRequest = new() { Name = request.Name,SettlementSchedule = settlementSchedule, Address = new Address {
                AddressLine1 = request.MerchantAddress.AddressLine1,
                Town = request.MerchantAddress.Town,
                Country = request.MerchantAddress.Country,
                PostalCode = request.MerchantAddress.PostalCode,
                Region = request.MerchantAddress.Region
            },
                Contact = new Contact {
                    ContactName = request.MerchantContact.ContactName,
                    EmailAddress = request.MerchantContact.ContactEmail,
                    PhoneNumber = request.MerchantContact.ContactPhone
                }
            };

            var apiResult = await this.TransactionProcessorClient.CreateMerchant(token.GetData(), request.EstateId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result<MerchantModels.MerchantOpeningHoursModel>> GetMerchantOpeningHours(MerchantQueries.GetMerchantOpeningHoursQuery request,
                                                                                                    CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<MerchantOpeningHour>> apiResult = await this.EstateReportingApiClient.GetMerchantOpeningHours(token.GetData(), request.EstateId, request.MerchantId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            MerchantModels.MerchantOpeningHoursModel merchantOpeningHours= APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(merchantOpeningHours);
        }

        public async Task<Result> UpdateMerchantSchedule(MerchantCommands.UpdateMerchantScheduleCommand request,
                                                         CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            UpdateMerchantScheduleRequest apiRequest = new()
            {
                Months = request.Schedule.Months
                    .OrderBy(month => month.Month)
                    .Select(month => new MerchantScheduleMonthRequest
                    {
                        Month = month.Month,
                        ClosedDays = month.ClosedDays.OrderBy(day => day).ToList()
                    }).ToList()
            };

            Result apiResult = await this.TransactionProcessorClient.UpdateMerchantSchedule(token.GetData(), request.EstateId, request.MerchantId, request.Schedule.Year, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> CreateMerchantSchedule(MerchantCommands.CreateMerchantScheduleCommand request,
                                                         CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            CreateMerchantScheduleRequest apiRequest = new() {
                Year = request.Schedule.Year,
                Months = request.Schedule.Months
                    .OrderBy(month => month.Month)
                    .Select(month => new MerchantScheduleMonthRequest {
                        Month = month.Month,
                        ClosedDays = month.ClosedDays.OrderBy(day => day).ToList()
                    }).ToList()
            };

            Result apiResult = await this.TransactionProcessorClient.CreateMerchantSchedule(token.GetData(), request.EstateId, request.MerchantId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> RemoveOperatorFromMerchant(MerchantCommands.RemoveOperatorFromMerchantCommand request,
                                                             CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.TransactionProcessorClient.RemoveOperatorFromMerchant(token.GetData(), request.EstateId, request.MerchantId, request.OperatorId, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result<MerchantModels.MerchantKpiModel>> GetMerchantKpi(MerchantQueries.GetMerchantKpiQuery request,
                                                                                  CancellationToken cancellationToken) {

            // Get a token here
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetMerchantKpi(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            MerchantModels.MerchantKpiModel merchantKpiModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(merchantKpiModel);
        }

        public async Task<Result<List<MerchantModels.RecentMerchantsModel>>> GetRecentMerchants(MerchantQueries.GetRecentMerchantsQuery request,
                                                                                                CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<Merchant>> apiResult = await this.EstateReportingApiClient.GetRecentMerchants(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<MerchantModels.RecentMerchantsModel> recentMerchantsModels = apiResult.GetData().ToRecentMerchant();

            return TransactionProcessing.UnionResults.Results.Ok(recentMerchantsModels);
        }

        public async Task<Result<List<MerchantModels.MerchantListModel>>> GetMerchants(MerchantQueries.GetMerchantsQuery request,
                                                                                       CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<Merchant>> apiResult = await this.EstateReportingApiClient.GetMerchants(token.GetData(), request.EstateId,
                request.Name, request.Reference, request.SettlementSchedule, request.Region, request.PostCode,cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<MerchantModels.MerchantListModel> merchantList = apiResult.GetData().ToMerchantList();

            return TransactionProcessing.UnionResults.Results.Ok(merchantList);
        }

        public async Task<Result<MerchantModels.MerchantModel>> GetMerchant(MerchantQueries.GetMerchantQuery request,
                                                                            CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<Merchant> apiResult = await this.EstateReportingApiClient.GetMerchant(token.GetData(), request.EstateId, request.MerchantId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            MerchantModels.MerchantModel merchant = apiResult.GetData().ToMerchant();

            return TransactionProcessing.UnionResults.Results.Ok(merchant);
        }

        public async Task<Result<MerchantModels.MerchantScheduleModel>> GetMerchantSchedule(MerchantQueries.GetMerchantScheduleQuery request,
                                                                                            CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<MerchantScheduleResponse> apiResult = await this.EstateReportingApiClient.GetMerchantSchedule(token.GetData(), request.EstateId, request.MerchantId, request.Year, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            MerchantModels.MerchantScheduleModel merchantSchedule = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(merchantSchedule);
        }

        public async Task<Result<List<MerchantModels.MerchantOperatorModel>>> GetMerchantOperators(MerchantQueries.GetMerchantOperatorsQuery request,
                                                                                                   CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetMerchantOperators(token.GetData(), request.EstateId, request.MerchantId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            var merchantOperators = apiResult.GetData().ToMerchantOperators();

            return TransactionProcessing.UnionResults.Results.Ok(merchantOperators);
        }

        public async Task<Result<List<MerchantModels.MerchantContractModel>>> GetMerchantContracts(MerchantQueries.GetMerchantContractsQuery request,
                                                                                                   CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetMerchantContracts(token.GetData(), request.EstateId, request.MerchantId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            var merchantContracts = apiResult.GetData().ToMerchantContracts();

            return TransactionProcessing.UnionResults.Results.Ok(merchantContracts);
        }

        public async Task<Result<List<MerchantModels.MerchantDeviceModel>>> GetMerchantDevices(MerchantQueries.GetMerchantDevicesQuery request,
                                                                                               CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetMerchantDevices(token.GetData(), request.EstateId, request.MerchantId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            var merchantDevices = apiResult.GetData().ToMerchantDevices();

            return TransactionProcessing.UnionResults.Results.Ok(merchantDevices);
        }

        public async Task<Result> UpdateMerchant(MerchantCommands.UpdateMerchantCommand request,
                                                 CancellationToken cancellationToken) {

            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            SettlementSchedule settlementSchedule = Enum.Parse<SettlementSchedule>(request.SettlementSchedule);

            UpdateMerchantRequest apiRequest = new() { SettlementSchedule = settlementSchedule, Name = request.Name };

            Result apiResult = await this.TransactionProcessorClient.UpdateMerchant(token.GetData(), request.EstateId, request.MerchantId,apiRequest,cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> UpdateMerchantOpeningHours(MerchantCommands.UpdateMerchantOpeningHoursCommand request,
                                                             CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            MerchantOpeningRequest apiRequest = new()
            {
                Sunday = new TransactionProcessor.DataTransferObjects.Requests.Merchant.OpeningHours { Opening = request.OpeningHours.Sunday.Opening, Closing = request.OpeningHours.Sunday.Closing },
                Monday = new TransactionProcessor.DataTransferObjects.Requests.Merchant.OpeningHours { Opening = request.OpeningHours.Monday.Opening, Closing = request.OpeningHours.Monday.Closing },
                Tuesday = new TransactionProcessor.DataTransferObjects.Requests.Merchant.OpeningHours { Opening = request.OpeningHours.Tuesday.Opening, Closing = request.OpeningHours.Tuesday.Closing },
                Wednesday = new TransactionProcessor.DataTransferObjects.Requests.Merchant.OpeningHours { Opening = request.OpeningHours.Wednesday.Opening, Closing = request.OpeningHours.Wednesday.Closing },
                Thursday = new TransactionProcessor.DataTransferObjects.Requests.Merchant.OpeningHours { Opening = request.OpeningHours.Thursday.Opening, Closing = request.OpeningHours.Thursday.Closing },
                Friday = new TransactionProcessor.DataTransferObjects.Requests.Merchant.OpeningHours { Opening = request.OpeningHours.Friday.Opening, Closing = request.OpeningHours.Friday.Closing },
                Saturday = new TransactionProcessor.DataTransferObjects.Requests.Merchant.OpeningHours { Opening = request.OpeningHours.Saturday.Opening, Closing = request.OpeningHours.Saturday.Closing }
            };

            Result apiResult = await this.TransactionProcessorClient.UpdateMerchantOpeningHours(token.GetData(), request.EstateId, request.MerchantId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> UpdateMerchantAddress(MerchantCommands.UpdateMerchantCommand request,
                                                  CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Address apiRequest = new() {
                AddressLine1 = request.MerchantAddress.AddressLine1, Town = request.MerchantAddress.Town,
                Country = request.MerchantAddress.Country, PostalCode = request.MerchantAddress.PostalCode,
                Region = request.MerchantAddress.Region
            };

            Result apiResult = await this.TransactionProcessorClient.UpdateMerchantAddress(token.GetData(), request.EstateId, request.MerchantId,request.MerchantAddress.AddressId,
                apiRequest, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> UpdateMerchantContact(MerchantCommands.UpdateMerchantCommand request,
                                                        CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Contact apiRequest = new()
            {
                ContactName = request.MerchantContact.ContactName,
                EmailAddress = request.MerchantContact.ContactEmail,
                PhoneNumber = request.MerchantContact.ContactPhone
            };

            Result apiResult = await this.TransactionProcessorClient.UpdateMerchantContact(token.GetData(), request.EstateId, request.MerchantId, request.MerchantContact.ContactId,
                apiRequest, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result<List<MerchantModels.MerchantDropDownModel>>> GetMerchants(MerchantQueries.GetMerchantsForDropDownQuery request,
                                                                                           CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<Merchant>> apiResult = await this.EstateReportingApiClient.GetMerchants(token.GetData(), request.EstateId,null,null,null,null,
                null, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<MerchantModels.MerchantDropDownModel> merchantDropDownModels = apiResult.GetData().ToMerchantDropDown();

            return TransactionProcessing.UnionResults.Results.Ok(merchantDropDownModels);
        }
    }
}
