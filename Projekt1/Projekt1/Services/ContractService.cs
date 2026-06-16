using Microsoft.EntityFrameworkCore;
using Projekt1.Data;
using Projekt1.DTOs;
using Projekt1.Exceptions;
using Projekt1.Models;

namespace Projekt1.Services;

public class ContractService : IContractService
{
    private readonly AppDbContext _dbContext;
    public ContractService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task CreateContractAsync(CreateContractDto dto)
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

            var isActiveContract = await _dbContext.Contracts.AnyAsync(c =>
                c.ClientId == dto.ClientId && c.SoftwareId == dto.SoftwareId && c.IsActive);
            
            var isActiveSubscription = await _dbContext.Subscriptions.AnyAsync(s =>
                s.ClientId == dto.ClientId && s.SoftwareId == dto.SoftwareId && s.IsActive);
            if (isActiveContract || isActiveSubscription)
            {
                throw new ConflictException(
                    "Client already have valid contract for this software or a valid subscription");
            }

            decimal basePrice = software.Price;
            decimal supportPrice = dto.AddSupportYears * 1000.00m;
            decimal orginalPrice = basePrice + supportPrice;

            decimal highestDiscountPrice = 0;
            Discount? bestDiscount = null;

            var activeDiscounts = await _dbContext.Discounts.Where(d =>
                    d.Type == TypeOfDiscount.Contract && d.DateFrom <= DateTime.Now && d.DateTo >= DateTime.Now)
                .ToListAsync();

            if (activeDiscounts.Any())
            {
                bestDiscount = activeDiscounts.OrderByDescending(d => d.ValuePerc).First();
                highestDiscountPrice = bestDiscount.ValuePerc;
            }

            var isRegularCustomer = await _dbContext.Contracts.AnyAsync(c => c.ClientId == dto.ClientId && c.IsSigned)
                                    || await _dbContext.Subscriptions.AnyAsync(s =>
                                        s.ClientId == dto.ClientId && s.IsActive);

            if (isRegularCustomer)
            {
                highestDiscountPrice += 5;
            }

            decimal finalPrice = orginalPrice * (1 - (highestDiscountPrice / 100));

            var contract = new Contract
            {
                ClientId = dto.ClientId,
                SoftwareId = dto.SoftwareId,
                SoftwareVersion = dto.SoftwareVersion,
                CreatedAt = DateTime.Now,
                PaymentDeadline = DateTime.Now.AddDays(dto.DaysToPay),
                UpdatesDate = DateTime.Now.AddYears(1 + dto.AddSupportYears),
                AddSupportYears = dto.AddSupportYears,
                PriceAfterDiscount = orginalPrice * (1 - (highestDiscountPrice / 100)),
                OriginalPrice = orginalPrice,
                FinalPrice = finalPrice,
                IsSigned = false,
                IsActive = true
            };

            _dbContext.Contracts.Add(contract);
            await _dbContext.SaveChangesAsync();

            if (bestDiscount != null)
            {
                var contracDiscount = new ContractDiscount()
                {
                    ContractId = contract.Id,
                    DiscountId = bestDiscount.Id,
                };
                _dbContext.ContractDiscounts.Add(contracDiscount);
                await _dbContext.SaveChangesAsync();
            }

            await _dbContext.SaveChangesAsync();
            
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task PayContractAsync(PayContractDto dto)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var contract = await _dbContext.Contracts.Include(c => c.Payments)
                .FirstOrDefaultAsync(c => c.Id == dto.ContractId && c.ClientId == dto.ClientId);
            if (contract == null)
            {
                throw new NotFoundException("Contract not found");
            }

            if (DateTime.Now > contract.PaymentDeadline && !contract.IsSigned)
            {
                contract.IsActive = false;
                foreach (var p in contract.Payments)
                {
                    p.IsMoneyReturned = true;
                }

                await _dbContext.SaveChangesAsync();
                throw new ConflictException("The deadline payment has passed");
            }

            var payment = new ContractPayment()
            {
                ContractId = dto.ContractId,
                Amount = dto.Amount,
                PaymentDate = DateTime.Now,
                IsMoneyReturned = false
            };

            _dbContext.ContractPayments.Add(payment);

            decimal totalPaid = contract.Payments.Sum(p => p.Amount) + dto.Amount;

            if (totalPaid >= contract.FinalPrice)
            {
                contract.IsSigned = true;
            }

            await _dbContext.SaveChangesAsync();
            
            await transaction.CommitAsync();
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw;
        }

    }
}