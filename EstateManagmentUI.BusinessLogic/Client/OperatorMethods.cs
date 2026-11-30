using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;
using System;
using System.Collections.Generic;
using System.Text;
using TransactionProcessor.DataTransferObjects.Requests.Operator;

namespace EstateManagementUI.BusinessLogic.Client
{
    public partial interface IApiClient
    {
        Task<Result<List<OperatorModels.OperatorModel>>> GetOperators(OperatorQueries.GetOperatorsQuery request,
                                                                      CancellationToken cancellationToken);

        Task<Result<List<OperatorModels.OperatorDropDownModel>>> GetOperators(OperatorQueries.GetOperatorsForDropDownQuery request,
                                                                              CancellationToken cancellationToken);

        Task<Result<OperatorModels.OperatorModel>> GetOperator(OperatorQueries.GetOperatorQuery request,
                                                               CancellationToken cancellationToken);

        Task<Result> UpdateOperator(OperatorCommands.UpdateOperatorCommand request,
                                                CancellationToken cancellationToken);

        Task<Result> CreateOperator(OperatorCommands.CreateOperatorCommand request,
                                    CancellationToken cancellationToken);
    }

    public partial class ApiClient : IApiClient {
        public async Task<Result<List<OperatorModels.OperatorModel>>> GetOperators(OperatorQueries.GetOperatorsQuery request,
                                                                                   CancellationToken cancellationToken) {
            // Get a token here 
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetOperators(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<OperatorModels.OperatorModel> operatorModels = apiResult.GetData().ToOperator();

            return TransactionProcessing.UnionResults.Results.Ok(operatorModels);
        }

        public async Task<Result<List<OperatorModels.OperatorDropDownModel>>> GetOperators(OperatorQueries.GetOperatorsForDropDownQuery request,
                                                                                           CancellationToken cancellationToken)
        {
            // Get a token here 
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetOperators(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<OperatorModels.OperatorDropDownModel> operatorModels = apiResult.GetData().ToOperatorDropDown();

            return TransactionProcessing.UnionResults.Results.Ok(operatorModels);
        }

        public async Task<Result<OperatorModels.OperatorModel>> GetOperator(OperatorQueries.GetOperatorQuery request,
                                                                            CancellationToken cancellationToken)
        {
            // Get a token here 
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetOperator(token.GetData(), request.EstateId, request.OperatorId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            OperatorModels.OperatorModel operatorModels = apiResult.GetData().ToOperator();

            return TransactionProcessing.UnionResults.Results.Ok(operatorModels);
        }

        public async Task<Result> UpdateOperator(OperatorCommands.UpdateOperatorCommand request,
                                                 CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiRequest = new UpdateOperatorRequest() { Name= request.Name, RequireCustomMerchantNumber = request.RequireCustomMerchantNumber, RequireCustomTerminalNumber = request.RequireCustomTerminalNumber};

            var apiResult = await this.TransactionProcessorClient.UpdateOperator(token.GetData(), request.EstateId, request.OperatorId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> CreateOperator(OperatorCommands.CreateOperatorCommand request,
                                                 CancellationToken cancellationToken)
        {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiRequest = new CreateOperatorRequest() { Name = request.Name, RequireCustomMerchantNumber = request.RequireCustomMerchantNumber, RequireCustomTerminalNumber = request.RequireCustomTerminalNumber };

            var apiResult = await this.TransactionProcessorClient.CreateOperator(token.GetData(), request.EstateId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }
    }
}
