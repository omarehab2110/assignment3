using System;

static (int sum, int difference) Calculate(int a, int b, int c, int d)
{
    int sum = a + b;
    int difference = c - d;
    return (sum, difference);
}

class ProgramQ3
{
    static void MainQ3()
    {
        Console.WriteLine("Enter 4 integers:");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        int d = int.Parse(Console.ReadLine());
        var result = Calculate(a, b, c, d);
        Console.WriteLine($"Sum of first two: {result.sum}");
        Console.WriteLine($"Subtraction of last two: {result.difference}");
    }
}
