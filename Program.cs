const string defaultVersion = "v4";
const int defaultCount = 3;

string selectedVersion = defaultVersion;
int numberOfGuids = defaultCount;

if (args.Length > 0)
{
    string candidate = args[0].Trim();
    if (string.Equals(candidate, "v7", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(candidate, "7", StringComparison.OrdinalIgnoreCase))
    {
        selectedVersion = "v7";
    }
    else if (!string.IsNullOrWhiteSpace(candidate) &&
             !(string.Equals(candidate, "v4", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(candidate, "4", StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine($"Unknown GUID version '{candidate}', defaulting to {defaultVersion}.");
    }
}

if (args.Length > 1)
{
    if (int.TryParse(args[1], out int parsedCount) && parsedCount > 0)
    {
        numberOfGuids = parsedCount;
    }
    else
    {
        Console.WriteLine($"Invalid count '{args[1]}', defaulting to {defaultCount}.");
    }
}

Console.WriteLine($"Generating {numberOfGuids} GUID(s) using version {selectedVersion.ToUpperInvariant()}.");

for (int i = 0; i < numberOfGuids; i++)
{
    Guid guid = selectedVersion == "v7" ? Guid.CreateVersion7() : Guid.NewGuid();
    Console.WriteLine($"Secret {i + 1}: {guid}");
}
