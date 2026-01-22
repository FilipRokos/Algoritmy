using System;
using System.Globalization;

namespace Bubble_Sort
{
    internal class Program
    {
       
        
        static void Main(string[] args)
        {


            double[] arr = File.ReadAllLines(
            "C:\\Users\\fifar\\Documents\\Programing\\Algoritmy\\Bubble_Sort\\Bubble_Sort\\random_10M_interval.txt")
            .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
            .ToArray();

            double Progress = 0;
            Console.WriteLine(arr.Length);
            for (int pass = 0; pass < arr.Length - 1; pass++)
            {
                for (int i = 0; i < arr.Length - pass - 1; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        double temp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = temp;
                    }
                }

                double progress = (double)pass / arr.Length * 100;
                if (pass % 1000 == 0) 
                    Console.Write($"\rProgress: {progress:F2} %");
            }
           
        }
    }
}
