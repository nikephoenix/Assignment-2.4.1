// See https://aka.ms/new-console-template for more information

using System;

public class Program
{
    public static void Main()
    {
        int n, sum = 0;

        Console.Write("Input the number of elements to be stored in the array: ");
        n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];

        Console.WriteLine($"Input {n} elements in the array :");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"element - {i} : ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
            sum += arr[i]; // add to sum while reading
        }

        Console.WriteLine($"Sum of all elements stored in the array is : {sum}");
    }
}

