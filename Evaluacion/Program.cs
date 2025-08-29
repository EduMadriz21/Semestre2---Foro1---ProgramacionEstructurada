using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese la calificación del estudiante: ");
        int nota = int.Parse(Console.ReadLine());

        switch (nota)
        {
            case int n when (n >= 70):
                Console.WriteLine("Aprobado");
                break;
            case int n when (n >= 50 && n <= 69):
                Console.WriteLine("Recuperación");
                break;
            case int n when (n < 50):
                Console.WriteLine("Reprobado");
                break;
            default:
                Console.WriteLine("Valor inválido.");
                break;
        }
    }
}
