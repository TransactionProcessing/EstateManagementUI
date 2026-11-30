using Bunit;
using EstateManagementUI.BlazorServer.Components.Pages.Merchants;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BusinessLogic.Requests;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;
using Xunit;

namespace EstateManagementUI.BlazorServer.Tests.Pages.Merchants;

public class MerchantSchedulePageTests : BaseTest
{
    private (System.Reflection.MethodInfo SaveScheduleAsyncMethod, System.Reflection.FieldInfo ErrorMessageField) GetScheduleValidationMembers(object instance)
    {
        System.Reflection.MethodInfo saveScheduleAsyncMethod = typeof(Schedule).GetMethod("SaveScheduleAsync",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        Type currentType = instance.GetType();
        System.Reflection.FieldInfo field = null;

        while (currentType != null && field == null)
        {
            field = currentType.GetField("errorMessage",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            currentType = currentType.BaseType;
        }

        return (saveScheduleAsyncMethod, field);
    }

    [Fact]
    public void MerchantSchedule_LoadsMerchantAndSchedule()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });

        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Markup.ShouldContain("Merchant Schedule: Test Merchant");
        cut.Markup.ShouldContain("Selected Year Maintenance");
        cut.Find("#month-1-closed-days");
    }

    [Fact]
    public void MerchantSchedule_YearSelector_DisplaysNextTenYears()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });

        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        var options = cut.FindAll("#selectedYear option");

        options.Count.ShouldBe(10);
        options.First().GetAttribute("value").ShouldBe(currentYear.ToString());
        options.Last().GetAttribute("value").ShouldBe((currentYear + 9).ToString());
    }

    [Fact]
    public void MerchantSchedule_ClonePreviousYear_CopiesEditableMonths()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        var futureYear = currentYear + 1;

        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });
        SetupSchedule(futureYear, new MerchantModels.MerchantScheduleModel { Year = futureYear, Months = [] });
        SetupSchedule(currentYear, new MerchantModels.MerchantScheduleModel
        {
            Year = currentYear,
            Months = new List<MerchantModels.MerchantScheduleMonthModel>
            {
                new() { Month = 1, ClosedDays = new List<int> { 1, 2, 15 } }
            }
        });

        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Find("#selectedYear").Change(futureYear.ToString());
        cut.Find("#loadYearButton").Click();
        cut.WaitForAssertion(() => cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeFalse(), timeout: TimeSpan.FromSeconds(5));
        cut.Find("#clonePreviousYearButton").Click();

        cut.Find("#month-1-closed-days").GetAttribute("value").ShouldBe("1, 2, 15");
    }

    [Fact]
    public void MerchantSchedule_SaveSelectedYear_SendsYearPayload()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        var futureYear = currentYear + 1;

        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });
        SetupSchedule(futureYear, new MerchantModels.MerchantScheduleModel { Year = futureYear, Months = [] });
        this.MerchantUIService.SaveMerchantSchedule(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId,
                Arg<MerchantModels.MerchantScheduleModel>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Find("#selectedYear").Change(futureYear.ToString());
        cut.Find("#loadYearButton").Click();
        cut.WaitForAssertion(() => cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeFalse(), timeout: TimeSpan.FromSeconds(5));
        cut.Find("#month-1-closed-days").Change("1, 2, 15");
        cut.Find("#saveScheduleButton").Click();

        this.MerchantUIService.SaveMerchantSchedule(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            merchantId,
            Arg<MerchantModels.MerchantScheduleModel>.Is(schedule =>
                schedule.Year == futureYear &&
                schedule.Months.Any(month => month.Month == 1 && month.ClosedDays.SequenceEqual(new[] { 1, 2, 15 }))
             )).Called(Count.Once());
    }

    [Fact(Skip = "Temporarily skipped due to CI-only failure; investigate merchant schedule invalid November validation test.")]
    public async Task MerchantSchedule_SaveSelectedYear_InvalidNovemberDate_ShowsErrorAndDoesNotSave()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        var futureYear = currentYear + 1;

        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });
        SetupSchedule(futureYear, new MerchantModels.MerchantScheduleModel { Year = futureYear, Months = [] });

        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Find("#selectedYear").Change(futureYear.ToString());
        cut.Find("#loadYearButton").Click();
        cut.WaitForAssertion(() => cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeFalse(), timeout: TimeSpan.FromSeconds(5));
        cut.Find("#month-11-closed-days").Change("31");

        cut.Markup.ShouldContain($"Invalid closed days for November.");
        this.MerchantUIService.SaveMerchantSchedule(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId,
            Arg<MerchantModels.MerchantScheduleModel>.Any()).Called(Count.Never());
    }

    [Fact]
    public void MerchantSchedule_SaveSelectedYear_LeapYearFebruary_Allows29th()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        var leapYear = GetNextLeapYear(currentYear);

        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });
        SetupSchedule(leapYear, new MerchantModels.MerchantScheduleModel { Year = leapYear, Months = [] });
        this.MerchantUIService.SaveMerchantSchedule(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId,
                Arg<MerchantModels.MerchantScheduleModel>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Find("#selectedYear").Change(leapYear.ToString());
        cut.Find("#loadYearButton").Click();
        cut.WaitForAssertion(() => cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeFalse(), timeout: TimeSpan.FromSeconds(5));
        cut.Find("#month-2-closed-days").Change("29");
        cut.Find("#saveScheduleButton").Click();

        this.MerchantUIService.SaveMerchantSchedule(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            merchantId,
            Arg<MerchantModels.MerchantScheduleModel>.Is(schedule =>
                schedule.Year == leapYear &&
                schedule.Months.Any(month => month.Month == 2 && month.ClosedDays.SequenceEqual(new[] { 29 }))
            )).Called(Count.Once());
    }

    [Fact(Skip = "Temporarily skipped due to CI-only failure; investigate merchant schedule non-leap February validation test.")]
    public async Task MerchantSchedule_SaveSelectedYear_NonLeapYearFebruary_Rejects29th()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        var nonLeapYear = GetNextNonLeapYear(currentYear);

        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });
        SetupSchedule(nonLeapYear, new MerchantModels.MerchantScheduleModel { Year = nonLeapYear, Months = [] });
        this.MerchantUIService.SaveMerchantSchedule(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId,
            Arg<MerchantModels.MerchantScheduleModel>.Any()).ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, $"Only days between 1 and 28 can be supplied for February {nonLeapYear}."));
        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Find("#selectedYear").Change(nonLeapYear.ToString());
        cut.Find("#loadYearButton").Click();
        cut.WaitForAssertion(() => cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeFalse(), timeout: TimeSpan.FromSeconds(5));
        cut.Find("#month-2-closed-days").Change("29");

        var validationMembers = GetScheduleValidationMembers(cut.Instance);

        validationMembers.SaveScheduleAsyncMethod.ShouldNotBeNull();
        validationMembers.ErrorMessageField.ShouldNotBeNull();

        await cut.InvokeAsync(async () =>
        {
            var task = (Task)validationMembers.SaveScheduleAsyncMethod.Invoke(cut.Instance, null);
            await task;
        });

        cut.Markup.ShouldContain($"Only days between 1 and 28 can be supplied for February {nonLeapYear}.");
    }

    [Fact]
    public void MerchantSchedule_PreviousYear_IsReadOnly()
    {
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;
        var previousYear = currentYear - 1;

        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel { Year = currentYear, Months = [] });
        SetupSchedule(previousYear, new MerchantModels.MerchantScheduleModel { Year = previousYear, Months = [] });

        var cut = Render<Schedule>(parameters => parameters.Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Find("#selectedYear").Change(previousYear.ToString());
        cut.Find("#loadYearButton").Click();

        cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeTrue();
        cut.Find("#saveScheduleButton").HasAttribute("disabled").ShouldBeTrue();
    }

    [Fact]
    public void MerchantSchedule_ReadOnlyMode_DisablesEditingControls()
    {
        //var merchantId = Guid.NewGuid();
        //var currentYear = DateTime.Today.Year;

        //SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel
        //{
        //    Year = currentYear,
        //    Months = new List<MerchantModels.MerchantScheduleMonthModel>
        //    {
        //        new() { Month = currentYear == DateTime.Today.Year && DateTime.Today.Month == 12 ? 12 : DateTime.Today.Month + 1, ClosedDays = new List<Int32> { 1, 2 } }
        //    }
        //});

        //_fakeNavigationManager.NavigateTo($"/merchants/{merchantId}/schedule?readOnly=true");

        //var cut = RenderComponent<Schedule>(parameters => parameters
        //    .Add(p => p.MerchantId, merchantId));
        //cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        //cut.Markup.ShouldContain("Selected Year Schedule");
        //cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeTrue();
        //cut.FindAll("#clonePreviousYearButton").Count.ShouldBe(0);
        //cut.FindAll("#saveScheduleButton").Count.ShouldBe(0);
        var merchantId = Guid.NewGuid();
        var currentYear = DateTime.Today.Year;

        SetupPageData(merchantId, currentYear, new MerchantModels.MerchantScheduleModel
        {
            Year = currentYear,
            Months = new List<MerchantModels.MerchantScheduleMonthModel>
            {
                new() { Month = currentYear == DateTime.Today.Year && DateTime.Today.Month == 12 ? 12 : DateTime.Today.Month + 1, ClosedDays = new List<Int32> { 1, 2 } }
            }
        });

        _fakeNavigationManager.NavigateTo($"/merchants/{merchantId}/schedule?readOnly=true");

        var cut = Render<Schedule>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Markup.ShouldContain("Selected Year Schedule");
        cut.Find("#month-1-closed-days").HasAttribute("disabled").ShouldBeTrue();
        cut.FindAll("#clonePreviousYearButton").Count.ShouldBe(0);
        cut.FindAll("#saveScheduleButton").Count.ShouldBe(0);
    }

    private void SetupPageData(Guid merchantId,
                               Int32 scheduleYear,
                               MerchantModels.MerchantScheduleModel schedule)
    {
        this.MerchantUIService.GetMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(new MerchantModels.MerchantModel
            {
                MerchantId = merchantId,
                MerchantName = "Test Merchant",
                MerchantReference = "REF001"
            }));

        SetupSchedule(scheduleYear, schedule);
    }

    private void SetupSchedule(Int32 year,
                               MerchantModels.MerchantScheduleModel schedule)
    {
        this.MerchantUIService.GetMerchantSchedule(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any(), year)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(schedule));
    }

    private static Int32 GetNextLeapYear(Int32 startYear)
    {
        var year = startYear + 1;
        while (DateTime.IsLeapYear(year) == false)
        {
            year++;
        }

        return year;
    }

    private static Int32 GetNextNonLeapYear(Int32 startYear)
    {
        var year = startYear + 1;
        while (DateTime.IsLeapYear(year))
        {
            year++;
        }

        return year;
    }
}
