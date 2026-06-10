using System.ComponentModel.DataAnnotations;

namespace CurrencyExchange.Models;

public class CreateLotRequest
{
    [Required]
    public CurrencyType CurrencyType { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string SellerLastName { get; set; } = string.Empty;
}
