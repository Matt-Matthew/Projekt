using Projekt1.DTOs;

namespace Projekt1.Services;

public interface ISubscriptionService
{
    Task CreateSubscriptionAsync(CreateSubscriptionDto dto);
    Task PaySubscriptionAsync(PaySubscriptionDto dto);
}