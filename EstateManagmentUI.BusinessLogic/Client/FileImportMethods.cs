using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BusinessLogic.Client {
    public partial interface IApiClient {
        Task<Result<List<FileProcessingModels.FileImportLogDetailsModel>>> GetFileImportLogsList(FileProcessingQueries.GetFileImportLogsListQuery query,
                                                                                                 CancellationToken cancellationToken);
         Task<Result<FileProcessingModels.FileImportLogDetailsModel>> GetFileImportLog(FileProcessingQueries.GetFileImportLogQuery query,
                                                                                       CancellationToken cancellationToken);
    }

    public partial class ApiClient : IApiClient {
        public async Task<Result<List<FileProcessingModels.FileImportLogDetailsModel>>> GetFileImportLogsList(FileProcessingQueries.GetFileImportLogsListQuery query,
                                                                                                        CancellationToken cancellationToken) {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<List<BackendAPI.FileImportLog>> apiResult = await this.EstateReportingApiClient.GetFileImportLogsList(token.GetData(), query.EstateId, query.MerchantId , query.StartDate, query.EndDate, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);

            List<FileProcessingModels.FileImportLogDetailsModel> fileImportLogList = apiResult.GetData().ToFileImportLogList();

            return TransactionProcessing.UnionResults.Results.Ok(fileImportLogList);

        }

        public async Task<Result<FileProcessingModels.FileImportLogDetailsModel>> GetFileImportLog(FileProcessingQueries.GetFileImportLogQuery query,
                                                                                                   CancellationToken cancellationToken)
        {
            Result<String> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
                return ResultHelpers.CreateFailure(token);

            Result<BackendAPI.FileImportLog> apiResult = await this.EstateReportingApiClient.GetFileImportLog(token.GetData(), query.EstateId, null, query.FileImportLogId, cancellationToken);
            if (!apiResult.IsSuccess())
                return ResultHelpers.CreateFailure(apiResult);
            
            FileProcessingModels.FileImportLogDetailsModel fileImportLog = apiResult.GetData().ToFileImportLog();

            return TransactionProcessing.UnionResults.Results.Ok(fileImportLog);
        }
    }
}
