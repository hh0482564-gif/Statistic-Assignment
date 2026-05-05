using System;

class Program
{
    static void Main()
    {
        double[] data = {115,182,191,31,196,1099,5,172,10,179,83,21,20,21,186,177,195,193,188,199,62,109,105,183,110};

        Array.Sort(data);

        double q1 = data[data.Length / 4];
        double q3 = data[3 * data.Length / 4];
        double iqr = q3 - q1;

        double lower = q1 - 1.5 * iqr;
        double upper = q3 + 1.5 * iqr;

        Console.WriteLine("Outliers:");

        foreach (double x in data)
        {
            if (x < lower || x > upper)
                Console.WriteLine(x);
        }
    }
}