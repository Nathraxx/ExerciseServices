namespace Models;

public enum CardIssuer { AmericanExpress, Visa, MasterCard, DinersClub }

public interface ICreditCard
{
    public string CardNumber { get; set; }
    public string ExpiryMonth { get; set; }
    public string ExpiryYear { get; set; }
}

public interface ICustomer
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public ICreditCard CreditCard { get; set; }
}