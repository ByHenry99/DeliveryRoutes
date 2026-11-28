namespace Backend;

public class Graph<T> where T : notnull
{
    private readonly Dictionary<T, List<Edge<T>>> _adj = new();

    public IEnumerable<T> Vertices => _adj.Keys;
    public int VertexCount => _adj.Count;

    public void AddVertex(T vertex)
    {
        if (!_adj.ContainsKey(vertex))
            _adj[vertex] = new List<Edge<T>>();
    }

    public void AddDirectedEdge(T from, T to, double weight)
    {
        AddVertex(from);
        AddVertex(to);
        _adj[from].Add(new Edge<T>(to, weight));
    }

    public IReadOnlyList<Edge<T>> GetNeighbors(T vertex) =>
        _adj.TryGetValue(vertex, out var list) ? list : Array.Empty<Edge<T>>();

    public bool ContainsVertex(T vertex) => _adj.ContainsKey(vertex);
}
