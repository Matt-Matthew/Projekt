using Projekt1.DTOs;
using Projekt1.Models;

namespace Projekt1.Services;

public interface IClientService
{
    Task CreatePersonAsync(CreatePersonDto dto);
    Task CreateCompanyAsync(CreateCompanyDto dto);
    
    Task UpdatePersonAsync(int id, UpdatePersonDto dto);
    Task UpdateCompanyAsync(int id, UpdateCompanyDto dto);
    
    Task DeletePersonAsync(int id);
    
}