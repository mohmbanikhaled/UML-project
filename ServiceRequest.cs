namespace GovernmentalDocumentsSystem;

using System.Text.Json.Serialization;

public sealed class ServiceRequest
{
    private const string fileName = "data/requests.json";

    [JsonPropertyName("requestNumber")]
    public string RequestNumber { get; set; } = "";

    [JsonPropertyName("applicationId")]
    public string ApplicationId { get; set; } = "";

    [JsonPropertyName("citizenName")]
    public string CitizenName { get; set; } = "";

    [JsonPropertyName("status")]
    public string Status { get; set; } = "pending";

    [JsonPropertyName("destination")]
    public string Destination { get; set; } = "";

    [JsonPropertyName("totalAmount")]
    public decimal TotalAmount { get; set; }

    [JsonPropertyName("discountAmount")]
    public decimal DiscountAmount { get; set; }

    [JsonPropertyName("deliveryFee")]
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

        CalculateTotal(application.Subtotal);
    }

    public decimal CalculateDiscount(decimal subtotal)
    {
        if (subtotal > 30m)
        {
            return subtotal * 0.10m;
        }

        return 0m;
    }

    public decimal CalculateDeliveryFee()
    {
        DeliveryFee = Destination switch
        {
            "Amman" => 2m,
            "Irbid" => 3m,
            "Zarqa" => 3m,
            "Karak" => 4m,
            "Aqaba" => 6m,
            _ => 0m
        };

        return DeliveryFee;
    }

    public decimal CalculateTotal(decimal subtotal)
    {
        DiscountAmount = CalculateDiscount(subtotal);
        CalculateDeliveryFee();
        TotalAmount = subtotal - DiscountAmount + DeliveryFee;

        return TotalAmount;
    }

    public void MarkAsIssued()
    {
        Status = "issued";
    }

    public static List<ServiceRequest> GetAll()
    {
        return JsonStorage.Load<ServiceRequest>(fileName);
    }

    public static List<ServiceRequest> GetPendingByCitizen(string citizenName)
    {
        List<ServiceRequest> requests = GetAll();
        return requests.FindAll(r => r.CitizenName == citizenName && r.Status == "pending");
    }

   public static ServiceRequest? GetPendingByNumber(string number, string citizenName)
{
    List<ServiceRequest> requests = GetAll();

    foreach (ServiceRequest request in requests)
    {
        if (request.RequestNumber == number)
        {
            if (request.CitizenName == citizenName)
            {
                if (request.Status == "pending")
                {
                    return request;
                }
            }
        }
    }

    return null;
}
    public void Save()
    {
        List<ServiceRequest> requests = GetAll();
        int index = requests.FindIndex(r => r.RequestNumber == RequestNumber);

        if (index == -1)
        {
            requests.Add(this);
        }
        else
        {
            requests[index] = this;
        }

        JsonStorage.Save(fileName, requests);
    }
}
