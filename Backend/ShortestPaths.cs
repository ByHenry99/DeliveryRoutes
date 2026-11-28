namespace Backend;

public class ShortestPaths
{
    private readonly Dictionary<string, Dictionary<string, double>> _distances = new();
    private readonly Dictionary<string, Dictionary<string, string?>> _previous = new();

    public ShortestPaths(Graph<string> graph, IEnumerable<string> relevantLocations)
    {
        var points = relevantLocations.Distinct().ToList();
        foreach (var source in points)
        {
            ComputeDijkstra(graph, source);
        }

        foreach (var from in points)
        {
            foreach (var to in points)
            {
                if (double.IsPositiveInfinity(GetDistance(from, to)))
                    throw new InvalidOperationException($"Location '{to}' is not reachable from '{from}'.");
            }
        }
    }

    private void ComputeDijkstra(Graph<string> graph, string start)
    {
        var dist = new Dictionary<string, double>();
        var prev = new Dictionary<string, string?>();
        var pq = new PriorityQueue<string, double>();

        foreach (var v in graph.Vertices)
        {
            dist[v] = double.PositiveInfinity;
            prev[v] = null;
        }

        dist[start] = 0;
        pq.Enqueue(start, 0);

        while (pq.Count > 0)
        {
            pq.TryDequeue(out string? current, out double currentDist);
            if (current is null || currentDist > dist[current])
                continue;

            foreach (var edge in graph.GetNeighbors(current))
            {
                double newDist = currentDist + edge.Weight;
                if (newDist < dist[edge.To])
                {
                    dist[edge.To] = newDist;
                    prev[edge.To] = current;
                    pq.Enqueue(edge.To, newDist);
                }
            }
        }

        _distances[start] = dist;
        _previous[start] = prev;
    }

    public double GetDistance(string from, string to) => _distances[from][to];

    public List<string> GetPath(string from, string to)
    {
        var path = new List<string>();
        string? curr = to;
        while (curr != null)
        {
            path.Add(curr);
            if (curr == from) break;
            curr = _previous[from][curr];
        }
        path.Reverse();
        return path;
    }
}
