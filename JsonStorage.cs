namespace GovernmentalDocumentsSystem;

using System.Text.Json;

public static class JsonStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public static string DataDirectory
    {
        get
        {
            var candidates = new[]
            {
                Directory.GetCurrentDirectory(),
                AppContext.BaseDirectory
            };

            foreach (var start in candidates)
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    var existing = directory.GetDirectories()
                        .FirstOrDefault(d => d.Name.Equals("Data", StringComparison.OrdinalIgnoreCase));
                    if (existing != null)
                    {
                        return existing.FullName;
                    }
                    directory = directory.Parent;
                }
            }

            var dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDirectory);
            return dataDirectory;
        }
    }

    public static List<T> Load<T>(string fileName)
    {
        var path = Path.Combine(DataDirectory, fileName);
        if (!File.Exists(path))
        {
            return new List<T>();
        }

        var json = File.ReadAllText(path);
        return string.IsNullOrWhiteSpace(json)
            ? new List<T>()
            : JsonSerializer.Deserialize<List<T>>(json, Options) ?? new List<T>();
    }

    public static void Save<T>(string fileName, List<T> records)
    {
        Directory.CreateDirectory(DataDirectory);
        var path = Path.Combine(DataDirectory, fileName);
        var json = JsonSerializer.Serialize(records, Options);
        File.WriteAllText(path, json);
    }

    public static void Initialize<T>(string fileName, List<T> initialRecords)
    {
        var path = Path.Combine(DataDirectory, fileName);
        var shouldInitialize = !File.Exists(path);
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path).Trim();
            shouldInitialize = json.Length == 0 ||
                               json == "[]" ||
                               json.Equals("null", StringComparison.OrdinalIgnoreCase);
        }

        if (!shouldInitialize)
        {
            return;
        }

        Directory.CreateDirectory(DataDirectory);
        Save(fileName, initialRecords);
    }
}
