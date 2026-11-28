# 🛵 Taller 5 - Archivos Planos y Grafos (`DeliveryRoutes`)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Estructuras de Datos](https://img.shields.io/badge/Estructuras_de_Datos-Grafos_&_Dijkstra-blue?style=for-the-badge)
![Estado](https://img.shields.io/badge/Estado-Completado-success?style=for-the-badge)

Aplicación de consola en **C# (.NET)** que modela el mapa de una ciudad como un **grafo dirigido y ponderado**, valida los archivos planos de entrada y calcula la ruta más corta para que un domiciliario recoja y entregue todos los paquetes sin ir en contravía[cite: 1, 2, 4, 5].

---

## 📂 Arquitectura del Proyecto

El código está separado en dos capas principales para mantener limpia la lógica de negocio:

| Capa | Carpeta | Responsabilidad |
| :--- | :--- | :--- |
| 🧠 **Backend** | `Backend/` | Modelo del grafo (`Graph`, `Edge`), lectura y validación de archivos (`CityFile`, `PackageFile`), algoritmo de Dijkstra (`ShortestPaths`), heurística de optimización (`RoutePlanner`) y formateo de salida (`RoutePrinter`)[cite: 10]. |
| 🖥️ **Frontend** | `Frontend/` | Punto de entrada (`Program.cs`), lectura de argumentos por consola y manejo de errores[cite: 10]. |
| 📄 **Datos** | Raíz `/` | Archivos planos de prueba (`city.txt`, `packages.txt`, `city_mini.txt`, `packages_mini.txt`)[cite: 10, 17]. |

---

## Cómo ejecutar el programa

### Paso 1: Ubicación del programa
Abre la carpeta principal del proyecto (`DeliveryRoutes`) y dirígete al directorio **`Frontend`**.

### Paso 2: Uso de la terminal
Abre una terminal dentro de la carpeta `Frontend` (*Clic derecho → Abrir en terminal*).

### Paso 3: Compilar y ejecutar
Mediante el comando `dotnet run` se compilará y ejecutará el programa leyendo los archivos `.txt`[cite: 11]:

```bash
# 1️⃣ Caso principal (100 ubicaciones, 30 paquetes, inicio en D)
dotnet run city.txt packages.txt D

# 2️⃣ Caso pequeño de prueba (7 ubicaciones, 3 paquetes, inicio en A)
dotnet run city_mini.txt packages_mini.txt A
