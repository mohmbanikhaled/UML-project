namespace GovernmentalDocumentsSystem;

public sealed class ConsoleUI
{
    public int ReadChoice(string prompt)
    {
        Console.Write(prompt);
        return int.TryParse(Console.ReadLine(), out var choice) ? choice : -1;
    }

    public string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        return decimal.TryParse(Console.ReadLine(), out var value) ? value : 0;
    }

    public List<string> SelectDocuments()
    {
        var selectedIds = new List<string>();
        while (true)
        {
            var id = ReadString("Enter document ID (0 to finish): ").Trim();
            if (id == "0")
            {
                return selectedIds;
            }
            if (!Document.GetAll().Any(document =>
                string.Equals(document.Id, id, StringComparison.OrdinalIgnoreCase)))
            {
                ShowMessage("Invalid document ID.");
                continue;
            }
            if (!selectedIds.Any(selected =>
                string.Equals(selected, id, StringComparison.OrdinalIgnoreCase)))
            {
                selectedIds.Add(id);
            }
        }
    }

    public string SelectDestination()
    {
        while (true)
        {
            Console.WriteLine("1. Amman");
            Console.WriteLine("2. Irbid");
            Console.WriteLine("3. Zarqa");
            Console.WriteLine("4. Karak");
            Console.WriteLine("5. Aqaba");
            var choice = ReadChoice("Select destination: ");
            var destination = choice switch
            {
                1 => "Amman",
                2 => "Irbid",
                3 => "Zarqa",
                4 => "Karak",
                5 => "Aqaba",
                _ => null
            };
            if (destination != null)
            {
                return destination;
            }
            ShowMessage("Invalid destination.");
        }
    }

    public string SelectCategory()
    {
        var choice = ReadChoice("Select category (1-5): ");
        return choice switch
        {
            1 => "Civil Status",
            2 => "Legal",
            3 => "Transport",
            4 => "Commercial",
            5 => "Educational",
            _ => "Educational"
        };
    }

    public void DisplayMenu(User user)
    {
        Console.WriteLine();
        user.DisplayMenu();
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void DisplayDocuments(List<Document> documents)
    {
        if (documents.Count == 0)
        {
            ShowMessage("No documents found.");
            return;
        }

        Console.WriteLine("ID\tDocument\tCategory\tFee (JOD)");
        foreach (var document in documents)
        {
            Console.WriteLine($"{document.Id}\t{document.Name}\t{document.Category}\t{document.Fee:0.00}");
        }
    }

    public void DisplayApplications(List<Application> applications)
    {
        if (applications.Count == 0)
        {
            ShowMessage("No applications found.");
            return;
        }

        foreach (var application in applications)
        {
            Console.WriteLine(
                $"{application.Id}\t{application.CitizenName}\t" +
                $"{string.Join(", ", application.DocumentIds)}\tSubtotal: {application.Subtotal:0.00}");
        }
    }

    public void DisplayRequests(List<ServiceRequest> requests)
    {
        if (requests.Count == 0)
        {
            ShowMessage("No service requests found.");
            return;
        }

        foreach (var request in requests)
        {
            Console.WriteLine(
                $"{request.RequestNumber}\tApplication: {request.ApplicationId}\t" +
                $"Citizen: {request.CitizenName}\tStatus: {request.Status}\t" +
                $"Destination: {request.Destination}\tDiscount: {request.DiscountAmount:0.00}\t" +
                $"Delivery: {request.DeliveryFee:0.00}\tTotal: {request.TotalAmount:0.00}");
        }
    }

    public void DisplayPayments(List<Payment> payments)
    {
        if (payments.Count == 0)
        {
            ShowMessage("No payments found.");
            return;
        }

        Console.WriteLine("Payment ID\tRequest\tAmount (JOD)");
        foreach (var payment in payments)
        {
            Console.WriteLine($"{payment.Id}\t{payment.RequestNumber}\t{payment.Amount:0.00}");
        }
    }
}
