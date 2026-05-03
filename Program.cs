using System;
using System.Linq;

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

        double Q1 = data.Take(n / 2).Average();
        double Q3 = data.Skip((n + 1) / 2).Average();
        double IQR = Q3 - Q1;

        double lowerBound = Q1 - 1.5 * IQR;
        double upperBound = Q3 + 1.5 * IQR;

        Console.WriteLine("Outliers:");

        foreach (var num in data)
        {
            if (num < lowerBound || num > upperBound)
            {
                Console.WriteLine(num);
            }
        }
    }
}