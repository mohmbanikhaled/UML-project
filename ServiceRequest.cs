namespace GovernmentalDocumentsSystem;

public sealed class ServiceRequest
{
    public string RequestNumber { get; set; } = string.Empty;
    public string ApplicationId { get; set; } = string.Empty;
    public string CitizenName { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
    public string Destination { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal DeliveryFee { get; set; }

    public ServiceRequest()
    {
    }

    public ServiceRequest(string requestNumber, Application application, string destination)
    {
        RequestNumber = requestNumber;
        ApplicationId = application.Id;
        CitizenName = application.CitizenName;
        Status = "pending";
        Destination = destination;
        DiscountAmount = CalculateDiscount(application.Subtotal);
        DeliveryFee = CalculateDeliveryFee(destination);
        TotalAmount = CalculateTotal(application.Subtotal);
    }

    public decimal CalculateDiscount(decimal subtotal)
        => subtotal > 30 ? Math.Round(subtotal * 0.10m, 2) : 0;

    public decimal CalculateDeliveryFee(string destination)
        => destination.ToLowerInvariant() switch
        {
            "amman" => 2,
            "irbid" => 3,
            "zarqa" => 3,
            "karak" => 4,
            "aqaba" => 6,
            _ => 0
        };

    public decimal CalculateTotal(decimal subtotal)
        => subtotal - DiscountAmount + DeliveryFee;

    public void MarkAsIssued()
    {
        Status = "issued";
    }

    public static List<ServiceRequest> GetAll()
        => JsonStorage.Load<ServiceRequest>("requests.json");

    public static List<ServiceRequest> GetPendingByCitizen(string citizenName)
        => GetAll()
            .Where(request =>
                string.Equals(request.CitizenName, citizenName, StringComparison.OrdinalIgnoreCase)
                && request.Status.Equals("pending", StringComparison.OrdinalIgnoreCase))
            .ToList();

    public static ServiceRequest? GetPendingByNumber(string requestNumber)
        => GetAll().FirstOrDefault(request =>
            string.Equals(request.RequestNumber, requestNumber, StringComparison.OrdinalIgnoreCase)
            && request.Status.Equals("pending", StringComparison.OrdinalIgnoreCase));

    public void Save()
    {
        var requests = GetAll();
        var index = requests.FindIndex(request =>
            string.Equals(request.RequestNumber, RequestNumber, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            requests[index] = this;
        }
        else
        {
            requests.Add(this);
        }
        JsonStorage.Save("requests.json", requests);
    }
}
