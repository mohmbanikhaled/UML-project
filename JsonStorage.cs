namespace GovernmentalDocumentsSystem;
using System.IO;
using System.Text.Json;
public static class JsonStorage
{
    public static List<T> Load<T>(string Name)
    {
        if (!File.Exists(Name))
        {
            return new List<T>();
        }
        // Read the JSON data from the file as string
        string sData = File.ReadAllText(Name);
        // Deserialize the JSON string into a list of objects of type T
        //  JsonSerializer => (this a bulit in calss in C#)
        //  Deserialize => (this a bulit in method in C#)
        //  <the data type>
        //  (the name of file); 
        return JsonSerializer.Deserialize<List<T>>(sData);
    }

    public static void Save<T>(string Name, List<T> data)
    {
        // Serialize the list of objects of type T into a JSON string
        string sData = JsonSerializer.Serialize(data);
        // Write the JSON string to the file
        File.WriteAllText(Name, sData);
    }

    public static void Initialize<T>(string fileName, List<T> data)
    {
        // Create the file only on the first run
        if (!File.Exists(fileName))
        {
            Save<T>(fileName, data);
        }
    }
}