using EstateManagementUI.BusinessLogic.Client;
using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.RequestHandlers;
using EstateManagementUI.BusinessLogic.Requests;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BlazorServer.Tests.RequestHandlers;

public class EstateRequestHandlerTests
{
    private readonly IApiClientImposter _mockApiClient;
    private readonly EstateRequestHandler _handler;

    public EstateRequestHandlerTests()
    {
        _mockApiClient = new IApiClientImposter();
        _handler = new EstateRequestHandler(_mockApiClient.Instance());
    }

    [Fact]
    public async Task Handle_GetEstateQuery_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var estateId = Guid.NewGuid();
        var query = new EstateQueries.GetEstateQuery(CorrelationIdHelper.New(), estateId);
        var estateModel = new EstateModels.EstateModel
        {
            EstateId = estateId,
            EstateName = "Test Estate"
        };

        _mockApiClient
            .GetEstate(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(estateModel));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();
        result.GetData().ShouldNotBeNull();
        result.GetData()!.EstateId.ShouldBe(estateId);
        result.GetData().EstateName.ShouldBe("Test Estate");

        _mockApiClient.GetEstate(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetEstateQuery_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var query = new EstateQueries.GetEstateQuery(CorrelationIdHelper.New(), Guid.NewGuid());

        _mockApiClient
            .GetEstate(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.GetEstate(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_AddOperatorToEstateCommand_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var command = new EstateCommands.AddOperatorToEstateCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid());

        _mockApiClient
            .AddEstateOperator(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();

        _mockApiClient.AddEstateOperator(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_AddOperatorToEstateCommand_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var command = new EstateCommands.AddOperatorToEstateCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid());

        _mockApiClient
            .AddEstateOperator(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.AddEstateOperator(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_RemoveOperatorFromEstateCommand_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var command = new EstateCommands.RemoveOperatorFromEstateCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid());

        _mockApiClient
            .RemoveEstateOperator(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();

        _mockApiClient.RemoveEstateOperator(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_RemoveOperatorFromEstateCommand_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var command = new EstateCommands.RemoveOperatorFromEstateCommand(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid());

        _mockApiClient
            .RemoveEstateOperator(command, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.RemoveEstateOperator(command, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetAssignedOperatorsQuery_ReturnsSuccess_WhenApiClientSucceeds()
    {
        // Arrange
        var estateId = Guid.NewGuid();
        var query = new EstateQueries.GetAssignedOperatorsQuery(CorrelationIdHelper.New(), estateId);
        var operators = new List<OperatorModels.OperatorModel>
        {
            new() { OperatorId = Guid.NewGuid(), Name = "Operator 1" },
            new() { OperatorId = Guid.NewGuid(), Name = "Operator 2" }
        };

        _mockApiClient
            .GetEstateAssignedOperators(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeTrue();
        result.GetData().ShouldNotBeNull();
        result.GetData()!.Count.ShouldBe(2);
        result.GetData()[0].Name.ShouldBe("Operator 1");
        result.GetData()[1].Name.ShouldBe("Operator 2");

        _mockApiClient.GetEstateAssignedOperators(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }

    [Fact]
    public async Task Handle_GetAssignedOperatorsQuery_ReturnsFailure_WhenApiClientFails()
    {
        // Arrange
        var query = new EstateQueries.GetAssignedOperatorsQuery(CorrelationIdHelper.New(), Guid.NewGuid());

        _mockApiClient
            .GetEstateAssignedOperators(query, Arg<CancellationToken>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "api error"));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.IsSuccess().ShouldBeFalse();

        _mockApiClient.GetEstateAssignedOperators(query, Arg<CancellationToken>.Any()).Called(Count.Once());
    }
}
