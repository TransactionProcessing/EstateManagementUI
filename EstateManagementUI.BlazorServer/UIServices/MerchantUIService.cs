using EstateManagementUI.BlazorServer.Factories;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using TransactionProcessing.UnionResults;
using Spectre.Console;
using static EstateManagementUI.BlazorServer.Models.MerchantModels;

namespace EstateManagementUI.BlazorServer.UIServices;

public interface IMerchantUIService {

    Task<Result<MerchantModels.MerchantModel>> GetMerchant(CorrelationId correlationId,
                                                           Guid estateId,
                                                           Guid merchantId);

    Task<Result<List<MerchantModels.MerchantListModel>>> GetMerchants(CorrelationId correlationId,
                                                                      Guid estateId,
                                                                      String name,
                                                                      String reference,
                                                                      Int32? settlementSchedule,
                                                                      String region,
                                                                      String postCode);

    Task<Result<List<MerchantModels.MerchantOperatorModel>>> GetMerchantOperators(CorrelationId correlationId,
                                                                                  Guid estateId,
                                                                                  Guid merchantId);

    Task<Result<List<MerchantModels.MerchantContractModel>>> GetMerchantContracts(CorrelationId correlationId,
                                                                                  Guid estateId,
                                                                                  Guid merchantId);

    Task<Result<List<MerchantModels.MerchantDeviceModel>>> GetMerchantDevices(CorrelationId correlationId,
                                                                              Guid estateId,
                                                                              Guid merchantId);

    Task<Result> CreateMerchant(CorrelationId correlationId,
                                Guid estateId,
                                Guid merchantId,
                                MerchantModels.CreateMerchantModel createMerchantModel);

    Task<Result> UpdateMerchant(CorrelationId correlationId,
                                Guid estateId,
                                Guid merchantId,
                                MerchantModels.MerchantEditModel editMerchantModel);

    Task<Result> UpdateMerchantOpeningHours(CorrelationId correlationId,
                                            Guid estateId,
                                            Guid merchantId,
                                            MerchantModels.MerchantOpeningHoursModel openingHoursModel);

    Task<Result> AddOperatorToMerchant(CorrelationId correlationId,
                                       Guid estateId,
                                       Guid merchantId,
                                       Guid operatorId,
                                       String? merchantNumber,
                                       String? terminalNumber);

    Task<Result> RemoveOperatorFromMerchant(CorrelationId correlationId,
                                            Guid estateId,
                                            Guid merchantId,
                                            Guid operatorId);

    Task<Result> AssignContractToMerchant(CorrelationId correlationId,
                                          Guid estateId,
                                          Guid merchantId,
                                          Guid contractId);

    Task<Result> RemoveContractFromMerchant(CorrelationId correlationId,
                                            Guid estateId,
                                            Guid merchantId,
                                            Guid contractId);

    Task<Result> AddMerchantDevice(CorrelationId correlationId,
                                   Guid estateId,
                                   Guid merchantId,
                                   String deviceIdentifier);

    Task<Result> SwapMerchantDevice(CorrelationId correlationId,
                                    Guid estateId,
                                    Guid merchantId,
                                    String originalDeviceIdentifier,
                                    String newDeviceIdentifier);

    Task<Result> MakeMerchantDeposit(CorrelationId correlationId,
                                     Guid estateId,
                                     Guid merchantId,
                                     MerchantModels.DepositModel depositModel);

    Task<Result<List<RecentMerchantsModel>>> GetRecentMerchants(CorrelationId correlationId, Guid estateId);

    Task<Result<TransactionModels.MerchantKpiModel>> GetMerchantKpis(CorrelationId correlationId, Guid estateId);

    Task<Result<List<MerchantModels.MerchantDropDownModel>>> GetMerchantsForDropDown(CorrelationId correlationId, Guid estateId);

    Task<Result<MerchantModels.MerchantScheduleModel>> GetMerchantSchedule(CorrelationId correlationId, Guid estateId, Guid merchantId, Int32 year);

    Task<Result> SaveMerchantSchedule(CorrelationId correlationId, Guid estateId, Guid merchantId, MerchantModels.MerchantScheduleModel scheduleModel);

    Task<Result<MerchantModels.MerchantOpeningHoursModel>> GetMerchantOpeningHours(CorrelationId correlationId, Guid estateId, Guid merchantId);
}

public class MerchantUIService : IMerchantUIService {
    private readonly IMediator Mediator;

    public MerchantUIService(IMediator mediator) {
        this.Mediator = mediator;
    }

    public async Task<Result<MerchantModels.MerchantModel>> GetMerchant(CorrelationId correlationId,
                                                                        Guid estateId,
                                                                        Guid merchantId) {
        MerchantQueries.GetMerchantQuery query = new(correlationId, estateId, merchantId);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var merchant = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(merchant);
    }

