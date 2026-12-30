namespace GovernmentalDocumentsSystem;

public sealed class Application
{
    public string Id { get; set; } = string.Empty;
    public string CitizenName { get; set; } = string.Empty;
    public List<string> DocumentIds { get; set; } = new();
    public decimal Subtotal { get; set; }

    public Application()
    {
    }

    public Application(string id, string citizenName)
    {
        Id = id;
        CitizenName = citizenName;
        DocumentIds = new List<string>();
        Subtotal = 0;
    }

    public void AddDocument(string documentId)
    {
        if (!DocumentIds.Any(id =>
            string.Equals(id, documentId, StringComparison.OrdinalIgnoreCase)))
        {
            DocumentIds.Add(documentId);
        }
        RecalculateSubtotal();
    }

    public void RemoveDocument(string documentId)
    {
        DocumentIds.RemoveAll(id =>
            string.Equals(id, documentId, StringComparison.OrdinalIgnoreCase));
        RecalculateSubtotal();
    }

    public List<Document> GetDocuments()
        => DocumentIds
            .Select(Document.GetById)
            .Where(document => document != null)
            .Select(document => document!)
            .ToList();

    public void RecalculateSubtotal()
    {
        Subtotal = DocumentIds
            .Select(Document.GetById)
            .Where(document => document != null)
            .Sum(document => document!.Fee);
    }

    public static List<Application> GetByCitizen(string citizenName)
        => JsonStorage.Load<Application>("applications.json")
            .Where(application =>
                string.Equals(application.CitizenName, citizenName, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public static Application? GetById(string id)
        => JsonStorage.Load<Application>("applications.json")
            .FirstOrDefault(application =>
                string.Equals(application.Id, id, StringComparison.OrdinalIgnoreCase));

    public void Save()
    {
        var applications = JsonStorage.Load<Application>("applications.json");
        var index = applications.FindIndex(application =>
            string.Equals(application.Id, Id, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            applications[index] = this;
        }
        else
        {
            applications.Add(this);
        }
        JsonStorage.Save("applications.json", applications);
    }

    public void Delete()
    {
        var applications = JsonStorage.Load<Application>("applications.json");
        applications.RemoveAll(application =>
            string.Equals(application.Id, Id, StringComparison.OrdinalIgnoreCase));
        JsonStorage.Save("applications.json", applications);
    }
}
