using System.Diagnostics;
using System.Globalization;

namespace Merge_Sort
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
            MergeSort(arr);
            sw.Stop();

            Console.WriteLine($"{sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"({sw.Elapsed.TotalSeconds:F3} s)");

            Console.ReadLine();
        }

        public static void MergeSort(double[] array)
        {
            double[] temp = new double[array.Length];
            MergeSort(array, temp, 0, array.Length - 1);
        }

        private static void MergeSort(double[] array, double[] temp, int left, int right)
        {
            if (left >= right)
                return;

            int mid = (left + right) / 2;

            MergeSort(array, temp, left, mid);
            MergeSort(array, temp, mid + 1, right);

            Merge(array, temp, left, mid, right);
        }

        private static void Merge(double[] array, double[] temp, int left, int mid, int right)
        {
            int i = left;
            int j = mid + 1;
            int k = left;

            while (i <= mid && j <= right)
            {
                if (array[i] <= array[j])
                    temp[k++] = array[i++];
                else
                    temp[k++] = array[j++];
            }

            while (i <= mid)
                temp[k++] = array[i++];

            while (j <= right)
                temp[k++] = array[j++];

            for (int x = left; x <= right; x++)
                array[x] = temp[x];
        }
    }

}

