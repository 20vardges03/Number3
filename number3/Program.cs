using System;

class Program
{
    static void PrintMatrix(int[,] m, string msg)
    {
        Console.WriteLine(msg);
        int n = m.GetLength(0);

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write(m[i, j] + "\t");
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    static int MainDiagonalSum(int[,] m)
    {
        int n = m.GetLength(0);
        int sum = 0;
        for (int i = 0; i < n; i++)
            sum += m[i, i];
        return sum;
    }

    static int SecondaryDiagonalSum(int[,] m)
    {
        int n = m.GetLength(0);
        int sum = 0;
        for (int i = 0; i < n; i++)
            sum += m[i, n - 1 - i];
        return sum;
    }

    static void Main()
    {
        Console.Write("Մուտքագրեք n-ը: ");
        int n = int.Parse(Console.ReadLine());

        int[,] arr = new int[n, n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                arr[i, j] = rnd.Next(1, 10);

        PrintMatrix(arr, "Մատրիցը՝");

        int mainSum = MainDiagonalSum(arr);
        int secSum = SecondaryDiagonalSum(arr);
        double ratio = (double)mainSum / secSum;

        Console.WriteLine("Հիմնական անկյունագծի գումարը = " + mainSum);
        Console.WriteLine("Օժանդակ անկյունագծի գումարը = " + secSum);
        Console.WriteLine("Հարաբերությունը = " + ratio);
    }
}
