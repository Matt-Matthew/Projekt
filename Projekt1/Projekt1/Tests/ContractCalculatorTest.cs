namespace Projekt1.Tests;
using Xunit;

public class ContractCalculatorTest
{
    [Fact]
    public void CalculateContractPrice_NoDiscounts_ReturnOrginalPriceAndSupport()
    {
        var calculator = new ContractCalculator();
        decimal basePrice = 5000;
        
        var res = calculator.CalculateFinalPrice(basePrice,suppYears : 2,promoDiscount:0,isRegularCustomer:false);
        
        Assert.Equal(7000,res);
    }
    [Fact]
    public void CalculateFinalPrice_NegativeValue_ThrowsException()
    {
        var calculator = new ContractCalculator();
        Assert.Throws<ArgumentException>(() => calculator.CalculateFinalPrice(-100m,1,0,false));
        
    }

    [Theory]
    [InlineData(5000, 0, 10, false, 4500)]
    [InlineData(5000, 0, 0, true, 4750)]
    [InlineData(5000, 1, 10, true, 5100)]
    public void CalculateFinalPrice_Discounts_ReturnCorrectValue(
        decimal basePrice, int suppYears, decimal promoDiscount, bool isRegularCustomer, decimal expected)
    {
        var calculator = new ContractCalculator();
        var res = calculator.CalculateFinalPrice(basePrice,suppYears,promoDiscount,isRegularCustomer);
        Assert.Equal(expected, res);
    }
   
}

