using RandomUserConsoleAsync.Services;

namespace RandomUserConsoleAsync;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        using var http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        IRandomUserClient client = new RandomUserClient(http);
        var fetcher = new UserFetcher(client);

        while (true)
        {
            Console.WriteLine("========================================");
            Console.Write("¿Cuántos usuarios aleatorios deseas obtener? ");
            var input = Console.ReadLine();

            if (!int.TryParse(input, out int count) || count <= 0)
            {
                Console.WriteLine("Por favor, escribe un número válido mayor que 0.");
                continue;
            }

            // Límite de concurrencia (simple y seguro)
            int maxConcurrency = Math.Min(5, count);

            Console.WriteLine($"\nSolicitando {count} usuarios (concurrencia máx: {maxConcurrency})...");
            Console.WriteLine("Progreso: 0/{0} (0%)", count);

            int progressLine = Console.CursorTop - 1; // línea del progreso

            var progress = new Progress<(int done, int total)>(p =>
            {
                int percent = (int)Math.Round((p.done * 100.0) / p.total);
                Console.SetCursorPosition(0, progressLine);
                Console.Write($"Progreso: {p.done}/{p.total} ({percent}%)".PadRight(40));
                Console.SetCursorPosition(0, progressLine + 1);
            });

            try
            {
                var users = await fetcher.FetchUsersAsync(count, maxConcurrency, progress, CancellationToken.None);

                Console.WriteLine("\n\n--- Usuarios obtenidos ---\n");

                int idx = 1;
                foreach (var u in users)
                {
                    Console.WriteLine($"{idx}) {u.FullName}");
                    Console.WriteLine($"   Género: {u.Gender}");
                    Console.WriteLine($"   Email : {u.Email}");
                    Console.WriteLine($"   País  : {u.Country}");
                    Console.WriteLine();
                    idx++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nOcurrió un error obteniendo usuarios.");
                Console.WriteLine($"Detalle: {ex.Message}");
            }

            Console.Write("¿Deseas buscar más usuarios? (S/N): ");
            var again = Console.ReadLine()?.Trim().ToUpperInvariant();

            if (again != "S" && again != "SI" && again != "SÍ")
                break;

            Console.Clear();
        }

        Console.WriteLine("\nPrograma finalizado. ¡Gracias!");
    }
}
