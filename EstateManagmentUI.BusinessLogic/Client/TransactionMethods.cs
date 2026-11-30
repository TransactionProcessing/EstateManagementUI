using EstateManagementUI.BusinessLogic.Models;
using TransactionProcessing.UnionResults;
using System;
using System.Collections.Generic;
using System.Text;
using EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects;
using EstateManagementUI.BusinessLogic.Requests;

namespace EstateManagementUI.BusinessLogic.Client
{
    public partial interface IApiClient
    {
        Task<Result<TodaysSalesModel>> GetTodaysSales(TransactionQueries.GetTodaysSalesQuery request, CancellationToken cancellationToken);
        Task<Result<TodaysSalesModel>> GetTodaysFailedSales(TransactionQueries.GetTodaysFailedSalesQuery request, CancellationToken cancellationToken);
        Task<Result<TransactionModels.TransactionDetailReportResponse>> GetTransactionDetailReport(TransactionQueries.GetTransactionDetailQuery request, CancellationToken cancellationToken);
        Task<Result<TransactionModels.TransactionSummaryByMerchantResponse>> GetMerchantTransactionSummary(TransactionQueries.GetMerchantTransactionSummaryQuery request, CancellationToken cancellationToken);
        Task<Result<TransactionModels.TransactionSummaryByOperatorResponse>> GetOperatorTransactionSummary(TransactionQueries.GetOperatorTransactionSummaryQuery request, CancellationToken cancellationToken);
        Task<Result<TransactionModels.ProductPerformanceResponse>> GetProductPerformance(TransactionQueries.GetProductPerformanceQuery request, CancellationToken cancellationToken);
        Task<Result<List<TransactionModels.TodaysSalesByHourModel>>> GetTodaysSalesByHour(TransactionQueries.GetTodaysSalesByHourQuery request, CancellationToken cancellationToken);
    }

    public partial class ApiClient : IApiClient {
        public async Task<Result<TodaysSalesModel>> GetTodaysSales(TransactionQueries.GetTodaysSalesQuery request,
                                                                   CancellationToken cancellationToken) {
            // Get a token here 
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetTodaysSales(token.GetData(), request.EstateId, 0, 0, request.ComparisonDate, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            TodaysSalesModel todaysSalesModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(todaysSalesModel);
        }

        public async Task<Result<TodaysSalesModel>> GetTodaysFailedSales(TransactionQueries.GetTodaysFailedSalesQuery request,
                                                                         CancellationToken cancellationToken)
        {
            // Get a token here 
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<TodaysSales> apiResult = await this.EstateReportingApiClient.GetTodaysFailedSales(token.GetData(), request.EstateId, 0, 0, request.ResponseCode, request.ComparisonDate, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            TodaysSalesModel todaysSalesModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(todaysSalesModel);
        }

        public async Task<Result<TransactionModels.TransactionDetailReportResponse>> GetTransactionDetailReport(TransactionQueries.GetTransactionDetailQuery request,
                                                                                                                CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            TransactionDetailReportRequest apiRequest = new TransactionDetailReportRequest {
                EndDate = request.EndDate,
                StartDate = request.StartDate,
                Merchants = request.MerchantIds,
                Operators = request.OperatorIds,
                Products = request.ProductIds
            };

            Result<TransactionDetailReportResponse> apiResult = await this.EstateReportingApiClient.GetTransactionDetailReport(token.GetData(), request.EstateId, apiRequest, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            TransactionModels.TransactionDetailReportResponse transactionDetailReportResponseModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(transactionDetailReportResponseModel);
        }

        public async Task<Result<TransactionModels.TransactionSummaryByMerchantResponse>> GetMerchantTransactionSummary(TransactionQueries.GetMerchantTransactionSummaryQuery request,
                                                                                                                   CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            TransactionSummaryByMerchantRequest apiRequest = new TransactionSummaryByMerchantRequest
            {
                EndDate = request.EndDate,
                StartDate = request.StartDate,
                Merchants = request.MerchantId.HasValue switch {
                    true => [request.MerchantId.Value],
                    _ => null
                },
                Operators = request.OperatorId.HasValue switch
                {
                    true => [request.OperatorId.Value],
                    _ => null
                }
            };

            Result<TransactionSummaryByMerchantResponse> apiResult = await this.EstateReportingApiClient.GetMerchantTransactionSummary(token.GetData(), request.EstateId, apiRequest, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            TransactionModels.TransactionSummaryByMerchantResponse transactionSummaryByMerchantResponseModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(transactionSummaryByMerchantResponseModel);
        }

        public async Task<Result<TransactionModels.TransactionSummaryByOperatorResponse>> GetOperatorTransactionSummary(TransactionQueries.GetOperatorTransactionSummaryQuery request,
                                                                                                                        CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            TransactionSummaryByOperatorRequest apiRequest = new TransactionSummaryByOperatorRequest
            {
                EndDate = request.EndDate,
                StartDate = request.StartDate,
                Merchants = request.MerchantId.HasValue switch
                {
                    true => [request.MerchantId.Value],
                    _ => null
                },
                Operators = request.OperatorId.HasValue switch
                {
                    true => [request.OperatorId.Value],
                    _ => null
                }
            };

            Result<TransactionSummaryByOperatorResponse> apiResult = await this.EstateReportingApiClient.GetOperatorTransactionSummary(token.GetData(), request.EstateId, apiRequest, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            TransactionModels.TransactionSummaryByOperatorResponse transactionSummaryByOperatorResponseModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(transactionSummaryByOperatorResponseModel);
        }

        public async Task<Result<TransactionModels.ProductPerformanceResponse>> GetProductPerformance(TransactionQueries.GetProductPerformanceQuery request,
                                                                                                      CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<ProductPerformanceResponse> apiResult = await this.EstateReportingApiClient.GetProductPerformance(token.GetData(), request.EstateId, request.StartDate, request.EndDate, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            TransactionModels.ProductPerformanceResponse productPerformanceResponseModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(productPerformanceResponseModel);
        }

        public async Task<Result<List<TransactionModels.TodaysSalesByHourModel>>> GetTodaysSalesByHour(TransactionQueries.GetTodaysSalesByHourQuery request,
                                                                                                        CancellationToken cancellationToken) {
            // Get a token here 
            var token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            var apiResult = await this.EstateReportingApiClient.GetTodaysSalesByHour(token.GetData(), request.EstateId, request.ComparisonDate, cancellationToken);

            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<TransactionModels.TodaysSalesByHourModel> todaysSalesByHourModel = APIModelFactory.ConvertFrom(apiResult.GetData());

            return TransactionProcessing.UnionResults.Results.Ok(todaysSalesByHourModel);
        }
    }
}
