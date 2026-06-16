using Projekt1.DTOs;

namespace Projekt1.Services;

public interface IIncomeService
{
    Task<IncomeResponseDto> GetCurrentIncomeAsync(int? id,string currency);
    Task<IncomeResponseDto> GetPredictedIncomeAsync(int? id, string currency);
}