using System.Diagnostics;
using System.Globalization;

namespace Quic_Sort
{
    internal class Program
    {

        static void Main()
        {
            double[] arr = File.ReadAllLines(
            "C:\\Users\\fifar\\Documents\\Programing\\Algoritmy\\Bubble_Sort\\Bubble_Sort\\random_10M_interval.txt")
            .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
            .ToArray();

            Stopwatch sw = new Stopwatch();

            sw.Start();
            QuickSort(arr, 0, arr.Length - 1);
            sw.Stop();

            Console.WriteLine($"{sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"({sw.Elapsed.TotalSeconds:F3} s)");

            Console.ReadLine();
        }

        public static void QuickSort(double[] array, int left, int right)
        {
            if (left >= right)
                return;

            int pivotIndex = Partition(array, left, right);

            QuickSort(array, left, pivotIndex - 1);
            QuickSort(array, pivotIndex + 1, right);
        }

        private static int Partition(double[] array, int left, int right)
        {
            double pivot = array[right]; 
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (array[j] <= pivot)
                {
                    i++;
                    Swap(array, i, j);
                }
            }

            Swap(array, i + 1, right);
            return i + 1;
        }

        private static void Swap(double[] array, int i, int j)
        {
            double temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

}

