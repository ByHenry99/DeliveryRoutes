namespace Backend;
public static class PackageFile
{
    public static List<Package> Load(string path, Graph<string> city)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Packages file not found: {path}");

        var pickups = new Dictionary<int, string>();
        var deliveries = new Dictionary<int, string>();

        string[] lines = File.ReadAllLines(path);
        for (int i = 0; i < lines.Length; i++)
        {
            int lineNum = i + 1;
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                continue;

            string[] parts = line.Split(',');
            if (parts.Length != 3)
                throw new FormatException($"Line {lineNum}: Expected 3 fields (location, action, package).");

            string loc = parts[0].Trim();
            if (!city.ContainsVertex(loc))
                throw new InvalidDataException($"Line {lineNum}: Location '{loc}' does not exist in the map.");

            string action = parts[1].Trim().ToLowerInvariant();
            if (action != "pickup" && action != "delivery")
                throw new FormatException($"Line {lineNum}: Action must be 'Pickup' or 'Delivery'.");

            if (!int.TryParse(parts[2].Trim(), out int pkgId) || pkgId <= 0)
                throw new FormatException($"Line {lineNum}: Package ID must be a positive integer.");

            if (action == "pickup")
            {
                if (!pickups.TryAdd(pkgId, loc))
                    throw new InvalidDataException($"Line {lineNum}: Duplicate Pickup for package {pkgId}.");
            }
            else
            {
                if (!deliveries.TryAdd(pkgId, loc))
                    throw new InvalidDataException($"Line {lineNum}: Duplicate Delivery for package {pkgId}.");
            }
        }

        var allIds = pickups.Keys.Union(deliveries.Keys).OrderBy(id => id);
        var result = new List<Package>();

        foreach (int id in allIds)
        {
            if (!pickups.ContainsKey(id))
                throw new InvalidDataException($"Package {id} is missing its Pickup task.");
            if (!deliveries.ContainsKey(id))
                throw new InvalidDataException($"Package {id} is missing its Delivery task.");

            result.Add(new Package(id, pickups[id], deliveries[id]));
        }

        return result;
    }
}
