namespace GovernmentalDocumentsSystem;
using System.Text.Json.Serialization;

public class Administrator : User
{
    public Administrator() : base("ad", "0")
    {
    }

    public override string[] GetMenuOptions()
    {
        return new string[]
        {
            "Add new document",
            "View all service requests",
            "View all documents",
            "View all payments",
            "View financial report",
            "Logout"
        };
    }
}