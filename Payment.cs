namespace GovernmentalDocumentsSystem;

public sealed class Payment
{
    public string Id { get; set; } = string.Empty;
    public string RequestNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }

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
        => JsonStorage.Load<Payment>("payments.json");

    public void Add()
    {
        var payments = GetAll();
        payments.Add(this);
        JsonStorage.Save("payments.json", payments);
    }
}
