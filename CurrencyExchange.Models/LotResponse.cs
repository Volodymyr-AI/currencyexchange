namespace CurrencyExchange.Models;

public class LotResponse
{
    public Guid Id { get; set; }
    public CurrencyType CurrencyType { get; set; }
    public decimal Amount { get; set; }
    public string SellerLastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
