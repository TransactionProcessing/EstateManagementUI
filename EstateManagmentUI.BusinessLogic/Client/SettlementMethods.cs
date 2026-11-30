using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BusinessLogic.Client
{
    public partial interface IApiClient
    {
        Task<Result<TodaysSettlementModel>> GetTodaysSettlement(SettlementQueries.GetTodaysSettlementQuery request, CancellationToken cancellationToken);
    }

    public partial class ApiClient {
        public async Task<Result<TodaysSettlementModel>> GetTodaysSettlement(SettlementQueries.GetTodaysSettlementQuery request,
                                                                             CancellationToken cancellationToken) {
            // Get a token here 
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetTodaysSettlement(token.GetData(), request.EstateId, request.ComparisonDate, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            TodaysSettlementModel todaysSettlementModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(todaysSettlementModel);
        }
    }
}
