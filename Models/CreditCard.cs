namespace Models;

public class CreditCard : ICreditCard
{
    public CardIssuer Issuer { get; set; }
    public string CardNumber { get; set; }
    public string ExpiryMonth { get; set; }
    public string ExpiryYear { get; set; }
}
