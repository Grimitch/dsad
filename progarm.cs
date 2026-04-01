using System;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 2, 9, 1, 7, 3, 8 };

        Console.WriteLine("массив: " + string.Join(", ", numbers));

        Task<int> minTask = Task.Run(() => FindMin(numbers));
        Task<int> maxTask = Task.Run(() => FindMax(numbers));
        Task<double> avgTask = Task.Run(() => FindAverage(numbers));
        Task<int> sumTask = Task.Run(() => FindSum(numbers));

        Task.WhenAll(minTask, maxTask, avgTask, sumTask).Wait();

        Console.WriteLine("\nРезультаты:");
        Console.WriteLine("минимум: " + minTask.Result);
        Console.WriteLine("максимум: " + maxTask.Result);
        Console.WriteLine("cреднее: " + avgTask.Result);
        Console.WriteLine("cумма: " + sumTask.Result);
    }
    static int FindMin(int[] arr)
    {
        int min = arr[0];
        foreach (var n in arr)
        {
            if (n < min)
                min = n;
        }
        return min;
    }
    static int FindMax(int[] arr)
    {
        int max = arr[0];
        foreach (var n in arr)
        {
            if (n > max)
                max = n;
        }
        return max;
    }
    static double FindAverage(int[] arr)
    {
        int sum = 0;
        foreach (var n in arr)
        {
            sum += n;
        }
        return (double)sum / arr.Length;
    }
    static int FindSum(int[] arr)
    {
        int sum = 0;
        foreach (var n in arr)
        {
            sum += n;
        }
        return sum;
    }
}