    public async Task<Result<List<MerchantModels.MerchantListModel>>> GetMerchants(CorrelationId correlationId,
                                                                                   Guid estateId,
                                                                                   String name,
                                                                                   String reference,
                                                                                   Int32? settlementSchedule,
                                                                                   String region,
                                                                                   String postCode) {
        MerchantQueries.GetMerchantsQuery query = new(correlationId, estateId, name, reference, settlementSchedule, region, postCode);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var merchantList = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(merchantList);
    }

    public async Task<Result<List<MerchantModels.MerchantOperatorModel>>> GetMerchantOperators(CorrelationId correlationId,
                                                                                               Guid estateId,
                                                                                               Guid merchantId) {
        MerchantQueries.GetMerchantOperatorsQuery query = new(correlationId, estateId, merchantId);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var merchantOperatorList = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(merchantOperatorList);
    }

    public async Task<Result<List<MerchantModels.MerchantContractModel>>> GetMerchantContracts(CorrelationId correlationId,
                                                                                               Guid estateId,
                                                                                               Guid merchantId) {
        MerchantQueries.GetMerchantContractsQuery query = new(correlationId, estateId, merchantId);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var merchantContractList = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(merchantContractList);
    }

    public async Task<Result<List<MerchantModels.MerchantDeviceModel>>> GetMerchantDevices(CorrelationId correlationId,
                                                                                           Guid estateId,
                                                                                           Guid merchantId) {
        MerchantQueries.GetMerchantDevicesQuery query = new(correlationId, estateId, merchantId);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var merchantDeviceList = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(merchantDeviceList);
    }

