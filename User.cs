namespace GovernmentalDocumentsSystem;

public abstract class User
{
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    protected User()
    {
    }

    protected User(string name, string password)
    {
        Name = name;
        Password = password;
    }

    public abstract bool VerifyCredentials(string name, string password);
    public abstract void DisplayMenu();
}
