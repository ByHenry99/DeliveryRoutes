namespace Backend;

using System.Text;
public static class RoutePrinter
{
    public static string Format(
        string start,
        int packageCount,
        int locationCount,
        int totalStreets,
        int oneWayStreets,
        List<Stop> route,
        RoutePlanner planner)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Posición inicial: {start}");
        sb.AppendLine($"Paquetes: {packageCount}  Ubicaciones: {locationCount}  Calles: {totalStreets} ({oneWayStreets} de un solo sentido)");
        sb.AppendLine();

        var groupedStops = new List<(string Location, List<Stop> Tasks)>();
        foreach (var stop in route)
        {
            if (groupedStops.Count > 0 && groupedStops[^1].Location == stop.Location)
            {
                groupedStops[^1].Tasks.Add(stop);
            }
            else
            {
                groupedStops.Add((stop.Location, new List<Stop> { stop }));
            }
        }

        string currentLoc = start;
        double sumMeters = 0;

        for (int i = 0; i < groupedStops.Count; i++)
        {
            var (targetLoc, tasks) = groupedStops[i];
            string actionDesc = DescribeTasks(tasks);

            if (i == 0 && targetLoc == start)
            {
                sb.AppendLine($"{i + 1}. En {start}: {actionDesc}.");
            }
            else
            {
                double dist = planner.DistanceBetween(currentLoc, targetLoc);
                sumMeters += dist;
                var path = planner.PathBetween(currentLoc, targetLoc);

                sb.AppendLine($"{i + 1}. Ir de {currentLoc} a {targetLoc} ({dist:0} m): {actionDesc}.");
                sb.AppendLine($"   Camino: {string.Join(" -> ", path)}");
                currentLoc = targetLoc;
            }
        }

        sb.AppendLine();
        sb.AppendLine("Todos los paquetes fueron recogidos y entregados.");
        sb.AppendLine($"Recorrido total: {sumMeters / 1000.0:F2} km");
        return sb.ToString();
    }

    private static string DescribeTasks(List<Stop> tasks)
    {
        var deliveries = tasks.Where(t => t.Kind == StopKind.Delivery).Select(t => t.PackageId).ToList();
        var pickups = tasks.Where(t => t.Kind == StopKind.Pickup).Select(t => t.PackageId).ToList();

        var parts = new List<string>();
        if (deliveries.Count == 1) parts.Add($"entregar paquete {deliveries[0]}");
        else if (deliveries.Count > 1) parts.Add($"entregar paquetes {JoinIds(deliveries)}");

        if (pickups.Count == 1) parts.Add($"recoger paquete {pickups[0]}");
        else if (pickups.Count > 1) parts.Add($"recoger paquetes {JoinIds(pickups)}");

        return string.Join(" y ", parts);
    }

    private static string JoinIds(List<int> ids) =>
        ids.Count == 2 ? $"{ids[0]} y {ids[1]}" : $"{string.Join(", ", ids.Take(ids.Count - 1))} y {ids[^1]}";
}