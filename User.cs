namespace GovernmentalDocumentsSystem;
using System.Text.Json.Serialization;

public abstract class User
{
    [JsonInclude]
    protected string name;
    [JsonInclude]
    protected string password;

    protected User(string name, string password)
    {
        this.name = name;
        this.password = password;
    }

    public bool VerifyCredentials(string name, string password)
    {
        return this.name == name && this.password == password;
    }

    public abstract string[] GetMenuOptions();
}