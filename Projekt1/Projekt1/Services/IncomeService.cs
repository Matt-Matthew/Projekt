using Microsoft.EntityFrameworkCore;
using Projekt1.Data;
using Projekt1.DTOs;
using Projekt1.Exceptions;

namespace Projekt1.Services;

public class IncomeService : IIncomeService
{
    private readonly AppDbContext _dbContext;
    public IncomeService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IncomeResponseDto> GetCurrentIncomeAsync(int? id, string currency)
    {
        var contractIncome = await _dbContext.ContractPayments.Include(cp => cp.Contract)
            .Where(cp => (id == null || cp.Contract.SoftwareId == id)
                         && cp.IsMoneyReturned == false)
            .SumAsync(cp => cp.Amount);

        var subscriptionIncome = await _dbContext.SubscriptionPayments.Include(sp => sp.Subscription)
            .Where(sp => id == null || sp.Subscription.SoftwareId == id)
            .SumAsync(sp => sp.PaidAmount);
        
        decimal totalIncome = contractIncome + subscriptionIncome;
        decimal convertedCurrency = ConvertCurrency(totalIncome, currency);
        return new IncomeResponseDto()
        {
            TotalIncome = Math.Round(convertedCurrency, 2),
            Currency = currency,
            ProductId = id
        };
        
    }

    public async Task<IncomeResponseDto> GetPredictedIncomeAsync(int? id, string currency)
    {
        var currentIncomeDto = await GetCurrentIncomeAsync(id, "PLN");
        decimal currentIncome = currentIncomeDto.TotalIncome;

        var predictContractIncome = await _dbContext.Contracts.Include(c => c.Payments)
            .Where(c => c.IsActive && (id == null || id == c.SoftwareId) && c.IsSigned == false)
            .SumAsync(c => c.FinalPrice - c.Payments.Sum(p => p.Amount));

        var predictSubscriptionIncome = await _dbContext.Subscriptions
            .Where(s => s.IsActive && (id == null || id == s.SoftwareId))
            .SumAsync(s => s.PricePerPeriod);
        
        decimal totalPredictedIncome =  currentIncome + predictSubscriptionIncome + predictContractIncome;
        decimal convertedIncome = ConvertCurrency(totalPredictedIncome, currency);
        return new IncomeResponseDto()
        {
            TotalIncome = Math.Round(convertedIncome, 2),
            Currency = currency,
            ProductId = id
        };
        
    }

    private decimal ConvertCurrency(decimal amount,string selectedCurrency)
    {
        string currency = selectedCurrency;

        if (currency == "PLN")
        {
            return amount;
        }

        var currencyDictionary = new Dictionary<string, decimal>
        {
            { "USD", 4.00m },
            { "EUR", 4.50m },
            { "GBP", 5.00m },

        };

        if (currencyDictionary.ContainsKey(currency))
        {
            decimal rate = currencyDictionary[currency];
            return amount / rate;
        }
        
        throw new ConflictException("Currency not supported");
    }
}