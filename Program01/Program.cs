namespace Program01;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ejemplos de uso de Console.ReadLine() en C#");
        Console.WriteLine("------------------------------------------\n");

        // 1) Leer una línea de texto básica
        Console.Write("1) Ingresa tu nombre: ");
        string nombre = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Hola, {nombre}!");

        // 2) Leer número y convertir con int.TryParse
        Console.Write("2) Ingresa tu edad: ");
        string edadTexto = Console.ReadLine() ?? string.Empty;
        if (int.TryParse(edadTexto, out int edad))
        {
            Console.WriteLine($"Tienes {edad} años.");
        }
        else
        {
            Console.WriteLine("No ingresaste un número válido para la edad.");
        }

        // 3) Leer una lista de valores separados por comas
        Console.Write("3) Ingresa tus colores favoritos (separados por coma): ");
        string coloresTexto = Console.ReadLine() ?? string.Empty;
        string[] colores = coloresTexto.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Console.WriteLine("Tus colores:");
        foreach (var c in colores)
        {
            Console.WriteLine($" - {c}");
        }

        // 4) Leer con un ciclo hasta valor de salida
        Console.WriteLine("4) Escribe mensajes. Para terminar escribe 'salir'.");
        while (true)
        {
            Console.Write("> ");
            string linea = Console.ReadLine() ?? string.Empty;
            if (linea.Equals("salir", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }
            Console.WriteLine($"Has escrito: {linea}");
        }

        // 5) Leer y procesar opciones simples
        Console.WriteLine("5) Elige una opción: (a) Sumar, (b) Multiplicar");
        Console.Write("Opción: ");
        string opcion = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

        switch (opcion)
        {
            case "a":
                Console.WriteLine("Has elegido sumar.");
                break;
            case "b":
                Console.WriteLine("Has elegido multiplicar.");
                break;
            default:
                Console.WriteLine("Opción inválida.");
                break;
        }

        Console.WriteLine("\nFin de los ejemplos. Presiona Enter para salir...");
        Console.ReadLine();
    }
}
