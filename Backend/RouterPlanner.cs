namespace Backend;

public class RoutePlanner
{
    private readonly ShortestPaths _sp;
    private readonly IReadOnlyList<Package> _packages;
    private readonly string _start;

    public RoutePlanner(Graph<string> city, IReadOnlyList<Package> packages, string start)
    {
        if (!city.ContainsVertex(start))
            throw new InvalidDataException($"Start location '{start}' does not exist in the map.");

        _packages = packages;
        _start = start;

        var points = new List<string> { start };
        foreach (var p in packages)
        {
            points.Add(p.Pickup);
            points.Add(p.Delivery);
        }
        _sp = new ShortestPaths(city, points);
    }

    public List<Stop> Plan()
    {
        List<Stop>? bestRoute = null;
        double bestCost = double.PositiveInfinity;
        var rng = new Random(42);

        int iterations = _packages.Count <= 8 ? 50 : 200;
        for (int iter = 0; iter < iterations; iter++)
        {
            var order = _packages.ToList();
            if (iter > 0)
            {
                for (int i = order.Count - 1; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    (order[i], order[j]) = (order[j], order[i]);
                }
            }

            var route = BuildInsertionRoute(order);
            route = ImproveByRelocation(route);

            double cost = TotalDistance(route);
            if (cost < bestCost)
            {
                bestCost = cost;
                bestRoute = route;
            }
        }

        return bestRoute ?? new List<Stop>();
    }

    private List<Stop> BuildInsertionRoute(List<Package> order)
    {
        var route = new List<Stop>(_packages.Count * 2);
        foreach (var pkg in order)
        {
            InsertPackageBestPosition(route, pkg);
        }
        return route;
    }

    private void InsertPackageBestPosition(List<Stop> route, Package pkg)
    {
        var pickupStop = new Stop(pkg.Pickup, StopKind.Pickup, pkg.Id);
        var deliveryStop = new Stop(pkg.Delivery, StopKind.Delivery, pkg.Id);

        int n = route.Count;
        int bestI = 0, bestJ = 1;
        double bestDelta = double.PositiveInfinity;

        for (int i = 0; i <= n; i++)
        {
            string prevI = i == 0 ? _start : route[i - 1].Location;
            string nextI = i == n ? "" : route[i].Location;

            // Cost change of inserting pickup at i
            double oldEdgeI = i == n ? 0 : _sp.GetDistance(prevI, nextI);
            double newEdgesI = _sp.GetDistance(prevI, pkg.Pickup) + (i == n ? 0 : _sp.GetDistance(pkg.Pickup, nextI));
            double deltaI = newEdgesI - oldEdgeI;

            // Case 1: delivery inserted immediately after pickup (j == i + 1)
            {
                double oldEdgeJ = i == n ? 0 : _sp.GetDistance(pkg.Pickup, nextI);
                double newEdgesJ = _sp.GetDistance(pkg.Pickup, pkg.Delivery) + (i == n ? 0 : _sp.GetDistance(pkg.Delivery, nextI));
                double totalDelta = deltaI + (newEdgesJ - oldEdgeJ);

                if (totalDelta < bestDelta)
                {
                    bestDelta = totalDelta;
                    bestI = i;
                    bestJ = i + 1;
                }
            }

            // Case 2: delivery inserted at j > i + 1 (corresponding to original index k = j - 1)
            for (int k = i + 1; k <= n; k++)
            {
                string prevK = route[k - 1].Location;
                string nextK = k == n ? "" : route[k].Location;

                double oldEdgeK = k == n ? 0 : _sp.GetDistance(prevK, nextK);
                double newEdgesK = _sp.GetDistance(prevK, pkg.Delivery) + (k == n ? 0 : _sp.GetDistance(pkg.Delivery, nextK));
                double totalDelta = deltaI + (newEdgesK - oldEdgeK);

                if (totalDelta < bestDelta)
                {
                    bestDelta = totalDelta;
                    bestI = i;
                    bestJ = k + 1;
                }
            }
        }

        route.Insert(bestI, pickupStop);
        route.Insert(bestJ, deliveryStop);
    }

    private List<Stop> ImproveByRelocation(List<Stop> route)
    {
        bool improved = true;
        while (improved)
        {
            improved = false;
            double currentBest = TotalDistance(route);

            foreach (var pkg in _packages)
            {
                int pIdx = route.FindIndex(s => s.PackageId == pkg.Id && s.Kind == StopKind.Pickup);
                int dIdx = route.FindIndex(s => s.PackageId == pkg.Id && s.Kind == StopKind.Delivery);

                route.RemoveAt(dIdx);
                route.RemoveAt(pIdx);

                InsertPackageBestPosition(route, pkg);
                double newCost = TotalDistance(route);

                if (newCost + 1e-6 < currentBest)
                {
                    currentBest = newCost;
                    improved = true;
                }
            }
        }
        return route;
    }

    public double TotalDistance(List<Stop> route)
    {
        double total = 0;
        string curr = _start;
        foreach (var stop in route)
        {
            if (curr != stop.Location)
            {
                total += _sp.GetDistance(curr, stop.Location);
                curr = stop.Location;
            }
        }
        return total;
    }

    public bool IsValid(List<Stop> route)
    {
        var picked = new HashSet<int>();
        var delivered = new HashSet<int>();

        foreach (var stop in route)
        {
            if (stop.Kind == StopKind.Pickup)
            {
                if (!picked.Add(stop.PackageId)) return false;
            }
            else
            {
                if (!picked.Contains(stop.PackageId)) return false;
                if (!delivered.Add(stop.PackageId)) return false;
            }
        }
        return picked.Count == _packages.Count && delivered.Count == _packages.Count;
    }

    public List<string> PathBetween(string from, string to) => _sp.GetPath(from, to);
    public double DistanceBetween(string from, string to) => _sp.GetDistance(from, to);
}