    public async Task<Result> CreateMerchant(CorrelationId correlationId,
                                             Guid estateId,
                                             Guid merchantId,
                                             MerchantModels.CreateMerchantModel createMerchantModel) {

        MerchantCommands.MerchantAddress address = new(Guid.NewGuid(), createMerchantModel.AddressLine1, createMerchantModel.Town, createMerchantModel.Region, createMerchantModel.PostCode, createMerchantModel.Country);
        MerchantCommands.MerchantContact contact = new(Guid.NewGuid(), createMerchantModel.ContactName, createMerchantModel.EmailAddress, createMerchantModel.PhoneNumber);
        MerchantCommands.CreateMerchantCommand command = new(correlationId, estateId, merchantId, createMerchantModel.MerchantName, createMerchantModel.SettlementSchedule, 
            address, contact);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> UpdateMerchant(CorrelationId correlationId,
                                             Guid estateId,
                                             Guid merchantId,
                                             MerchantModels.MerchantEditModel editMerchantModel) {
        MerchantCommands.MerchantAddress address = new(editMerchantModel.AddressId, editMerchantModel.AddressLine1, editMerchantModel.Town, editMerchantModel.Region, editMerchantModel.PostalCode, editMerchantModel.Country);
        MerchantCommands.MerchantContact contact = new(editMerchantModel.ContactId, editMerchantModel.ContactName, editMerchantModel.ContactEmailAddress, editMerchantModel.ContactPhoneNumber);

        MerchantCommands.UpdateMerchantCommand command = new(correlationId, estateId, merchantId, editMerchantModel.MerchantName, editMerchantModel.SettlementSchedule, 
            address,contact);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> UpdateMerchantOpeningHours(CorrelationId correlationId,
                                                         Guid estateId,
                                                         Guid merchantId,
                                                         MerchantModels.MerchantOpeningHoursModel openingHoursModel) {
        var opening = new MerchantCommands.MerchantOpeningHours(new MerchantCommands.OpeningHours(openingHoursModel.Sunday.Opening, openingHoursModel.Sunday.Closing),
                new MerchantCommands.OpeningHours(openingHoursModel.Monday.Opening, openingHoursModel.Monday.Closing),
                new MerchantCommands.OpeningHours(openingHoursModel.Tuesday.Opening, openingHoursModel.Tuesday.Closing),
                new MerchantCommands.OpeningHours(openingHoursModel.Wednesday.Opening, openingHoursModel.Wednesday.Closing),
                new MerchantCommands.OpeningHours(openingHoursModel.Thursday.Opening, openingHoursModel.Thursday.Closing),
                new MerchantCommands.OpeningHours(openingHoursModel.Friday.Opening, openingHoursModel.Friday.Closing),
                new MerchantCommands.OpeningHours(openingHoursModel.Saturday.Opening, openingHoursModel.Saturday.Closing)
            );


        MerchantCommands.UpdateMerchantOpeningHoursCommand command = new(correlationId, estateId, merchantId, opening);
        
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> AddOperatorToMerchant(CorrelationId correlationId,
                                                    Guid estateId,
                                                    Guid merchantId,
                                                    Guid operatorId,
                                                    String? merchantNumber,
                                                    String? terminalNumber) {
        MerchantCommands.AddOperatorToMerchantCommand command = new(correlationId, estateId, merchantId, operatorId, merchantNumber, terminalNumber);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> RemoveOperatorFromMerchant(CorrelationId correlationId,
                                                         Guid estateId,
                                                         Guid merchantId,
                                                         Guid operatorId) {
        MerchantCommands.RemoveOperatorFromMerchantCommand command = new(correlationId, estateId, merchantId, operatorId);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> AssignContractToMerchant(CorrelationId correlationId,
                                                       Guid estateId,
                                                       Guid merchantId,
                                                       Guid contractId) {
        MerchantCommands.AssignContractToMerchantCommand command = new(correlationId, estateId, merchantId, contractId);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> RemoveContractFromMerchant(CorrelationId correlationId,
                                                         Guid estateId,
                                                         Guid merchantId,
                                                         Guid contractId) {
        MerchantCommands.RemoveContractFromMerchantCommand command = new(correlationId, estateId, merchantId, contractId);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> AddMerchantDevice(CorrelationId correlationId,
                                                Guid estateId,
                                                Guid merchantId,
                                                String deviceIdentifier) {
        MerchantCommands.AddMerchantDeviceCommand command = new(correlationId, estateId, merchantId, deviceIdentifier);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> SwapMerchantDevice(CorrelationId correlationId,
                                                 Guid estateId,
                                                 Guid merchantId,
                                                 String originalDeviceIdentifier,
                                                 String newDeviceIdentifier) {
        MerchantCommands.SwapMerchantDeviceCommand command = new(correlationId, estateId, merchantId, originalDeviceIdentifier, newDeviceIdentifier);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> MakeMerchantDeposit(CorrelationId correlationId,
                                                  Guid estateId,
                                                  Guid merchantId,
                                                  MerchantModels.DepositModel depositModel) {
        MerchantCommands.MakeMerchantDepositCommand command = new(correlationId, estateId, merchantId, depositModel.Amount, depositModel.Date, depositModel.Reference);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result<List<RecentMerchantsModel>>> GetRecentMerchants(CorrelationId correlationId,
                                                                          Guid estateId) {
        MerchantQueries.GetRecentMerchantsQuery command = new(correlationId, estateId);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var recentMerchantsModels = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(recentMerchantsModels);
    }

    public async Task<Result<TransactionModels.MerchantKpiModel>> GetMerchantKpis(CorrelationId correlationId,
                                                                                  Guid estateId) {
        MerchantQueries.GetMerchantKpiQuery command = new(correlationId, estateId);
        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var merchantKpiModel = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(merchantKpiModel);
    }

    public async Task<Result<List<MerchantModels.MerchantDropDownModel>>> GetMerchantsForDropDown(CorrelationId correlationId,
                                                                               Guid estateId) {
        MerchantQueries.GetMerchantsForDropDownQuery query = new(correlationId, estateId);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var merchantList = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(merchantList);
    }

    public async Task<Result<MerchantModels.MerchantScheduleModel>> GetMerchantSchedule(CorrelationId correlationId,
                                                                                        Guid estateId,
                                                                                        Guid merchantId,
                                                                                        Int32 year) {
        MerchantQueries.GetMerchantScheduleQuery query = new(correlationId, estateId, merchantId, year);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var schedule = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(schedule);
    }

    public async Task<Result> SaveMerchantSchedule(CorrelationId correlationId,
                                                   Guid estateId,
                                                   Guid merchantId,
                                                   MerchantModels.MerchantScheduleModel scheduleModel) {
        Result<MerchantModels.MerchantScheduleModel> loadResult = await this.GetMerchantSchedule(correlationId, estateId, merchantId, scheduleModel.Year);
        if (!loadResult.IsSuccess() && !loadResult.GetErrors().Any(error => error.ErrorType == ErrorType.NotFound))
            return ResultHelpers.CreateFailure(loadResult);

        BusinessLogic.Models.MerchantModels.MerchantScheduleModel businessLogicModel = new() {
            Year = scheduleModel.Year,
            Months = scheduleModel.Months
                .OrderBy(month => month.Month)
                .Where(month => month.ClosedDays.Any())
                .Select(month => new BusinessLogic.Models.MerchantModels.MerchantScheduleMonthModel {
                    Month = month.Month,
                    ClosedDays = month.ClosedDays.OrderBy(day => day).ToList()
                }).ToList()
        };

        IRequest<Result> command;
        if (loadResult.GetErrors().Any(error => error.ErrorType == ErrorType.NotFound)) {
            command = new MerchantCommands.CreateMerchantScheduleCommand(correlationId, estateId, merchantId, businessLogicModel);
        }
        else {
            command = new MerchantCommands.UpdateMerchantScheduleCommand(correlationId, estateId, merchantId, businessLogicModel);
        }

        var result = await this.Mediator.Send(command);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);

        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result<MerchantOpeningHoursModel>> GetMerchantOpeningHours(CorrelationId correlationId,
                                                                                 Guid estateId,
                                                                                 Guid merchantId) {
        MerchantQueries.GetMerchantOpeningHoursQuery query = new(correlationId, estateId, merchantId);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var openingHours = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(openingHours);
    }
}
