using System.Diagnostics;
using System.Globalization;

namespace Heap_Sort
{
    internal class Program
    {
        

        static void Main(string[] args)
        {

            double[] arr = File.ReadAllLines(
            "C:\\Users\\fifar\\Documents\\Programing\\Algoritmy\\Bubble_Sort\\Bubble_Sort\\random_10M_interval.txt")
            .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
            .ToArray();

            Stopwatch sw = Stopwatch.StartNew();

            int n = arr.Length;

            
            for (int i = n / 2 - 1; i >= 0; i--)
            {
                int root = i;

                while (true)
                {
                    int largest = root;
                    int left = 2 * root + 1;
                    int right = 2 * root + 2;

                    if (left < n && arr[left] > arr[largest])
                        largest = left;

                    if (right < n && arr[right] > arr[largest])
                        largest = right;

                    if (largest == root)
                        break;

            
                    double temp = arr[root];
                    arr[root] = arr[largest];
                    arr[largest] = temp;

                    root = largest;
                }
            }

                        for (int i = n - 1; i > 0; i--)
            {
                
                double temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;

                int root = 0;

                while (true)
                {
                    int largest = root;
                    int left = 2 * root + 1;
                    int right = 2 * root + 2;

                    if (left < i && arr[left] > arr[largest])
                        largest = left;

                    if (right < i && arr[right] > arr[largest])
                        largest = right;

                    if (largest == root)
                        break;

                    
                    temp = arr[root];
                    arr[root] = arr[largest];
                    arr[largest] = temp;

                    root = largest;
                }
            }

            sw.Stop();

            Console.WriteLine($"{sw.ElapsedMilliseconds} ms");
            Console.WriteLine($"({sw.Elapsed.TotalSeconds:F3} s)");
        }
    }


}

