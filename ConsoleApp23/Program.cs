using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        Array.Sort(data);
        int n = data.Length;

        // Mean
        double mean = data.Average();

        // Median
        double median;
        if (n % 2 == 0)
            median = (data[n / 2 - 1] + data[n / 2]) / 2.0;
        else
            median = data[n / 2];

        // Mode
        var mode = data.GroupBy(x => x)
                       .OrderByDescending(g => g.Count())
                       .First()
                       .Key;

        // Variance
        double variance = data.Sum(x => Math.Pow(x - mean, 2)) / n;

        // Standard Deviation
        double stdDev = Math.Sqrt(variance);

        // Range
        int range = data.Max() - data.Min();

        // Quartiles
        double Q2 = median; // Second Quartile
        double Q1 = data[n / 4];
        double Q3 = data[(3 * n) / 4];

        // Interquartile Range
        double IQR = Q3 - Q1;

        // Percentiles
        double P20 = data[(int)(0.20 * n)];
        double P50 = median;

        // Summation
        int sum = data.Sum();

        Console.WriteLine("Sorted Data:");
        foreach (int num in data)
            Console.Write(num + " ");

        Console.WriteLine("\n");

        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("P20 = " + P20);
        Console.WriteLine("P50 = " + P50);
        Console.WriteLine("Second Quartile (Q2) = " + Q2);
        Console.WriteLine("Third Quartile (Q3) = " + Q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("Interquartile Range = " + IQR);
        Console.WriteLine("Standard Deviation = " + stdDev);
        Console.WriteLine("Summation = " + sum);
    }
}
