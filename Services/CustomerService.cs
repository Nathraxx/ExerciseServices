using Models;
using Seido.Utilities.SeedGenerator;

namespace Services;

public class CustomerService : ICustomerService
{
    public List<ICustomer> GetCustomers(int nrItems)
    {
        var seeder = new SeedGenerator();

        return Enumerable.Range(0, nrItems).Select(_ => new Customer
        {
            FirstName = seeder.FirstName,
            LastName = seeder.LastName,
            CreditCard = new CreditCard
            {
                Issuer = seeder.FromEnum<CardIssuer>(),
                CardNumber = $"{seeder.Next(2222, 9999)}-{seeder.Next(2222, 9999)}-{seeder.Next(2222, 9999)}-{seeder.Next(2222, 9999)}",
                ExpiryYear = $"{seeder.Next(25, 32)}",
                ExpiryMonth = $"{seeder.Next(1, 13):D2}"
            }
        }).ToList<ICustomer>();
    }
}
