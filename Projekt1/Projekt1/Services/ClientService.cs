using Microsoft.EntityFrameworkCore;
using Projekt1.Data;
using Projekt1.DTOs;
using Projekt1.Models;
using Projekt1.Exceptions;
namespace Projekt1.Services;

public class ClientService : IClientService
{
    
    private readonly AppDbContext _dbContext;
    
    public ClientService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task CreatePersonAsync(CreatePersonDto dto)
    {
        var peselExists =await _dbContext.People.FirstOrDefaultAsync(p=> p.Pesel == dto.Pesel);
        if (peselExists != null)
        {
         throw new ConflictException("Pesel already exists");   
        }
        var newPerson = new Person()
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber,
            Pesel = dto.Pesel,
            IsDeleted = false
        };
        
        _dbContext.People.Add(newPerson);
        await _dbContext.SaveChangesAsync();
        

    }

    public async Task CreateCompanyAsync(CreateCompanyDto dto)
    {
        var KRSExists = await _dbContext.Companies.FirstOrDefaultAsync(c => c.KRS.Equals(dto.KRS));
        if (KRSExists != null)
        {
            throw new ConflictException("KRS already exists");
        }

        var newCompany = new Company()
        {
            Name = dto.Name,
            Address = dto.Address,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            KRS = dto.KRS,
            IsDeleted = false
        };
        _dbContext.Companies.Add(newCompany);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdatePersonAsync(int id, UpdatePersonDto dto)
    {
        var person = await _dbContext.People.FirstOrDefaultAsync(p => p.Id == id);
        if (person == null)
        {
            throw new NotFoundException("Person not found");
        }
        
        person.FirstName = dto.FirstName;
        person.LastName = dto.LastName;
        person.Address = dto.Address;
        person.Email = dto.Email;
        person.PhoneNumber = dto.PhoneNumber;
        
        _dbContext.Update(person);
        await _dbContext.SaveChangesAsync();
        
    }

    public async Task UpdateCompanyAsync(int id, UpdateCompanyDto dto)
    {
        var company = await _dbContext.Companies.FirstOrDefaultAsync(c => c.Id == id);
        if (company == null)
        {
            throw new NotFoundException("Company not found");
        }
        company.Name = dto.Name;
        company.Address = dto.Address;
        company.Email = dto.Email;
        company.PhoneNumber = dto.PhoneNumber;
        
        _dbContext.Companies.Update(company);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeletePersonAsync(int id)
    {
        var client = await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
        {
            throw new NotFoundException("Client not found");
        }

        if (client is Company)
        {
            throw new ConflictException("Company cant be deleted");
        }

        if (client is Person person)
        {
            person.IsDeleted = true;
        }
        
        await _dbContext.SaveChangesAsync();
    }
}