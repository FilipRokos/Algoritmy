using System.Diagnostics;
using System.Globalization;

namespace Insertion_Sort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] arr = File.ReadAllLines(
            "C:\\Users\\fifar\\Documents\\Programing\\Algoritmy\\Bubble_Sort\\Bubble_Sort\\random_10M_interval.txt")
            .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
            .ToArray();
            Stopwatch sw = new Stopwatch();

            sw.Start();
            InsertionSort(arr);
            sw.Stop();

            Console.WriteLine($"{sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"({sw.Elapsed.TotalSeconds:F2} s)");

            Console.ReadLine();

        }
        public static void InsertionSort(double[] array)
        {
            double n = array.Length;

            for (int i = 1; i < n; i++)
            {
                double key = array[i];
                int j = i - 1;

                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }

                array[j + 1] = key;
            }
        }
    }
}
