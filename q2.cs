using System;

static void ChangeArrayByValue(int[] arr)
{
    arr[0] = 100; // Modifies the array contents
    arr = new int[] { 200, 300 }; // Only changes local reference
}

static void ChangeArrayByReference(ref int[] arr)
{
    arr[0] = 400; // Modifies the array contents
    arr = new int[] { 500, 600 }; // Changes the original reference
}

class ProgramQ2
{
    static void MainQ2()
    {
        int[] numbers = { 1, 2 };
        ChangeArrayByValue(numbers);
        Console.WriteLine($"After ChangeArrayByValue: {numbers[0]}, {numbers[1]}"); // 100, 2
        ChangeArrayByReference(ref numbers);
        Console.WriteLine($"After ChangeArrayByReference: {numbers[0]}, {numbers[1]}"); // 500, 600
    }
}
