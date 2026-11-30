using EstateManagementUI.BusinessLogic.BackendAPI;
using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using SecurityService.Client;
using TransactionProcessing.UnionResults;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects;
using FileProcessor.Client;
using SecurityService.DataTransferObjects;
using TransactionProcessing.Shared.General;
using TransactionProcessor.Client;

namespace EstateManagementUI.BusinessLogic.Client
{
    public partial interface IApiClient {
        Task<Result<List<ComparisonDateModel>>> GetComparisonDates(DateQueries.GetComparisonDatesQuery request,
                                                                   CancellationToken cancellationToken);
    }

    public partial class ApiClient : IApiClient {
        private readonly IEstateReportingApiClient EstateReportingApiClient;
        private readonly ISecurityServiceClient SecurityServiceClient;
        private readonly IUserAccessTokenProvider UserAccessTokenProvider;
        private readonly ITransactionProcessorClient TransactionProcessorClient;
        private readonly IFileProcessorClient FileProcessorClient;

        public ApiClient(IEstateReportingApiClient estateReportingApiClient, 
                         ISecurityServiceClient securityServiceClient,
                         IUserAccessTokenProvider userAccessTokenProvider,
                         ITransactionProcessorClient transactionProcessorClient,
                         IFileProcessorClient fileProcessorClient) {
            this.EstateReportingApiClient = estateReportingApiClient;
            this.SecurityServiceClient = securityServiceClient;
            this.UserAccessTokenProvider = userAccessTokenProvider;
            this.TransactionProcessorClient = transactionProcessorClient;
            this.FileProcessorClient = fileProcessorClient;
        }
        public async Task<Result<List<ComparisonDateModel>>> GetComparisonDates(DateQueries.GetComparisonDatesQuery request,
                                                                                CancellationToken cancellationToken) {

            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);
            Result<List<ComparisonDate>> apiResult = await this.EstateReportingApiClient.GetComparisonDates(token.GetData(), request.EstateId, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<ComparisonDateModel> comparisonDates = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(comparisonDates);
        }

        private async Task<Result<String>> GetUserToken(CancellationToken cancellationToken) {
            return await this.UserAccessTokenProvider.GetAccessTokenAsync(cancellationToken);
        }
    }
}
