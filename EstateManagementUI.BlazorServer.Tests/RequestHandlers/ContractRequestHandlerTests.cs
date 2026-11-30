using EstateManagementUI.BusinessLogic.Client;
using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.RequestHandlers;
using EstateManagementUI.BusinessLogic.Requests;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BlazorServer.Tests.RequestHandlers;

public class ContractRequestHandlerTests
{
    private readonly IApiClientImposter _mockApiClient;
    private readonly ContractRequestHandler _handler;

    public ContractRequestHandlerTests()
    {
        _mockApiClient = new IApiClientImposter();
        _handler = new ContractRequestHandler(_mockApiClient.Instance());
    }

    [Fact]
    public async Task Handle_GetContractsQuery_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var estateId = Guid.NewGuid();
        var query = new ContractQueries.GetContractsQuery(CorrelationIdHelper.New(), estateId);
        var contracts = new List<ContractModels.ContractModel>
        {
            new() { ContractId = Guid.NewGuid(), Description = "Contract 1", OperatorName = "Operator 1" },
            new() { ContractId = Guid.NewGuid(), Description = "Contract 2", OperatorName = "Operator 2" }
        };

        _mockApiClient
            .GetContracts(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contracts));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();
        result.GetData().ShouldNotBeNull();
        result.GetData()!.Count.ShouldBe(2);

        _mockApiClient.GetContracts(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetContractsQuery_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var query = new ContractQueries.GetContractsQuery(CorrelationIdHelper.New(), Guid.NewGuid());

        _mockApiClient
            .GetContracts(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.GetContracts(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetContractQuery_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var estateId = Guid.NewGuid();
        var contractId = Guid.NewGuid();
        var query = new ContractQueries.GetContractQuery(CorrelationIdHelper.New(), estateId, contractId);
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Contract 1",
            OperatorName = "Operator 1"
        };

        _mockApiClient
            .GetContract(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();
        result.GetData().ShouldNotBeNull();
        result.GetData()!.ContractId.ShouldBe(contractId);

        _mockApiClient.GetContract(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetContractQuery_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var query = new ContractQueries.GetContractQuery(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid());

        _mockApiClient
            .GetContract(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.GetContract(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_CreateContractCommand_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var command = new ContractCommands.CreateContractCommand(CorrelationIdHelper.New(), Guid.NewGuid(), "Test Contract", Guid.NewGuid());

        _mockApiClient
            .CreateContract(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();

        _mockApiClient.CreateContract(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_CreateContractCommand_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var command = new ContractCommands.CreateContractCommand(CorrelationIdHelper.New(), Guid.NewGuid(), "Test Contract", Guid.NewGuid());

        _mockApiClient
            .CreateContract(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.CreateContract(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_AddProductToContractCommand_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var command = new ContractCommands.AddProductToContractCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), "Product 1", "Product Display", 9.99m);

        _mockApiClient
            .AddProductToContract(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();

        _mockApiClient.AddProductToContract(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_AddProductToContractCommand_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var command = new ContractCommands.AddProductToContractCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), "Product 1", "Product Display", 9.99m);

        _mockApiClient
            .AddProductToContract(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.AddProductToContract(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_AddTransactionFeeToProductCommand_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var command = new ContractCommands.AddTransactionFeeToProductCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Fee Description", 1.50m, "Fixed", "Merchant");

        _mockApiClient
            .AddTransactionFeeToProduct(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();

        _mockApiClient.AddTransactionFeeToProduct(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_AddTransactionFeeToProductCommand_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var command = new ContractCommands.AddTransactionFeeToProductCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Fee Description", 1.50m, "Fixed", "Merchant");

        _mockApiClient
            .AddTransactionFeeToProduct(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.AddTransactionFeeToProduct(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_RemoveTransactionFeeFromProductCommand_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var command = new ContractCommands.RemoveTransactionFeeFromProductCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        _mockApiClient
            .RemoveTransactionFeeFromProduct(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();

        _mockApiClient.RemoveTransactionFeeFromProduct(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_RemoveTransactionFeeFromProductCommand_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var command = new ContractCommands.RemoveTransactionFeeFromProductCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        _mockApiClient
            .RemoveTransactionFeeFromProduct(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.RemoveTransactionFeeFromProduct(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetRecentContractsQuery_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var estateId = Guid.NewGuid();
        var query = new ContractQueries.GetRecentContractsQuery(CorrelationIdHelper.New(), estateId);
        var recentContracts = new List<ContractModels.RecentContractModel>
        {
            new() { ContractId = Guid.NewGuid(), Description = "Contract 1", OperatorName = "Operator 1" }
        };

        _mockApiClient
            .GetRecentContracts(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(recentContracts));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();
        result.GetData().ShouldNotBeNull();
        result.GetData()!.Count.ShouldBe(1);

        _mockApiClient.GetRecentContracts(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetRecentContractsQuery_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var query = new ContractQueries.GetRecentContractsQuery(CorrelationIdHelper.New(), Guid.NewGuid());

        _mockApiClient
            .GetRecentContracts(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.GetRecentContracts(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetContractsForDropDownQuery_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var estateId = Guid.NewGuid();
        var query = new ContractQueries.GetContractsForDropDownQuery(CorrelationIdHelper.New(), estateId);
        var dropDownContracts = new List<ContractModels.ContractDropDownModel>
        {
            new() { ContractId = Guid.NewGuid(), Description = "Contract 1", OperatorName = "Operator 1" },
            new() { ContractId = Guid.NewGuid(), Description = "Contract 2", OperatorName = "Operator 2" }
        };

        _mockApiClient
            .GetContracts(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(dropDownContracts));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();
        result.GetData().ShouldNotBeNull();
        result.GetData()!.Count.ShouldBe(2);

        _mockApiClient.GetContracts(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetContractsForDropDownQuery_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var query = new ContractQueries.GetContractsForDropDownQuery(CorrelationIdHelper.New(), Guid.NewGuid());

        _mockApiClient
            .GetContracts(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.GetContracts(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }
}
