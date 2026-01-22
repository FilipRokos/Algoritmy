using System.Globalization;

namespace SelectionSort

{
    internal class Program
    {
        static void Main()
        {
            double[] arr = File.ReadAllLines(
            "C:\\Users\\fifar\\Documents\\Programing\\Algoritmy\\Bubble_Sort\\Bubble_Sort\\random_10M_interval.txt")
            .Select(x => double.Parse(x, CultureInfo.InvariantCulture))
            .ToArray();



            ParallelSelectionSort(arr, 6, progress =>
            {
                Console.Write($"\rProgress: {progress:F2}%");
            });

            Console.WriteLine("\nSeřazené pole:");
            foreach (double x in arr)
            {
                Console.Write(x + " ");
            }
            Console.WriteLine();
        }


        struct MinResult
        {
            public double Value;
            public int Index;
        }

        static void ParallelSelectionSort(double[] arr, int threadCount, Action<double>? progressCallback = null)
        {
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                
                int remaining = n - i;
                int chunk = remaining / threadCount;
                if (chunk < 1) chunk = 1;

                MinResult[] results = new MinResult[threadCount];

                Parallel.For(0, threadCount, t =>
                {
                    int start = i + t * chunk;
                    int end = (t == threadCount - 1) ? n : start + chunk;

                    if (start >= n)
                    {
                        results[t].Value = double.MaxValue;
                        results[t].Index = start;
                        return;
                    }

                    double minVal = double.MaxValue;
                    int minIndex = start;

                    for (int j = start; j < end && j < n; j++)
                    {
                        if (arr[j] < minVal)
                        {
                            minVal = arr[j];
                            minIndex = j;
                        }
                    }

                    results[t].Value = minVal;
                    results[t].Index = minIndex;
                });

                
                double globalMinVal = double.MaxValue;
                int globalMinIdx = i;

                foreach (var r in results)
                {
                    if (r.Value < globalMinVal)
                    {
                        globalMinVal = r.Value;
                        globalMinIdx = r.Index;
                    }
                }

                
                (arr[i], arr[globalMinIdx]) = (arr[globalMinIdx], arr[i]);

                
                progressCallback?.Invoke((double)i / (n - 1) * 100.0);
            }

            progressCallback?.Invoke(100.0);
        }

        
    }

}
