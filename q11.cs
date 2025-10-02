using System;

class Program
{
    
    static void Main()
    {
        int[] arr1 = { 3, 8, 15, 20, 25, 3, 8, 15, 15, 8, 25, 0 };
        int[] freq = { };
        for (int i = 0; i < arr1.length(); i++)
        {
            freq[arr1[i]]++;
        }
        for (int i = 0; i < arr1.length(); i++)
        {
            Console.WriteLine(arr1[i] + " " + freq[arr1[i]] + "\n");
        }
    }
    
    
}

