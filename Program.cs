using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        double[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        Array.Sort(data);
        int n = data.Length;

        Console.WriteLine("Sorted Data:");
        foreach (double num in data)
            Console.Write(num + " ");
        Console.WriteLine("\n");

        double mean = data.Average();
        double median = GetMedian(data);
        double mode = GetMode(data);
        double variance = data.Select(x => Math.Pow(x - mean, 2)).Sum() / n;
        double stdDev = Math.Sqrt(variance);
        double sumDev = data.Select(x => x - mean).Sum();

        double p20 = GetPercentile(data, 20);
        double p50 = GetPercentile(data, 50);

        double q1 = GetPercentile(data, 25);
        double q2 = GetPercentile(data, 50);
        double q3 = GetPercentile(data, 75);

        double range = data.Max() - data.Min();
        double iqr = q3 - q1;

        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Mode = " + mode);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("P20 = " + p20);
        Console.WriteLine("P50 = " + p50);
        Console.WriteLine("Q1 = " + q1);
        Console.WriteLine("Q2 = " + q2);
        Console.WriteLine("Q3 = " + q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("Interquartile Range = " + iqr);
        Console.WriteLine("Standard Deviation = " + stdDev);
        Console.WriteLine("Summation of Deviations = " + sumDev);

        Console.WriteLine("\nOutliers:");
        double lower = q1 - 1.5 * iqr;
        double upper = q3 + 1.5 * iqr;

        foreach (double x in data)
        {
            if (x < lower || x > upper)
                Console.WriteLine(x + " is an outlier");
            else
                Console.WriteLine(x + " is not an outlier");
        }
    }

    static double GetMedian(double[] arr)
    {
        int n = arr.Length;
        if (n % 2 == 0)
            return (arr[n / 2 - 1] + arr[n / 2]) / 2.0;
        else
            return arr[n / 2];
    }

    static double GetMode(double[] arr)
    {
        return arr.GroupBy(x => x)
                  .OrderByDescending(g => g.Count())
                  .First()
                  .Key;
    }

    static double GetPercentile(double[] arr, double p)
    {
        double pos = (p / 100.0) * (arr.Length - 1);
        int lower = (int)Math.Floor(pos);
        int upper = (int)Math.Ceiling(pos);

        if (lower == upper)
            return arr[lower];

        return arr[lower] + (pos - lower) * (arr[upper] - arr[lower]);
    }
}