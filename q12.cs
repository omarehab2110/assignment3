using System;

public class ArrayMinMax
{
    public static void Main(string[] args)
    {
        int[] numbers = { 15, 7, 201, 42, 9, 88, 5, 107, -3, 60 };

        int maxVal = numbers[0];
        int minVal = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > maxVal)
            {
                maxVal = numbers[i];
            }

            if (numbers[i] < minVal)
            {
                minVal = numbers[i];
            }
        }

        Console.WriteLine($"Max element: {maxVal}");
        Console.WriteLine($"Min element: {minVal}");
    }
}
