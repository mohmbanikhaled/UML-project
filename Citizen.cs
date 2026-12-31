namespace GovernmentalDocumentsSystem;
using System.Text.Json.Serialization;
public sealed class Citizen : User
{
    [JsonInclude]
    private decimal balance ;
    private string fileName = "data/citizens.json";
    public Citizen(string name, string password, decimal balance) : base(name, password)
    {
        this.balance = balance;
    }

    public void DeductBalance(decimal amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Save();
        }
        else
        {
            print("balance is not enough");
        }
    }

    public void Save()
    {
        List<Citizen> citizens = JsonStorage.Load<Citizen>(fileName);
        citizens.Add(this);
        JsonStorage.Save(fileName, citizens);
    }    
   public Citizen GetCitizenByName(string name)
    {
        List<Citizen> citizens = JsonStorage.Load<Citizen>(fileName);
        foreach (Citizen citizen in citizens)
        {
            if (citizen.name == name)
            {
                return citizen;
            }
        }
        return null;
    }
    public override string[] GetMenuOptions()
    {
        return new string[]
        {
            "Request a service",
            "View my requests",
            "Make a payment",
            "Logout"
        };
    }
}

