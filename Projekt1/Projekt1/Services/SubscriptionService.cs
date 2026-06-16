using Microsoft.EntityFrameworkCore;
using Projekt1.Data;
using Projekt1.DTOs;
using Projekt1.Exceptions;
using Projekt1.Models;

namespace Projekt1.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly AppDbContext _dbContext;
    
    public SubscriptionService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task CreateSubscriptionAsync(CreateSubscriptionDto dto)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var client = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == dto.ClientId);
            if (client == null)
            {
                throw new NotFoundException("Client not found");
            }

            var software = await _dbContext.Softwares.FirstOrDefaultAsync(s => s.Id == dto.SoftwareId);
            if (software == null)
            {
                throw new NotFoundException("Software not found");
            }

            var isActiveSubscription = await _dbContext.Subscriptions.AnyAsync(s =>
                s.ClientId == dto.ClientId && s.SoftwareId == dto.SoftwareId && s.IsActive);
            if (isActiveSubscription)
            {
                throw new ConflictException("Client already has active subscription for this software");
            }

            decimal basePrice = dto.PricePerPeriod;
            decimal promoDiscount = 0;
            decimal lolayDiscount = 0;

            Discount? bestDiscount = null;

            var activeDiscounts = await _dbContext.Discounts.Where(d => d.Type == TypeOfDiscount.Subscription &&
                                                                        d.DateFrom <= DateTime.Now
                                                                        && d.DateTo >= DateTime.Now).ToListAsync();

            if (activeDiscounts.Any())
            {
                bestDiscount = activeDiscounts.OrderByDescending(d => d.ValuePerc).First();
                promoDiscount = bestDiscount.ValuePerc;
            }

            var isRegularCustomer = await _dbContext.Contracts.AnyAsync(c => c.ClientId == dto.ClientId && c.IsSigned)
                                    || await _dbContext.Subscriptions.AnyAsync(s =>
                                        s.ClientId == dto.ClientId && s.IsActive);

            if (isRegularCustomer)
            {
                lolayDiscount = 5;
            }

            decimal regularPricePerPeriod = basePrice * (1 - (lolayDiscount / 100));

            decimal firstPaymentPrice = basePrice * (1 - ((promoDiscount + lolayDiscount) / 100));


            var subscription = new Subscription
            {
                ClientId = dto.ClientId,
                SoftwareId = dto.SoftwareId,
                Name = dto.Name,
                RenewalPeriod = dto.RenewalPeriod,
                PricePerPeriod = regularPricePerPeriod,
                IsActive = true,
                StartDate = DateTime.Now,
                CurrentPeriodEndDate = DateTime.Now.AddMonths(dto.RenewalPeriod)
            };

            _dbContext.Subscriptions.Add(subscription);

            var firstPayment = new SubscriptionPayment()
            {
                Subscription = subscription,
                PeriodStartDate = DateTime.Now,
                PeriodEndDate = DateTime.Now.AddMonths(dto.RenewalPeriod),
                PaidAmount = firstPaymentPrice,
                PaymentDate = DateTime.Now,

            };
            _dbContext.SubscriptionPayments.Add(firstPayment);

            await _dbContext.SaveChangesAsync();

            if (bestDiscount != null)
            {
                var subscriptionDiscount = new SubscriptionDiscount()
                {
                    SubscriptionId = subscription.Id,
                    DiscountId = bestDiscount.Id
                };
                _dbContext.SubscriptionDiscounts.Add(subscriptionDiscount);
                await _dbContext.SaveChangesAsync();
            }

            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task PaySubscriptionAsync(PaySubscriptionDto dto)
    {
        var subscription = await _dbContext.Subscriptions.FirstOrDefaultAsync(s => s.Id == dto.SubscriptionId);
        if (subscription == null)
        {
            throw new NotFoundException("Subscription not found");
        }
        
        //Jeżeli klient nie zapłacił za poprzednie okresy odnowienia, subskrypcja powinna zostać anulowana.
        if (subscription.CurrentPeriodEndDate.AddMonths(subscription.RenewalPeriod) < DateTime.Now)
        {
            subscription.IsActive = false;
            await _dbContext.SaveChangesAsync();
            throw new ConflictException("Subscription has been canceled due to unpaid periods");
        }
        
        if (subscription.CurrentPeriodEndDate > DateTime.Now && subscription.IsActive)
        {
            throw new ConflictException("Current period end date cannot be in the future");
        }

        if (!subscription.IsActive)
        {
            throw new ConflictException("Subscription is not active");
        }

        if (dto.Amount != subscription.PricePerPeriod)
        {
            throw new ConflictException("Subscription price must be equal to price per period");
        }

        var payment = new SubscriptionPayment()
        {
            SubscriptionId = dto.SubscriptionId,
            PaidAmount = dto.Amount,
            PaymentDate = DateTime.Now,
            PeriodStartDate = subscription.CurrentPeriodEndDate,
            PeriodEndDate = DateTime.Now.AddMonths(subscription.RenewalPeriod),
        };
        _dbContext.SubscriptionPayments.Add(payment);

        subscription.CurrentPeriodEndDate = DateTime.Now.AddMonths(subscription.RenewalPeriod);
        await _dbContext.SaveChangesAsync();
    }
}