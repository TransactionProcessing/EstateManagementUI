    using EstateManagementUI.BlazorServer.UIServices;
    using EstateManagementUI.BusinessLogic.Requests;
    using MediatR;
    using Imposter.Abstractions;
    using Shouldly;
    using TransactionProcessing.UnionResults;

    namespace EstateManagementUI.BlazorServer.Tests.UIServices;

    public class OperatorUIServiceTests
    {
        private readonly IMediatorImposter _mockMediator;
        private readonly OperatorUIService _service;

        public OperatorUIServiceTests()
        {
            _mockMediator = new IMediatorImposter();
            _service = new OperatorUIService(_mockMediator.Instance());
        }

        [Fact]
        public async Task GetOperators_ReturnsMappedList_WhenMediatorSucceeds()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var correlationId = CorrelationIdHelper.New();

            var bizOperators = new List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>
            {
                new() { OperatorId = Guid.NewGuid(), Name = "OpA", RequireCustomMerchantNumber = true, RequireCustomTerminalNumber = false }
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(bizOperators));

            // Act
            var result = await _service.GetOperators(correlationId, estateId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            result.GetData().ShouldNotBeNull();
            result.GetData()!.Count.ShouldBe(1);
            var mapped = result.GetData().First();
            mapped.OperatorId.ShouldBe(bizOperators[0].OperatorId);
            mapped.Name.ShouldBe("OpA");
            mapped.RequireCustomMerchantNumber.ShouldBeTrue();
            mapped.RequireCustomTerminalNumber.ShouldBeFalse();
        }

        [Fact]
        public async Task GetOperators_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "failure"));

            // Act
            var result = await _service.GetOperators(CorrelationIdHelper.New(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task GetOperator_ReturnsMappedModel_WhenMediatorSucceeds()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var correlationId = CorrelationIdHelper.New();
            var operatorId = Guid.NewGuid();

            var bizOperator = new EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel
            {
                OperatorId = operatorId,
                Name = "OpDetail",
                RequireCustomMerchantNumber = false,
                RequireCustomTerminalNumber = true
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(bizOperator));

            // Act
            var result = await _service.GetOperator(correlationId, estateId, operatorId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            var model = result.GetData()!;
            model.OperatorId.ShouldBe(operatorId);
            model.Name.ShouldBe("OpDetail");
            model.RequireCustomMerchantNumber.ShouldBeFalse();
            model.RequireCustomTerminalNumber.ShouldBeTrue();
        }

        [Fact]
        public async Task GetOperator_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorModel>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "not found"));

            // Act
            var result = await _service.GetOperator(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task UpdateOperator_CallsMediatorWithCorrectCommand_AndReturnsResult()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var correlationId = CorrelationIdHelper.New();
            var operatorId = Guid.NewGuid();

            var editModel = new EstateManagementUI.BlazorServer.Models.OperatorModels.EditOperatorModel
            {
                OperatorName = "UpdatedName",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

            // Act
            var result = await _service.UpdateOperator(correlationId, estateId, operatorId, editModel);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Is(c =>
                ((dynamic)c).EstateId == estateId &&
                ((dynamic)c).OperatorId == operatorId &&
                ((dynamic)c).Name == editModel.OperatorName &&
                ((dynamic)c).RequireCustomMerchantNumber == editModel.RequireCustomMerchantNumber &&
                ((dynamic)c).RequireCustomTerminalNumber == editModel.RequireCustomTerminalNumber
            ), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task CreateOperator_CallsMediatorWithCorrectCommand_AndReturnsResult()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var correlationId = CorrelationIdHelper.New();

            var createModel = new EstateManagementUI.BlazorServer.Models.OperatorModels.CreateOperatorModel
            {
                OperatorName = "NewOperator",
                RequireCustomMerchantNumber = false,
                RequireCustomTerminalNumber = true
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

            // Act
            var result = await _service.CreateOperator(correlationId, estateId, createModel);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Is(c =>
                ((dynamic)c).EstateId == estateId &&
                ((dynamic)c).Name == createModel.OperatorName &&
                ((dynamic)c).RequireCustomMerchantNumber == createModel.RequireCustomMerchantNumber &&
                ((dynamic)c).RequireCustomTerminalNumber == createModel.RequireCustomTerminalNumber
            ), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task CreateOperator_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

            // Act
            var result = await _service.CreateOperator(CorrelationIdHelper.New(), Guid.NewGuid(), new EstateManagementUI.BlazorServer.Models.OperatorModels.CreateOperatorModel { OperatorName = "x" });

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task GetOperatorsForDropDown_ReturnsMappedList_WhenMediatorSucceeds()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var bizList = new List<BusinessLogic.Models.OperatorModels.OperatorDropDownModel>
            {
                new() { OperatorId = Guid.NewGuid(), OperatorName = "Op1" }
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(bizList));

            // Act
            var result = await _service.GetOperatorsForDropDown(CorrelationIdHelper.New(), estateId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            result.GetData().ShouldNotBeNull();
            result.GetData()!.Count.ShouldBe(1);
            result.GetData()[0].OperatorName.ShouldBe("Op1");

            _mockMediator.Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>>.Is(q => ((dynamic)q).EstateId == estateId),
                    Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task GetOperatorsForDropDown_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "backend error"));

            // Act
            var result = await _service.GetOperatorsForDropDown(CorrelationIdHelper.New(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.OperatorModels.OperatorDropDownModel>>>>.Any(), Arg<CancellationToken>.Any()).Called(Count.Once());
        }
}
