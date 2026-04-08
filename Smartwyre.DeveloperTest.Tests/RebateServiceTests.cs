using System.ComponentModel;
using Moq;
using Smartwyre.DeveloperTest.Calculators;
using Smartwyre.DeveloperTest.Data;
using Smartwyre.DeveloperTest.Services;
using Smartwyre.DeveloperTest.Types;
using Xunit;

namespace Smartwyre.DeveloperTest.Tests;

public class RebateServiceTests
{
    private readonly Mock<IRebateDataStore> _rebateDataStore = new();
    private readonly Mock<IProductDataStore> _productDataStore = new();
    private readonly RebateService _sut;

    public RebateServiceTests()
    {
        _sut = new RebateService(
            _rebateDataStore.Object,
            _productDataStore.Object,
            [new FixedCashAmountCalculator(), new FixedRateRebateCalculator(), new AmountPerUomCalculator()]);
    }

    // -------------------------------------------------------------------------
    // FixedCashAmount
    // -------------------------------------------------------------------------

    [Fact]
    [Description("When the rebate is not found in the data store, the calculation should fail regardless of incentive type.")]
    public void Calculate_FixedCashAmount_RebateNotFound_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns((Rebate)null);
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product());

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When the product is not found in the data store, the FixedCashAmount calculation should fail.")]
    public void Calculate_FixedCashAmount_ProductNotFound_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns((Product)null);

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When the product does not have FixedCashAmount in its supported incentives flag, the calculation should fail.")]
    public void Calculate_FixedCashAmount_ProductDoesNotSupportIncentive_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate
        });

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When the rebate amount is zero, there is nothing to pay out and the calculation should fail.")]
    public void Calculate_FixedCashAmount_RebateAmountIsZero_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 0m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        });

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When all inputs are valid, the calculation should succeed and store the rebate amount as-is (fixed cash, no multiplication).")]
    public void Calculate_FixedCashAmount_ValidInputs_ReturnsTrue_AndStoresResult()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedCashAmount, Amount = 150m };

        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        });

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.True(result.Success);
        _rebateDataStore.Verify(x => x.StoreCalculationResult(rebate, 150m), Times.Once);
    }

    // -------------------------------------------------------------------------
    // FixedRateRebate
    // -------------------------------------------------------------------------

    [Fact]
    [Description("When the rebate is not found in the data store, the calculation should fail regardless of incentive type.")]
    public void Calculate_FixedRateRebate_RebateNotFound_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns((Rebate)null);
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product());

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When the product is not found in the data store, the FixedRateRebate calculation should fail.")]
    public void Calculate_FixedRateRebate_ProductNotFound_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.FixedRateRebate,
            Percentage = 0.1m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns((Product)null);

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When the product does not have FixedRateRebate in its supported incentives flag, the calculation should fail.")]
    public void Calculate_FixedRateRebate_ProductDoesNotSupportIncentive_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.FixedRateRebate,
            Percentage = 0.1m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        });

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Theory]
    [Description("When any factor in the formula (percentage, price, or volume) is zero, the result would be zero and the calculation should fail.")]
    [InlineData(0, 10, 5)]   // percentage = 0
    [InlineData(0.1, 0, 5)]  // price = 0
    [InlineData(0.1, 10, 0)] // volume = 0
    public void Calculate_FixedRateRebate_ZeroValues_ReturnsFalse(double percentage, double price, double volume)
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.FixedRateRebate,
            Percentage = (decimal)percentage
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate,
            Price = (decimal)price
        });

        var result = _sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "r1",
            ProductIdentifier = "p1",
            Volume = (decimal)volume
        });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When all inputs are valid, the calculation should succeed and store the amount as Price * Percentage * Volume.")]
    public void Calculate_FixedRateRebate_ValidInputs_ReturnsTrue_AndStoresCorrectAmount()
    {
        var rebate = new Rebate { Incentive = IncentiveType.FixedRateRebate, Percentage = 0.1m };

        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedRateRebate,
            Price = 200m
        });

        var result = _sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "r1",
            ProductIdentifier = "p1",
            Volume = 5m
        });

        // 200 * 0.1 * 5 = 100
        Assert.True(result.Success);
        _rebateDataStore.Verify(x => x.StoreCalculationResult(rebate, 100m), Times.Once);
    }

    // -------------------------------------------------------------------------
    // AmountPerUom
    // -------------------------------------------------------------------------

    [Fact]
    [Description("When the rebate is not found in the data store, the calculation should fail regardless of incentive type.")]
    public void Calculate_AmountPerUom_RebateNotFound_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns((Rebate)null);
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product());

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When the product is not found in the data store, the AmountPerUom calculation should fail.")]
    public void Calculate_AmountPerUom_ProductNotFound_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.AmountPerUom,
            Amount = 10m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns((Product)null);

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When the product does not have AmountPerUom in its supported incentives flag, the calculation should fail.")]
    public void Calculate_AmountPerUom_ProductDoesNotSupportIncentive_ReturnsFalse()
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.AmountPerUom,
            Amount = 10m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        });

        var result = _sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }

    [Theory]
    [Description("When either the rebate amount or the volume is zero, the result would be zero and the calculation should fail.")]
    [InlineData(0, 5)]  // amount = 0
    [InlineData(10, 0)] // volume = 0
    public void Calculate_AmountPerUom_ZeroValues_ReturnsFalse(double amount, double volume)
    {
        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.AmountPerUom,
            Amount = (decimal)amount
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        });

        var result = _sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "r1",
            ProductIdentifier = "p1",
            Volume = (decimal)volume
        });

        Assert.False(result.Success);
    }

    [Fact]
    [Description("When all inputs are valid, the calculation should succeed and store the amount as RebateAmount * Volume.")]
    public void Calculate_AmountPerUom_ValidInputs_ReturnsTrue_AndStoresCorrectAmount()
    {
        var rebate = new Rebate { Incentive = IncentiveType.AmountPerUom, Amount = 10m };

        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(rebate);
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.AmountPerUom
        });

        var result = _sut.Calculate(new CalculateRebateRequest
        {
            RebateIdentifier = "r1",
            ProductIdentifier = "p1",
            Volume = 3m
        });

        // 10 * 3 = 30
        Assert.True(result.Success);
        _rebateDataStore.Verify(x => x.StoreCalculationResult(rebate, 30m), Times.Once);
    }

    // -------------------------------------------------------------------------
    // No matching calculator
    // -------------------------------------------------------------------------

    [Fact]
    [Description("When no calculator is registered for the rebate's incentive type, the calculation should fail gracefully without throwing.")]
    public void Calculate_NoMatchingCalculator_ReturnsFalse()
    {
        var sut = new RebateService(
            _rebateDataStore.Object,
            _productDataStore.Object,
            []); // empty — no calculators registered

        _rebateDataStore.Setup(x => x.GetRebate(It.IsAny<string>())).Returns(new Rebate
        {
            Incentive = IncentiveType.FixedCashAmount,
            Amount = 100m
        });
        _productDataStore.Setup(x => x.GetProduct(It.IsAny<string>())).Returns(new Product
        {
            SupportedIncentives = SupportedIncentiveType.FixedCashAmount
        });

        var result = sut.Calculate(new CalculateRebateRequest { RebateIdentifier = "r1", ProductIdentifier = "p1" });

        Assert.False(result.Success);
    }
}
