public static class Program
{
    public static void Main()
    {
        Console.WriteLine(BuscaBinaria(new int[] { 1, 2, 3, 4, 5 }, 3));
    }

    //public static double Fibonacci(int n)
    //{
    //    if (n <= 0)
    //        return 0;
    //    if (n == 1)
    //        return 1;
        
    //    return Fibonacci(n - 1) + Fibonacci(n - 2);
    //}

    public static int BuscaBinaria(int[] arr, int target)
    {
        var esq = 0;
        var dir = arr.Length - 1;

        while (esq <= dir)
        {
            var mid = esq + (dir - esq) / 2;

            if (arr[mid] == target) 
                return mid;
            
            else if 
                (arr[mid] < target) esq = mid + 1;
            
            else
                dir = mid - 1;
        }
        return -1; 
    }


}