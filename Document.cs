namespace GovernmentalDocumentsSystem;
using System.Text.Json.Serialization;
public sealed class Document
{

    //[JsonInclude] => (this a bulit in attribute in C#)
    // what i now about it is that it is used make the property or field of a class to be included in the JSON  

    [JsonInclude]
    private string id;
    [JsonInclude]
    private string name;
    [JsonInclude]
    private string category;
    [JsonInclude]
    private decimal fee;
    private static string  fileName = "data/documents.json";
    public Document(string id, string name, string category, decimal fee)
    {
        this.id = id;
        this.name = name;
        this.category = category;
        this.fee = fee;
    }

    // this method is used to get all documents
    public static List<Document> GetAll()
    {
        return JsonStorage.Load<Document>(fileName);
    }

    // this method is used to get a document by id
    public static Document GetById(string id)
    {
        List<Document> Doc =  JsonStorage.Load<Document>(fileName);
        foreach(Document D in Doc)
        {
            if(D.id == id)
            return D;
        }
        return null;
    }

    //this method is used for adding a new document to the list 
    public void Add()
    {
        List<Document> Doc = GetAll();
        Doc.Add(this);
        JsonStorage.Save(fileName,Doc);
    }
}
