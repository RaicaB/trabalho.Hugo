using System;
class Mesa
{
    public bool Faca1 { get; set; } = true;
    public bool Garfo1 { get; set; } = true;
    public bool Prato1 { get; set; } = true;

    public bool Faca2 { get; set; } = true;
    public bool Garfo2 { get; set; } = true;
    public bool Prato2 { get; set; } = true;

    public void MostrarEstado()
    {
        Console.WriteLine("\n--- Estado da Mesa ---");
        Console.WriteLine($"Faca1: {(Faca1 ? "Na mesa" : "Com F1")}");
        Console.WriteLine($"Garfo1: {(Garfo1 ? "Na mesa" : "Com F1")}");
        Console.WriteLine($"Prato1: {(Prato1 ? "Na mesa" : "Usado")}");
        Console.WriteLine($"Faca2: {(Faca2 ? "Na mesa" : "Com F2")}");
        Console.WriteLine($"Garfo2: {(Garfo2 ? "Na mesa" : "Com F2")}");
        Console.WriteLine($"Prato2: {(Prato2 ? "Na mesa" : "Usado")}");
    }
}