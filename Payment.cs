namespace GovernmentalDocumentsSystem;

using System.Text.Json.Serialization;

public sealed class Payment
{
    private const string fileName = "data/payments.json";

    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("requestNumber")]
    public string RequestNumber { get; set; } = "";

    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    // Used when JsonStorage loads a payment from the JSON file.
    public Payment()
    {
    }

    public Payment(string id, string requestNumber, decimal amount)
    {
        Id = id;
        RequestNumber = requestNumber;
        Amount = amount;
    }

    public static List<Payment> GetAll()
    {
        return JsonStorage.Load<Payment>(fileName);
    }

    public void Add()
    {
        List<Payment> payments = GetAll();
        payments.Add(this);
        JsonStorage.Save(fileName, payments);
    }
}
