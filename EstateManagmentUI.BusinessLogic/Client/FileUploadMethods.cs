using EstateManagementUI.BusinessLogic.BackendAPI.DataTransferObjects;
using FileProcessor.Client;
using FileProcessor.DataTransferObjects;
using TransactionProcessing.Shared.General;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BusinessLogic.Client
{
    public partial interface IApiClient
    {
        Task<Result<List<FileProcessor.Models.FileProfile>>> GetFileProfiles(CancellationToken cancellationToken = default);

        Task<Result<Guid>> UploadFileAsync(Guid estateId,
                                           Guid merchantId,
                                           Guid userId,
                                           Guid fileProfileId,
                                           Stream fileStream,
                                           string fileName,
                                           CancellationToken cancellationToken = default);
    }

    public partial class ApiClient
    {
        public async Task<Result<List<FileProcessor.Models.FileProfile>>> GetFileProfiles(CancellationToken cancellationToken = default)
        {
            Result<string> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
            {
                return ResultHelpers.CreateFailure(token);
            }

            Result<List<FileProcessor.Models.FileProfile>> result = await this.FileProcessorClient.GetFileProfiles(token.GetData(), cancellationToken);
            if (!result.IsSuccess())
            {
                return ResultHelpers.CreateFailure(result);
            }

            return TransactionProcessing.UnionResults.Results.Ok(result.GetData());
        }

        public async Task<Result<Guid>> UploadFileAsync(Guid estateId,
                                                        Guid merchantId,
                                                        Guid userId,
                                                        Guid fileProfileId,
                                                        Stream fileStream,
                                                        string fileName,
                                                        CancellationToken cancellationToken = default)
        {
            if (fileStream == null)
            {
                return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "A file stream is required.");
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                return new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "A file name is required.");
            }

            Result<string> token = await this.GetUserToken(cancellationToken);
            if (!token.IsSuccess())
            {
                return ResultHelpers.CreateFailure(token);
            }

            byte[] fileBytes;
            using (MemoryStream memoryStream = new())
            {
                await fileStream.CopyToAsync(memoryStream, cancellationToken);
                fileBytes = memoryStream.ToArray();
            }

            UploadFileRequest request = new()
            {
                FileId = Guid.NewGuid(),
                EstateId = estateId,
                MerchantId = merchantId,
                UserId = userId,
                FileProfileId = fileProfileId,
                UploadDateTime = DateTime.UtcNow
            };

            Result<Guid> result = await this.FileProcessorClient.UploadFile(token.GetData(), fileName, fileBytes, request, cancellationToken);
            if (!result.IsSuccess())
            {
                return ResultHelpers.CreateFailure(result);
            }

            return TransactionProcessing.UnionResults.Results.Ok(result.GetData());
        }
    }
}
