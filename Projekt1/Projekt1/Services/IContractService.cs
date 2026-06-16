using Projekt1.DTOs;

namespace Projekt1.Services;

public interface IContractService
{
    Task CreateContractAsync(CreateContractDto dto);
    Task PayContractAsync(PayContractDto dto);
    
}