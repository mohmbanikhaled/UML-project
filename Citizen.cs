namespace GovernmentalDocumentsSystem;

public sealed class Citizen : User
{
    public decimal Balance { get; set; }

    public Citizen()
    {
    }

    public Citizen(string name, string password, decimal balance)
        : base(name, password)
    {
        Balance = balance;
    }

    public override bool VerifyCredentials(string name, string password)
        => string.Equals(Name, name, StringComparison.OrdinalIgnoreCase)
           && Password == password;

    public override void DisplayMenu()
    {
        Console.WriteLine("1. Create Application");
        Console.WriteLine("2. Update Application");
        Console.WriteLine("3. View Applications");
        Console.WriteLine("4. Submit Service Request");
        Console.WriteLine("5. Pay for Service Request");
        Console.WriteLine("6. Logout");
    }

    public static Citizen? GetByName(string name)
        => JsonStorage.Load<Citizen>("citizens.json")
            .FirstOrDefault(citizen =>
                string.Equals(citizen.Name, name, StringComparison.OrdinalIgnoreCase));

    public void Save()
    {
        var citizens = JsonStorage.Load<Citizen>("citizens.json");
        var index = citizens.FindIndex(citizen =>
            string.Equals(citizen.Name, Name, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            citizens[index] = this;
        }
        else
        {
            citizens.Add(this);
        }
        JsonStorage.Save("citizens.json", citizens);
    }

    public bool DeductBalance(decimal amount)
    {
        if (amount > Balance)
        {
            return false;
        }

        Balance -= amount;
        Save();
        return true;
    }
}
