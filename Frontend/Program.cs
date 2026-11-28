using Backend;

static string ResolvePath(string fileName)
{
    if (File.Exists(fileName)) return fileName;

    // Look in solution root folder (C:\Users\ASUS\source\repos\DeliveryRoutes)
    string parentPath = Path.Combine("..", fileName);
    if (File.Exists(parentPath)) return parentPath;

    string binRootPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", fileName);
    if (File.Exists(binRootPath)) return binRootPath;

    return fileName;
}

try
{
    string cityPath, packagesPath, startLocation;

    if (args.Length >= 3)
    {
        cityPath = args[0];
        packagesPath = args[1];
        startLocation = args[2];
    }
    else
    {
        Console.Write("Ruta del archivo del mapa (ej. city.txt): ");
        cityPath = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Ruta del archivo de paquetes (ej. packages.txt): ");
        packagesPath = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Posición inicial del domiciliario (ej. D): ");
        startLocation = Console.ReadLine()?.Trim() ?? "";
    }

    var (cityGraph, totalStreets, oneWayStreets) = CityFile.Load(ResolvePath(cityPath));
    var packages = PackageFile.Load(ResolvePath(packagesPath), cityGraph);

    var planner = new RoutePlanner(cityGraph, packages, startLocation);
    var bestRoute = planner.Plan();

    if (!planner.IsValid(bestRoute))
        throw new InvalidOperationException("Generated route failed validation.");

    string output = RoutePrinter.Format(
        startLocation,
        packages.Count,
        cityGraph.VertexCount,
        totalStreets,
        oneWayStreets,
        bestRoute,
        planner);

    Console.WriteLine();
    Console.WriteLine(output);
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
}
