namespace CurrencyExchange.Models;

public class CurrencyLot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public CurrencyType CurrencyType { get; set; }
    public decimal Amount { get; set; }
    public string SellerLastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
