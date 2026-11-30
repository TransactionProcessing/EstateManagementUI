using AngleSharp.Dom;
using Bunit;
using EstateManagementUI.BlazorServer.Common;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BusinessLogic.Requests;
using Microsoft.AspNetCore.Components.Web;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;
using MerchantsEdit = EstateManagementUI.BlazorServer.Components.Pages.Merchants.Edit;

namespace EstateManagementUI.BlazorServer.Tests.Pages.Merchants;

public class MerchantsEditPageTests : BaseTest
{
    [Fact]
    public void MerchantsEdit_RendersCorrectly()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        // Act
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));

        // Assert
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));
        cut.Markup.ShouldContain("Edit Merchant");
    }

    [Fact]
    public void MerchantsEdit_HasCorrectPageTitle()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        // Act
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));

        // Assert
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));
        IRenderedComponent<PageTitle> pageTitle = cut.FindComponent<Microsoft.AspNetCore.Components.Web.PageTitle>();
        pageTitle.Instance.ChildContent.ShouldNotBeNull();
    }

    [Fact]
    public void MerchantsEdit_DisplaysMerchantDetails()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId, "Test Merchant", "MERCH001");

        // Act
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));

        // Assert
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));
        cut.Markup.ShouldContain("Test Merchant");
        cut.Markup.ShouldContain("MERCH001");
    }

    [Fact]
    public void MerchantsEdit_BackToListButton_NavigatesToMerchantsList()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find Back to List button and click it
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? backButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Back to List"));
        backButton?.Click();

        // Assert
        _fakeNavigationManager.Uri.ShouldContain("/merchants");
    }

    [Fact]
    public void MerchantsEdit_EditScheduleButton_NavigatesToEditableMerchantSchedule()
    {
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        cut.Find("#editScheduleButton").Click();

        _fakeNavigationManager.Uri.ShouldContain($"/merchants/{merchantId}/schedule");
        _fakeNavigationManager.Uri.ShouldNotContain("readOnly=true");
    }

    [Fact]
    public void MerchantsEdit_TabSwitch_ToAddress_UpdatesActiveTab()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find address button and click it
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addressButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Address Details"));
        addressButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Address Line 1"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_TabSwitch_ToContact_UpdatesActiveTab()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find contact button and click it
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contactButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Contact Details"));
        contactButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Contact Name"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_TabSwitch_ToOpeningHours_UpdatesActiveTab()
    {
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? openingHoursButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Opening Hours"));
        openingHoursButton?.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Save Opening Hours"), timeout: TimeSpan.FromSeconds(5));
        cut.Markup.IndexOf("Monday", StringComparison.Ordinal).ShouldBeLessThan(cut.Markup.IndexOf("Sunday", StringComparison.Ordinal));
        cut.Markup.IndexOf("Saturday", StringComparison.Ordinal).ShouldBeLessThan(cut.Markup.IndexOf("Sunday", StringComparison.Ordinal));
        cut.Markup.ShouldContain("Sunday");
        cut.Markup.ShouldContain("Saturday");
    }

    [Fact]
    public void MerchantsEdit_TabSwitch_ToOperators_UpdatesActiveTab()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find operators button and click it
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Assigned Operators"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_TabSwitch_ToContracts_UpdatesActiveTab()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find contracts button and click it
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Assigned Contracts"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_TabSwitch_ToDevices_UpdatesActiveTab()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find devices button and click it
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Assigned Devices"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_TabSwitch_BackToDetails_UpdatesActiveTab()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to address first
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addressButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Address Details"));
        addressButton?.Click();

        // Act - switch back to details
        IElement? detailsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Merchant Details"));
        detailsButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Merchant Name"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_LoadMerchantData_LoadFails_NavigatesToError()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        this.MerchantUIService.GetMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId)
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

        // Act
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));

        // Assert
        cut.WaitForState(() => _fakeNavigationManager.Uri.Contains("error"), TimeSpan.FromSeconds(5));
        _fakeNavigationManager.Uri.ShouldContain("error");
    }

    [Fact]
    public void MerchantsEdit_DisplaysNoOperators_WhenNoneAssigned()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Switch to operators tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("No operators assigned"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_DisplaysNoContracts_WhenNoneAssigned()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Switch to contracts tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("No contracts assigned"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_DisplaysNoDevices_WhenNoneAssigned()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("No devices assigned"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_AddOperatorButton_TogglesAddOperatorForm()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to operators tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Act - Click Add Operator button
        IElement addOperatorButton = cut.Find("#addOperatorButton");
        addOperatorButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Select Operator"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_AddContractButton_TogglesAddContractForm()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to contracts tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Act - Click Add Contract button
        IElement addContractButton = cut.Find("#addContractButton");
        addContractButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Select Contract"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_AddDeviceButton_TogglesAddDeviceForm()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Act - Click Add Device button
        IElement addDeviceButton = cut.Find("#addDeviceButton");
        addDeviceButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Device Identifier"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_AddOperator_Success_ShowsSuccessMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid operatorId = Guid.NewGuid();
        OperatorModels.OperatorDropDownModel operatorToAdd = new() {
            OperatorId = operatorId,
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithOperators(merchantId, new List<OperatorModels.OperatorDropDownModel> { operatorToAdd });

        OperatorModels.OperatorModel operatorDetails = new() {
            OperatorId = operatorId,
            Name = "Test Operator",
            RequireCustomMerchantNumber = false,
            RequireCustomTerminalNumber = false
        };

        this.OperatorUIService.GetOperator(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), operatorId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operatorDetails));
        this.MerchantUIService.AddOperatorToMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, operatorId, Arg<String?>.Any(), Arg<String?>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to operators tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Click Add Operator button
        IElement addOperatorButton = cut.Find("#addOperatorButton");
        addOperatorButton.Click();

        // Act - Select operator and add
        IElement selectElement = cut.Find("select");
        selectElement.Change(operatorId.ToString());
        cut.WaitForState(() => cut.Markup.Contains("Add"), TimeSpan.FromSeconds(5));

        IElement addButton = cut.FindAll("button")
            .First(b => b.TextContent.Trim() == "Add" && (b.GetAttribute("id") ?? "") != "addOperatorButton");
        addButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Operator added successfully"), timeout: TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void MerchantsEdit_AddOperator_Failure_ShowsErrorMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid operatorId = Guid.NewGuid();
        OperatorModels.OperatorDropDownModel operatorToAdd = new() {
            OperatorId = operatorId,
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithOperators(merchantId, new List<OperatorModels.OperatorDropDownModel> { operatorToAdd });

        OperatorModels.OperatorModel operatorDetails = new() {
            OperatorId = operatorId,
            Name = "Test Operator",
            RequireCustomMerchantNumber = false,
            RequireCustomTerminalNumber = false
        };

        this.OperatorUIService.GetOperator(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), operatorId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operatorDetails));
        this.MerchantUIService.AddOperatorToMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, operatorId, Arg<String?>.Any(), Arg<String?>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to operators tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Click Add Operator button
        IElement addOperatorButton = cut.Find("#addOperatorButton");
        addOperatorButton.Click();

        // Act - Select operator and add
        IElement selectElement = cut.Find("select");
        selectElement.Change(operatorId.ToString());
        cut.WaitForState(() => cut.Markup.Contains("Add"), TimeSpan.FromSeconds(5));

        IElement addButton = cut.FindAll("button")
            .First(b => b.TextContent.Trim() == "Add" && (b.GetAttribute("id") ?? "") != "addOperatorButton");
        addButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Failed to add operator"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_RemoveOperator_Success_ShowsSuccessMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid operatorId = Guid.NewGuid();
        MerchantModels.MerchantOperatorModel assignedOperator = new() {
            OperatorId = operatorId,
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithAssignedOperators(merchantId, new List<MerchantModels.MerchantOperatorModel> { assignedOperator });

        this.MerchantUIService.RemoveOperatorFromMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, operatorId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to operators tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Act - Remove operator
        IReadOnlyList<IElement> removeButtons = cut.FindAll("button");
        IElement? removeButton = removeButtons.FirstOrDefault(b => b.TextContent.Contains("Remove"));
        removeButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Operator removed successfully"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_RemoveOperator_Failure_ShowsErrorMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid operatorId = Guid.NewGuid();
        MerchantModels.MerchantOperatorModel assignedOperator = new() {
            OperatorId = operatorId,
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithAssignedOperators(merchantId, new List<MerchantModels.MerchantOperatorModel> { assignedOperator });

        this.MerchantUIService.RemoveOperatorFromMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, operatorId)
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, String.Empty));

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to operators tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Act - Remove operator
        IReadOnlyList<IElement> removeButtons = cut.FindAll("button");
        IElement? removeButton = removeButtons.FirstOrDefault(b => b.TextContent.Contains("Remove"));
        removeButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Failed to remove operator"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_AssignContract_Success_ShowsSuccessMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid contractId = Guid.NewGuid();
        ContractModels.ContractDropDownModel contractToAdd = new() {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithContracts(merchantId, new List<ContractModels.ContractDropDownModel> { contractToAdd });

        this.MerchantUIService.AssignContractToMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, contractId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to contracts tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Click Add Contract button
        IElement addContractButton = cut.Find("#addContractButton");
        addContractButton.Click();

        // Act - Select contract and assign
        IElement selectElement = cut.Find("select");
        selectElement.Change(contractId.ToString());
        IElement assignButton = cut.FindAll("button")
            .First(b => b.TextContent.Trim() == "Assign");
        assignButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Contract assigned successfully"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_AssignContract_Failure_ShowsErrorMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid contractId = Guid.NewGuid();
        ContractModels.ContractDropDownModel contractToAdd = new() {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithContracts(merchantId, new List<ContractModels.ContractDropDownModel> { contractToAdd });

        this.MerchantUIService.AssignContractToMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, contractId)
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to contracts tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Click Add Contract button
        IElement addContractButton = cut.Find("#addContractButton");
        addContractButton.Click();

        // Act - Select contract and assign
        IElement selectElement = cut.Find("select");
        selectElement.Change(contractId.ToString());
        IElement assignButton = cut.FindAll("button")
            .First(b => b.TextContent.Trim() == "Assign");
        assignButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Failed to assign contract"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_RemoveContract_Success_ShowsSuccessMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid contractId = Guid.NewGuid();
        MerchantModels.MerchantContractModel assignedContract = new() {
            ContractId = contractId,
            ContractName = "Test Contract",
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithAssignedContracts(merchantId, new List<MerchantModels.MerchantContractModel> { assignedContract });

        this.MerchantUIService.RemoveContractFromMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, contractId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to contracts tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Act - Remove contract
        IReadOnlyList<IElement> removeButtons = cut.FindAll("button");
        IElement? removeButton = removeButtons.FirstOrDefault(b => b.TextContent.Contains("Remove"));
        removeButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Contract removed successfully"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_RemoveContract_Failure_ShowsErrorMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid contractId = Guid.NewGuid();
        MerchantModels.MerchantContractModel assignedContract = new() {
            ContractId = contractId,
            ContractName = "Test Contract",
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithAssignedContracts(merchantId, new List<MerchantModels.MerchantContractModel> { assignedContract });

        this.MerchantUIService.RemoveContractFromMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, contractId)
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, String.Empty));

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to contracts tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Act - Remove contract
        IReadOnlyList<IElement> removeButtons = cut.FindAll("button");
        IElement? removeButton = removeButtons.FirstOrDefault(b => b.TextContent.Contains("Remove"));
        removeButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Failed to remove contract"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_DisplaysAssignedOperators_WhenPresent()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid operatorId = Guid.NewGuid();
        MerchantModels.MerchantOperatorModel assignedOperator = new() {
            OperatorId = operatorId,
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithAssignedOperators(merchantId, new List<MerchantModels.MerchantOperatorModel> { assignedOperator });

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Switch to operators tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? operatorsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Operators"));
        operatorsButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Test Operator"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_DisplaysAssignedContracts_WhenPresent()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        Guid contractId = Guid.NewGuid();
        MerchantModels.MerchantContractModel assignedContract = new() {
            ContractId = contractId,
            ContractName = "Test Contract",
            OperatorName = "Test Operator"
        };

        SetupSuccessfulDataLoadWithAssignedContracts(merchantId, new List<MerchantModels.MerchantContractModel> { assignedContract });

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Switch to contracts tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? contractsButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Contracts"));
        contractsButton?.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Test Contract"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_LoadMerchant_Success_LoadsAllData()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId, "Test Merchant", "MERCH001");

        // Act
        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Test Merchant"), timeout: TimeSpan.FromSeconds(5));
        cut.Markup.ShouldContain("MERCH001");
        this.MerchantUIService.GetMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId).Called(Count.Once());
        this.MerchantUIService.GetMerchantOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId).Called(Count.Once());
        this.MerchantUIService.GetMerchantContracts(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId).Called(Count.Once());
        this.MerchantUIService.GetMerchantDevices(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId).Called(Count.Once());
    }

    [Fact]
    public void MerchantsEdit_AddDeviceToMerchant_Success_ShowsSuccessMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        this.MerchantUIService.AddMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<String>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Click Add Device button
        IElement addDeviceButton = cut.Find("#addDeviceButton");
        addDeviceButton.Click();

        // Act - Enter device identifier and add
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Device Identifier"), timeout: TimeSpan.FromSeconds(5));
        IElement deviceInput = cut.Find("input[placeholder*='device']");
        deviceInput.Change("DEV123");

        IElement addButton = cut.FindAll("button")
            .First(b => b.TextContent.Trim() == "Add" && (b.GetAttribute("id") ?? "") != "addDeviceButton");
        addButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Device added successfully"), timeout: TimeSpan.FromSeconds(10));
        this.MerchantUIService.AddMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, "DEV123").Called(Count.Once());
    }

    [Fact]
    public void MerchantsEdit_AddDeviceToMerchant_Failure_ShowsErrorMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        this.MerchantUIService.AddMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<String>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Click Add Device button
        IElement addDeviceButton = cut.Find("#addDeviceButton");
        addDeviceButton.Click();

        // Act - Enter device identifier and add
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Device Identifier"), timeout: TimeSpan.FromSeconds(5));
        IElement deviceInput = cut.Find("input[placeholder*='device']");
        deviceInput.Change("DEV123");

        IElement addButton = cut.FindAll("button")
            .First(b => b.TextContent.Trim() == "Add" && (b.GetAttribute("id") ?? "") != "addDeviceButton");
        addButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Failed to add device"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void MerchantsEdit_SaveAllChanges_Success_ShowsSuccessMessageAndNavigates()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        this.MerchantUIService.UpdateMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<MerchantModels.MerchantEditModel>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find and click save button (button text is "Save" not "Save Changes")
        IReadOnlyList<IElement> buttons = cut.FindAll("button[type='submit']");
        IElement? saveButton = buttons.FirstOrDefault();
        saveButton.ShouldNotBeNull();
        saveButton.Click();

        // Assert - Component has WaitOnUIRefresh() with 2.5s delay before navigation
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Merchant details updated successfully"), timeout: TimeSpan.FromSeconds(10));
        cut.WaitForState(() => _fakeNavigationManager.Uri.Contains("/merchants"), TimeSpan.FromSeconds(10));
        _fakeNavigationManager.Uri.ShouldContain("/merchants");
        this.MerchantUIService.UpdateMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<MerchantModels.MerchantEditModel>.Any()).Called(Count.Once());
    }

    [Fact]
    public void MerchantsEdit_SaveAllChanges_Failure_ShowsErrorMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        this.MerchantUIService.UpdateMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<MerchantModels.MerchantEditModel>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find and click save button (button text is "Save" not "Save Changes")
        IReadOnlyList<IElement> buttons = cut.FindAll("button[type='submit']");
        IElement? saveButton = buttons.FirstOrDefault();
        saveButton.ShouldNotBeNull();
        saveButton.Click();

        // Assert - Use longer timeout to account for async operations
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Failed to update merchant"), timeout: TimeSpan.FromSeconds(10));
        this.MerchantUIService.UpdateMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<MerchantModels.MerchantEditModel>.Any()).Called(Count.Once());
    }

    [Fact]
    public void MerchantsEdit_SaveOpeningHours_Success_ShowsSuccessMessageAndCallsService()
    {
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        this.MerchantUIService.UpdateMerchantOpeningHours(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<MerchantModels.MerchantOpeningHoursModel>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        IElement? openingHoursButton = cut.FindAll("button").FirstOrDefault(b => b.TextContent.Contains("Opening Hours"));
        openingHoursButton?.Click();

        cut.Find("#mondayOpening").Change("0800");
        cut.Find("#mondayClosing").Change("1700");
        cut.Find("#tuesdayOpening").Change("0800");
        cut.Find("#tuesdayClosing").Change("1700");
        cut.Find("#wednesdayOpening").Change("0800");
        cut.Find("#wednesdayClosing").Change("1700");
        cut.Find("#thursdayOpening").Change("0800");
        cut.Find("#thursdayClosing").Change("1700");
        cut.Find("#fridayOpening").Change("0800");
        cut.Find("#fridayClosing").Change("1700");
        cut.Find("#saturdayOpening").Change("0900");
        cut.Find("#saturdayClosing").Change("1600");
        cut.Find("#sundayOpening").Change("8:00");
        cut.Find("#sundayClosing").Change("1800");

        cut.Find("#saveOpeningHoursButton").Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Merchant opening hours updated successfully"), timeout: TimeSpan.FromSeconds(10));
        this.MerchantUIService.UpdateMerchantOpeningHours(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            merchantId,
            Arg<MerchantModels.MerchantOpeningHoursModel>.Is(hours =>
                hours.Sunday.Opening == "0800" &&
                hours.Sunday.Closing == "1800" &&
                hours.Saturday.Opening == "0900" &&
                hours.Saturday.Closing == "1600")).Called(Count.Once());
    }

    [Fact]
    public void MerchantsEdit_SaveOpeningHours_InvalidClosingTimeAbove2359_ShowsErrorAndDoesNotCallService()
    {
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        IElement? openingHoursButton = cut.FindAll("button").FirstOrDefault(b => b.TextContent.Contains("Opening Hours"));
        openingHoursButton?.Click();

        PopulateValidOpeningHours(cut);
        cut.Find("#sundayClosing").Change("2400");

        cut.Find("#saveOpeningHoursButton").Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Sunday closing time must be entered in HHmm format."), timeout: TimeSpan.FromSeconds(10));
        this.MerchantUIService.UpdateMerchantOpeningHours(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<MerchantModels.MerchantOpeningHoursModel>.Any()).Called(Count.Never());
    }

    [Fact]
    public void MerchantsEdit_SaveOpeningHours_InvalidOpeningTimeBelow0000_ShowsErrorAndDoesNotCallService()
    {
        var merchantId = Guid.NewGuid();
        SetupSuccessfulDataLoad(merchantId);

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        IElement? openingHoursButton = cut.FindAll("button").FirstOrDefault(b => b.TextContent.Contains("Opening Hours"));
        openingHoursButton?.Click();

        PopulateValidOpeningHours(cut);
        cut.Find("#mondayOpening").Change("-100");

        cut.Find("#saveOpeningHoursButton").Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Monday opening time must be entered in HHmm format."), timeout: TimeSpan.FromSeconds(10));
        this.MerchantUIService.UpdateMerchantOpeningHours(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, Arg<MerchantModels.MerchantOpeningHoursModel>.Any()).Called(Count.Never());
    }

    [Fact]
    public void MerchantsEdit_SwapDeviceConfirm_Success_ShowsSuccessMessage()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var existingDevice = new MerchantModels.MerchantDeviceModel { DeviceIdentifier = "DEV123" };
        SetupSuccessfulDataLoad(merchantId, assignedDevices: new List<MerchantModels.MerchantDeviceModel> { existingDevice });

        this.MerchantUIService.SwapMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, "DEV123", "DEV456")
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok());

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Click Swap button for the device
        cut.WaitForAssertion(() => cut.FindAll("button").Any(b => b.TextContent.Contains("Swap")).ShouldBeTrue(), timeout: TimeSpan.FromSeconds(5));
        IElement swapButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Swap"));
        swapButton.Click();

        // Act - Enter new device identifier and confirm swap
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("New Device Identifier"), timeout: TimeSpan.FromSeconds(5));
        IElement swapInput = cut.FindAll("input").Last();
        swapInput.Change("DEV456");

        IElement confirmButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Confirm"));
        confirmButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Device DEV123 swapped for DEV456"), timeout: TimeSpan.FromSeconds(5));
        this.MerchantUIService.SwapMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, "DEV123", "DEV456").Called(Count.Once());
    }

    [Fact]
    public void MerchantsEdit_SwapDeviceConfirm_EmptyIdentifier_ShowsError()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var existingDevice = new MerchantModels.MerchantDeviceModel { DeviceIdentifier = "DEV123" };
        SetupSuccessfulDataLoad(merchantId, assignedDevices: new List<MerchantModels.MerchantDeviceModel> { existingDevice });

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Click Swap button for the device
        cut.WaitForAssertion(() => cut.FindAll("button").Any(b => b.TextContent.Contains("Swap")).ShouldBeTrue(), timeout: TimeSpan.FromSeconds(5));
        IElement swapButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Swap"));
        swapButton.Click();

        // Act - Try to confirm swap without entering identifier
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("New Device Identifier"), timeout: TimeSpan.FromSeconds(5));
        IElement confirmButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Confirm"));
        confirmButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("New device identifier is required"), timeout: TimeSpan.FromSeconds(5));
        this.MerchantUIService.SwapMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any(), Arg<String>.Any(), Arg<String>.Any()).Called(Count.Never());
    }

    [Fact]
    public void MerchantsEdit_SwapDeviceConfirm_SameIdentifier_ShowsError()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var existingDevice = new MerchantModels.MerchantDeviceModel { DeviceIdentifier = "DEV123" };
        SetupSuccessfulDataLoad(merchantId, assignedDevices: new List<MerchantModels.MerchantDeviceModel> { existingDevice });

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Click Swap button for the device
        cut.WaitForAssertion(() => cut.FindAll("button").Any(b => b.TextContent.Contains("Swap")).ShouldBeTrue(), timeout: TimeSpan.FromSeconds(5));
        IElement swapButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Swap"));
        swapButton.Click();

        // Act - Enter same device identifier and try to confirm swap
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("New Device Identifier"), timeout: TimeSpan.FromSeconds(5));
        IElement swapInput = cut.FindAll("input").Last();
        swapInput.Change("DEV123");

        IElement confirmButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Confirm"));
        confirmButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("New device identifier cannot be the same as the current device"), timeout: TimeSpan.FromSeconds(5));
        this.MerchantUIService.SwapMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any(), Arg<String>.Any(), Arg<String>.Any()).Called(Count.Never());
    }

    [Fact]
    public void MerchantsEdit_SwapDeviceConfirm_DuplicateIdentifier_ShowsError()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var device1 = new MerchantModels.MerchantDeviceModel { DeviceIdentifier = "DEV123" };
        var device2 = new MerchantModels.MerchantDeviceModel { DeviceIdentifier = "DEV456" };
        SetupSuccessfulDataLoad(merchantId, assignedDevices: new List<MerchantModels.MerchantDeviceModel> { device1, device2 });

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Click Swap button for the first device
        cut.WaitForAssertion(() => cut.FindAll("button").Any(b => b.TextContent.Contains("Swap")).ShouldBeTrue(), timeout: TimeSpan.FromSeconds(5));
        IElement swapButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Swap"));
        swapButton.Click();

        // Act - Try to swap to an already assigned device identifier
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("New Device Identifier"), timeout: TimeSpan.FromSeconds(5));
        IElement swapInput = cut.FindAll("input").Last();
        swapInput.Change("DEV456");

        IElement confirmButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Confirm"));
        confirmButton.Click();

        // Assert
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("The specified device identifier is already assigned"), timeout: TimeSpan.FromSeconds(5));
        this.MerchantUIService.SwapMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any(), Arg<String>.Any(), Arg<String>.Any()).Called(Count.Never());
    }

    [Fact]
    public void MerchantsEdit_SwapDeviceConfirm_Failure_ClearsSwapUI()
    {
        // Arrange
        var merchantId = Guid.NewGuid();
        var existingDevice = new MerchantModels.MerchantDeviceModel { DeviceIdentifier = "DEV123" };
        SetupSuccessfulDataLoad(merchantId, assignedDevices: new List<MerchantModels.MerchantDeviceModel> { existingDevice });

        this.MerchantUIService.SwapMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, "DEV123", "DEV456")
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

        IRenderedComponent<MerchantsEdit> cut = Render<MerchantsEdit>(parameters => parameters
            .Add(p => p.MerchantId, merchantId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Switch to devices tab
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? devicesButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Assigned Devices"));
        devicesButton?.Click();

        // Click Swap button for the device
        cut.WaitForAssertion(() => cut.FindAll("button").Any(b => b.TextContent.Contains("Swap")).ShouldBeTrue(), timeout: TimeSpan.FromSeconds(5));
        IElement swapButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Swap"));
        swapButton.Click();

        // Verify swap UI is shown
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("New Device Identifier"), timeout: TimeSpan.FromSeconds(5));

        // Act - Enter new device identifier and confirm swap
        IElement swapInput = cut.FindAll("input").Last();
        swapInput.Change("DEV456");

        IElement confirmButton = cut.FindAll("button")
            .First(b => b.TextContent.Contains("Confirm"));
        confirmButton.Click();

        // Assert - Component calls CancelSwapDevice() which clears the swap UI even on failure
        // This means "New Device Identifier" should no longer be in markup after the operation
        cut.WaitForAssertion(() => cut.Markup.ShouldNotContain("New Device Identifier"), timeout: TimeSpan.FromSeconds(5));
        this.MerchantUIService.SwapMerchantDevice(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId, "DEV123", "DEV456").Called(Count.Once());
    }

    // Helper methods
    private void SetupSuccessfulDataLoad(Guid merchantId,
                                         string merchantName = "Test Merchant",
                                         string merchantReference = "MERCH001",
                                         List<MerchantModels.MerchantOperatorModel>? assignedOperators = null,
                                         List<OperatorModels.OperatorDropDownModel>? availableOperators = null,
                                         List<MerchantModels.MerchantContractModel>? assignedContracts = null,
                                         List<ContractModels.ContractDropDownModel>? availableContracts = null,
                                         List<MerchantModels.MerchantDeviceModel>? assignedDevices = null)
    {
        MerchantModels.MerchantModel merchant = new() {
            MerchantId = merchantId,
            MerchantName = merchantName,
            MerchantReference = merchantReference,
            AddressId = Guid.NewGuid(),
            AddressLine1 = "123 Test St",
            AddressLine2 = "Suite 100",
            Town = "Test Town",
            Region = "Test Region",
            PostalCode = "12345",
            Country = "United Kingdom",
            ContactId = Guid.NewGuid(),
            ContactName = "Test Contact",
            ContactEmailAddress = "test@example.com",
            ContactPhoneNumber = "1234567890",
            SettlementSchedule = "Immediate",
            Balance = 1000.00m,
            AvailableBalance = 500.00m
        };

        var openingHours = new MerchantModels.MerchantOpeningHoursModel
        {
            Monday = new MerchantModels.DayOpeningHoursModel { Opening = "0800", Closing = "1700" },
            Tuesday = new MerchantModels.DayOpeningHoursModel { Opening = "0800", Closing = "1700" },
            Wednesday = new MerchantModels.DayOpeningHoursModel { Opening = "0800", Closing = "1700" },
            Thursday = new MerchantModels.DayOpeningHoursModel { Opening = "0800", Closing = "1700" },
            Friday = new MerchantModels.DayOpeningHoursModel { Opening = "0800", Closing = "1700" },
            Saturday = new MerchantModels.DayOpeningHoursModel { Opening = "0900", Closing = "1600" },
            Sunday = new MerchantModels.DayOpeningHoursModel { Opening = "1000", Closing = "1500" }
        };

        this.MerchantUIService.GetMerchant(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(merchant));

        this.MerchantUIService.GetMerchantOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(assignedOperators ?? new List<MerchantModels.MerchantOperatorModel>()));

        this.MerchantUIService.GetMerchantContracts(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(assignedContracts ?? new List<MerchantModels.MerchantContractModel>()));

        this.MerchantUIService.GetMerchantDevices(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(assignedDevices ?? new List<MerchantModels.MerchantDeviceModel>()));
        this.MerchantUIService.GetMerchantOpeningHours(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), merchantId)
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(openingHours));

        this.OperatorUIService.GetOperatorsForDropDown(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(availableOperators ?? new List<OperatorModels.OperatorDropDownModel>()));

        this.ContractUIService.GetContractsForDropDown(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(availableContracts ?? new List<ContractModels.ContractDropDownModel>()));
    }

    private void SetupSuccessfulDataLoadWithOperators(Guid merchantId, List<OperatorModels.OperatorDropDownModel> operators)
        => SetupSuccessfulDataLoad(merchantId, availableOperators: operators);

    private void SetupSuccessfulDataLoadWithAssignedOperators(Guid merchantId, List<MerchantModels.MerchantOperatorModel> assignedOperators)
        => SetupSuccessfulDataLoad(merchantId, assignedOperators: assignedOperators);

    private void SetupSuccessfulDataLoadWithContracts(Guid merchantId, List<ContractModels.ContractDropDownModel> contracts)
        => SetupSuccessfulDataLoad(merchantId, availableContracts: contracts);

    private void SetupSuccessfulDataLoadWithAssignedContracts(Guid merchantId, List<MerchantModels.MerchantContractModel> assignedContracts)
        => SetupSuccessfulDataLoad(merchantId, assignedContracts: assignedContracts);

    private static void PopulateValidOpeningHours(IRenderedComponent<MerchantsEdit> cut)
    {
        cut.Find("#mondayOpening").Change("0800");
        cut.Find("#mondayClosing").Change("1700");
        cut.Find("#tuesdayOpening").Change("0800");
        cut.Find("#tuesdayClosing").Change("1700");
        cut.Find("#wednesdayOpening").Change("0800");
        cut.Find("#wednesdayClosing").Change("1700");
        cut.Find("#thursdayOpening").Change("0800");
        cut.Find("#thursdayClosing").Change("1700");
        cut.Find("#fridayOpening").Change("0800");
        cut.Find("#fridayClosing").Change("1700");
        cut.Find("#saturdayOpening").Change("0900");
        cut.Find("#saturdayClosing").Change("1600");
        cut.Find("#sundayOpening").Change("0800");
        cut.Find("#sundayClosing").Change("1800");
    }
}
