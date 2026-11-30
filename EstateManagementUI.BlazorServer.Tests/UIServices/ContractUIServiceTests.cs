using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.UIServices;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EstateManagementUI.BlazorServer.Tests.UIServices
{
    public class ContractUIServiceTests
    {
        private readonly IMediatorImposter _mockMediator;
        private readonly ContractUIService _service;

        public ContractUIServiceTests()
        {
            _mockMediator = new IMediatorImposter();
            _service = new ContractUIService(_mockMediator.Instance());
        }

        [Fact]
        public async Task GetContracts_ReturnsMappedList_WhenMediatorSucceeds()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var correlationId = CorrelationIdHelper.New();

            var bizContracts = new List<BusinessLogic.Models.ContractModels.ContractModel>
            {
                new()
                {
                    ContractId = Guid.NewGuid(),
                    Description = "Contract A",
                    OperatorId = Guid.NewGuid(),
                    OperatorName = "OpA",
                    Products = new List<BusinessLogic.Models.ContractModels.ContractProductModel>
                    {
                        new()
                        {
                            ContractProductId = Guid.NewGuid(),
                            ProductName = "Prod1",
                            DisplayText = "Prod 1",
                            ProductType = "NotSet",
                            Value = "10.00",
                            NumberOfFees = 0,
                            TransactionFees = new List<BusinessLogic.Models.ContractModels.ContractProductTransactionFeeModel>()
                        }
                    }
                }
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(bizContracts));

            // Act
            var result = await _service.GetContracts(correlationId, estateId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            result.GetData().ShouldNotBeNull();
            result.GetData()!.Count.ShouldBe(1);
            var mapped = result.GetData().First();
            mapped.ContractId.ShouldBe(bizContracts[0].ContractId);
            mapped.Description.ShouldBe("Contract A");
            mapped.OperatorName.ShouldBe("OpA");
            mapped.Products.ShouldNotBeNull();
            mapped.Products!.Count.ShouldBe(1);
            mapped.Products![0].ProductName.ShouldBe("Prod1");
        }

        [Fact]
        public async Task GetContracts_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "err"));

            // Act
            var result = await _service.GetContracts(CorrelationIdHelper.New(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task GetContract_ReturnsMappedModel_WhenMediatorSucceeds()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var contractId = Guid.NewGuid();
            var bizContract = new BusinessLogic.Models.ContractModels.ContractModel
            {
                ContractId = contractId,
                Description = "Contract Detail",
                OperatorId = Guid.NewGuid(),
                OperatorName = "OpDetail",
                Products = new List<BusinessLogic.Models.ContractModels.ContractProductModel>()
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(bizContract));

            // Act
            var result = await _service.GetContract(CorrelationIdHelper.New(), estateId, contractId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            var model = result.GetData()!;
            model.ContractId.ShouldBe(contractId);
            model.Description.ShouldBe("Contract Detail");
            model.OperatorName.ShouldBe("OpDetail");
        }

        [Fact]
        public async Task GetContract_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractModel>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "nf"));

            // Act
            var result = await _service.GetContract(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task AddProductToContract_SendsCommand_WithValue_WhenNotVariable()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var contractId = Guid.NewGuid();

            var productModel = new ContractModels.AddProductModel
            {
                ProductName = "P1",
                DisplayText = "P One",
                IsVariableValue = false,
                Value = 12.34m
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

            // Act
            var result = await _service.AddProductToContract(CorrelationIdHelper.New(), estateId, contractId, productModel);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Is(c =>
                ((dynamic)c).EstateId == estateId &&
                ((dynamic)c).ContractId == contractId &&
                ((dynamic)c).ProductName == productModel.ProductName &&
                ((dynamic)c).DisplayText == productModel.DisplayText &&
                ((dynamic)c).Value == productModel.Value
            ), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task AddProductToContract_SendsCommand_NullValue_WhenVariable()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var contractId = Guid.NewGuid();

            var productModel = new ContractModels.AddProductModel
            {
                ProductName = "P2",
                DisplayText = "P Two",
                IsVariableValue = true,
                Value = 99.99m
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

            // Act
            var result = await _service.AddProductToContract(CorrelationIdHelper.New(), estateId, contractId, productModel);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Is(c =>
                ((dynamic)c).EstateId == estateId &&
                ((dynamic)c).ContractId == contractId &&
                ((dynamic)c).ProductName == productModel.ProductName &&
                ((dynamic)c).DisplayText == productModel.DisplayText &&
                ((dynamic)c).Value == null
            ), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task AddProductToContract_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

            // Act
            var result = await _service.AddProductToContract(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), new ContractModels.AddProductModel { ProductName = "x", DisplayText = "y", IsVariableValue = false, Value = 1m });

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task AddTransactionFeeToProduct_SendsCorrectCommand()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var contractId = Guid.NewGuid();
            var contractProductId = Guid.NewGuid();

            var feeModel = new ContractModels.AddTransactionFeeModel
            {
                Description = "Fee A",
                FeeValue = 2.50m,
                CalculationType = "Fixed",
                FeeType = "Charge"
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

            // Act
            var result = await _service.AddTransactionFeeToProduct(CorrelationIdHelper.New(), estateId, contractId, contractProductId, feeModel);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Is(c =>
                ((dynamic)c).EstateId == estateId &&
                ((dynamic)c).ContractId == contractId &&
                ((dynamic)c).ProductId == contractProductId &&
                ((dynamic)c).Description == feeModel.Description &&
                ((dynamic)c).Value == feeModel.FeeValue.Value &&
                ((dynamic)c).CalculationType == feeModel.CalculationType &&
                ((dynamic)c).FeeType == feeModel.FeeType
            ), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task AddTransactionFeeToProduct_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

            // Act
            var result = await _service.AddTransactionFeeToProduct(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new ContractModels.AddTransactionFeeModel { Description = "d", FeeValue = 1m, CalculationType = "c", FeeType = "f" });

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task RemoveTransactionFeeFromProduct_SendsCorrectCommand()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var contractId = Guid.NewGuid();
            var contractProductId = Guid.NewGuid();
            var transactionFeeId = Guid.NewGuid();

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

            // Act
            var result = await _service.RemoveTransactionFeeFromProduct(CorrelationIdHelper.New(), estateId, contractId, contractProductId, transactionFeeId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
        }

        [Fact]
        public async Task RemoveTransactionFeeFromProduct_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

            // Act
            var result = await _service.RemoveTransactionFeeFromProduct(CorrelationIdHelper.New(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task CreateContract_SendsCreateCommand_WithParsedOperatorId()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var operatorId = Guid.NewGuid();
            var createModel = new ContractModels.CreateContractFormModel
            {
                Description = "New Contract",
                OperatorId = operatorId.ToString()
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

            // Act
            var result = await _service.CreateContract(CorrelationIdHelper.New(), estateId, createModel);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Is(c =>
                ((dynamic)c).EstateId == estateId &&
                ((dynamic)c).Description == createModel.Description &&
                ((dynamic)c).OperatorId == operatorId
            ), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task CreateContract_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

            // Act
            var result = await _service.CreateContract(CorrelationIdHelper.New(), Guid.NewGuid(), new ContractModels.CreateContractFormModel { Description = "x", OperatorId = Guid.NewGuid().ToString() });

            // Assert
            result.IsSuccess().ShouldBeFalse();
        }

        [Fact]
        public async Task GetContractsForDropDown_ReturnsMappedList_WhenMediatorSucceeds()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var correlationId = CorrelationIdHelper.New();

            var bizList = new List<BusinessLogic.Models.ContractModels.ContractDropDownModel>
            {
                new() { ContractId = Guid.NewGuid(), Description = "Contract A", OperatorName = "Op A" },
                new() { ContractId = Guid.NewGuid(), Description = "Contract B", OperatorName = "Op B" }
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(bizList));

            // Act
            var result = await _service.GetContractsForDropDown(correlationId, estateId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            result.GetData().ShouldNotBeNull();
            result.GetData()!.Count.ShouldBe(2);
            result.GetData()[0].ContractId.ShouldBe(bizList[0].ContractId);
            result.GetData()[0].Description.ShouldBe("Contract A");
            result.GetData()[0].OperatorName.ShouldBe("Op A");

            _mockMediator.Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>>.Is(q => ((dynamic)q).EstateId == estateId), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task GetContractsForDropDown_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "backend error"));

            // Act
            var result = await _service.GetContractsForDropDown(CorrelationIdHelper.New(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ContractModels.ContractDropDownModel>>>>.Any(), Arg<CancellationToken>.Any()).Called(Count.Once());
        }
    }
}
