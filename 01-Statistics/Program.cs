using System;
using System.Linq;

class Program
{
    static void Main()
    {
        double[] data = {115,182,191,31,196,1099,5,172,10,179,83,21,20,21,186,177,195,193,188,199,62,109,105,183,110};

        Array.Sort(data);

        double mean = data.Average();
        double median = data[data.Length / 2];
        double sum = data.Sum();

        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();
        double stdDev = Math.Sqrt(variance);

        double q1 = data[data.Length / 4];
        double q2 = median;
        double q3 = data[3 * data.Length / 4];

        double range = data.Max() - data.Min();
        double iqr = q3 - q1;

        Console.WriteLine("Mean = " + mean);
        Console.WriteLine("Median = " + median);
        Console.WriteLine("Variance = " + variance);
        Console.WriteLine("Standard Deviation = " + stdDev);
        Console.WriteLine("Q1 = " + q1);
        Console.WriteLine("Q2 = " + q2);
        Console.WriteLine("Q3 = " + q3);
        Console.WriteLine("Range = " + range);
        Console.WriteLine("IQR = " + iqr);
        Console.WriteLine("Sum = " + sum);
    }
}