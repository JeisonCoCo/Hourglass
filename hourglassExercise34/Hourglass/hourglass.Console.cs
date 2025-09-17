internal class Program
{
    private static void Main(string[] args)
    {
      
        Console.Write("     Ingrese orden de la matriz: ");
        var n = int.Parse(Console.ReadLine()!);

        int[,] matriz = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matriz[i, j] = i * 2 + j;
            }
        }

        Console.WriteLine("  MATRIZ COMPLETA");
        Console.WriteLine("\n");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"{matriz[i, j],4}");
            }
            Console.WriteLine();

        }
        Console.WriteLine("\n");

        Console.WriteLine($"  RELOJ DE ARENA\n");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i <= j && i + j <= n - 1 || i >= j && i + j >= n - 1)
                    Console.Write($"{matriz[i, j],4}");
                else
                    Console.Write("    ");
            }
            Console.WriteLine();
        }
    }
}

