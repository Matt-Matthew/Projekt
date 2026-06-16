using Microsoft.EntityFrameworkCore;
using Projekt1.Models;
namespace Projekt1.Data;

public class AppDbContext : DbContext
{
    public  AppDbContext() {}

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Client> Clients { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<ContractPayment> ContractPayments { get; set; }
    public DbSet<Discount> Discounts { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Person> People { get; set; }
    public DbSet<Software> Softwares { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<SubscriptionPayment> SubscriptionPayments { get; set; }
    public DbSet<ContractDiscount> ContractDiscounts { get; set; }
    public DbSet<SubscriptionDiscount> SubscriptionDiscounts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasDiscriminator<string>("ClientType").HasValue<Person>("Person").HasValue<Company>("Company");

        modelBuilder.Entity<Client>().HasQueryFilter(c => !c.IsDeleted);

        modelBuilder.Entity<Discount>().HasData(new List<Discount>()
        {
            new Discount()
            {
                Id = 1, Name = "Discount 1", ValuePerc = 1, DateFrom = new DateTime(2021, 1, 1),
                DateTo = new DateTime(2021, 1, 2), Type = TypeOfDiscount.Contract
            },
            new Discount()
            {
                Id = 2, Name = "Discount 2", ValuePerc = 2, DateFrom = new DateTime(2021, 2, 2),
                DateTo = new DateTime(2021, 2, 3), Type = TypeOfDiscount.Contract
            },
            new Discount()
            {
                Id = 3, Name = "Discount 3", ValuePerc = 3, DateFrom = new DateTime(2021, 3, 3),
                DateTo = new DateTime(2021, 3, 4), Type = TypeOfDiscount.Subscription
            }
        });

        modelBuilder.Entity<Employee>().HasData(new List<Employee>()
        {
            new Employee()
            {
                Id = 1, Login = "Login1", Password = "$2a$12$5txBuGRfuB4vteu1yQNMwOUvpZA70dum1f1G7uXPgRGnmRr8kwRU2", Role = EmployeeRole.Admin
            },
            new Employee()
            {
                Id = 2, Login = "Login2", Password = "$2a$12$6i4I8FMrxrrlCfwkNho4J.207NgBwUrzi2QqOvEnmqoZPcpawfJ3i", Role = EmployeeRole.Admin
            },
            new Employee()
            {
                Id = 3, Login = "Login3", Password = "$2a$12$HK.8j/qvQ/VInLVyHJMdZuZMsnEDYjjIN5ngYG0gxPfJ4offVuTs.", Role = EmployeeRole.Standard
            }
        });

        modelBuilder.Entity<Software>().HasData(new List<Software>()
        {
            new Software()
            {
                Id = 1, Name = "SoftwareName1", Description = "SoftwareDescription1", Category = SoftwareCat.Business,
                CurrentVersion = "1",Price = 500
            },
            new Software()
            {
                Id = 2, Name = "SoftwareName2", Description = "SoftwareDescription2", Category = SoftwareCat.Education,
                CurrentVersion = "2", Price = 1000
            },
            new Software()
            {
                Id = 3, Name = "SoftwareName3", Description = "SoftwareDescription3", Category = SoftwareCat.Finance,
                CurrentVersion = "3", Price = 1500
            }
        });

        modelBuilder.Entity<Person>().HasData(new List<Person>()
            {
                new Person()
                {
                    Id = 1, Address = "PersonAddress1",Email = "PersonEmail1",PhoneNumber = "111222333",IsDeleted = false,FirstName = "PersonFirstName1", LastName = "PersonLastName1", Pesel = "11111111111"
                },
                new Person()
                {
                    Id = 2, Address = "PersonAddress2",Email = "PersonEmail2",PhoneNumber = "222333444",IsDeleted = false,FirstName = "PersonFirstName2", LastName = "PersonLastName2", Pesel = "22222222222"
                },
                new Person()
                {
                    Id = 3, Address = "PersonAddress3",Email = "PersonEmail3",PhoneNumber = "333444555",IsDeleted = false,FirstName = "PersonFirstName3", LastName = "PersonLastName3", Pesel = "33333333333"
                }
            });
        modelBuilder.Entity<Company>().HasData(new List<Company>()
        {
            new Company()
            {
                Id = 4, Address = "CompanyAddress1",Email = "CompanyAddress1",PhoneNumber = "123456789",IsDeleted = false,Name = "CompanyName1", KRS = "KRS1"
            },
            new Company()
            {
                Id = 5, Address = "CompanyAddress2",Email = "CompanyAddress2",PhoneNumber = "987654321",IsDeleted = false,Name = "CompanyName2", KRS = "KRS2"
            },
            new Company()
            {
                Id = 6, Address = "CompanyAddress3",Email = "CompanyAddress3",PhoneNumber = "123456798",IsDeleted = false,Name = "CompanyName3", KRS = "KRS3"
            }
        });
        modelBuilder.Entity<Contract>().HasData(new List<Contract>()
        {
            new Contract()
            {
                Id = 1, ClientId = 1, SoftwareId = 1, SoftwareVersion = "SoftwareVersion1", CreatedAt =  new DateTime(2021, 1, 1), PaymentDeadline = new DateTime(2021, 1, 20), UpdatesDate =  new DateTime(2022, 2, 1),AddSupportYears = 1, OriginalPrice = 100, PriceAfterDiscount = 100, FinalPrice = 100, IsSigned = true,IsActive = true
                
            },
            new Contract()
            {
                Id = 2, ClientId = 2, SoftwareId = 2, SoftwareVersion = "SoftwareVersion2", CreatedAt =  new DateTime(2022, 1, 1), PaymentDeadline = new DateTime(2022, 1, 15), UpdatesDate =  new DateTime(2025, 2, 1),AddSupportYears = 2, OriginalPrice = 1000, PriceAfterDiscount = 1000, FinalPrice = 1000, IsSigned = true,IsActive = false
            },
            new Contract()
            {
                Id = 3, ClientId = 3, SoftwareId = 3, SoftwareVersion = "SoftwareVersion3", CreatedAt =  new DateTime(2023, 1, 1), PaymentDeadline = new DateTime(2023, 1, 30), UpdatesDate =  new DateTime(2025, 2, 1),AddSupportYears = 3, OriginalPrice = 200, PriceAfterDiscount = 170, FinalPrice = 170, IsSigned = true,IsActive = true
            }
        });

        modelBuilder.Entity<Subscription>().HasData(new List<Subscription>()
        {
            new Subscription()
            {
                Id = 1, ClientId = 4, SoftwareId = 1, Name = "SubscriptionName1", RenewalPeriod = 1, PricePerPeriod = 120, StartDate = new DateTime(2021,1,1), CurrentPeriodEndDate = new DateTime(2021,2,1), IsActive = true
            },
            new Subscription()
            {
                Id = 2, ClientId = 5, SoftwareId = 2, Name = "SubscriptionName2", RenewalPeriod = 2, PricePerPeriod = 100, StartDate = new DateTime(2022,1,1), CurrentPeriodEndDate = new DateTime(2022,2,1), IsActive = true
            },
            new Subscription()
            {
                Id = 3, ClientId = 6, SoftwareId = 3, Name = "SubscriptionName3", RenewalPeriod = 3, PricePerPeriod = 300, StartDate = new DateTime(2023,1,1), CurrentPeriodEndDate = new DateTime(2023,4,1), IsActive = false
            }
        });

        modelBuilder.Entity<ContractPayment>().HasData(new List<ContractPayment>()
        {
            new ContractPayment()
            {
                Id = 1, ContractId = 1, Amount = 100, PaymentDate = new DateTime(2021,1,1),IsMoneyReturned = false
            },
            new ContractPayment()
            {
                Id = 2, ContractId = 2, Amount = 1000, PaymentDate = new DateTime(2022,1,1),IsMoneyReturned = false
            },
            new ContractPayment()
            {
                Id = 3, ContractId = 3, Amount = 300, PaymentDate = new DateTime(2023,1,1),IsMoneyReturned = true
            }
        });
        modelBuilder.Entity<SubscriptionDiscount>().HasData(new List<SubscriptionDiscount>()
        {
            new  SubscriptionDiscount()
            {
                SubscriptionId = 1, DiscountId = 1
            },
            new SubscriptionDiscount()
            {
                SubscriptionId = 2, DiscountId = 2
            },
            new SubscriptionDiscount()
            {
                SubscriptionId = 3, DiscountId = 3
            }
        });

        modelBuilder.Entity<SubscriptionPayment>().HasData(new List<SubscriptionPayment>()
        {
            new  SubscriptionPayment()
            {
                Id = 1, SubscriptionId = 1, PeriodStartDate = new DateTime(2021,1,1), PeriodEndDate = new DateTime(2022,1,1),PaidAmount = 100, PaymentDate = new DateTime(2021,1,1)
            },
            new SubscriptionPayment()
            {
                Id = 2, SubscriptionId = 2, PeriodStartDate = new DateTime(2022,1,1), PeriodEndDate = new DateTime(2023,1,1),PaidAmount = 200, PaymentDate = new DateTime(2022,1,1)
            },
            new SubscriptionPayment()
            {
                Id = 3, SubscriptionId = 3, PeriodStartDate = new DateTime(2023,1,1), PeriodEndDate = new DateTime(2024,1,1),PaidAmount = 300, PaymentDate = new DateTime(2023,1,1)
            }
        });

        modelBuilder.Entity<ContractDiscount>().HasData(new List<ContractDiscount>()
        {
            new  ContractDiscount()
            {
                ContractId = 1, DiscountId = 1
            },
            new ContractDiscount()
            {
                ContractId = 2, DiscountId = 2
            },
            new ContractDiscount()
            {
                ContractId = 3, DiscountId = 1
            }
        });
    }
}