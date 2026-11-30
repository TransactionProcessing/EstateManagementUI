using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;
using EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects;
using TransactionProcessor.DataTransferObjects.Requests.Estate;
using TransactionProcessor.DataTransferObjects.Responses.Estate;

namespace EstateManagementUI.BusinessLogic.Client {
    public partial interface IApiClient {
        Task<Result<EstateModels.EstateModel>> GetEstate(EstateQueries.GetEstateQuery request,
                                                         CancellationToken cancellationToken);

        Task<Result<List<OperatorModels.OperatorModel>>> GetEstateAssignedOperators(EstateQueries.GetAssignedOperatorsQuery request,
                                                                                    CancellationToken cancellationToken);

        Task<Result> RemoveEstateOperator(EstateCommands.RemoveOperatorFromEstateCommand request,
                                            CancellationToken cancellationToken);
        Task<Result> AddEstateOperator(EstateCommands.AddOperatorToEstateCommand request,
                                       CancellationToken cancellationToken);
    }

    public partial class ApiClient : IApiClient {

        public async Task<Result<EstateModels.EstateModel>> GetEstate(EstateQueries.GetEstateQuery request,
                                                                      CancellationToken cancellationToken) {
            // Get a token here 
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<Estate> apiResult = await this.EstateReportingApiClient.GetEstate(token.GetData(), request.EstateId, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            EstateModels.EstateModel estate = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(estate);
        }

        public async Task<Result<List<OperatorModels.OperatorModel>>> GetEstateAssignedOperators(EstateQueries.GetAssignedOperatorsQuery request,
                                                                                                 CancellationToken cancellationToken) {
            // Get a token here 
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<EstateOperator>> apiResult = await this.EstateReportingApiClient.GetEstateAssignedOperators(token.GetData(), request.EstateId, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<OperatorModels.OperatorModel> estateOperators = apiResult.GetData().ToOperator();

            return TransactionProcessing.UnionResults.Results.Ok(estateOperators);
        }

        public async Task<Result> RemoveEstateOperator(EstateCommands.RemoveOperatorFromEstateCommand request,
                                                       CancellationToken cancellationToken) {
            // Get a token here 
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result apiResult = await this.TransactionProcessorClient.RemoveOperatorFromEstate(token.GetData(), request.EstateId, request.OperatorId, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> AddEstateOperator(EstateCommands.AddOperatorToEstateCommand request,
                                                    CancellationToken cancellationToken)
        {
            // Get a token here 
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            AssignOperatorRequest assignOperatorRequest = new AssignOperatorRequest
            {
                OperatorId = request.OperatorId
            };

            Result apiResult = await this.TransactionProcessorClient.AssignOperatorToEstate(token.GetData(), request.EstateId, assignOperatorRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }
    }
}
