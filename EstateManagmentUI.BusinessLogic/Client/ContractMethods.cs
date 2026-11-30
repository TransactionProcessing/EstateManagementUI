using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;
using System;
using System.Collections.Generic;
using System.Text;
using EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects;
using TransactionProcessor.DataTransferObjects.Requests.Contract;
using TransactionProcessor.DataTransferObjects.Responses.Contract;

namespace EstateManagementUI.BusinessLogic.Client {
    public partial interface IApiClient {
        Task<Result<List<ContractModels.RecentContractModel>>> GetRecentContracts(ContractQueries.GetRecentContractsQuery request,
                                                                                  CancellationToken cancellationToken);

        Task<Result<List<ContractModels.ContractDropDownModel>>> GetContracts(ContractQueries.GetContractsForDropDownQuery request,
                                                                              CancellationToken cancellationToken);
        Task<Result<List<ContractModels.ContractModel>>> GetContracts(ContractQueries.GetContractsQuery request,
                                                                      CancellationToken cancellationToken);
        Task<Result<ContractModels.ContractModel>> GetContract(ContractQueries.GetContractQuery request,
                                                               CancellationToken cancellationToken);

        Task<Result> CreateContract(ContractCommands.CreateContractCommand request,
                                    CancellationToken cancellationToken);
        Task<Result> AddProductToContract(ContractCommands.AddProductToContractCommand request,
                                    CancellationToken cancellationToken);
        Task<Result> AddTransactionFeeToProduct(ContractCommands.AddTransactionFeeToProductCommand request,
                                                           CancellationToken cancellationToken);
        Task<Result> RemoveTransactionFeeFromProduct(ContractCommands.RemoveTransactionFeeFromProductCommand request,
                                                     CancellationToken cancellationToken);

    }

    public partial class ApiClient : IApiClient {
        public async Task<Result<List<ContractModels.RecentContractModel>>> GetRecentContracts(ContractQueries.GetRecentContractsQuery request,
                                                                                               CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<Contract>> apiResult = await this.EstateReportingApiClient.GetRecentContracts(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<ContractModels.RecentContractModel> recentContractModels = apiResult.GetData().ToRecentContracts();

            return TransactionProcessing.UnionResults.Results.Ok(recentContractModels);
        }

        public async Task<Result<List<ContractModels.ContractDropDownModel>>> GetContracts(ContractQueries.GetContractsForDropDownQuery request,
                                                                                           CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<Contract>> apiResult = await this.EstateReportingApiClient.GetContracts(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<ContractModels.ContractDropDownModel> contractModels = apiResult.GetData().ToContractDropDown();

            return TransactionProcessing.UnionResults.Results.Ok(contractModels);
        }

        public async Task<Result<List<ContractModels.ContractModel>>> GetContracts(ContractQueries.GetContractsQuery request,
                                                                                   CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<Contract>> apiResult = await this.EstateReportingApiClient.GetContracts(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<ContractModels.ContractModel> contractModels = apiResult.GetData().ToContract();

            return TransactionProcessing.UnionResults.Results.Ok(contractModels);
        }

        public async Task<Result<ContractModels.ContractModel>> GetContract(ContractQueries.GetContractQuery request,
                                                                            CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<Contract> apiResult = await this.EstateReportingApiClient.GetContract(token.GetData(), request.EstateId, request.ContractId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            ContractModels.ContractModel contractModel = apiResult.GetData().ToContract();

            return TransactionProcessing.UnionResults.Results.Ok(contractModel);
        }

        public async Task<Result> CreateContract(ContractCommands.CreateContractCommand request,
                                                 CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiRequest = new CreateContractRequest() { Description = request.Description, OperatorId = request.OperatorId };

            var apiResult = await this.TransactionProcessorClient.CreateContract(token.GetData(), request.EstateId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> AddProductToContract(ContractCommands.AddProductToContractCommand request,
                                                       CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiRequest = new AddProductToContractRequest() { ProductType = ProductType.NotSet, Value = request.Value, DisplayText = request.DisplayText, ProductName = request.ProductName};

            var apiResult = await this.TransactionProcessorClient.AddProductToContract(token.GetData(), request.EstateId, request.ContractId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }

        public async Task<Result> AddTransactionFeeToProduct(ContractCommands.AddTransactionFeeToProductCommand request,
                                                             CancellationToken cancellationToken) {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiRequest = new AddTransactionFeeForProductToContractRequest() { Value = request.Value, 
                CalculationType = Enum.Parse<CalculationType>(request.CalculationType), Description = request.Description, 
                FeeType = Enum.Parse<FeeType>(request.FeeType)};

            var apiResult = await this.TransactionProcessorClient.AddTransactionFeeForProductToContract(token.GetData(), request.EstateId, request.ContractId, request.ProductId, apiRequest, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }
        public async Task<Result> RemoveTransactionFeeFromProduct(ContractCommands.RemoveTransactionFeeFromProductCommand request,
                                                                  CancellationToken cancellationToken)
        {
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.TransactionProcessorClient.DisableTransactionFeeForProduct(token.GetData(), request.EstateId, request.ContractId, request.ProductId, request.FeeId, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            return TransactionProcessing.UnionResults.Results.Ok();
        }
    }
}
