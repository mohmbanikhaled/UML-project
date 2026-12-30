namespace GovernmentalDocumentsSystem;

public sealed class Document
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Fee { get; set; }

    public Document()
    {
    }

    public Document(string id, string name, string category, decimal fee)
    {
        Id = id;
        Name = name;
        Category = category;
        Fee = fee;
    }

    public static List<Document> GetAll()
        => JsonStorage.Load<Document>("documents.json");

    public static Document? GetById(string id)
        => GetAll().FirstOrDefault(document =>
            string.Equals(document.Id, id, StringComparison.OrdinalIgnoreCase));

    public void Add()
    {
        var documents = GetAll();
        documents.Add(this);
        JsonStorage.Save("documents.json", documents);
    }
}
