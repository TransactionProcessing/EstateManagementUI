using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EstateManagementUI.BlazorServer.UIServices;
using EstateManagementUI.BusinessLogic.Models;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;
using Xunit;

namespace EstateManagementUI.BlazorServer.Tests.UIServices
{
    public class CalendarUIServiceTests
    {
        private readonly IMediatorImposter _mockMediator;
        private readonly CalendarUIService _service;

        public CalendarUIServiceTests()
        {
            _mockMediator = new IMediatorImposter();
            _service = new CalendarUIService(_mockMediator.Instance());
        }

        [Fact]
        public async Task GetComparisonDates_ReturnsMappedList_WhenMediatorSucceeds()
        {
            // Arrange
            var estateId = Guid.NewGuid();
            var bizList = new List<ComparisonDateModel>
            {
                new() { Date = DateTime.UtcNow.Date.AddDays(-7), Description = "Last Week" },
                new() { Date = DateTime.UtcNow.Date.AddDays(-30), Description = "Last Month" }
            };

            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(bizList));

            // Act
            var result = await _service.GetComparisonDates(CorrelationIdHelper.New(), estateId);

            // Assert
            result.IsSuccess().ShouldBeTrue();
            result.GetData().ShouldNotBeNull();
            result.GetData()!.Count.ShouldBe(2);
            result.GetData()[0].Description.ShouldBe("Last Week");
            result.GetData()[1].Description.ShouldBe("Last Month");

            _mockMediator.Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>>.Any(), Arg<CancellationToken>.Any()).Called(Count.Once());
        }

        [Fact]
        public async Task GetComparisonDates_ReturnsFailure_WhenMediatorFails()
        {
            // Arrange
            _mockMediator
                .Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>>.Any(), Arg<CancellationToken>.Any())
                .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "backend error"));

            // Act
            var result = await _service.GetComparisonDates(CorrelationIdHelper.New(), Guid.NewGuid());

            // Assert
            result.IsSuccess().ShouldBeFalse();
            _mockMediator.Send<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>(Arg<global::MediatR.IRequest<TransactionProcessing.UnionResults.Result<List<EstateManagementUI.BusinessLogic.Models.ComparisonDateModel>>>>.Any(), Arg<CancellationToken>.Any()).Called(Count.Once());
        }
    }
}
