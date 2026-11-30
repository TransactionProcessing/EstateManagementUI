using EstateManagementUI.BlazorServer.Factories;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using TransactionProcessing.UnionResults;

namespace EstateManagementUI.BlazorServer.UIServices;

public interface ICalendarUIService {
    Task<Result<List<ComparisonDateModel>>> GetComparisonDates(CorrelationId correlationId, Guid estateId);
}

public class CalendarUIService : ICalendarUIService {
    private readonly IMediator Mediator;

    public CalendarUIService(IMediator mediator) {
        this.Mediator = mediator;
    }

    public async Task<Result<List<ComparisonDateModel>>> GetComparisonDates(CorrelationId correlationId, Guid estateId) {
        var query = new DateQueries.GetComparisonDatesQuery(correlationId, estateId);
        var result = await this.Mediator.Send(query);
        if (!result.IsSuccess())
            return ResultHelpers.CreateFailure(result);
        var comparisonDates = ModelFactory.ConvertFrom(result.GetData());
        return TransactionProcessing.UnionResults.Results.Ok(comparisonDates);
    }
}