namespace GovernmentalDocumentsSystem;

using System.Text.Json.Serialization;

public sealed class Application
{
    private const string fileName = "data/applications.json";
    private const string documentsFileName = "data/documents.json";

    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("citizenName")]
    public string CitizenName { get; set; } = "";

    [JsonPropertyName("documentIds")]
    public List<string> DocumentIds { get; set; } = new();

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; set; }

    public Application()
    {
    }

    public Application(string id, string citizenName)
    {
        Id = id;
        CitizenName = citizenName;
    }

    public void AddDocument(string documentId)
    {
        if (!DocumentIds.Contains(documentId))
        {
            DocumentIds.Add(documentId);
        }
    }

    public void RemoveDocument(string documentId)
    {
        DocumentIds.Remove(documentId);
    }

    public List<Document> GetDocuments()
    {
        List<Document> documents = new();

        foreach (string documentId in DocumentIds)
        {
            Document? document = Document.GetById(documentId);

            if (document != null)
            {
                documents.Add(document);
            }
        }

        return documents;
    }

    public void RecalculateSubtotal()
    {
        List<DocumentFee> documents = JsonStorage.Load<DocumentFee>(documentsFileName);
        Subtotal = 0m;

        foreach (string documentId in DocumentIds)
        {
            DocumentFee? document = documents.Find(d => d.Id == documentId);

            if (document != null)
            {
                Subtotal += document.Fee;
            }
        }
    }

    public static List<Application> GetByCitizen(string citizenName)
    {
        List<Application> applications = JsonStorage.Load<Application>(fileName);
        return applications.FindAll(a => a.CitizenName == citizenName);
    }

    public static Application? GetById(string id, string citizenName)
    {
        List<Application> applications = JsonStorage.Load<Application>(fileName);
        return applications.Find(a => a.Id == id && a.CitizenName == citizenName);
    }

    public void Save()
    {
        List<Application> applications = JsonStorage.Load<Application>(fileName);
        int index = applications.FindIndex(a => a.Id == Id && a.CitizenName == CitizenName);

        if (index == -1)
        {
            applications.Add(this);
        }
        else
        {
            applications[index] = this;
        }

        JsonStorage.Save(fileName, applications);
    }

    public void Delete()
    {
        List<Application> applications = JsonStorage.Load<Application>(fileName);
        applications.RemoveAll(a => a.Id == Id && a.CitizenName == CitizenName);
        JsonStorage.Save(fileName, applications);
    }

    private sealed class DocumentFee
    {
        public DocumentFee()
        {
        }

        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("fee")]
        public decimal Fee { get; set; }
    }
}
