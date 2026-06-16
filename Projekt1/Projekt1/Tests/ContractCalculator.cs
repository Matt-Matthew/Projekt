namespace Projekt1.Tests;
using System;
public class ContractCalculator
{
    public decimal CalculateFinalPrice(decimal basePrice, int suppYears, decimal promoDiscount, bool isRegularCustomer)
    {
        if (basePrice < 0 || suppYears < 0)
        {
            throw new ArgumentException("Values cant be negative");
        }

        decimal suppPrice = suppYears * 1000;
        decimal orginalPrice = basePrice + suppPrice;

        decimal totalDiscount = promoDiscount;
        if (isRegularCustomer)
        {
            totalDiscount += 5;
        }
        return orginalPrice * (1-(totalDiscount/100));
    }
}