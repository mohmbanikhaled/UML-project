namespace GovernmentalDocumentsSystem;

public sealed class Administrator : User
{
    public Administrator()
    {
    }

    public Administrator(string name, string password)
        : base(name, password)
    {
    }

    public override bool VerifyCredentials(string name, string password)
        => string.Equals(Name, name, StringComparison.OrdinalIgnoreCase)
           && Password == password;

    public override void DisplayMenu()
    {
        Console.WriteLine("1. Add New Document");
        Console.WriteLine("2. View All Service Requests");
        Console.WriteLine("3. View All Documents");
        Console.WriteLine("4. View All Payments");
        Console.WriteLine("5. View Financial Report");
        Console.WriteLine("6. Logout");
    }
}
