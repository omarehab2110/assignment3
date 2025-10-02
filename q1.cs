/*
Question 1: Explain the difference between passing (Value type parameters) by value and by reference then write a suitable C# example.
*/

using System;

static void IncrementByValue(int x)
{
    x++;
}

static void IncrementByReference(ref int x)
{
    x++;
}

class ProgramQ1
{
    static void MainQ1()
    {
        int a = 5;
        IncrementByValue(a); // a remains 5
        Console.WriteLine($"After IncrementByValue: {a}");
        IncrementByReference(ref a); // a becomes 6
        Console.WriteLine($"After IncrementByReference: {a}");
    }
}



