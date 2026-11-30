using Bunit;
using EstateManagementUI.BlazorServer.Components.Permissions;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BlazorServer.Tests.Pages.FileProcessing;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;
using OperatorsIndex = EstateManagementUI.BlazorServer.Components.Pages.Operators.Index;

namespace EstateManagementUI.BlazorServer.Tests.Pages.Operators;

public class OperatorsIndexPageTests : BaseTest
{
    [Fact]
    public void OperatorsIndex_RendersCorrectly()
    {
        // Arrange
        var operators = new List<OperatorModels.OperatorModel>
        {
            new OperatorModels.OperatorModel
            {
                OperatorId = Guid.NewGuid(),
                Name = "Test Operator",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            }
        };

        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        // Act
        var cut = Render<OperatorsIndex>();

        // Assert
        cut.Markup.ShouldContain("Operator Management");
    }

    [Fact]
    public void OperatorsIndex_WithNoOperators_ShowsEmptyState()
    {
        // Arrange
        var emptyList = new List<OperatorModels.OperatorModel>();
        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(emptyList));

        // Act
        var cut = Render<OperatorsIndex>();
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"));

        // Assert
        cut.Markup.ShouldContain("No operators found");
    }

    [Fact]
    public void OperatorsIndex_WithOperators_DisplaysOperatorList()
    {
        // Arrange
        var operators = new List<OperatorModels.OperatorModel>
        {
            new OperatorModels.OperatorModel
            {
                OperatorId = Guid.NewGuid(),
                Name = "Operator 1",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            },
            new OperatorModels.OperatorModel
            {
                OperatorId = Guid.NewGuid(),
                Name = "Operator 2",
                RequireCustomMerchantNumber = false,
                RequireCustomTerminalNumber = true
            }
        };

        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        // Act
        var cut = Render<OperatorsIndex>();
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("Operator 1");
        cut.Markup.ShouldContain("Operator 2");
    }

    [Fact]
    public void OperatorsIndex_DisplaysCustomNumberRequirements()
    {
        // Arrange
        var operators = new List<OperatorModels.OperatorModel>
        {
            new OperatorModels.OperatorModel
            {
                OperatorId = Guid.NewGuid(),
                Name = "Test Operator",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            }
        };

        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        // Act
        var cut = Render<OperatorsIndex>();
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("Custom Merchant Number");
        cut.Markup.ShouldContain("Custom Terminal Number");
    }

    [Fact]
    public void OperatorsIndex_HasCorrectPageTitle()
    {
        // Arrange
        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(new List<OperatorModels.OperatorModel>()));

        // Act
        var cut = Render<OperatorsIndex>();

        // Assert
        var pageTitle = cut.FindComponent<Microsoft.AspNetCore.Components.Web.PageTitle>();
        pageTitle.Instance.ChildContent.ShouldNotBeNull();
    }

    [Fact]
    public void OperatorsIndex_AddNewOperatorButton_NavigatesToNewOperatorPage()
    {
        // Arrange
        var operators = new List<OperatorModels.OperatorModel>
        {
            new OperatorModels.OperatorModel
            {
                OperatorId = Guid.NewGuid(),
                Name = "Test Operator",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            }
        };

        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        var cut = Render<OperatorsIndex>();
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find and click "Add New Operator" button
        var buttons = cut.FindAll("button");
        var addNewOperatorButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add New Operator"));
        addNewOperatorButton.ShouldNotBeNull();
        addNewOperatorButton.Click();

        // Assert
        _fakeNavigationManager.Uri.ShouldContain("/operators/new");
    }

    [Fact]
    public void OperatorsIndex_ViewButton_NavigatesToOperatorViewPage()
    {
        // Arrange
        var operatorId = Guid.NewGuid();
        var operators = new List<OperatorModels.OperatorModel>
        {
            new OperatorModels.OperatorModel
            {
                OperatorId = operatorId,
                Name = "Test Operator",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            }
        };

        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        var cut = Render<OperatorsIndex>();
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find and click View button (button with eye icon/title="View")
        var buttons = cut.FindAll("button");
        var viewButton = buttons.FirstOrDefault(b => b.GetAttribute("title") == "View");
        viewButton.ShouldNotBeNull();
        viewButton.Click();

        // Assert
        _fakeNavigationManager.Uri.ShouldContain($"/operators/{operatorId}");
    }

    [Fact]
    public void OperatorsIndex_EditButton_NavigatesToOperatorEditPage()
    {
        // Arrange
        var operatorId = Guid.NewGuid();
        var operators = new List<OperatorModels.OperatorModel>
        {
            new OperatorModels.OperatorModel
            {
                OperatorId = operatorId,
                Name = "Test Operator",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            }
        };

        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        var cut = Render<OperatorsIndex>();
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find and click Edit button (button with title="Edit")
        var buttons = cut.FindAll("button");
        var editButton = buttons.FirstOrDefault(b => b.GetAttribute("title") == "Edit");
        editButton.ShouldNotBeNull();
        editButton.Click();

        // Assert
        _fakeNavigationManager.Uri.ShouldContain($"/operators/{operatorId}/edit");
    }

    [Fact]
    public void OperatorsIndex_TableRowClick_NavigatesToOperatorViewPage()
    {
        // Arrange
        var operatorId = Guid.NewGuid();
        var operators = new List<OperatorModels.OperatorModel>
        {
            new OperatorModels.OperatorModel
            {
                OperatorId = operatorId,
                Name = "Test Operator",
                RequireCustomMerchantNumber = true,
                RequireCustomTerminalNumber = false
            }
        };

        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(operators));

        var cut = Render<OperatorsIndex>();
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Act - Find and click table row
        var tableRows = cut.FindAll("tr");
        var operatorRow = tableRows.FirstOrDefault(tr => tr.TextContent.Contains("Test Operator"));
        operatorRow.ShouldNotBeNull();
        operatorRow.Click();

        // Assert
        _fakeNavigationManager.Uri.ShouldContain($"/operators/{operatorId}");
    }

    [Fact]
    public void OperatorsIndex_LoadOperators_LoadFails_NavigatesToError()
    {
        // Arrange
        this.OperatorUIService.GetOperators(Arg<CorrelationId>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(new TransactionProcessing.UnionResults.Error(TransactionProcessing.UnionResults.ErrorType.Failure, "The operation failed."));

        // Act
        var cut = Render<OperatorsIndex>();

        // Assert
        _fakeNavigationManager.Uri.ShouldContain("error");
    }
}
