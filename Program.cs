using ConsoleApp83;
class Program
{
    static void Main()
    {
        Mesa mesa = new Mesa();
        Filosofo1 F1 = new Filosofo1(mesa);
        Filosofo2 F2 = new Filosofo2(mesa);

        Console.WriteLine("Posição inicial: dois filósofos sentados, talheres e pratos na mesa.");
        mesa.MostrarEstado();

        // Caso 1: F1 comeu
        Console.WriteLine("\n=== Caso 1: F1 comeu ===");
        F1.Comer();
        mesa.MostrarEstado();

        // Caso 2: F2 comeu
        Console.WriteLine("\n=== Caso 2: F2 comeu ===");
        F2.Comer();
        mesa.MostrarEstado();

        // Caso 3: F2 e F1 comeram
        Console.WriteLine("\n=== Caso 3: F2 e F1 comeram (sequencial) ===");
        F2.Comer();
        F1.Comer();
        mesa.MostrarEstado();

        // Caso 4: F1 e F2 
        Console.WriteLine("\n=== Caso 4: F1 e F2 comeram (concorrente) ===");
        F1.Comer();
        F2.Comer();
        mesa.MostrarEstado();

        Console.WriteLine("\nSimulação concluída.");
    }
}