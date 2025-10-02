using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a sentence: ");
        string input = Console.ReadLine();

        string[] words = input.Split(' ');   
        Array.Reverse(words);                
        Console.WriteLine(string.Join(" ", words)); 
    }
}