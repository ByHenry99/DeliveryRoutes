namespace Backend;

public static class CityFile
{
    public static (Graph<string> Graph, int TotalStreets, int OneWayStreets) Load(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"City file not found: {path}");

        var graph = new Graph<string>();
        var seenStreets = new HashSet<string>();
        int totalStreets = 0;
        int oneWayStreets = 0;

        string[] lines = File.ReadAllLines(path);
        for (int i = 0; i < lines.Length; i++)
        {
            int lineNum = i + 1;
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                continue;

            string[] parts = line.Split(',');
            if (parts.Length != 4)
                throw new FormatException($"Line {lineNum}: Expected 4 fields (from, to, distance, direction).");

            string from = parts[0].Trim();
            string to = parts[1].Trim();
            if (string.IsNullOrEmpty(from) || string.IsNullOrEmpty(to) || from == to)
                throw new FormatException($"Line {lineNum}: Invalid origin or destination.");

            if (!double.TryParse(parts[2].Trim(), out double distance) || distance <= 0)
                throw new FormatException($"Line {lineNum}: Distance must be a positive number.");

            string dir = parts[3].Trim().ToLowerInvariant();
            if (dir != "twoway" && dir != "oneway")
                throw new FormatException($"Line {lineNum}: Direction must be 'Twoway' or 'Oneway'.");

            string pairKey = string.CompareOrdinal(from, to) < 0 ? $"{from}|{to}" : $"{to}|{from}";
            if (!seenStreets.Add(pairKey))
                throw new InvalidDataException($"Line {lineNum}: Duplicate street between {from} and {to}.");

            totalStreets++;
            if (dir == "twoway")
            {
                graph.AddDirectedEdge(from, to, distance);
                graph.AddDirectedEdge(to, from, distance);
            }
            else
            {
                graph.AddDirectedEdge(from, to, distance);
                oneWayStreets++;
            }
        }

        return (graph, totalStreets, oneWayStreets);
    }
}
