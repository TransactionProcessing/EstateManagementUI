using AngleSharp.Dom;
using Bunit;
using EstateManagementUI.BlazorServer.Components.Pages.Contracts;
using EstateManagementUI.BlazorServer.Components.Permissions;
using EstateManagementUI.BlazorServer.Models;
using EstateManagementUI.BlazorServer.Permissions;
using EstateManagementUI.BusinessLogic.Requests;
using MediatR;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Imposter.Abstractions;
using Shouldly;
using TransactionProcessing.UnionResults;
using TransactionProcessor.DataTransferObjects.Responses.Contract;

namespace EstateManagementUI.BlazorServer.Tests.Pages.Contracts;

public class ContractsEditPageTests : BaseTest
{
    [Fact]
    public void ContractsEdit_RendersCorrectly()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));

        // Assert
        cut.Markup.ShouldContain("Edit Contract");
    }

    [Fact]
    public void ContractsEdit_DisplaysContractDetails()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("Test Contract");
        cut.Markup.ShouldContain("Test Operator");
    }

    [Fact]
    public void ContractsEdit_HasCorrectPageTitle()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));

        // Assert
        var pageTitle = cut.FindComponent<Microsoft.AspNetCore.Components.Web.PageTitle>();
        pageTitle.Instance.ChildContent.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_UpdateContractButton_CanBeFound()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find Update Contract button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? updateButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Update Contract"));

        // Assert
        updateButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_AddProductButton_CanBeFound()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find Add Product button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product"));

        // Assert
        addProductButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_AddProductButton_OpensModal()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find and click Add Product button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product"));
        addProductButton.ShouldNotBeNull();
        addProductButton.Click();

        // Assert - Modal should be visible
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add New Product"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ContractsEdit_WithProducts_DisplaysProductList()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = Guid.NewGuid(),
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 2,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("Product 1");
        cut.Markup.ShouldContain("Display 1");
    }

    [Fact]
    public void ContractsEdit_WithProducts_HasRemoveProductButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find remove button (it has a trash icon svg)
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        var removeButton = buttons.FirstOrDefault(b =>
            b.GetAttribute("title") == "Remove Product");

        // Assert
        removeButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_WithProductHavingFees_HasAddFeeButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 1,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>
                    {
                        new ContractModels.ContractProductTransactionFeeModel
                        {
                            TransactionFeeId = Guid.NewGuid(),
                            Description = "Fee 1",
                            Value = 1.5m,
                            CalculationType = 0,
                            FeeType = 0
                        }
                    }
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find Add Fee button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addFeeButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Fee"));

        // Assert
        addFeeButton.ShouldNotBeNull();
        cut.Markup.ShouldContain("Fee 1");
    }

    [Fact]
    public void ContractsEdit_AddFeeButton_OpensModal()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find and click Add Fee button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addFeeButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Fee"));
        addFeeButton.ShouldNotBeNull();
        addFeeButton.Click();

        // Assert - Modal should be visible
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add Transaction Fee"), timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void ContractsEdit_WithNoProducts_ShowsEmptyState()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("No products added yet");
    }

    [Fact]
    public void ContractsEdit_BackToListButton_NavigatesToContractsIndex() {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find and click Back to List button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? backButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Back to List"));
        backButton.ShouldNotBeNull();
        backButton.Click();

        // Assert
        _fakeNavigationManager.Uri.ShouldContain("/contracts");
    }

    [Fact]
    public void ContractsEdit_ProductModal_HasCancelButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open the modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product"));
        addProductButton?.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add New Product"), timeout: TimeSpan.FromSeconds(5));

        // Find cancel button in modal (type="button" excludes submit buttons)
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? cancelButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Cancel") &&
            b.GetAttribute("type") == "button");

        // Assert
        cancelButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_FeeModal_HasCancelButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open the modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addFeeButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Fee"));
        addFeeButton?.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add Transaction Fee"), timeout: TimeSpan.FromSeconds(5));

        // Find cancel button in modal (type="button" excludes submit buttons)
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? cancelButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Cancel") &&
            b.GetAttribute("type") == "button");

        // Assert
        cancelButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_WithTransactionFees_HasRemoveFeeButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var feeId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 1,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>
                    {
                        new ContractModels.ContractProductTransactionFeeModel
                        {
                            TransactionFeeId = feeId,
                            Description = "Fee 1",
                            Value = 1.5m,
                            CalculationType = 0,
                            FeeType = 0
                        }
                    }
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find remove fee button (it has a trash icon svg and title)
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        var removeFeeButton = buttons.FirstOrDefault(b =>
            b.GetAttribute("title") == "Remove Fee");

        // Assert
        removeFeeButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_DisplaysOperatorNameAsReadOnly()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("Test Operator");
        cut.Markup.ShouldContain("Operator cannot be changed after contract creation");
    }

    [Fact]
    public void ContractsEdit_UpdateContractButton_Exists()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert - Find Update Contract button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? updateButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Update Contract"));
        updateButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_AddProductModal_HasRequiredFields()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product") && b.GetAttribute("type") != "submit");
        addProductButton.ShouldNotBeNull();
        addProductButton.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add New Product"), timeout: TimeSpan.FromSeconds(5));

        // Assert - Check form has required fields
        cut.Markup.ShouldContain("Product Name");
        cut.Markup.ShouldContain("Display Text");
        cut.Markup.ShouldContain("Variable Value");
        cut.Markup.ShouldContain("Value");

        // Check submit button exists
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? submitButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Add Product") && b.GetAttribute("type") == "submit");
        submitButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_AddProductModal_HasSubmitButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product") && b.GetAttribute("type") != "submit");
        addProductButton.ShouldNotBeNull();
        addProductButton.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add New Product"), timeout: TimeSpan.FromSeconds(5));

        // Assert - Check submit button exists
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? submitButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Add Product") && b.GetAttribute("type") == "submit");
        submitButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_AddProductModal_HasVariableValueCheckbox()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product") && b.GetAttribute("type") != "submit");
        addProductButton.ShouldNotBeNull();
        addProductButton.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add New Product"), timeout: TimeSpan.FromSeconds(5));

        // Assert - Check variable value checkbox exists
        cut.Markup.ShouldContain("Variable Value");
        var checkbox = cut.Find("input[type='checkbox']");
        checkbox.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_AddFeeModal_HasRequiredFields()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addFeeButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Fee"));
        addFeeButton.ShouldNotBeNull();
        addFeeButton.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add Transaction Fee"), timeout: TimeSpan.FromSeconds(5));

        // Assert - Check form has required fields
        cut.Markup.ShouldContain("Description");
        cut.Markup.ShouldContain("Calculation Type");
        cut.Markup.ShouldContain("Fee Type");
        cut.Markup.ShouldContain("Fee Value");

        // Check submit button exists
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? submitButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Add Fee") && b.GetAttribute("type") == "submit");
        submitButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_AddFeeModal_HasSubmitButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addFeeButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Fee"));
        addFeeButton.ShouldNotBeNull();
        addFeeButton.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add Transaction Fee"), timeout: TimeSpan.FromSeconds(5));

        // Assert - Check submit button exists
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? submitButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Add Fee") && b.GetAttribute("type") == "submit");
        submitButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_RemoveProduct_HasRemoveButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert - Find remove product button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        var removeButton = buttons.FirstOrDefault(b =>
            b.GetAttribute("title") == "Remove Product");
        removeButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_RemoveFee_HasRemoveButton()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var feeId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 1,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>
                    {
                        new ContractModels.ContractProductTransactionFeeModel
                        {
                            TransactionFeeId = feeId,
                            Description = "Fee 1",
                            Value = 1.5m,
                            CalculationType = 0,
                            FeeType = 0
                        }
                    }
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert - Find remove fee button
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        var removeFeeButton = buttons.FirstOrDefault(b =>
            b.GetAttribute("title") == "Remove Fee");
        removeFeeButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_ProductModal_HasCancelButtonWithCorrectType()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open the modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product"));
        addProductButton?.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add New Product"), timeout: TimeSpan.FromSeconds(5));

        // Assert - Check cancel button exists with correct type
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? cancelButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Cancel") &&
            b.GetAttribute("type") == "button");
        cancelButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_FeeModal_HasCancelButtonWithCorrectType()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open the modal
        IReadOnlyList<IElement> buttons = cut.FindAll("button");
        IElement? addFeeButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Fee"));
        addFeeButton?.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add Transaction Fee"), timeout: TimeSpan.FromSeconds(5));

        // Assert - Check cancel button exists with correct type
        IReadOnlyList<IElement> modalButtons = cut.FindAll("button");
        IElement? cancelButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Cancel") &&
            b.GetAttribute("type") == "button");
        cancelButton.ShouldNotBeNull();
    }

    [Fact]
    public void ContractsEdit_WithMultipleProducts_DisplaysAllProducts()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = Guid.NewGuid(),
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                },
                new ContractModels.ContractProductModel
                {
                    ContractProductId = Guid.NewGuid(),
                    ProductName = "Product 2",
                    DisplayText = "Display 2",
                    ProductType = ProductType.NotSet,
                    Value = "200",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("Product 1");
        cut.Markup.ShouldContain("Product 2");
        cut.Markup.ShouldContain("Display 1");
        cut.Markup.ShouldContain("Display 2");
    }

    [Fact]
    public void ContractsEdit_WithMultipleFees_DisplaysAllFees()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 2,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>
                    {
                        new ContractModels.ContractProductTransactionFeeModel
                        {
                            TransactionFeeId = Guid.NewGuid(),
                            Description = "Fee 1",
                            Value = 1.5m,
                            CalculationType = 0,
                            FeeType = 0
                        },
                        new ContractModels.ContractProductTransactionFeeModel
                        {
                            TransactionFeeId = Guid.NewGuid(),
                            Description = "Fee 2",
                            Value = 2.5m,
                            CalculationType = CalculationType.Fixed,
                            FeeType = FeeType.Merchant
                        }
                    }
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Assert
        cut.Markup.ShouldContain("Fee 1");
        cut.Markup.ShouldContain("Fee 2");
    }

    [Fact]
    public async Task ContractsEdit_AddProduct_CallsServiceAndReloadsContract()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var estateId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>()
        };

        var contractWithProduct = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = Guid.NewGuid(),
                    ProductName = "New Product",
                    DisplayText = "New Display",
                    ProductType = ProductType.NotSet,
                    Value = "50",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        this.ContractUIService.AddProductToContract(
                Arg<CorrelationId>.Any(),
                Arg<Guid>.Any(),
                Arg<Guid>.Any(),
                Arg<ContractModels.AddProductModel>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok())
            .Callback((_, _, _, _) =>
            {
                // After successful add, GetContract should return updated contract
                this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
                    .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contractWithProduct));
                return Task.CompletedTask;
            });

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.Instance.SetDelayOverride(0);
        cut.Render(); // required to trigger re-render
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open Add Product Modal
        var buttons = cut.FindAll("button");
        var addProductButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Product") && b.GetAttribute("type") != "submit");
        addProductButton.ShouldNotBeNull();
        addProductButton.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add New Product"), timeout: TimeSpan.FromSeconds(5));

        // Fill in product form
        var productNameInput = cut.Find("input[placeholder='Enter product name']");
        productNameInput.Change("New Product");

        var displayTextInput = cut.Find("input[placeholder='Enter display text']");
        displayTextInput.Change("New Display");

        var valueInput = cut.Find("input[placeholder='Enter value']");
        valueInput.Change("50");

        // Submit form
        var modalButtons = cut.FindAll("button");
        var submitButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Add Product") && b.GetAttribute("type") == "submit");
        submitButton.ShouldNotBeNull();

        await cut.InvokeAsync(() => submitButton.Click());

        // Wait for success message to appear
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Product added successfully"), timeout: TimeSpan.FromSeconds(5));

        // Assert
        this.ContractUIService.AddProductToContract(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            contractId,
            Arg<ContractModels.AddProductModel>.Is(p =>
                p.ProductName == "New Product" &&
                p.DisplayText == "New Display")).Called(Count.Once());

        // Verify contract was reloaded (called at least twice - once on init, once after add)
        this.ContractUIService.GetContract(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            contractId).Called(Count.AtLeast(2));
    }

    [Fact]
    public async Task ContractsEdit_AddFee_CallsServiceAndReloadsContract()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        var contractWithFee = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 1,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>
                    {
                        new ContractModels.ContractProductTransactionFeeModel
                        {
                            TransactionFeeId = Guid.NewGuid(),
                            Description = "New Fee",
                            Value = 1.5m,
                            CalculationType = CalculationType.Fixed,
                            FeeType = FeeType.Merchant
                        }
                    }
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        this.ContractUIService.AddTransactionFeeToProduct(
                Arg<CorrelationId>.Any(),
                Arg<Guid>.Any(),
                Arg<Guid>.Any(),
                Arg<Guid>.Any(),
                Arg<ContractModels.AddTransactionFeeModel>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok())
            .Callback((_, _, _, _, _) =>
            {
                // After successful add, GetContract should return updated contract
                this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
                    .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contractWithFee));
                return Task.CompletedTask;
            });

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.Instance.SetDelayOverride(0);
        cut.Render(); // required to trigger re-render
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Open Add Fee Modal
        var buttons = cut.FindAll("button");
        var addFeeButton = buttons.FirstOrDefault(b => b.TextContent.Contains("Add Fee"));
        addFeeButton.ShouldNotBeNull();
        addFeeButton.Click();

        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Add Transaction Fee"), timeout: TimeSpan.FromSeconds(5));

        // Fill in fee form
        var descriptionInput = cut.Find("input[placeholder='Enter fee description']");
        descriptionInput.Change("New Fee");

        var calculationTypeSelect = cut.FindAll("select").FirstOrDefault(s =>
            s.OuterHtml.Contains("Select Calculation Type"));
        calculationTypeSelect.ShouldNotBeNull();
        calculationTypeSelect.Change("0"); // Fixed

        var feeTypeSelect = cut.FindAll("select").FirstOrDefault(s =>
            s.OuterHtml.Contains("Select Fee Type"));
        feeTypeSelect.ShouldNotBeNull();
        feeTypeSelect.Change("0"); // Merchant

        var feeValueInput = cut.Find("input[placeholder='Enter fee value']");
        feeValueInput.Change("1.5");

        // Submit form
        var modalButtons = cut.FindAll("button");
        var submitButton = modalButtons.FirstOrDefault(b =>
            b.TextContent.Contains("Add Fee") && b.GetAttribute("type") == "submit");
        submitButton.ShouldNotBeNull();

        await cut.InvokeAsync(() => submitButton.Click());

        // Wait for success message to appear
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Transaction fee added successfully"), timeout: TimeSpan.FromSeconds(5));

        // Assert
        this.ContractUIService.AddTransactionFeeToProduct(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            contractId,
            productId,
            Arg<ContractModels.AddTransactionFeeModel>.Is(f =>
                f.Description == "New Fee" &&
                f.FeeValue == 1.5m)).Called(Count.Once());

        // Verify contract was reloaded
        this.ContractUIService.GetContract(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            contractId).Called(Count.AtLeast(2));
    }

    [Fact]
    public async Task ContractsEdit_RemoveProduct_ShowsNotSupportedMessage()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find and click Remove Product button
        var buttons = cut.FindAll("button");
        var removeButton = buttons.FirstOrDefault(b => b.GetAttribute("title") == "Remove Product");
        removeButton.ShouldNotBeNull();

        await cut.InvokeAsync(() => removeButton.Click());

        // Assert - Should show error message about unsupported feature
        cut.WaitForAssertion(() =>
            cut.Markup.ShouldContain("Product removal is not yet supported by the backend API"),
            timeout: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task ContractsEdit_RemoveFee_CallsServiceAndReloadsContract()
    {
        // Arrange
        var contractId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var feeId = Guid.NewGuid();
        var contract = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 1,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>
                    {
                        new ContractModels.ContractProductTransactionFeeModel
                        {
                            TransactionFeeId = feeId,
                            Description = "Fee to Remove",
                            Value = 1.5m,
                            CalculationType = CalculationType.Fixed,
                            FeeType = FeeType.Merchant
                        }
                    }
                }
            }
        };

        var contractWithoutFee = new ContractModels.ContractModel
        {
            ContractId = contractId,
            Description = "Test Contract",
            OperatorName = "Test Operator",
            Products = new List<ContractModels.ContractProductModel>
            {
                new ContractModels.ContractProductModel
                {
                    ContractProductId = productId,
                    ProductName = "Product 1",
                    DisplayText = "Display 1",
                    ProductType = ProductType.NotSet,
                    Value = "100",
                    NumberOfFees = 0,
                    TransactionFees = new List<ContractModels.ContractProductTransactionFeeModel>()
                }
            }
        };

        this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contract));

        this.ContractUIService.RemoveTransactionFeeFromProduct(
                Arg<CorrelationId>.Any(),
                Arg<Guid>.Any(),
                Arg<Guid>.Any(),
                Arg<Guid>.Any(),
                Arg<Guid>.Any())
            .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok())
            .Callback((_, _, _, _, _) =>
            {
                // After successful removal, GetContract should return updated contract
                this.ContractUIService.GetContract(Arg<CorrelationId>.Any(), Arg<Guid>.Any(), Arg<Guid>.Any())
                    .ReturnsAsync(TransactionProcessing.UnionResults.Results.Ok(contractWithoutFee));
                return Task.CompletedTask;
            });

        // Act
        var cut = Render<Edit>(parameters => parameters
            .Add(p => p.ContractId, contractId));
        cut.Instance.SetDelayOverride(0);
        cut.Render(); // required to trigger re-render
        cut.WaitForState(() => !cut.Markup.Contains("animate-spin"), TimeSpan.FromSeconds(5));

        // Find and click Remove Fee button
        var buttons = cut.FindAll("button");
        var removeFeeButton = buttons.FirstOrDefault(b => b.GetAttribute("title") == "Remove Fee");
        removeFeeButton.ShouldNotBeNull();

        await cut.InvokeAsync(() => removeFeeButton.Click());

        // Wait for success message to appear
        cut.WaitForAssertion(() => cut.Markup.ShouldContain("Transaction fee removed successfully"), timeout: TimeSpan.FromSeconds(5));

        // Assert
        this.ContractUIService.RemoveTransactionFeeFromProduct(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            contractId,
            productId,
            feeId).Called(Count.Once());

        // Verify contract was reloaded
        this.ContractUIService.GetContract(
            Arg<CorrelationId>.Any(),
            Arg<Guid>.Any(),
            contractId).Called(Count.AtLeast(2));
    }
}
