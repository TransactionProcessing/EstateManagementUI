using EstateManagementUI.BusinessLogic.Client;
using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BusinessLogic.RequestHandlers;

public class MerchantRequestHandler : IRequestHandler<MerchantQueries.GetMerchantsQuery, Result<List<MerchantModels.MerchantListModel>>>,
    IRequestHandler<MerchantQueries.GetMerchantQuery, Result<MerchantModels.MerchantModel>>,
    IRequestHandler<MerchantQueries.GetMerchantScheduleQuery, Result<MerchantModels.MerchantScheduleModel>>,
    IRequestHandler<MerchantCommands.AddMerchantDeviceCommand, Result>,
    IRequestHandler<MerchantCommands.AddOperatorToMerchantCommand, Result>,
    IRequestHandler<MerchantCommands.CreateMerchantCommand, Result>,
    IRequestHandler<MerchantCommands.CreateMerchantScheduleCommand, Result>,
    IRequestHandler<MerchantCommands.UpdateMerchantScheduleCommand, Result>,
    IRequestHandler<MerchantCommands.MakeMerchantDepositCommand, Result>,
    IRequestHandler<MerchantCommands.RemoveContractFromMerchantCommand, Result>,
    IRequestHandler<MerchantCommands.RemoveOperatorFromMerchantCommand, Result>,
    IRequestHandler<MerchantCommands.SwapMerchantDeviceCommand, Result>,
    IRequestHandler<MerchantCommands.UpdateMerchantCommand, Result>,
    IRequestHandler<MerchantCommands.UpdateMerchantOpeningHoursCommand, Result>,
    IRequestHandler<MerchantCommands.AssignContractToMerchantCommand, Result>,
    IRequestHandler<MerchantQueries.GetRecentMerchantsQuery, Result<List<MerchantModels.RecentMerchantsModel>>>,
    IRequestHandler<MerchantQueries.GetMerchantsForDropDownQuery, Result<List<MerchantModels.MerchantDropDownModel>>>,
    IRequestHandler<MerchantQueries.GetMerchantContractsQuery, Result<List<MerchantModels.MerchantContractModel>>>,
    IRequestHandler<MerchantQueries.GetMerchantOperatorsQuery, Result<List<MerchantModels.MerchantOperatorModel>>>,
    IRequestHandler<MerchantQueries.GetMerchantDevicesQuery, Result<List<MerchantModels.MerchantDeviceModel>>>,
    IRequestHandler<MerchantQueries.GetMerchantKpiQuery, Result<MerchantModels.MerchantKpiModel>>,
    IRequestHandler<MerchantQueries.GetMerchantOpeningHoursQuery, Result<MerchantModels.MerchantOpeningHoursModel>>
{

    private readonly IApiClient ApiClient;

    public MerchantRequestHandler(IApiClient apiClient)
    {
        this.ApiClient = apiClient;
    }

    public async Task<Result<List<MerchantModels.MerchantListModel>>> Handle(MerchantQueries.GetMerchantsQuery request,
                                                                             CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchants(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.AddMerchantDeviceCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.AddDeviceToMerchant(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.AddOperatorToMerchantCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.AddOperatorToMerchant(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.CreateMerchantCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.CreateMerchant(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.MakeMerchantDepositCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.MakeMerchantDeposit(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.RemoveContractFromMerchantCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.RemoveContractFromMerchant(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.RemoveOperatorFromMerchantCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.RemoveOperatorFromMerchant(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.SwapMerchantDeviceCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.SwapMerchantDevice(request, cancellationToken);
    }


    public async Task<Result> Handle(MerchantCommands.UpdateMerchantCommand request,
                                     CancellationToken cancellationToken) {
        Result updateMerchantResult = await this.ApiClient.UpdateMerchant(request, cancellationToken);
        if (!updateMerchantResult.IsSuccess())
            return ResultHelpers.CreateFailure(updateMerchantResult);

        Result updateMerchantAddressResult = await this.ApiClient.UpdateMerchantAddress(request, cancellationToken);
        if (!updateMerchantAddressResult.IsSuccess())
            return ResultHelpers.CreateFailure(updateMerchantAddressResult);
        Result updateMerchantContactResult = await this.ApiClient.UpdateMerchantContact(request, cancellationToken);
        if (!updateMerchantContactResult.IsSuccess())
            return ResultHelpers.CreateFailure(updateMerchantContactResult);

        return TransactionProcessing.UnionResults.Results.Ok();
    }

    public async Task<Result> Handle(MerchantCommands.UpdateMerchantOpeningHoursCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.UpdateMerchantOpeningHours(request, cancellationToken);
    }

    public async Task<Result<MerchantModels.MerchantModel>> Handle(MerchantQueries.GetMerchantQuery request,
                                                                   CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchant(request, cancellationToken);
    }

    public async Task<Result<MerchantModels.MerchantScheduleModel>> Handle(MerchantQueries.GetMerchantScheduleQuery request,
                                                                           CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchantSchedule(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.AssignContractToMerchantCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.AddContractToMerchant(request, cancellationToken);
    }

    public async Task<Result<List<MerchantModels.RecentMerchantsModel>>> Handle(MerchantQueries.GetRecentMerchantsQuery request,
                                                                                CancellationToken cancellationToken) {
        return await this.ApiClient.GetRecentMerchants(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.CreateMerchantScheduleCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.CreateMerchantSchedule(request, cancellationToken);
    }

    public async Task<Result<List<MerchantModels.MerchantDropDownModel>>> Handle(MerchantQueries.GetMerchantsForDropDownQuery request,
                                                                                 CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchants(request, cancellationToken);
    }

    public async Task<Result<List<MerchantModels.MerchantContractModel>>> Handle(MerchantQueries.GetMerchantContractsQuery request,
                                                                                 CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchantContracts(request, cancellationToken);
    }

    public async Task<Result<List<MerchantModels.MerchantOperatorModel>>> Handle(MerchantQueries.GetMerchantOperatorsQuery request,
                                                                                 CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchantOperators(request, cancellationToken);
    }

    public async Task<Result<List<MerchantModels.MerchantDeviceModel>>> Handle(MerchantQueries.GetMerchantDevicesQuery request,
                                                                               CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchantDevices(request, cancellationToken);
    }

    public async Task<Result<MerchantModels.MerchantKpiModel>> Handle(MerchantQueries.GetMerchantKpiQuery request,
                                                                      CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchantKpi(request, cancellationToken);
    }

    public async Task<Result<MerchantModels.MerchantOpeningHoursModel>> Handle(MerchantQueries.GetMerchantOpeningHoursQuery request,
                                                                               CancellationToken cancellationToken) {
        return await this.ApiClient.GetMerchantOpeningHours(request, cancellationToken);
    }

    public async Task<Result> Handle(MerchantCommands.UpdateMerchantScheduleCommand request,
                                     CancellationToken cancellationToken) {
        return await this.ApiClient.UpdateMerchantSchedule(request, cancellationToken);
    }
}
