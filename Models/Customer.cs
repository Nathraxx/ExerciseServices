namespace Models;

public class Customer : ICustomer
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public ICreditCard CreditCard { get; set; }
}
