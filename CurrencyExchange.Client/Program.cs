using System.Net.Http.Json;
using System.Text.Json;
using CurrencyExchange.Models;

const string BaseUrl = "http://localhost:5001";
using var http = new HttpClient { BaseAddress = new Uri(BaseUrl) };
http.DefaultRequestHeaders.Add("Accept", "application/json");

var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
};

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║     Currency Exchange Lots System    ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║  1. Place a lot (sell currency)      ║");
    Console.WriteLine("║  2. View lots (buy currency)         ║");
    Console.WriteLine("║  3. Buy a specific lot               ║");
    Console.WriteLine("║  0. Exit                             ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("Choice: ");

    var choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            await PlaceLotAsync();
            break;
        case "2":
            await ViewLotsAsync();
            break;
        case "3":
            await BuyLotAsync();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Invalid choice.");
            Pause();
            break;
    }
}

async Task PlaceLotAsync()
{
    Console.Clear();
    Console.WriteLine("=== Place a New Lot ===\n");

    var currency = SelectCurrency();
    if (currency is null) return;

    Console.Write("Amount: ");
    if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
    {
        Console.WriteLine("Invalid amount.");
        Pause();
        return;
    }

    Console.Write("Seller last name: ");
    var seller = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(seller))
    {
        Console.WriteLine("Seller last name cannot be empty.");
        Pause();
        return;
    }

    var request = new CreateLotRequest
    {
        CurrencyType = currency.Value,
        Amount = amount,
        SellerLastName = seller
    };

    try
    {
        var response = await http.PostAsJsonAsync("api/lots", request, jsonOptions);
        var body = await response.Content.ReadAsStringAsync();
        Console.WriteLine(response.IsSuccessStatusCode
            ? $"\n{body}"
            : $"\nError: {body}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nRequest failed: {ex.Message}");
    }

    Pause();
}

async Task ViewLotsAsync()
{
    Console.Clear();
    Console.WriteLine("=== View Lots by Currency ===\n");

    var currency = SelectCurrency();
    if (currency is null) return;

    await FetchAndDisplayLotsAsync(currency.Value);
    Pause();
}

async Task FetchAndDisplayLotsAsync(CurrencyType currency)
{
    try
    {
        var response = await http.GetAsync($"api/lots/{currency}");
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Error: {body}");
            return;
        }

        var lots = JsonSerializer.Deserialize<List<LotResponse>>(body, jsonOptions);

        if (lots is null || lots.Count == 0)
        {
            Console.WriteLine($"No lots available for {currency}.");
            return;
        }

        Console.WriteLine($"\nAvailable {currency} lots ({lots.Count}):\n");
        Console.WriteLine($"{"#",-4} {"ID",-36} {"Amount",10} {"Seller",-20} {"Posted (UTC)",-20}");
        Console.WriteLine(new string('-', 95));

        for (int i = 0; i < lots.Count; i++)
        {
            var l = lots[i];
            Console.WriteLine($"{i + 1,-4} {l.Id,-36} {l.Amount,10:F2} {l.SellerLastName,-20} {l.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Request failed: {ex.Message}");
    }
}

async Task BuyLotAsync()
{
    Console.Clear();
    Console.WriteLine("=== Buy a Lot ===\n");

    var currency = SelectCurrency();
    if (currency is null) return;

    await FetchAndDisplayLotsAsync(currency.Value);

    Console.Write("\nEnter the Lot ID to purchase (or press Enter to cancel): ");
    var input = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(input)) return;

    if (!Guid.TryParse(input, out var lotId))
    {
        Console.WriteLine("Invalid ID format.");
        Pause();
        return;
    }

    try
    {
        var response = await http.PostAsync($"api/lots/{lotId}/buy", null);
        var body = await response.Content.ReadAsStringAsync();
        Console.WriteLine(response.IsSuccessStatusCode
            ? $"\n{body}"
            : $"\nError: {body}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nRequest failed: {ex.Message}");
    }

    Pause();
}

CurrencyType? SelectCurrency()
{
    Console.WriteLine("Currency types:");
    var values = Enum.GetValues<CurrencyType>();
    for (int i = 0; i < values.Length; i++)
        Console.WriteLine($"  {i + 1}. {values[i]}");

    Console.Write("Select (1-5): ");
    if (!int.TryParse(Console.ReadLine(), out var idx) || idx < 1 || idx > values.Length)
    {
        Console.WriteLine("Invalid selection.");
        Pause();
        return null;
    }

    return values[idx - 1];
}

void Pause()
{
    Console.Write("\nPress Enter to continue...");
    Console.ReadLine();
}
